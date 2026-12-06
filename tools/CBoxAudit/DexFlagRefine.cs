using PKHeX.Core;
using System.Text.Json;
internal static class DexFlagRefine
{
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static bool Need(SaveFile s,PKM p)
    {
        if(s is SAV9ZA za){var e=za.Zukan.GetEntry(p.Species);return !e.GetIsGenderSeen(p.Gender);}
        if(s is SAV7b gg && ((p.Species==25&&p.Form==8)||(p.Species==133&&p.Form==1)))return !gg.Zukan.GetSeen(p.Species,(p.Gender==1?1:0)+(p.IsShiny?2:0));
        return false;
    }
    public static int Run(string path,string output)
    {
        var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);
        if(save is not (SAV9ZA or SAV7b))throw new IOException("ZA or LGPE only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();var copy=save.Clone();
        var slots=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>save.GetPartySlotAtIndex(i)).ToArray();
        var bag=save.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).ToArray();
        var changed=new List<int>();using var log=new StreamWriter(Path.Combine(output,"dex-flags.tsv"));log.WriteLine("Slot\tSpecies\tForm\tGender\tShiny\tStatus");
        for(int i=0;i<slots.Length;i++){
            var p=slots[i];if(p.Species==0||!Need(copy,p))continue;if(!Valid(p)||!copy.GetCaught(p.Species))throw new IOException("Source not legal/caught");
            if(copy is SAV9ZA za)za.Zukan.GetEntry(p.Species).SetIsGenderSeen(p.Gender,true);
            else if(copy is SAV7b gg)gg.Zukan.SetSeen(p.Species,(p.Gender==1?1:0)+(p.IsShiny?2:0),true);
            if(Need(copy,p))throw new IOException("Flag write failed");
            changed.Add(i);log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.Gender}\t{p.IsShiny}\tREGISTERED_EXISTING_ENTITY");
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
        for(int i=0;i<slots.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(slots[i]))||p.Species!=0&&!Valid(p))throw new IOException("Slot");}
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(Stored(party[i])))throw new IOException("Party");
        foreach(int i in changed)if(Need(read,slots[i]))throw new IOException("Flag readback");
        if(!File.ReadAllBytes(path).SequenceEqual(bytes))throw new IOException("Source changed");
        File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
        var json=JsonSerializer.Serialize(new{changed=changed.Count,limitation="Only missing gender flags in ZA or shared base-form partner flags in LGPE for legal, existing caught entities. No unrelated dex completion or game/HOME test."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}