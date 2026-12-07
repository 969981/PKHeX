using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class Seed32RefineAudit
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool SW(PK8 p,uint seed,int flawless){
  var r=new Xoroshiro128Plus(seed);p.EncryptionConstant=(uint)r.NextInt(uint.MaxValue);p.PID=(uint)r.NextInt(uint.MaxValue);
  Span<int> iv=stackalloc int[6];iv.Fill(-1);
  for(int i=0;i<flawless;i++){int j;do{j=(int)r.NextInt(6);}while(iv[j]!=-1);iv[j]=31;}
  for(int i=0;i<6;i++)if(iv[i]==-1)iv[i]=(int)r.NextInt(32);
  p.IV_HP=iv[0];p.IV_ATK=iv[1];p.IV_DEF=iv[2];p.IV_SPA=iv[3];p.IV_SPD=iv[4];p.IV_SPE=iv[5];
  p.HeightScalar=(byte)(r.NextInt(129)+r.NextInt(128));p.WeightScalar=(byte)(r.NextInt(129)+r.NextInt(128));
  return p.IVTotal==186;
 }
 public static int Run(string path,string seeds,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var input=File.ReadLines(seeds).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>Convert.ToUInt32(x.Trim(),16)).Distinct().ToArray();
  var used=new HashSet<uint>();var occupied=new HashSet<(uint,uint)>();for(int i=0;i<save.SlotCount;i++){var p=save.GetBoxSlotAtIndex(i);if(p.Species!=0)occupied.Add((p.EncryptionConstant,p.PID));}
  string? approval=Environment.GetEnvironmentVariable("CBOX_SEED32_APPROVED");
  var approved=approval is null?null:File.ReadLines(approval).Skip(1).Select(x=>x.Split('\t')).Where(x=>x[15]=="PASS").ToDictionary(x=>int.Parse(x[0]));
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();var changes=new Dictionary<int,PKM>();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  int target=0,pass=0,tests=0,raid=0;using var log=new StreamWriter(Path.Combine(output,"seed-replay.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tOrigin\tShinyXorBefore\tShinyXorAfter\tAbility\tSeed\tEC\tPID\tHeight\tWeight\tHashBefore\tHashCandidate\tStatus");
  for(int i=0;i<save.SlotCount;i++){
   var old=save.GetBoxSlotAtIndex(i);if(old.Species==0)continue;var a=new LegalityAnalysis(old);if(!old.ChecksumValid||!a.Valid)throw new IOException("Baseline");
   if(old.IVTotal==186||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||a.EncounterMatch is MysteryGift||a.EncounterOriginal is MysteryGift or IFixedTrainer {IsFixedTrainer:true})continue;
   var e=a.EncounterOriginal;bool bd=e is EncounterStatic8b {IsRoaming:true};bool sw=e is EncounterStatic8 {IsOverworldCorrelation:true};if(!bd&&!sw){if(old is PK8){raid++;log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{e.GetType().Name}\t{old.ShinyXor}\t\t{old.AbilityNumber}\t\t\t\t\t\t{H(old)}\t\tSEPARATE_RNG_MODEL");}continue;}
   target++;if(approved is not null&&!approved.ContainsKey(i))continue;bool found=false;
   foreach(uint seed in input){if(used.Contains(seed)||approved is not null&&Convert.ToUInt32(approved[i][8],16)!=seed)continue;tests++;var q=old.Clone();bool ok;
    if(bd&&q is PB8 b&&e is EncounterStatic8b enc){var c=EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31,Shiny=old.IsShiny?(old.ShinyXor==0?Shiny.AlwaysSquare:Shiny.AlwaysStar):Shiny.Never};ok=Roaming8bRNG.TryApplyFromSeed(b,c,enc.Shiny==Shiny.Random?Shiny.Random:enc.Shiny,enc.FlawlessIVCount,seed)&&Roaming8bRNG.ValidateRoamingEncounter(b,enc.Shiny,enc.FlawlessIVCount);}
    else if(sw&&q is PK8 s&&e is EncounterStatic8 w){ok=SW(s,seed,w.FlawlessIVCount)&&Overworld8RNG.ValidateOverworldEncounter(s,seed,w.Shiny==Shiny.Random?Shiny.FixedValue:w.Shiny,w.FlawlessIVCount);}
    else continue;
    if(!ok||q.IVTotal!=186||q.IsShiny!=old.IsShiny||(q.ShinyXor==0)!=(old.ShinyXor==0)||q.Ability!=old.Ability||q.AbilityNumber!=old.AbilityNumber||q.Nature!=old.Nature||q.Gender!=old.Gender||occupied.Contains((q.EncryptionConstant,q.PID)))continue;
    if(q is IHyperTrain t)t.HyperTrainFlags=0;q.ResetPartyStats();
    if(!Valid(q,e)||q.CurrentLevel!=old.CurrentLevel)continue;
    var sz=(IScaledSize)q;
    if(approved is not null){
     if(save.IsBoxSlotOverwriteProtected(i)||H(old)!=approved[i][13]||H(q)!=approved[i][14])throw new IOException("Approved candidate mismatch");
     var undo=q.Clone();undo.EncryptionConstant=old.EncryptionConstant;undo.PID=old.PID;
     undo.IV_HP=old.IV_HP;undo.IV_ATK=old.IV_ATK;undo.IV_DEF=old.IV_DEF;undo.IV_SPA=old.IV_SPA;undo.IV_SPD=old.IV_SPD;undo.IV_SPE=old.IV_SPE;
     if(undo is IHyperTrain u&&old is IHyperTrain t0)u.HyperTrainFlags=t0.HyperTrainFlags;
     ((IScaledSize)undo).HeightScalar=((IScaledSize)old).HeightScalar;((IScaledSize)undo).WeightScalar=((IScaledSize)old).WeightScalar;
     undo.ResetPartyStats();undo.RefreshChecksum();var norm=old.Clone();norm.ResetPartyStats();norm.RefreshChecksum();
     if(!Stored(undo).SequenceEqual(Stored(norm)))throw new IOException("Other stored fields changed");
     copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);
     if(!Stored(back).SequenceEqual(Stored(q))||!Valid(back,e))throw new IOException("Slot mismatch");changes[i]=back;
    }
    used.Add(seed);occupied.Add((q.EncryptionConstant,q.PID));pass++;found=true;
    log.WriteLine($"{i}\t{q.Species}\t{q.Form}\t{q.CurrentLevel}\t{e.GetType().Name}\t{old.ShinyXor}\t{q.ShinyXor}\t{q.AbilityNumber}\t{seed:X8}\t{q.EncryptionConstant:X8}\t{q.PID:X8}\t{sz.HeightScalar}\t{sz.WeightScalar}\t{H(old)}\t{H(q)}\tPASS");break;
   }
   if(!found)log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{e.GetType().Name}\t{old.ShinyXor}\t\t{old.AbilityNumber}\t\t\t\t\t\t{H(old)}\t\tNO_ACCEPTED_SEED");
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
  var json=JsonSerializer.Serialize(new{target,pass,tests,raid,seeds=input.Length,changed=changes.Count,limitation="32-bit seed replay; apply requires exact approved hashes and strict readback. Original shiny class, nature, ability, gender, level and encounter preserved. No HOME/simulator validation."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}