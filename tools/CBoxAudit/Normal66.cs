using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class Normal66
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string Hash(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p){p.RefreshChecksum();return p.ChecksumValid&&new LegalityAnalysis(p).Valid;}
 static bool Alpha(PKM p)=>p is IAlphaReadOnly {IsAlpha:true};
 static uint Arg(PKM p)=>p.Species==869&&p is IFormArgument a?a.FormArgument:0;
 static void Refresh(PKM p){if(p is PA8 la){la.ResetHeight();la.ResetWeight();}p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
 static bool Match(PKM p,PKM old)=>p.Species==old.Species&&p.Form==old.Form&&p.Gender==old.Gender&&Arg(p)==Arg(old)&&Alpha(p)==Alpha(old)&&!p.IsShiny&&!p.IsEgg;
 static bool OwnOrGift(PKM p,SaveFile s,IEncounterable enc)=>RealCarrier.Own(p,s)||enc is MysteryGift or IFixedTrainer {IsFixedTrainer:true};
 static PKM? Overlay(PKM old,PKM g,IEncounterable enc,SaveFile s,HashSet<(uint,uint)> used){
  if(g.IsEgg||g.IsShiny||g.GetType()!=old.GetType()||g.Gender!=old.Gender||Alpha(g)!=Alpha(old)||used.Contains((g.EncryptionConstant,g.PID)))return null;
  var p=old.Clone();
  p.EncryptionConstant=g.EncryptionConstant;p.PID=g.PID;p.IV_HP=g.IV_HP;p.IV_ATK=g.IV_ATK;p.IV_DEF=g.IV_DEF;p.IV_SPA=g.IV_SPA;p.IV_SPD=g.IV_SPD;p.IV_SPE=g.IV_SPE;p.Nature=g.Nature;
  if(p is IHyperTrain h)h.HyperTrainFlags=0;
  if(p is IScaledSize sz&&g is IScaledSize sg){sz.HeightScalar=sg.HeightScalar;sz.WeightScalar=sg.WeightScalar;}
  if(p is IScaledSize3 sc&&g is IScaledSize3 gs)sc.Scale=gs.Scale;
  if(p is PK9 q&&g is PK9 r){q.TeraTypeOriginal=r.TeraTypeOriginal;if(TeraTypeUtil.CanChangeTeraType(q.Species))q.SetTeraType(((PK9)old).TeraType);}
  if(p is IHyperTrain ht){ht.HT_HP=p.IV_HP!=31;ht.HT_ATK=p.IV_ATK!=31;ht.HT_DEF=p.IV_DEF!=31;ht.HT_SPA=p.IV_SPA!=31;ht.HT_SPD=p.IV_SPD!=31;ht.HT_SPE=p.IV_SPE!=31;Refresh(p);if(!Valid(p))ht.HyperTrainFlags=0;}
  // Keep former non-encounter achievements only when the new entity's native encounter accepts them.
  for(int j=0;j<3;j++){
   if(j==1)p.RefreshAbility(g.AbilityNumber==4?2:g.AbilityNumber==2?1:0);
   if(j==2){foreach(var prop in p.GetType().GetProperties().Where(x=>x.Name.StartsWith("RibbonMark")&&x.CanWrite&&x.PropertyType==typeof(bool))){if(prop.GetValue(p) is true&&prop.GetValue(g) is false)prop.SetValue(p,false);}}
   Refresh(p);
   if(Match(p,old)&&OwnOrGift(p,s,enc)&&Valid(p)&&Equals(enc,new LegalityAnalysis(p).EncounterOriginal))return p;
  }
  return null;
 }
 public static int Run(string path,string category,string pool,string output){
  var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);var copy=save.Clone();Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var original=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var used=File.ReadLines(pool).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Split('\t')).Select(x=>(Convert.ToUInt32(x[0],16),Convert.ToUInt32(x[1],16))).ToHashSet();
  var free=new Queue<int>();var expected=new List<PKM>();
  for(int i=0;i<original.Length;i++){
   var p=original[i];if(p.Species!=0&&!Valid(p))throw new IOException("Baseline");
   if(save.IsBoxSlotOverwriteProtected(i)){if(p.Species!=0)throw new IOException("Protected source slot");continue;}
   if(p.Species!=0)copy.SetBoxSlotAtIndex(save.BlankPKM,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));free.Enqueue(i);
  }
  int target=0,added=0,unresolved=0,reference=0,locked=0,exact=0,fallback=0,six=0;long attempts=0;
  using var log=new StreamWriter(Path.Combine(output,"normal.tsv"));log.WriteLine("OldSlot\tSpecies\tForm\tArg\tGender\tAlpha\tOldShiny\tOldLevel\tStatus\tNewSlot\tIVTotal\tLevel\tEC\tPID\tAttempts\tSource");
  foreach(var (old,i) in original.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;target++;var enc=new LegalityAnalysis(old).EncounterOriginal;PKM? best=null;int tries=0;string status="";
   if(enc is IEncounterConvertible conv&&enc.Shiny!=Shiny.Always&&enc.Shiny!=Shiny.AlwaysStar&&enc.Shiny!=Shiny.AlwaysSquare&&old is not IHomeTrack{HasTracker:true}){
    var tr=new SimpleTrainerInfo(old.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=old.Language};
    var c=EncounterCriteria.Unrestricted with{Shiny=Shiny.Never,Gender=(Gender)old.Gender};
    var strict=c with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
    foreach(var crit in new[]{strict,c}){
     for(int j=0;j<2;j++){tries++;try{
      var g=conv.ConvertToPKM(tr,crit);g.RefreshChecksum();
      if(enc is MysteryGift){
       if(g.IsShiny||g.IsEgg||g.GetType()!=old.GetType()||used.Contains((g.EncryptionConstant,g.PID)))continue;
       g.MetDate=old.MetDate;g.Form=old.Form;g.HeldItem=old.HeldItem;var a=g.AbilityNumber;g.RefreshAbility(a==4?2:a==2?1:0);g.Move1=old.Move1;g.Move2=old.Move2;g.Move3=old.Move3;g.Move4=old.Move4;g.HealPP();Refresh(g);
       if(Match(g,old)&&Valid(g)&&Equals(enc,new LegalityAnalysis(g).EncounterOriginal))best=g;
      }else{var p=Overlay(old,g,enc,save,used);if(p is not null&&(best is null||p.IVTotal>best.IVTotal))best=p;}
      if(best?.IVTotal==186||best is not null&&enc is MysteryGift)break;
     }catch(Exception){}}
     if(best is not null)break;
    }
   }
   if(best is not null){exact++;status="SAME_NATIVE_SOURCE";}
   else if(old is not IHomeTrack{HasTracker:true}){
    try{for(int j=0;j<(old.Species is 982 or 925?32:3)&&best is null;j++){best=CoverageRefine.Generate(save,old,old.Species,old.Form,Arg(old),Alpha(old),false,used,out int n,old.Gender);tries+=n;
     if(best is not null&&!Match(best,old))best=null;}
    }catch(Exception){}
    if(best is not null){fallback++;status="ALTERNATE_NATIVE_SOURCE";}
   }
   attempts+=tries;
   if(best is null){
    if(!old.IsShiny){reference++;status="ORIGINAL_NORMAL_REFERENCE";}
    else if(enc.Shiny.IsShiny()){locked++;status="SHINY_FIXED_SOURCE_REVIEW";}
    else {unresolved++;status="NO_NORMAL_CANDIDATE";}
    log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{Arg(old)}\t{old.Gender}\t{Alpha(old)}\t{old.IsShiny}\t{old.CurrentLevel}\t{status}\t\t\t\t\t\t{tries}\t{enc.GetType().Name}");log.Flush();continue;
   }
   if(!Valid(best)||!Match(best,old)||used.Contains((best.EncryptionConstant,best.PID)))throw new IOException("Candidate");
   if(free.Count==0)throw new IOException("Capacity");
   int slot=free.Dequeue();copy.SetBoxSlotAtIndex(best,slot,EntityImportSettings.FromFlags(EntityImportFlags.Checksum|EntityImportFlags.Dex));var back=copy.GetBoxSlotAtIndex(slot);
   if(!Stored(best).SequenceEqual(Stored(back))||!Valid(back))throw new IOException("Insert mismatch");
   expected.Add(back);used.Add((back.EncryptionConstant,back.PID));added++;if(back.IVTotal==186)six++;
   log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{Arg(old)}\t{old.Gender}\t{Alpha(old)}\t{old.IsShiny}\t{old.CurrentLevel}\t{status}\t{slot}\t{back.IVTotal}\t{back.CurrentLevel}\t{back.EncryptionConstant:X8}\t{back.PID:X8}\t{tries}\t{new LegalityAnalysis(back).EncounterOriginal.GetType().Name}");log.Flush();
  }
  var names=new Dictionary<int,string>();if(copy is IBoxDetailName nm)for(int b=0;b<copy.BoxCount;b++){var count=Enumerable.Range(b*copy.BoxSlotCount,copy.BoxSlotCount).Count(i=>copy.GetBoxSlotAtIndex(i).Species!=0);var prefix=category=="alpha"?"原色头目":category=="nonalpha"?"原色普通":category=="supplement"?"原色补充":"原色";var name=count==0?$"空盒{b+1:D2}":$"{prefix}{b+1:D2}";nm.SetBoxName(b,name);names[b]=nm.GetBoxName(b);}
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  var final=Enumerable.Range(0,read.SlotCount).Select(i=>read.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();
  if(final.Any(p=>p.IsShiny||!Valid(p))||!final.Select(Hash).Order().SequenceEqual(expected.Select(Hash).Order()))throw new IOException("Readback");
  if(read is IBoxDetailName rn)foreach(var (b,n) in names)if(rn.GetBoxName(b)!=n)throw new IOException("Name");
  if(!bytesEqual())throw new IOException("Original changed");bool bytesEqual()=>source.SequenceEqual(File.ReadAllBytes(path));
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var json=JsonSerializer.Serialize(new{target,added,reference,locked,unresolved,exact,fallback,six,attempts,boxNames=names.Count,limitation="Independent non-shiny counterpart, bounded original encounter or alternate native generation. References remain in original album, fixed shiny sources not forcibly recolored. Offline only; no HOME/server verification."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}