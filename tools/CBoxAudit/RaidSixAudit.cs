using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class RaidSixAudit
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static ulong Mix(ulong x){x=(x^(x>>30))*0xBF58476D1CE4E5B9UL;x=(x^(x>>27))*0x94D049BB133111EBUL;return x^(x>>31);}
 static uint Xor(uint a,uint b){uint x=a^b;return (x^(x>>16))&65535;}
 public static int Run(string path,string output)
 {
  var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
  var occupied=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  var used=new HashSet<ulong>();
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
   target++;
   var f=((IFlawlessIVCount)e).FlawlessIVCount;var nd=e as EncounterStatic8ND;var n=e as EncounterStatic8N;
   var sh=n?.Shiny??nd!.Shiny;var ab=n?.Ability??nd!.Ability;
   var oldStatus=n is not null?n.TryGetSeed(old,out ulong oldSeed):nd!.TryGetSeed(old,out oldSeed);
   var tr=new SimpleTrainerInfo(save.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
   var g=old.Clone();bool found=false;long count=0;ulong hit=0;string ec="",pid="",hash="";
   for(long j=0;j<limit;j++){
    count++;
    ulong seed=Mix(salt+unchecked((ulong)j)*0x9E3779B97F4A7C15UL+old.EncryptionConstant);
    if(used.Contains(seed))continue;
    var r=new Xoroshiro128Plus(seed);_ = r.NextInt();var tid=(uint)r.NextInt();var raw=(uint)r.NextInt();
    bool shiny=Xor(tid,raw)<16;if(sh==Shiny.Never)shiny=false;
    if(shiny!=old.IsShiny)continue;
    if(n is not null){var (possible,force)=n.IsPossibleSeed(old,seed,true);if(!possible||force&&old.IsShiny)continue;}
    if(n is not null)n.GenerateSeed64(g,tr,seed);else nd!.GenerateSeed64(g,tr,seed);
    if(g.IVTotal!=186||g.IsShiny!=old.IsShiny||(g.ShinyXor==0)!=(old.ShinyXor==0)||g.Gender!=old.Gender||g.Nature!=old.Nature||g.Ability!=old.Ability||g.AbilityNumber!=old.AbilityNumber||occupied.Contains((g.EncryptionConstant,g.PID)))continue;
    var q=old.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.IV_HP=q.IV_ATK=q.IV_DEF=q.IV_SPA=q.IV_SPD=q.IV_SPE=31;q.HyperTrainFlags=0;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.ResetPartyStats();
    bool verified=n is not null?n.Verify(q,seed):nd!.Verify(q,seed,old.MetLevel<nd.Level);
    if(!verified||!Valid(q,e)||q.CurrentLevel!=old.CurrentLevel)continue;
    var replay=old.Clone();if(n is not null)n.GenerateSeed64(replay,tr,seed);else nd!.GenerateSeed64(replay,tr,seed);
    if(replay.IVTotal!=186||replay.PID!=q.PID||replay.EncryptionConstant!=q.EncryptionConstant||replay.HeightScalar!=q.HeightScalar||replay.WeightScalar!=q.WeightScalar||replay.Nature!=q.Nature||replay.Gender!=q.Gender||replay.AbilityNumber!=q.AbilityNumber)throw new IOException("Replay mismatch");
    used.Add(seed);occupied.Add((q.EncryptionConstant,q.PID));pass++;found=true;hit=seed;ec=q.EncryptionConstant.ToString("X8");pid=q.PID.ToString("X8");hash=H(q);break;
   }
   trials+=count;log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{old.MetLevel}\t{e.Name}\t{f}\t{sh}\t{ab}\t{oldStatus}\t{oldSeed:X16}\t{count}\t{(found?hit.ToString("X16"):"")}\t{ec}\t{pid}\t{H(old)}\t{hash}\t{(found?"PASS":"BOUNDED_NO_HIT")}");
  }
  if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  var json=JsonSerializer.Serialize(new{target,pass,trials,limit,salt,limitation="Read-only, finite search, explicit raid verification and deterministic replay; not proof of game session availability or HOME acceptance."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}