using PKHeX.Core;
using System.Text.Json;
internal static class ZAFixedIVSourceAudit
{
    public static int Run(string path,string output)
    {
        var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);if(save.Version!=GameVersion.ZA)throw new IOException("ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var tr=new SimpleTrainerInfo(save.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
        int targets=0,alternates=0,allTemplates=0;using var log=new StreamWriter(Path.Combine(output,"sources.tsv"));
        using var sums=new StreamWriter(Path.Combine(output,"target-summary.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tShiny\tEncounterType\tOriginSpecies\tOriginForm\tLevel\tShinyRule\tStatus");
        sums.WriteLine("Slot\tSpecies\tForm\tIVTotal\tCandidates\tCompatible");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;
            int total=p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;if(total==186)continue;targets++;
            var six=p.Clone();six.IV_HP=six.IV_ATK=six.IV_DEF=six.IV_SPA=six.IV_SPD=six.IV_SPE=31;
            var all=new List<IEncounterable>();
            foreach(byte gender in new byte[]{0,1,2}){
                var q=save.BlankPKM;q.Species=p.Species;q.Form=p.Form;q.CurrentLevel=100;q.Gender=gender;
                all.AddRange(EncounterMovesetGenerator.GenerateEncounters(q,tr,Array.Empty<ushort>(),save.Version));
            }
            int compatible=0,n=0;
            foreach(var e in all.Distinct()){
                if(e.Context!=save.Context)continue;
                n++;allTemplates++;
                string status;
                if(e is not (EncounterSlot9a or EncounterStatic9a or EncounterGift9a))status="NOT_NATIVE_SELF_ID_TEMPLATE";
                else if(e is IAlphaReadOnly a&&a.IsAlpha)status="ALPHA_SCOPE";
                else if(e is IFixedTrainer {IsFixedTrainer:true})status="FIXED_TRAINER";
                else if(p.IsShiny&&e.Shiny==Shiny.Never||!p.IsShiny&&e.Shiny.IsShiny())status="COLOR_CONSTRAINT";
                else if(e is IFixedIVSet v&&v.IVs.IsSpecified&&!Legal.GetIsFixedIVSequenceValidSkipRand(v.IVs,six))status="FIXED_IV_CONSTRAINT";
                else{status="ALTERNATIVE_TO_TEST";compatible++;}
                log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.IsShiny}\t{e.GetType().Name}\t{e.Species}\t{e.Form}\t{e.LevelMin}\t{e.Shiny}\t{status}");
            }
            if(compatible>0)alternates++;
            sums.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{total}\t{n}\t{compatible}");
        }
        if(!File.ReadAllBytes(path).SequenceEqual(bytes))throw new IOException("Source changed");
        var json=JsonSerializer.Serialize(new{targets,alternates,allTemplates,limitation="Native template enumeration; alternatives are candidates, not validated individuals. Historical mystery gifts and transfers are out of scope."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}