using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class FinalQualityRefine
{
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static bool Effective6(PA9 p)=>(p.IV_HP==31||p.HT_HP)&&(p.IV_ATK==31||p.HT_ATK)&&(p.IV_DEF==31||p.HT_DEF)&&(p.IV_SPA==31||p.HT_SPA)&&(p.IV_SPD==31||p.HT_SPD)&&(p.IV_SPE==31||p.HT_SPE);
    static string H(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    public static int Run(string path,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);
        if(save.Version!=GameVersion.ZA)throw new IOException("ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
        var entities=prior.Where(p=>p.Species!=0).ToArray();
        if(entities.Length!=433||entities.Any(p=>p is not PA9 {IsAlpha:false}||!Valid(p))||entities.Count(p=>p.IVTotal!=186)!=16||entities.Count(p=>p.EVTotal==0)!=15)throw new IOException("Unexpected baseline; requires V3.8 ZA nonalpha");
        var bag=save.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).ToArray();
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
        var copy=save.Clone();var changed=new Dictionary<int,PKM>();int ht=0,ev=0;
        using var log=new StreamWriter(Path.Combine(output,"changes.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tIVTotal\tBeforeHT\tAfterHT\tBeforeEV\tAfterEV\tEVSpread\tLevel\tEncounter\tStatus");
        for(int i=0;i<prior.Length;i++){
            if(prior[i] is not PA9 old||old.Species==0)continue;
            bool needsHT=old.IVTotal!=186,needsEV=old.EVTotal==0;
            if(!needsHT&&!needsEV)continue;
            if(save.IsBoxSlotOverwriteProtected(i))throw new IOException("Protected slot");
            var p=(PA9)old.Clone();var enc=new LegalityAnalysis(old).EncounterOriginal;
            if(needsHT){
                p.HT_HP=p.IV_HP!=31;p.HT_ATK=p.IV_ATK!=31;p.HT_DEF=p.IV_DEF!=31;p.HT_SPA=p.IV_SPA!=31;p.HT_SPD=p.IV_SPD!=31;p.HT_SPE=p.IV_SPE!=31;
                ht++;
            }
            if(needsEV){
                var pi=p.PersonalInfo;
                if(pi.ATK>=pi.SPA)p.EV_ATK=252;else p.EV_SPA=252;
                if(pi.SPE>=75){p.EV_SPE=252;p.EV_HP=6;}else{p.EV_HP=252;p.EV_DEF=6;}
                ev++;
            }
            p.ResetPartyStats();p.RefreshChecksum();
            var la=new LegalityAnalysis(p);
            if(!la.Valid||!Equals(enc,la.EncounterOriginal)||p.IVTotal!=old.IVTotal||!Effective6(p)||p.CurrentLevel!=old.CurrentLevel||p.PID!=old.PID||p.EncryptionConstant!=old.EncryptionConstant||p.ID32!=old.ID32||p.Ability!=old.Ability||p.AbilityNumber!=old.AbilityNumber||p.Tracker!=old.Tracker)throw new IOException($"Candidate {i}: {la.Report()}");
            copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
            var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p)))throw new IOException("Slot write altered entity");
            changed[i]=p;
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.IVTotal}\t{old.HyperTrainFlags}\t{p.HyperTrainFlags}\t{old.EVTotal}\t{p.EVTotal}\t{p.EV_HP},{p.EV_ATK},{p.EV_DEF},{p.EV_SPA},{p.EV_SPD},{p.EV_SPE}\t{p.CurrentLevel}\t{enc.GetType().Name}\tPASS");
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier changed");
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party changed");
        var final=new List<PA9>();
        for(int i=0;i<prior.Length;i++){
            var p=read.GetBoxSlotAtIndex(i);
            if(!Stored(p).SequenceEqual(Stored(changed.GetValueOrDefault(i)??prior[i])))throw new IOException($"Readback slot {i}");
            if(p.Species==0)continue;if(p is not PA9 a||!Valid(a)||!Effective6(a))throw new IOException($"Invalid final {i}");final.Add(a);
        }
        if(ht!=16||ev!=15||final.Count!=433||final.Count(p=>p.IVTotal==186)!=417||final.Any(p=>p.EVTotal==0)||!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Final invariant");
        File.WriteAllBytes(Path.Combine(output,"main"),data);
        var json=JsonSerializer.Serialize(new{ht,ev,changed=changed.Count,occupied=final.Count,legal=final.Count,true6v=final.Count(p=>p.IVTotal==186),effective6v=final.Count(Effective6),zeroEV=final.Count(p=>p.EVTotal==0),sourceSHA256=H(source),outputSHA256=H(data),limitation="Offline legality only; EV build uses base stat heuristic, not competitive set optimization. No HOME or emulator test."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}