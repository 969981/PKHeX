using PKHeX.Core;
using System.Reflection;
using System.Text.Json;
internal static class AchievementRefine
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static readonly string[] Contest=["RibbonMasterCoolness","RibbonMasterBeauty","RibbonMasterCuteness","RibbonMasterCleverness","RibbonMasterToughness","RibbonContestStar","RibbonTwinklingStar"];
 static readonly string[] PpNames=["Move1_PPUps","Move2_PPUps","Move3_PPUps","Move4_PPUps","Move1_PP","Move2_PP","Move3_PP","Move4_PP"];
 static readonly string[] MemoryNames=["OriginalTrainerMemory","OriginalTrainerMemoryIntensity","OriginalTrainerMemoryFeeling","OriginalTrainerMemoryVariable"];
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
  ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var changed=new Dictionary<int,PKM>();var counts=new Dictionary<string,int>();int occupied=0,skipped=0,ppEntities=0,ppMoves=0,ppUnavailable=0,ppRejected=0,memory=0,memoryRejected=0,memoryTests=0,contest=0,contestRejected=0,markRejected=0;
  using var log=new StreamWriter(Path.Combine(output,"changes.tsv"));log.WriteLine("Slot\tSpecies\tForm\tPPMoves\tMemoryID\tAdded\tRejected");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;occupied++;var a=new LegalityAnalysis(old);if(!old.ChecksumValid||!a.Valid)throw new IOException("Illegal baseline");
   var e=a.EncounterOriginal;if(a.EncounterMatch is MysteryGift||e is MysteryGift or IFixedTrainer {IsFixedTrainer:true}||old.IsEgg||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||save.IsBoxSlotOverwriteProtected(i)){skipped++;continue;}
   var p=old.Clone();var edits=new HashSet<string>();var added=new List<string>();var rejected=new List<string>();int pp=0,mem=0;
   void Register(string name){edits.Add(name);}
   bool TryFlags(string[] names){
    var props=names.Select(n=>p.GetType().GetProperty(n)).Where(x=>x is not null&&x.CanWrite&&x.PropertyType==typeof(bool)&&x.GetValue(p) is false).Cast<PropertyInfo>().ToArray();if(props.Length==0)return true;
    var q=p.Clone();foreach(var prop in props)prop.SetValue(q,true);if(!Valid(q,e)){rejected.AddRange(props.Select(x=>x.Name));return false;}
    p=q;foreach(var prop in props){Register(prop.Name);added.Add(prop.Name);counts[prop.Name]=counts.GetValueOrDefault(prop.Name)+1;}return true;
   }
   if(Legal.IsPPUpAvailable(p)){
    var q=p.Clone();ushort[] moves=[p.Move1,p.Move2,p.Move3,p.Move4];int[] ups=[p.Move1_PPUps,p.Move2_PPUps,p.Move3_PPUps,p.Move4_PPUps];
    for(int j=0;j<4;j++)if(moves[j]!=0&&Legal.IsPPUpAvailable(moves[j])&&ups[j]<3){q.GetType().GetProperty(PpNames[j])!.SetValue(q,3);pp++;}
    if(pp>0){q.HealPP();if(Valid(q,e)){p=q;foreach(var n in PpNames)Register(n);ppEntities++;ppMoves+=pp;}else{ppRejected++;pp=0;}}
   }else ppUnavailable++;
   if(save.Version is GameVersion.BD or GameVersion.SP){
    // Contest victory does not require a fixed contest-condition total; retain existing stats.
    int before=added.Count;if(TryFlags(Contest)){if(added.Count>before)contest++;}else contestRejected++;
    TryFlags(["RibbonTowerMaster"]);TryFlags(["RibbonFootprint"]);
   }
   if(save.Version is GameVersion.SL or GameVersion.VL){
    foreach(var n in new[]{"RibbonMarkGourmand","RibbonMarkItemfinder","RibbonMarkPartner"}){if(n=="RibbonMarkPartner"&&p.CurrentFriendship<200)continue;if(!TryFlags([n]))markRejected++;}
    if(p is IScaledSize3 {Scale:255}&&!TryFlags(["RibbonMarkJumbo"]))markRejected++;
    if(p is IScaledSize3 {Scale:0}&&!TryFlags(["RibbonMarkMini"]))markRejected++;
   }
   // SW/SH native OT only. Use champion memory (existing champion ribbon), or a currently known move practice memory.
   if(p is PK8&&p is IMemoryOT {OriginalTrainerMemory:0}&&p.CurrentHandler==0&&e.Context==EntityContext.Gen8&&p.SWSH){
    var options=new List<(byte ID,ushort Var)>();if(p.GetType().GetProperty("RibbonChampionGalar")?.GetValue(p) is true)options.Add((27,0));
    foreach(ushort m in new[]{p.Move1,p.Move2,p.Move3,p.Move4}.Where(x=>x!=0).Distinct())options.Add((80,m));
    foreach(var (id,v) in options){if(mem!=0)break;for(byte intensity=1;intensity<=7&&mem==0;intensity++)for(byte feeling=0;feeling<24;feeling++){
      var q=p.Clone();var m=(IMemoryOT)q;m.OriginalTrainerMemory=id;m.OriginalTrainerMemoryVariable=v;m.OriginalTrainerMemoryIntensity=intensity;m.OriginalTrainerMemoryFeeling=feeling;memoryTests++;
      if(!Valid(q,e))continue;p=q;mem=id;memory++;foreach(var n in MemoryNames)Register(n);break;
    }}
    if(mem==0)memoryRejected++;
   }
   if(edits.Count==0&&rejected.Count==0)continue;
   log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{pp}\t{mem}\t{string.Join(",",added)}\t{string.Join(",",rejected)}");
   if(edits.Count==0)continue;
   var undo=p.Clone();foreach(var n in edits){var prop=p.GetType().GetProperty(n)!;prop.SetValue(undo,prop.GetValue(old));}undo.RefreshChecksum();if(!Stored(undo).SequenceEqual(Stored(old)))throw new IOException("Unapproved byte change");
   copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Slot mismatch");changed[i]=back;
  }
  var data=changed.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changed.GetValueOrDefault(i)??prior[i])))throw new IOException("Slot");if(p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Readback legality");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var json=JsonSerializer.Serialize(new{occupied,skipped,changed=changed.Count,ppEntities,ppMoves,ppUnavailable,ppRejected,memory,memoryRejected,memoryTests,contest,contestRejected,markRejected,counts,limitation="Only native achievable non-encounter marks, BDSP contest ribbons (existing contest stats retained), supported PP Ups, and SWSH OT memory probes. Offline possible configuration not actual play history. No HOME/simulator. Fixed gifts preserved."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}