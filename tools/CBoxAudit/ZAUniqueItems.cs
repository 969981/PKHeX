using PKHeX.Core;
using System.Text.Json;
internal static class ZAUniqueItems
{
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static Dictionary<(InventoryType Type,int Item),int> Counts(SaveFile s)=>s.Inventory.Pouches.SelectMany(p=>p.Items.Where(i=>i.Index!=0&&i.Count>0).Select(i=>(p.Type,Item:(int)i.Index,i.Count))).GroupBy(i=>(i.Type,i.Item)).ToDictionary(g=>g.Key,g=>g.Sum(i=>i.Count));
    public static int Run(string path,string targets,string output)
    {
        var original=File.ReadAllBytes(path);var save=RealCarrier.Load(path);if(save.Version!=GameVersion.ZA)throw new IOException("ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();var copy=save.Clone();var before=Counts(save);var expected=new Dictionary<(InventoryType Type,int Item),int>(before);
        var slots=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>save.GetPartySlotAtIndex(i)).ToArray();
        var requests=File.ReadLines(targets).Skip(1).Select(l=>l.Split('\t')).Where(x=>x[5]=="UNIQUE_ITEM_REVIEW").GroupBy(x=>ushort.Parse(x[4])).ToArray();
        int added=0,present=0,skipped=0;var inv=copy.Inventory;
        using var log=new StreamWriter(Path.Combine(output,"unique-items.tsv"));log.WriteLine("Item\tRequestedCombinations\tBagBefore\tBoxBefore\tPartyBefore\tStatus\tReason");
        foreach(var g in requests){
            var id=g.Key;if(!ItemStorage9ZA.IsUniqueHeldItem(id))throw new IOException("Not unique");
            int b=before.Where(k=>k.Key.Item==id).Sum(k=>k.Value);int h=slots.Count(p=>p.Species!=0&&p.HeldItem==id);int ph=party.Count(p=>p.Species!=0&&p.HeldItem==id);
            void Report(string status,string reason)=>log.WriteLine($"{id}\t{g.Count()}\t{b}\t{h}\t{ph}\t{status}\t{reason}");
            if(b+h+ph>0){present++;Report("ALREADY_OWNED","No duplicate created");continue;}
            var pouch=inv.Pouches.FirstOrDefault(p=>p.CanContain(id)&&inv.IsLegal(p.Type,id,1)&&inv.Clamp(p.Type,id,1)==1);
            if(pouch is null){skipped++;Report("UNSUPPORTED","No legal inventory pouch");continue;}
            var entry=pouch.Items.FirstOrDefault(i=>i.Index==id);
            if(entry is not null){entry.SetNewDetails(1);entry.Count=1;}
            else if(pouch.GiveItem(inv,id,1)<0){skipped++;Report("POUCH_FULL","No slot");continue;}
            expected[(pouch.Type,id)]=1;added++;Report("ADDED_ONE_TO_BAG","Offline item addition only; no acquisition flags changed");
        }
        inv.CopyTo(copy);var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length)throw new IOException("Carrier");
        for(int i=0;i<slots.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(slots[i]))||p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Slot");}
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(Stored(party[i])))throw new IOException("Party");
        var actual=Counts(read);if(actual.Count!=expected.Count||expected.Any(x=>actual.GetValueOrDefault(x.Key)!=x.Value))throw new IOException("Inventory readback");
        if(!File.ReadAllBytes(path).SequenceEqual(original))throw new IOException("Original");
        File.WriteAllBytes(Path.Combine(output,"main"),data);
        var json=JsonSerializer.Serialize(new{requestedCombinations=requests.Sum(g=>g.Count()),distinctItems=requests.Length,added,present,skipped,limitation="One item per absent unique ID per independent save, in bag rather than duplicating held items. No acquisition or quest flags set. Game and HOME not tested."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}