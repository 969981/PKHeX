using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class RaidSixAudit
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p,IEncounterable e,ulong seed=0){
 p.RefreshChecksum();var a=new LegalityAnalysis(p);
 if(!p.ChecksumValid||!a.Valid)return false;
 if(Equals(e,a.EncounterOriginal))return true;
 // A source selector can prefer a different matching raid when 6V overlaps.
 // Limited to the two fossil species; prove the original template explicitly.
 if(seed==0||p.Species is not (881 or 883)||e is not EncounterStatic8N n||n.Species!=p.Species||n.Form!=p.Form)return false;
 var evo=new EvoCriteria{Species=p.Species,Form=p.Form,LevelMin=p.MetLevel,LevelMax=p.CurrentLevel};
 var (possible,force)=n.IsPossibleSeed(p,seed,true);
 bool proven=possible&&!force&&n.IsMatchExact(p,evo)&&n.GetMatchRating(p)==EncounterMatchRating.Match&&n.Verify(p,seed);
 if(proven)Console.WriteLine($"SOURCE_OVERLAP original={e.Name}; selected={a.EncounterOriginal.Name}; species={p.Species}; seed={seed:X16}; exact=true; rating=Match; seed_verified=true");
 return proven;
}
 static ulong Mix(ulong x){x=(x^(x>>30))*0xBF58476D1CE4E5B9UL;x=(x^(x>>27))*0x94D049BB133111EBUL;return x^(x>>31);}
 static uint Xor(uint a,uint b){uint x=a^b;return (x^(x>>16))&65535;}
 public static int Run(string path,string output)
 {
  var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
  var occupied=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  var used=new HashSet<ulong>();
  string? approval=Environment.GetEnvironmentVariable("CBOX_RAID_APPROVED");
  var approved=approval is null?null:File.ReadLines(approval).Skip(1).Select(x=>x.Split('\t')).Where(x=>x[17]=="PASS").ToDictionary(x=>int.Parse(x[0]));
  var copy=save.Clone();var changes=new Dictionary<int,PKM>();
  string? poolPath=Environment.GetEnvironmentVariable("CBOX_RAID_POOL");
  var pool=poolPath is null?null:File.ReadLines(poolPath).Skip(1).Select(x=>x.Split('\t')).Select(x=>(F:int.Parse(x[0]),Seed:Convert.ToUInt64(x[1],16))).Distinct().GroupBy(x=>x.F).ToDictionary(x=>x.Key,x=>x.Select(z=>z.Seed).ToArray());
  var global=Environment.GetEnvironmentVariable("CBOX_RAID_GLOBAL");if(global is not null)foreach(var row in File.ReadLines(global)){var x=row.Split('\t');occupied.Add((Convert.ToUInt32(x[0],16),Convert.ToUInt32(x[1],16)));}
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  long limit=long.Parse(Environment.GetEnvironmentVariable("CBOX_RAID_TRIALS")??"20000000");
  ulong salt=ulong.Parse(Environment.GetEnvironmentVariable("CBOX_RAID_SALT")??"610001");
  int target=0,pass=0;long trials=0;
  using var log=new StreamWriter(Path.Combine(output,"raid-six.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tMetLevel\tTemplate\tFlawless\tShinyRule\tAbilityRule\tOriginalSeedStatus\tOriginalSeed\tTrials\tSeed\tEC\tPID\tOldHash\tCandidateHash\tStatus");
  for(int i=0;i<prior.Length;i++){
   if(prior[i] is not PK8 old||old.Species==0||old.IVTotal==186)continue;
   var la=new LegalityAnalysis(old);if(!la.Valid||!old.ChecksumValid)throw new IOException("Baseline");
   var e=la.EncounterOriginal;
   if(e is not EncounterStatic8N&&e is not EncounterStatic8ND)continue;
   if(!RealCarrier.Own(old,save)||old.IsEgg||old is IHomeTrack {HasTracker:true}||save.IsBoxSlotOverwriteProtected(i))continue;
   target++;if(approved is not null&&!approved.ContainsKey(i))continue;
   var f=((IFlawlessIVCount)e).FlawlessIVCount;var nd=e as EncounterStatic8ND;var n=e as EncounterStatic8N;
   var sh=n?.Shiny??nd!.Shiny;var ab=n?.Ability??nd!.Ability;
   var oldStatus=n is not null?n.TryGetSeed(old,out ulong oldSeed):nd!.TryGetSeed(old,out oldSeed);
   var tr=new SimpleTrainerInfo(save.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
   var g=old.Clone();int shinyOk=0,levelOk=0,ivOk=0,identityOk=0,seedOk=0,legalOk=0;string firstFailure="";bool found=false;long count=0;ulong hit=0;string ec="",pid="",hash="";
   var selected=pool is null?null:pool.GetValueOrDefault(f)??Array.Empty<ulong>();
   for(long j=0;j<(approved is null?(selected is null?limit:selected.Length):1);j++){
    count++;
    ulong seed=approved is null?(selected is null?Mix(salt+unchecked((ulong)j)*0x9E3779B97F4A7C15UL+old.EncryptionConstant):selected[j]):Convert.ToUInt64(approved[i][12],16);
    // Constrain the native xoroshiro IV draws; preserve deterministic approved replay.
    if(approved is null&&selected is null&&Environment.GetEnvironmentVariable("CBOX_RAID_GF2")=="1"&&f<6&&j%16!=15){
     int first=3+f+(int)(j%8);
     if(!LAReverse6V.TrySample(first,seed,out seed,6-f))continue;
    }
    if(used.Contains(seed))continue;
    var r=new Xoroshiro128Plus(seed);_ = r.NextInt();var tid=(uint)r.NextInt();var raw=(uint)r.NextInt();
    bool shiny=Xor(tid,raw)<16;if(sh==Shiny.Never)shiny=false;
    if(shiny!=old.IsShiny)continue;shinyOk++;
    if(n is not null){var (possible,force)=n.IsPossibleSeed(old,seed,true);if(!possible||force&&old.IsShiny)continue;}
    levelOk++;if(n is not null)n.GenerateSeed64(g,tr,seed);else nd!.GenerateSeed64(g,tr,seed);if(g.IVTotal==186)ivOk++;
    if(g.IVTotal!=186||g.IsShiny!=old.IsShiny||(g.ShinyXor==0)!=(old.ShinyXor==0)||g.Gender!=old.Gender||g.Nature!=old.Nature||g.Ability!=old.Ability||g.AbilityNumber!=old.AbilityNumber||occupied.Contains((g.EncryptionConstant,g.PID)))continue;
    identityOk++;var q=old.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.IV_HP=q.IV_ATK=q.IV_DEF=q.IV_SPA=q.IV_SPD=q.IV_SPE=31;q.HyperTrainFlags=0;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.ResetPartyStats();
    bool verified=n is not null?n.Verify(q,seed):nd!.Verify(q,seed,old.MetLevel<nd.Level);
    if(!verified){if(firstFailure=="")firstFailure="Native verify false";continue;}seedOk++;if(!Valid(q,e,seed)||q.CurrentLevel!=old.CurrentLevel){if(firstFailure=="")firstFailure=new LegalityAnalysis(q).Report().Replace('\n',' ').Replace('\r',' ');continue;}legalOk++;
    var replay=old.Clone();if(n is not null)n.GenerateSeed64(replay,tr,seed);else nd!.GenerateSeed64(replay,tr,seed);
    if(replay.IVTotal!=186||replay.PID!=q.PID||replay.EncryptionConstant!=q.EncryptionConstant||replay.HeightScalar!=q.HeightScalar||replay.WeightScalar!=q.WeightScalar||replay.Nature!=q.Nature||replay.Gender!=q.Gender||replay.AbilityNumber!=q.AbilityNumber)throw new IOException("Replay mismatch");
    if(approved is not null){
     if(H(old)!=approved[i][15]||H(q)!=approved[i][16])throw new IOException("Approved hash mismatch");
     var undo=q.Clone();undo.EncryptionConstant=old.EncryptionConstant;undo.PID=old.PID;
     undo.IV_HP=old.IV_HP;undo.IV_ATK=old.IV_ATK;undo.IV_DEF=old.IV_DEF;undo.IV_SPA=old.IV_SPA;undo.IV_SPD=old.IV_SPD;undo.IV_SPE=old.IV_SPE;
     undo.HyperTrainFlags=old.HyperTrainFlags;undo.HeightScalar=old.HeightScalar;undo.WeightScalar=old.WeightScalar;
     undo.ResetPartyStats();undo.RefreshChecksum();var norm=old.Clone();norm.ResetPartyStats();norm.RefreshChecksum();
     if(!Stored(undo).SequenceEqual(Stored(norm)))throw new IOException("Unapproved field changed");
     copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);
     if(!Stored(back).SequenceEqual(Stored(q))||!Valid(back,e,seed))throw new IOException("Slot mismatch");changes[i]=back;
    }
    used.Add(seed);occupied.Add((q.EncryptionConstant,q.PID));pass++;found=true;hit=seed;ec=q.EncryptionConstant.ToString("X8");pid=q.PID.ToString("X8");hash=H(q);break;
   }
   Console.WriteLine($"DIAG {i} {old.Species}: shiny={shinyOk} level={levelOk} iv={ivOk} identity={identityOk} verify={seedOk} legal={legalOk} first={firstFailure}");
   trials+=count;log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{old.MetLevel}\t{e.Name}\t{f}\t{sh}\t{ab}\t{oldStatus}\t{oldSeed:X16}\t{count}\t{(found?hit.ToString("X16"):"")}\t{ec}\t{pid}\t{H(old)}\t{hash}\t{(found?"PASS":"BOUNDED_NO_HIT")}");
  }
  if(approved is not null){
   if(changes.Count!=approved.Count)throw new IOException("Missing approved candidates");
   var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
   if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
   for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
   for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Slot");if(q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Strict legality");}
   File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  }
  if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  var json=JsonSerializer.Serialize(new{target,pass,trials,limit,salt,changed=changes.Count,limitation="Finite search, explicit raid verification and deterministic replay; apply only exact approved hashes, not proof of game session availability or HOME acceptance."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}