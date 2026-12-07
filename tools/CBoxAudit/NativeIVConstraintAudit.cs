using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class NativeIVConstraintAudit
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string Hash(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Effective(PKM p)=>p.IVTotal==186||p is IHyperTrain t&&(p.IV_HP==31||t.HT_HP)&&(p.IV_ATK==31||t.HT_ATK)&&(p.IV_DEF==31||t.HT_DEF)&&(p.IV_SPA==31||t.HT_SPA)&&(p.IV_SPD==31||t.HT_SPD)&&(p.IV_SPE==31||t.HT_SPE);
 static uint Draw(Random r)=>(uint)r.NextInt64(0,1L<<32);
 public static int Run(string path,string output){
  var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
  ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  int targets=0,nonEffective=0,fixedIV=0,roaming=0,wild=0,candidates=0;long attempts=0;
  var used=new HashSet<(uint,uint)>();for(int i=0;i<save.SlotCount;i++){var p=save.GetBoxSlotAtIndex(i);if(p.Species!=0)used.Add((p.EncryptionConstant,p.PID));}
  using var log=new StreamWriter(Path.Combine(output,"constraints.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tOrigin\tEffective6V\tFixedIVs\tFlawlessCount\tClassification\tTrials\tState0\tState1\tOldHash\tCandidateHash\tStatus");
  for(int i=0;i<save.SlotCount;i++){
   var old=save.GetBoxSlotAtIndex(i);if(old.Species==0)continue;var a=new LegalityAnalysis(old);if(!a.Valid||!old.ChecksumValid)throw new IOException("Baseline illegal");if(old.IVTotal==186)continue;
   targets++;bool eff=Effective(old);if(!eff)nonEffective++;
   var e=a.EncounterOriginal;var obj=e.GetType().GetProperty("IVs")?.GetValue(e);string iv="NA";bool fixedBelow=false;
   if(obj is IndividualValueSet s&&s.IsSpecified){int[] v=[s.HP,s.ATK,s.DEF,s.SPA,s.SPD,s.SPE];iv=string.Join(",",v);fixedBelow=v.Any(x=>x>=0&&x<31);}
   int f=e is IFlawlessIVCount c?c.FlawlessIVCount:-1;string kind="OTHER_RNG_RESEARCH",status="NOT_SEARCHED",hash="",s0="",s1="";int trial=0;
   bool scope=RealCarrier.Own(old,save)&&a.EncounterMatch is not MysteryGift&&e is not (MysteryGift or IFixedTrainer {IsFixedTrainer:true})&&!old.IsEgg&&old is not IHomeTrack {HasTracker:true}&&!save.IsBoxSlotOverwriteProtected(i);
   if(fixedBelow){fixedIV++;kind="FIXED_IV_TEMPLATE";status="PRESERVE";}
   else if(!scope){kind="PROTECTED";status="PRESERVE";}
   else if(e is EncounterStatic8b {IsRoaming:true}){roaming++;kind="BDSP_ROAMING_32BIT";}
   else if(e is EncounterStatic8b b&&old is PB8 p&&b.FlawlessIVCount==3){
    wild++;kind="BDSP_XORSHIFT128_3FLAWLESS";
    var criteria=EncounterCriteria.Unrestricted with{Nature=p.Nature,Gender=(Gender)p.Gender,Shiny=p.IsShiny?(p.ShinyXor==0?Shiny.AlwaysSquare:Shiny.AlwaysStar):Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
    var random=new Random(unchecked((int)p.EncryptionConstant)^i^0x593849);var g=p.Clone();
    for(trial=1;trial<=200000;trial++){
     // Construct the state after 9 calls: EC, fake TID, PID, 3 distinct guaranteed-IV draws, 3 random IV draws.
     // The last 3 raw outputs must be 31 modulo 32. Rewind, then use the real generator to verify.
     var rng=new XorShift128(Draw(random),(Draw(random)&~31u)|31u,(Draw(random)&~31u)|31u,(Draw(random)&~31u)|31u);
     for(int j=0;j<9;j++)rng.Prev();
     var (u,v)=rng.GetState64();if(!Wild8bRNG.TryApplyFromSeed(g,criteria,b.Shiny==Shiny.Never?Shiny.Never:Shiny.Random,3,rng,b.Ability))continue;
     if(g.IVTotal!=186||g.IsShiny!=p.IsShiny||(g.ShinyXor==0)!=(p.ShinyXor==0)||g.Nature!=p.Nature||g.Gender!=p.Gender||g.Ability!=p.Ability||g.AbilityNumber!=p.AbilityNumber||used.Contains((g.EncryptionConstant,g.PID)))continue;
     var q=p.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.IV_HP=q.IV_ATK=q.IV_DEF=q.IV_SPA=q.IV_SPD=q.IV_SPE=31;q.HyperTrainFlags=0;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.ResetPartyStats();
     if(!Valid(q,e)||q.CurrentLevel!=p.CurrentLevel)continue;
     // Replay from the same 128-bit initial state and confirm all generated fields.
     var replay=p.Clone();if(!Wild8bRNG.TryApplyFromSeed(replay,criteria,b.Shiny==Shiny.Never?Shiny.Never:Shiny.Random,3,new XorShift128(u,v),b.Ability)||replay.IVTotal!=186||replay.PID!=q.PID||replay.EncryptionConstant!=q.EncryptionConstant||replay.HeightScalar!=q.HeightScalar||replay.WeightScalar!=q.WeightScalar||replay.Nature!=q.Nature||replay.Gender!=q.Gender||replay.AbilityNumber!=q.AbilityNumber)throw new IOException("Replay mismatch");
     used.Add((q.EncryptionConstant,q.PID));s0=u.ToString("X16");s1=v.ToString("X16");hash=Hash(q);status="NATIVE_CANDIDATE";candidates++;break;
    }
    trial=Math.Min(trial,200000);attempts+=trial;if(status=="NOT_SEARCHED")status="BOUNDED_SEARCH_NO_HIT";
   }else if(e is EncounterStatic8b){kind="BDSP_OTHER_FLAWLESS";}
   log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{e.GetType().Name}\t{eff}\t{iv}\t{f}\t{kind}\t{trial}\t{s0}\t{s1}\t{Hash(old)}\t{hash}\t{status}");
  }
  if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  var json=JsonSerializer.Serialize(new{targets,nonEffective,fixedIV,roaming,wild,candidates,attempts,limitation="Read-only. BDSP stationary 128-bit state replay under PKHeX model, not proof of reachable console initial seed. Other templates not searched. Candidate not written. No HOME or simulator."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}