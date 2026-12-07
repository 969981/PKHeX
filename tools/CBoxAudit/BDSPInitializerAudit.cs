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
  var used=new HashSet<(uint,int)>();var occupied=prior.Where(x=>x.Species!=0).Select(x=>(x.EncryptionConstant,x.PID)).ToHashSet();
  int target=0,pass=0,tests=0;using var log=new StreamWriter(Path.Combine(output,"initializer-replay.tsv"));
  log.WriteLine("Slot\tSpecies\tForm\tLevel\tSeed32\tOffset\tState0\tState1\tEC\tPID\tAbility\tOldHash\tCandidateHash\tStatus");
  for(int i=0;i<prior.Length;i++){
   if(prior[i] is not PB8 old||old.Species==0||old.IVTotal==186)continue;
   var a=new LegalityAnalysis(old);if(!a.Valid||!old.ChecksumValid)throw new IOException("Baseline");
   if(a.EncounterOriginal is not EncounterStatic8b {IsRoaming:false,FlawlessIVCount:3} e||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||save.IsBoxSlotOverwriteProtected(i))continue;
   target++;bool found=false;
   var c=EncounterCriteria.Unrestricted with{Nature=old.Nature,Gender=(Gender)old.Gender,Shiny=old.IsShiny?(old.ShinyXor==0?Shiny.AlwaysSquare:Shiny.AlwaysStar):Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
   foreach(var row in rows){
    uint seed=Convert.ToUInt32(row[1],16);int offset=int.Parse(row[2]);if(used.Contains((seed,offset)))continue;tests++;
    var rng=new XorShift128(seed);for(int j=0;j<offset;j++)rng.Next();var (s0,s1)=rng.GetState64();
    var g=old.Clone();if(!Wild8bRNG.TryApplyFromSeed(g,c,e.Shiny==Shiny.Never?Shiny.Never:Shiny.Random,3,rng,e.Ability))continue;
    if(g.EncryptionConstant!=Convert.ToUInt32(row[3],16)||g.PID!=Convert.ToUInt32(row[4],16))throw new IOException("Native prefilter disagreement");
    if(g.IVTotal!=186||g.IsShiny!=old.IsShiny||(g.ShinyXor==0)!=(old.ShinyXor==0)||g.Nature!=old.Nature||g.Gender!=old.Gender||g.Ability!=old.Ability||g.AbilityNumber!=old.AbilityNumber||occupied.Contains((g.EncryptionConstant,g.PID)))continue;
    var q=old.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.IV_HP=q.IV_ATK=q.IV_DEF=q.IV_SPA=q.IV_SPD=q.IV_SPE=31;q.HyperTrainFlags=0;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.ResetPartyStats();
    if(!Valid(q,e)||q.CurrentLevel!=old.CurrentLevel)continue;
    used.Add((seed,offset));occupied.Add((q.EncryptionConstant,q.PID));found=true;pass++;
    log.WriteLine($"{i}\t{q.Species}\t{q.Form}\t{q.CurrentLevel}\t{seed:X8}\t{offset}\t{s0:X16}\t{s1:X16}\t{q.EncryptionConstant:X8}\t{q.PID:X8}\t{q.AbilityNumber}\t{H(old)}\t{H(q)}\tPASS");break;
   }
   if(!found)log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t\t\t\t\t\t\t{old.AbilityNumber}\t{H(old)}\t\tNO_MATCH");
  }
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  var json=JsonSerializer.Serialize(new{target,pass,tests,pool=rows.Length,limitation="Native PKHeX XorShift128(uint) initializer and offset replay. Does not establish actual game boot seeding or encounter scheduling. Read-only, no save write."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}