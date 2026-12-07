using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
internal static class NativeTrainingRefine
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Effective(PKM p,IHyperTrain t)=>(p.IV_HP==31||t.HT_HP)&&(p.IV_ATK==31||t.HT_ATK)&&(p.IV_DEF==31||t.HT_DEF)&&(p.IV_SPA==31||t.HT_SPA)&&(p.IV_SPD==31||t.HT_SPD)&&(p.IV_SPE==31||t.HT_SPE);
 static void Stats(PKM p){p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
 public static int Run(string path,string approved,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var rows=File.ReadLines(approved).Skip(1).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Split('\t')).ToDictionary(x=>int.Parse(x[0]));
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();var changed=new Dictionary<int,PKM>();
  int ht=0,ev=0;using var log=new StreamWriter(Path.Combine(output,"changes.tsv"));log.WriteLine("Slot\tSpecies\tForm\tKind\tOldHT\tNewHT\tOldEV\tNewEV\tLevel\tBeforeSHA256\tAfterSHA256");
  foreach(var (i,row) in rows.OrderBy(x=>x.Key)){
   if(i<0||i>=prior.Length)throw new IOException("Slot");var old=prior[i];var a=new LegalityAnalysis(old);var e=a.EncounterOriginal;
   if(!old.ChecksumValid||!a.Valid||H(Stored(old))!=row[1]||save.IsBoxSlotOverwriteProtected(i)||old.IsEgg||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||a.EncounterMatch is MysteryGift||e is MysteryGift or IFixedTrainer {IsFixedTrainer:true})throw new IOException($"Baseline {i}");
   var p=old.Clone();var kind=row[2];
   if(kind=="HT"){
    if(p is not IHyperTrain t||old is not IHyperTrain ot||Effective(old,ot)||p is PA8)throw new IOException("HT scope");
    t.HT_HP=p.IV_HP!=31;t.HT_ATK=p.IV_ATK!=31;t.HT_DEF=p.IV_DEF!=31;t.HT_SPA=p.IV_SPA!=31;t.HT_SPD=p.IV_SPD!=31;t.HT_SPE=p.IV_SPE!=31;
    if(!Effective(p,t))throw new IOException("HT effective");
    ht++;
   }else if(kind=="EV"){
    if(p is not PA9 {IsAlpha:true}||p.EVTotal!=0||p.Species is not (697 or 699))throw new IOException("EV scope");
    if(p.PersonalInfo.ATK>=p.PersonalInfo.SPA)p.EV_ATK=252;else p.EV_SPA=252;
    if(p.PersonalInfo.SPE>=75){p.EV_SPE=252;p.EV_HP=6;}else{p.EV_HP=252;p.EV_DEF=6;}
    if(p.EVTotal!=510)throw new IOException("EV total");ev++;
   }else throw new IOException("Kind");
   Stats(p);if(!Valid(p,e)||p.CurrentLevel!=old.CurrentLevel)throw new IOException($"Rejected {i}: {new LegalityAnalysis(p).Report()}");
   var undo=p.Clone();
   if(kind=="HT")((IHyperTrain)undo).HyperTrainFlags=((IHyperTrain)old).HyperTrainFlags;
   else{undo.EV_HP=old.EV_HP;undo.EV_ATK=old.EV_ATK;undo.EV_DEF=old.EV_DEF;undo.EV_SPA=old.EV_SPA;undo.EV_SPD=old.EV_SPD;undo.EV_SPE=old.EV_SPE;}
   Stats(undo);var normalized=old.Clone();Stats(normalized);if(!Stored(undo).SequenceEqual(Stored(normalized)))throw new IOException("Other bytes changed");
   copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write mismatch");changed[i]=back;
   log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{kind}\t{(old is IHyperTrain h?h.HyperTrainFlags:0)}\t{(p is IHyperTrain n?n.HyperTrainFlags:0)}\t{old.EVTotal}\t{p.EVTotal}\t{p.CurrentLevel}\t{H(Stored(old))}\t{H(Stored(p))}");
  }
  var data=changed.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changed.GetValueOrDefault(i)??prior[i])))throw new IOException("Readback slot");if(p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Strict legality");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var json=JsonSerializer.Serialize(new{requested=rows.Count,changed=changed.Count,ht,ev,sourceSHA256=H(bytes),outputSHA256=H(data),limitation="Only approved same-level HT and two missing ZA EV configurations; no IV, origin, form, Tera or levels altered. Offline verification only."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}