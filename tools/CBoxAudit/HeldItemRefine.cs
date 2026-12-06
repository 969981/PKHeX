using PKHeX.Core;
using System.Text.Json;
internal static class HeldItemRefine
{
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static Dictionary<(InventoryType Type,int Item),int> Counts(SaveFile s)=>s.Inventory.Pouches.SelectMany(p=>p.Items.Where(i=>i.Index!=0&&i.Count>0).Select(i=>(p.Type,Item:(int)i.Index,Count:i.Count))).GroupBy(i=>(i.Type,i.Item)).ToDictionary(g=>g.Key,g=>g.Sum(i=>i.Count));
    public static int Run(string path,string targets,string output)
    {
        var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).ToDictionary(i=>i,i=>save.GetBoxSlotAtIndex(i));
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>save.GetPartySlotAtIndex(i)).ToArray();
        var expected=Counts(save);var changed=new Dictionary<int,PKM>();int applied=0,moved=0,added=0,unique=0,skipped=0;
        using var report=new StreamWriter(Path.Combine(output,"item-write.tsv"));
        report.WriteLine("Slot\tSpecies\tForm\tItem\tBagBefore\tBoxBefore\tPartyBefore\tStatus\tReason");
        foreach(var row in File.ReadLines(targets).Skip(1))
        {
            var x=row.Split('\t');int slot=int.Parse(x[0]),species=int.Parse(x[1]),form=int.Parse(x[2]),oldItem=int.Parse(x[3]),item=int.Parse(x[4]);string status=x[5];
            var old=prior[slot];if(old.Species!=species||old.Form!=form||old.HeldItem!=oldItem||!Valid(old))throw new IOException("Target drift");
            int b=expected.Where(k=>k.Key.Item==item).Sum(k=>k.Value);
            int held=Enumerable.Range(0,copy.SlotCount).Count(i=>copy.GetBoxSlotAtIndex(i).Species!=0&&copy.GetBoxSlotAtIndex(i).HeldItem==item);
            int ph=party.Count(p=>p.HeldItem==item);
            void Report(string state,string reason)=>report.WriteLine($"{slot}\t{species}\t{form}\t{item}\t{b}\t{held}\t{ph}\t{state}\t{reason}");
            if(status=="UNIQUE_ITEM_REVIEW"){unique++;Report("UNIQUE_REVIEW_ONLY","No new unique item or story flag written");continue;}
            if(status!="LEGAL_CANDIDATE"){skipped++;Report("NOT_SELECTED",status);continue;}
            if(save.Context==EntityContext.Gen9a||old.HeldItem!=0||save.IsBoxSlotOverwriteProtected(slot)||changed.ContainsKey(slot)||party.Any(p=>Stored(p).SequenceEqual(Stored(old)))){skipped++;Report("PROTECTED_OR_UNSUPPORTED","Scope guard");continue;}
            // For potentially limited rusted sword/shield, never create a second owned item.
            if((item is 1103 or 1104)&&held+ph>0){skipped++;Report("LIMITED_ITEM_ALREADY_HELD","Avoid duplicate");continue;}
            var q=old.Clone();q.HeldItem=item;q.RefreshChecksum();
            if(!Valid(q)||!Equals(new LegalityAnalysis(old).EncounterOriginal,new LegalityAnalysis(q).EncounterOriginal)){skipped++;Report("REJECTED","Legality or encounter changed");continue;}
            var scratch=copy.Clone();var inv=scratch.Inventory;var pouch=inv.Pouches.FirstOrDefault(p=>p.CanContain((ushort)item)&&inv.IsLegal(p.Type,(ushort)item,1));
            if(pouch is null){skipped++;Report("BAG_UNSUPPORTED","Item is not accepted by inventory storage");continue;}
            (InventoryType Type,int Item)? transferred=null;
            if(b>0){
                var from=inv.Pouches.FirstOrDefault(p=>p.Items.Any(i=>i.Index==item&&i.Count>0));
                if(from is null)throw new IOException("Bag count drift");
                var entry=from.Items.First(i=>i.Index==item&&i.Count>0);
                if(entry.Count==1)entry.Clear();else entry.Count--;
                inv.CopyTo(scratch);transferred=(from.Type,item);
            }
            scratch.SetBoxSlotAtIndex(q,slot,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
            var back=scratch.GetBoxSlotAtIndex(slot);
            if(!Valid(back)||!Stored(back).SequenceEqual(Stored(q))){skipped++;Report("WRITE_REJECTED","Slot roundtrip mismatch");continue;}
            copy=scratch;changed[slot]=back;applied++;
            if(transferred is { } key){expected[key]--;if(expected[key]==0)expected.Remove(key);moved++;Report("TRANSFERRED_FROM_BAG","Preserved total item ownership");}
            else{added++;Report("NEW_HELD_ITEM","Offline requested item addition; acquisition not independently proven");}
        }
        if(applied>0){
            var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
            if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length)throw new IOException("Carrier changed");
            for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(Stored(party[i])))throw new IOException("Party changed");
            foreach(var (slot,old) in prior){var p=read.GetBoxSlotAtIndex(slot);if(!Stored(p).SequenceEqual(Stored(changed.GetValueOrDefault(slot)??old))||(p.Species!=0&&!Valid(p)))throw new IOException("Slot changed or illegal");}
            var actual=Counts(read);if(actual.Count!=expected.Count||expected.Any(k=>actual.GetValueOrDefault(k.Key)!=k.Value))throw new IOException("Bag readback mismatch");
            File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
        }
        if(!File.ReadAllBytes(path).SequenceEqual(bytes))throw new IOException("Source changed");
        var json=JsonSerializer.Serialize(new{applied,moved,added,unique,skipped,limitation="Only audited ordinary held-item candidates; unique ZA items are read-only. Offline individual legality and exact box/bag/party roundtrip; no gameplay acquisition proof."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}