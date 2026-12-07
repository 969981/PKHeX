using PKHeX.Core;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
internal static class FriendshipRibbonRefine
{
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
    static IEnumerable<string> Native(PKM p,GameVersion v){
        if(v==GameVersion.PLA){yield return "RibbonHisui";yield break;}
        if(v is not(GameVersion.SW or GameVersion.SH or GameVersion.BD or GameVersion.SP or GameVersion.SL or GameVersion.VL))yield break;
        if(p.CurrentFriendship==255)yield return "RibbonBestFriends";
        if(p.EVTotal==510)yield return "RibbonEffort";
        if(v is GameVersion.SW or GameVersion.SH){yield return "RibbonChampionGalar";yield return "RibbonTowerMaster";}
        if(v is GameVersion.SL or GameVersion.VL)yield return "RibbonChampionPaldea";
        if(v is GameVersion.BD or GameVersion.SP){
            yield return "RibbonChampionSinnoh";
            foreach(var r in new[]{"RibbonAlert","RibbonShock","RibbonDowncast","RibbonCareless","RibbonRelax","RibbonSnooze","RibbonSmile","RibbonGorgeous","RibbonRoyal","RibbonGorgeousRoyal"})yield return r;
            if(p.CurrentLevel-p.MetLevel>=30)yield return "RibbonFootprint";
        }
    }
    public static int Run(string path,string output){
        var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
        var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();
        var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
        var changed=new Dictionary<int,PKM>();var ribbons=new Dictionary<string,int>();int occupied=0,skipped=0,friendship=0,friendRejected=0,ribbonRejected=0;
        using var log=new StreamWriter(Path.Combine(output,"changes.tsv"));log.WriteLine("Slot\tSpecies\tForm\tFriendBefore\tFriendAfter\tAddedRibbons\tRejectedRibbons");
        foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
            if(old.Species==0)continue;occupied++;
            var a=new LegalityAnalysis(old);if(!old.ChecksumValid||!a.Valid)throw new IOException("Baseline illegal");
            var e=a.EncounterOriginal;
            if(a.EncounterMatch is MysteryGift||e is MysteryGift or IFixedTrainer {IsFixedTrainer:true}||old.IsEgg||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||save.IsBoxSlotOverwriteProtected(i)){skipped++;continue;}
            var p=old.Clone();bool friend=false;var add=new List<PropertyInfo>();var reject=new List<string>();
            if(p.CurrentFriendship!=255){var q=p.Clone();q.CurrentFriendship=255;if(Valid(q,e)){p=q;friend=true;}else friendRejected++;}
            foreach(var name in Native(p,save.Version).Distinct()){
                var prop=p.GetType().GetProperty(name);if(prop is null||!prop.CanWrite||prop.PropertyType!=typeof(bool)||prop.GetValue(p) is true)continue;
                var q=p.Clone();prop.SetValue(q,true);
                if(Valid(q,e)){p=q;add.Add(prop);}else{ribbonRejected++;reject.Add(name);}
            }
            if(!friend&&add.Count==0&&reject.Count==0)continue;
            log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentFriendship}\t{p.CurrentFriendship}\t{string.Join(",",add.Select(x=>x.Name))}\t{string.Join(",",reject)}");
            if(!friend&&add.Count==0)continue;
            var undo=p.Clone();if(friend)undo.CurrentFriendship=old.CurrentFriendship;
            foreach(var prop in add)prop.SetValue(undo,false);undo.RefreshChecksum();
            if(!Stored(undo).SequenceEqual(Stored(old)))throw new IOException("Other fields changed");
            copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
            var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write mismatch");changed[i]=back;
            if(friend)friendship++;foreach(var prop in add)ribbons[prop.Name]=ribbons.GetValueOrDefault(prop.Name)+1;
        }
        var data=changed.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier changed");
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party changed");
        for(int i=0;i<prior.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changed.GetValueOrDefault(i)??prior[i])))throw new IOException("Slot mismatch");if(p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Strict readback failed");}
        if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
        File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
        var json=JsonSerializer.Serialize(new{occupied,skipped,changed=changed.Count,friendship,friendRejected,ribbonRejected,ribbons,limitation="Offline possible native achievement ribbons only; no competitive, event or encounter marks added. Not actual gameplay history. Original fixed gifts and foreign/tracked individuals preserved. No HOME validation."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}