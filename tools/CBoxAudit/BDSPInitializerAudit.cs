using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class BDSPInitializerAudit
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 public static int Run(string path,string pool,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  if(save.Version is not (GameVersion.BD or GameVersion.SP))throw new IOException("BDSP only");
  var rows=File.ReadLines(pool).Skip(1).Select(x=>x.Split('\t')).Where(x=>int.Parse(x[0])==(save.Version==GameVersion.BD?0:1)).ToArray();
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
  string? approval=Environment.GetEnvironmentVariable("CBOX_BDSP_APPROVED");
  var approved=approval is null?null:File.ReadLines(approval).Skip(1).Select(x=>x.Split('\t')).Where(x=>x[14]=="PASS"&&x[0]==save.Version.ToString()).ToDictionary(x=>int.Parse(x[1]));
  var copy=save.Clone();var changes=new Dictionary<int,PKM>();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var used=new HashSet<(uint,int)>();var occupied=prior.Where(x=>x.Species!=0).Select(x=>(x.EncryptionConstant,x.PID)).ToHashSet();
  int target=0,pass=0,tests=0;using var log=new StreamWriter(Path.Combine(output,"initializer-replay.tsv"));
  log.WriteLine("Slot\tSpecies\tForm\tLevel\tSeed32\tOffset\tState0\tState1\tEC\tPID\tAbility\tOldHash\tCandidateHash\tStatus");
  for(int i=0;i<prior.Length;i++){
   if(prior[i] is not PB8 old||old.Species==0||old.IVTotal==186)continue;
   var a=new LegalityAnalysis(old);if(!a.Valid||!old.ChecksumValid)throw new IOException("Baseline");
   if(a.EncounterOriginal is not EncounterStatic8b {IsRoaming:false,FlawlessIVCount:3} e||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||save.IsBoxSlotOverwriteProtected(i))continue;
   target++;if(approved is not null&&!approved.ContainsKey(i))continue;bool found=false;
   var c=EncounterCriteria.Unrestricted with{Nature=old.Nature,Gender=(Gender)old.Gender,Shiny=old.IsShiny?(old.ShinyXor==0?Shiny.AlwaysSquare:Shiny.AlwaysStar):Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
   foreach(var row in rows){
    uint seed=Convert.ToUInt32(row[1],16);int offset=int.Parse(row[2]);if(used.Contains((seed,offset))||approved is not null&&(Convert.ToUInt32(approved[i][5],16)!=seed||int.Parse(approved[i][6])!=offset))continue;tests++;
    var rng=new XorShift128(seed);for(int j=0;j<offset;j++)rng.Next();var (s0,s1)=rng.GetState64();
    var g=old.Clone();if(!Wild8bRNG.TryApplyFromSeed(g,c,e.Shiny==Shiny.Never?Shiny.Never:Shiny.Random,3,rng,e.Ability))continue;
    if(g.EncryptionConstant!=Convert.ToUInt32(row[3],16)||g.PID!=Convert.ToUInt32(row[4],16))throw new IOException("Native prefilter disagreement");
    if(g.IVTotal!=186||g.IsShiny!=old.IsShiny||(g.ShinyXor==0)!=(old.ShinyXor==0)||g.Nature!=old.Nature||g.Gender!=old.Gender||g.Ability!=old.Ability||g.AbilityNumber!=old.AbilityNumber||occupied.Contains((g.EncryptionConstant,g.PID)))continue;
    var q=old.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.IV_HP=q.IV_ATK=q.IV_DEF=q.IV_SPA=q.IV_SPD=q.IV_SPE=31;q.HyperTrainFlags=0;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.ResetPartyStats();
    if(!Valid(q,e)||q.CurrentLevel!=old.CurrentLevel)continue;
    if(approved is not null){
     if(H(old)!=approved[i][12]||H(q)!=approved[i][13])throw new IOException("Approved hash mismatch");
     var undo=q.Clone();undo.EncryptionConstant=old.EncryptionConstant;undo.PID=old.PID;
     undo.IV_HP=old.IV_HP;undo.IV_ATK=old.IV_ATK;undo.IV_DEF=old.IV_DEF;undo.IV_SPA=old.IV_SPA;undo.IV_SPD=old.IV_SPD;undo.IV_SPE=old.IV_SPE;
     undo.HyperTrainFlags=old.HyperTrainFlags;undo.HeightScalar=old.HeightScalar;undo.WeightScalar=old.WeightScalar;
     undo.ResetPartyStats();undo.RefreshChecksum();var norm=old.Clone();norm.ResetPartyStats();norm.RefreshChecksum();
     if(!Stored(undo).SequenceEqual(Stored(norm)))throw new IOException("Unapproved bytes changed");
     copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);
     if(!Stored(back).SequenceEqual(Stored(q))||!Valid(back,e))throw new IOException("Slot mismatch");changes[i]=back;
    }
    used.Add((seed,offset));occupied.Add((q.EncryptionConstant,q.PID));found=true;pass++;
    log.WriteLine($"{i}\t{q.Species}\t{q.Form}\t{q.CurrentLevel}\t{seed:X8}\t{offset}\t{s0:X16}\t{s1:X16}\t{q.EncryptionConstant:X8}\t{q.PID:X8}\t{q.AbilityNumber}\t{H(old)}\t{H(q)}\tPASS");break;
   }
   if(!found)log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t\t\t\t\t\t\t{old.AbilityNumber}\t{H(old)}\t\tNO_MATCH");
  }
  if(approved is not null){
   if(changes.Count!=approved.Count)throw new IOException("Missing approved candidates");
   var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
   if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
   for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
   for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Readback slot");if(q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Strict legality");}
   File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  }
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  var json=JsonSerializer.Serialize(new{target,pass,tests,pool=rows.Length,changed=changes.Count,limitation="Native PKHeX XorShift128(uint) initializer and offset replay. Optional approved hash write in development only. Does not establish actual game boot seeding or encounter scheduling."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}