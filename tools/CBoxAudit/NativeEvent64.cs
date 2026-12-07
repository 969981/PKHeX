using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
internal static class NativeEvent64
{
 static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Native(MysteryGift g,GameVersion v)=>g.IsEntity&&g.Species!=0&&(g switch {
  WB7 x=>v is GameVersion.GP or GameVersion.GE&&!x.IsHOMEGift&&x.CanBeReceivedByVersion(v),
  WC8 x=>v is GameVersion.SW or GameVersion.SH&&!x.IsHOMEGift&&x.CanBeReceivedByVersion(v),
  WB8 x=>v is GameVersion.BD or GameVersion.SP&&!x.IsHOMEGift,
  WA8 x=>v==GameVersion.PLA&&!x.IsHOMEGift,
  WC9 x=>v is GameVersion.SL or GameVersion.VL&&!x.IsHOMEGift&&CandidateAudit.InScope(g,v),
  WA9 x=>v==GameVersion.ZA&&!x.IsHOMEGift,_=>false});
 static bool Key(MysteryGift a,MysteryGift b)=>a.GetType()==b.GetType()&&a.CardID==b.CardID&&a.Species==b.Species&&a.Form==b.Form;
 static bool Window(MysteryGift g,out DistributionWindow w){
  switch(g){case WB7 x:return x.GetDistributionWindow(out w);case WC8 x:return x.GetDistributionWindow(out w);case WB8 x:return x.GetDistributionWindow(out w);case WA8 x:return x.GetDistributionWindow(out w);case WC9 x:return x.GetDistributionWindow(out w);case WA9 x:return x.GetDistributionWindow(out w);default:w=default;return false;}
 }
 static string CardKey(MysteryGift g)=>$"{g.GetType().Name}:{g.CardID}:{g.Species}:{g.Form}";
 static Dictionary<string,DateOnly> Dates(string file)=>File.ReadLines(file).Skip(1).Select(x=>x.Split('\t')).ToDictionary(x=>x[0],x=>DateOnly.ParseExact(x[1],"yyyy-MM-dd"));
 static bool Adjust(PKM p,MysteryGift g,Dictionary<string,DateOnly> dates,out string status){
  DateOnly? date=null;status="DATE_UNVERIFIED";
  if(dates.TryGetValue(CardKey(g),out var d)||dates.TryGetValue($"{g.GetType().Name}:{g.CardID}",out d)){date=d;status="PUBLIC_WINDOW_START";}
  else if(Window(g,out var w)){date=w.GetGenerateDate();status="CORE_WINDOW";}
  else if(g is WB7 b&&b.Date is {} dt){date=dt;status="CARD_DATE";}
  if(date is null)return true;
  if(Window(g,out var win)&&!win.Contains(date.Value)){status="DATE_WINDOW_CONFLICT";return false;}
  if(p is PB7 l){l.ReceivedDate=date.Value;}
  if(p.EggLocation!=0){p.EggMetDate=date.Value;if(!p.IsEgg&&p.MetDate is {} m&&m<date)p.MetDate=date.Value;}
  else p.MetDate=date.Value;
  p.RefreshChecksum();return Valid(p)&&new LegalityAnalysis(p).EncounterOriginal is MysteryGift matched&&Key(matched,g);
 }
 static PKM? Generate(MysteryGift g,SaveFile save,Dictionary<string,DateOnly> dates,HashSet<(uint,uint)> used,out string status){
  status="NO_ACCEPTED_CANDIDATE";
  foreach(var lang in new[]{9,1,2,10,8,3,4,5,7})for(int j=0;j<3;j++){
   try{
    var t=new SimpleTrainerInfo(save.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=lang};
    var p=g.ConvertToPKM(t);p.RefreshChecksum();
    if(p.GetType()!=save.PKMType||(p.IsEgg&&g is not WB8 {CardID:1701})||p.Species!=g.Species||p.Form!=g.Form||used.Contains((p.EncryptionConstant,p.PID))||!Valid(p)||new LegalityAnalysis(p).EncounterOriginal is not MysteryGift m||!Key(g,m)||!Native(m,save.Version))continue;
    if(!Adjust(p,g,dates,out status))continue;
    return p;
   }catch(Exception){}
  }return null;
 }
 public static int Run(string mode,string path,string datepath,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);var copy=save.Clone();Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var dates=Dates(datepath);var cards=EncounterEvent.GetAllEvents().Where(g=>Native(g,save.Version)&&save.Personal.IsPresentInGame(g.Species,g.Form)).ToArray();
  var before=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var bag=save.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).ToArray();
  var used=before.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  var expected=new Dictionary<int,PKM>();var empty=new Queue<int>();int kept=0,added=0,failed=0,corrected=0,unknown=0,excluded=0;
  using var log=new StreamWriter(Path.Combine(output,"events.tsv"));log.WriteLine("Slot\tCardType\tCardID\tSpecies\tForm\tOT\tLanguage\tOldDate\tNewDate\tDateStatus\tResult\tEC\tPID\tEggDate\tIsEgg");
  void Log(int slot,MysteryGift g,PKM? p,DateOnly? old,string status,string result)=>log.WriteLine($"{slot}\t{g.GetType().Name}\t{g.CardID}\t{g.Species}\t{g.Form}\t{p?.OriginalTrainerName}\t{p?.Language}\t{old:yyyy-MM-dd}\t{p?.MetDate:yyyy-MM-dd}\t{status}\t{result}\t{p?.EncryptionConstant:X8}\t{p?.PID:X8}\t{p?.EggMetDate:yyyy-MM-dd}\t{p?.IsEgg}");
  for(int i=0;i<before.Length;i++){
   var p=before[i];if(p.Species==0){if(!save.IsBoxSlotOverwriteProtected(i))empty.Enqueue(i);continue;}
   if(!Valid(p))throw new IOException("Baseline illegal");
   if(mode=="new"){
    if(save.IsBoxSlotOverwriteProtected(i))throw new IOException("Protected occupied slot");
    copy.SetBoxSlotAtIndex(save.BlankPKM,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));empty.Enqueue(i);continue;
   }
   expected[i]=p;
   if(mode!="dates")continue;
   if(new LegalityAnalysis(p).EncounterOriginal is not MysteryGift g||!Native(g,save.Version))throw new IOException("Non-native existing gift");
   var q=p.Clone();var old=q.MetDate;
   if(!Adjust(q,g,dates,out var st)){failed++;Log(i,g,p,old,st,"UNCHANGED");continue;}
   if(st=="DATE_UNVERIFIED")unknown++;
   if(!Stored(p).SequenceEqual(Stored(q))){copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));expected[i]=copy.GetBoxSlotAtIndex(i);corrected++;}
   kept++;Log(i,g,q,old,st,"PRESERVED");
  }
  if(mode=="new"||mode=="caps"||mode=="forms"){
   var chosen=mode=="caps"?cards.Where(g=>g.Species==25&&g.Form is >=1 and <=7 or 9).GroupBy(g=>g.Form).Select(g=>g.OrderBy(x=>x.CardID is >=1627 and <=1634?0:1).First()).ToArray():mode=="forms"?cards.Where(g=>g is not WB8 {CardID:1701}&&!before.Any(p=>p.Species==g.Species&&p.Form==g.Form)).OrderByDescending(g=>g.Shiny.IsShiny()).ToArray():cards;
   foreach(var g in chosen){
    if(mode=="caps"&&before.Any(p=>p.Species==25&&p.Form==g.Form))continue;
    if(mode=="forms"&&expected.Values.Any(p=>p.Species==g.Species&&p.Form==g.Form))continue;
    if(empty.Count==0){failed++;Log(-1,g,null,null,"","CAPACITY");continue;}
    var q=Generate(g,save,dates,used,out var st);if(q is null){failed++;Log(-1,g,null,null,st,"UNRESOLVED");continue;}
    if(st=="DATE_UNVERIFIED")unknown++;
    var slot=empty.Dequeue();copy.SetBoxSlotAtIndex(q,slot,EntityImportSettings.FromFlags(EntityImportFlags.Checksum|EntityImportFlags.Dex));
    var back=copy.GetBoxSlotAtIndex(slot);if(!Valid(back)||!Stored(back).SequenceEqual(Stored(q)))throw new IOException("Insert mismatch");
    expected[slot]=back;used.Add((back.EncryptionConstant,back.PID));added++;Log(slot,g,back,null,st,"ADDED");
   }
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  var final=Enumerable.Range(0,read.SlotCount).Select(i=>read.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();
  if(final.Any(p=>!Valid(p))||!final.Select(H).Order().SequenceEqual(expected.Values.Select(H).Order()))throw new IOException("Strict readback mismatch");
  if(mode is "new" or "dates"&&final.Any(p=>new LegalityAnalysis(p).EncounterOriginal is not MysteryGift m||!Native(m,save.Version)))throw new IOException("Non-native");
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var summary=new{game=save.Version.ToString(),mode,cards=cards.Length,kept,added,failed,corrected,unknown,occupied=final.Length,limitation="Offline candidate saves; selected dates represent a documented distribution window, not historical receipt evidence. Unverified dates explicitly reported. No HOME gifts or fabricated trackers; no HOME/server verification."};
  var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}