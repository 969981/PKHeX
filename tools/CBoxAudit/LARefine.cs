using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

internal static class LARefine
{
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static bool Better(PKM a,PKM b)=>a.IsShiny&&!b.IsShiny||a.IsShiny==b.IsShiny&&IV(a)>IV(b);
    public static int Run(string path,string output,bool alpha)
    {
        var bytes=File.ReadAllBytes(path);
        var save=RealCarrier.Load(path);if(save.Version!=GameVersion.PLA)throw new IOException("LA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var copy=save.Clone();var slots=Enumerable.Range(0,save.SlotCount).ToArray();
        var prior=slots.ToDictionary(i=>i,i=>save.GetBoxSlotAtIndex(i));
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Hash(Stored(save.GetPartySlotAtIndex(i)))).ToArray();
        var changed=new Dictionary<int,PKM>();
        int tries=0,shinyGain=0,sixGain=0,attempted=0,failed=0,scopeSkipped=0,seedProven=0;
        int budget=int.TryParse(Environment.GetEnvironmentVariable("CBOX_LA_BUDGET"),out int limit)?limit:312;
        using var log=new StreamWriter(Path.Combine(output,"refine.tsv"));log.WriteLine("Slot\tSpecies\tForm\tBeforeShiny\tBeforeIV\tAfterShiny\tAfterIV\tStatus");
        foreach(var (slot,old) in prior)
        {
            if(old.Species==0)continue;
            if(old is not PA8 pa||pa.IsAlpha!=alpha||!RealCarrier.Own(old,save)||!Valid(old))throw new IOException("Unexpected baseline entity");
            if(alpha?IV(old)==186:old.IsShiny)continue;
            if(attempted>=budget)break;
            if(save.IsBoxSlotOverwriteProtected(slot))continue;
            attempted++;
            var enc=new LegalityAnalysis(old).EncounterOriginal;
            if(enc is not IEncounterConvertible conv||enc is MysteryGift or IFixedTrainer {IsFixedTrainer:true}||(!alpha&&enc.Shiny==Shiny.Never)){scopeSkipped++;continue;}
            var tr=new SimpleTrainerInfo(GameVersion.PLA){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
            var criteria=EncounterCriteria.Unrestricted with {Shiny=alpha&&!old.IsShiny?Shiny.Never:Shiny.Always};
            if(alpha)criteria=criteria with {IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
            PKM best=old;
            int retries=alpha?2:1;
            for(int j=0;j<retries;j++)
            {
                tries++;
                try
                {
                    var p=conv.ConvertToPKM(tr,criteria);
                    if(p is not PA8 q||q.IsAlpha!=alpha||p.IsEgg||!RealCarrier.Own(p,save)||(!alpha&&!p.IsShiny)||alpha&&(p.IsShiny!=old.IsShiny||IV(p)!=186))continue;
                    if(p.Species!=old.Species||p.Form!=old.Form)
                    {
                        p.Species=old.Species;p.Form=old.Form;p.CurrentLevel=Math.Max(p.CurrentLevel,old.CurrentLevel);
                        p.Nickname=SpeciesName.GetSpeciesNameGeneration(p.Species,p.Language,p.Generation);p.IsNicknamed=false;
                        p.RefreshAbility(p.AbilityNumber==4?2:p.AbilityNumber==2?1:0);
                        if(p is IFormArgument fa&&old is IFormArgument sa)fa.FormArgument=sa.FormArgument;
                        p.SetMoveset();p.HealPP();
                    }
                    if(!Better(p,best))continue;
                    p.StatAlignment=old.StatAlignment;
                    if(p is IGanbaru g)
                    {
                        g.GV_HP=(byte)(10-GanbaruExtensions.GetBias(p.IV_HP));g.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(p.IV_ATK));g.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(p.IV_DEF));g.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPA));g.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPD));g.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPE));
                    }
                    p.ResetPartyStats();p.RefreshChecksum();
                    if(!Valid(p)||!Equals(enc,new LegalityAnalysis(p).EncounterOriginal))continue;
                    best=p;break;
                }catch(Exception){}
            }
            if(ReferenceEquals(best,old)){failed++;log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{old.IsShiny}\t{IV(old)}\t{old.IsShiny}\t{IV(old)}\tNO_IMPROVEMENT");continue;}
            var scratch=copy.Clone();
            scratch.SetBoxSlotAtIndex(best.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
            var back=scratch.GetBoxSlotAtIndex(slot);
            if(!Valid(back)||!RealCarrier.Own(back,save)||back.Species!=old.Species||back.Form!=old.Form||back is not PA8 ba||ba.IsAlpha!=alpha||!Better(back,old)){failed++;continue;}
            copy=scratch;changed[slot]=back;
            if(back.IsShiny&&!old.IsShiny)shinyGain++;
            if(IV(back)==186&&IV(old)!=186)sixGain++;
            if(new LegalityAnalysis(back).EncounterOriginal is ISeedCorrelation64<PKM> corr&&corr.TryGetSeed(back,out _)==SeedCorrelationResult.Success)seedProven++;
            log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{old.IsShiny}\t{IV(old)}\t{back.IsShiny}\t{IV(back)}\tIMPROVED");
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||!Enumerable.Range(0,read.PartyCount).Select(i=>Hash(Stored(read.GetPartySlotAtIndex(i)))).SequenceEqual(party))throw new IOException("Identity/party");
        var final=new List<PKM>();
        foreach(var (slot,old) in prior)
        {
            var pk=read.GetBoxSlotAtIndex(slot);var want=changed.GetValueOrDefault(slot)??old;
            if(!Stored(pk).SequenceEqual(Stored(want)))throw new IOException("Slot mismatch "+slot);
            if(pk.Species!=0){if(!Valid(pk)||!RealCarrier.Own(pk,save)||pk is not PA8 a||a.IsAlpha!=alpha)throw new IOException("Final slot invalid");final.Add(pk);}
        }
        if(!File.ReadAllBytes(path).SequenceEqual(bytes))throw new IOException("Original modified");
        File.WriteAllBytes(Path.Combine(output,"main"),data);
        var summary=new {alpha,attempted,tries,changed=changed.Count,shinyGain,sixGain,failed,scopeSkipped,seedProven,occupied=final.Count,shiny=final.Count(p=>p.IsShiny),true6v=final.Count(p=>IV(p)==186),shiny6v=final.Count(p=>p.IsShiny&&IV(p)==186),readback=final.Count,original_unchanged=true,limitation="Bounded native encounter re-generation; shiny priority may reduce IV count on newly shiny non-alpha. No claims of complete RNG recovery, locked forms or complete dex."};
        var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}
