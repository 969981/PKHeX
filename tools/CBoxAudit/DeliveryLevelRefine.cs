using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;

internal static class DeliveryLevelRefine
{
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static string H(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static bool Legal(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    public static int Run(string path,string list,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var rows=File.ReadLines(list).Skip(1).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Split('\t')).Where(x=>x[7]=="LOWER_LEVEL_CANDIDATE").ToDictionary(x=>int.Parse(x[0]));
        if(rows.Count==0)throw new IOException("No approved candidates");
        var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
        var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
        var changes=new Dictionary<int,PKM>();int tests=0,totalReduction=0;
        using var log=new StreamWriter(Path.Combine(output,"level-replay.tsv"));log.WriteLine("Slot\tSpecies\tForm\tOrigin\tBefore\tAfter\tMetLevel\tStatus");
        foreach(var (i,row) in rows.OrderBy(x=>x.Key))
        {
            if(i<0||i>=prior.Length||save.IsBoxSlotOverwriteProtected(i))throw new IOException($"Protected slot {i}");
            var p=prior[i];var a=new LegalityAnalysis(p);var enc=a.EncounterOriginal;
            int target=int.Parse(row[6]);
            if(!p.ChecksumValid||!a.Valid||p.Species!=ushort.Parse(row[1])||p.Form!=byte.Parse(row[2])||enc.GetType().Name!=row[3]||p.CurrentLevel!=int.Parse(row[4])||p.MetLevel!=int.Parse(row[5])||target>=p.CurrentLevel||target<Math.Max(1,(int)p.MetLevel)||a.EncounterMatch is MysteryGift||enc is MysteryGift or IFixedTrainer {IsFixedTrainer:true})throw new IOException($"Baseline mismatch {i}");
            PKM? selected=null;
            for(int lv=Math.Max(1,(int)p.MetLevel);lv<=target;lv++){
                tests++;var q=p.Clone();q.CurrentLevel=(byte)lv;q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();q.RefreshChecksum();
                var check=new LegalityAnalysis(q);
                if(q.CurrentLevel!=lv||!q.ChecksumValid||!check.Valid||!Equals(enc,check.EncounterOriginal))continue;
                if(lv!=target)throw new IOException($"Lower than approved candidate {i}");
                selected=q;break;
            }
            if(selected is null)throw new IOException($"Approved candidate not reproduced {i}");
            var restored=selected.Clone();restored.EXP=p.EXP;restored.ResetPartyStats();if(restored is PB7 rb)rb.ResetCalculatedValues();restored.RefreshChecksum();
            // Restoring EXP must reproduce all original stored bytes, except any level-derived fields reset by the generator.
            var normalized=p.Clone();normalized.ResetPartyStats();if(normalized is PB7 pb)pb.ResetCalculatedValues();normalized.RefreshChecksum();
            if(!Stored(restored).SequenceEqual(Stored(normalized)))throw new IOException($"Nonlevel stored-byte change {i}");
            copy.SetBoxSlotAtIndex(selected,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
            var back=copy.GetBoxSlotAtIndex(i);
            if(!Stored(back).SequenceEqual(Stored(selected)))throw new IOException($"Slot write mismatch {i}");
            changes[i]=back;totalReduction+=p.CurrentLevel-target;
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{row[3]}\t{p.CurrentLevel}\t{back.CurrentLevel}\t{p.MetLevel}\tPASS");
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier mismatch");
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party mismatch");
        int occupied=0;for(int i=0;i<prior.Length;i++){
            var p=read.GetBoxSlotAtIndex(i);
            if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException($"Readback mismatch {i}");
            if(p.Species==0)continue;occupied++;if(!Legal(p))throw new IOException($"Illegal readback {i}");
            if(changes.ContainsKey(i)&&!Equals(new LegalityAnalysis(p).EncounterOriginal,new LegalityAnalysis(prior[i]).EncounterOriginal))throw new IOException("Encounter changed");
        }
        if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source modified");
        File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
        var json=JsonSerializer.Serialize(new{requested=rows.Count,changed=changes.Count,tests,totalReduction,occupied,sourceSHA256=H(source),outputSHA256=H(data),limitation="Same original encounter and existing moves/records. Only experience/level-derived fields and checksum altered. Independent simulation or HOME verification not performed."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}