using PKHeX.Core;
using System.Text.Json;
internal static class LAScope
{
    public static int Run(string path,string output,bool alpha)
    {
        var save=RealCarrier.Load(path);if(save.Version is not (GameVersion.PLA or GameVersion.ZA))throw new IOException("LA/ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var present=new Dictionary<(ushort,byte),PKM>();
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;
            if(p is not IAlphaReadOnly a||a.IsAlpha!=alpha||!p.ChecksumValid||!new LegalityAnalysis(p).Valid)throw new IOException("Baseline mismatch");
            present[(p.Species,p.Form)]=p;
        }
        var tr=new SimpleTrainerInfo(save.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
        var counts=new Dictionary<string,int>();var missingCounts=new Dictionary<string,int>();var normalCounts=new Dictionary<string,int>();
        using var log=new StreamWriter(Path.Combine(output,"scope.tsv"));
        log.WriteLine("Species\tForm\tPresent\tShiny\tIVTotal\tTemplates\tMatchingAlpha\tPotentialShiny\tWild\tStatic\tDirect\tChain\tStatus\tActualEncounter\tActualShinyRule");
        using var detail=new StreamWriter(Path.Combine(output,"templates.tsv"));detail.WriteLine("TargetSpecies\tTargetForm\tSourceSpecies\tSourceForm\tType\tShinyRule\tAlpha\tLevelMin\tLevelMax");
        int target=0;
        for(ushort s=1;s<=save.MaxSpeciesID;s++)
        {
            if(!save.Personal.IsSpeciesInGame(s))continue;
            for(byte f=0;f<save.Personal[s].FormCount;f++)
            {
                if(!save.Personal.IsPresentInGame(s,f)||FormInfo.IsLordForm(s,f,save.Context)||FormInfo.IsBattleOnlyForm(s,f,save.Generation)||FormInfo.IsFusedForm(s,f,save.Generation))continue;
                target++;present.TryGetValue((s,f),out var actual);
                var encs=new[]{(byte)0,(byte)1,(byte)2}.SelectMany(g=>{
                    var q=save.BlankPKM;q.Species=s;q.Form=f;q.Gender=g;q.CurrentLevel=100;
                    return EncounterMovesetGenerator.GenerateEncounters(q,tr,Array.Empty<ushort>(),save.Version).ToArray();
                }).Where(e=>e.Context==save.Context&&e is not MysteryGift).Distinct().ToArray();
                var eligible=encs.Where(e=>e is IAlphaReadOnly a?a.IsAlpha==alpha:!alpha).ToArray();
                var pot=eligible.Where(e=>e.Shiny!=Shiny.Never).ToArray();
                int wild=eligible.Count(e=>e is EncounterSlot8a or EncounterSlot9a),stat=eligible.Count(e=>e is EncounterStatic8a or EncounterStatic9a),direct=eligible.Count(e=>e.Species==s&&e.Form==f);
                string status=eligible.Length==0?"NO_MATCHING_ALPHA_TEMPLATE":pot.Length==0?"ALL_ENUMERATED_TEMPLATES_LOCKED":pot.Any(e=>e is EncounterSlot8a or EncounterSlot9a)?"POTENTIAL_WILD_SHINY":"POTENTIAL_FIXED_OR_OTHER_SHINY";
                counts[status]=counts.GetValueOrDefault(status)+1;
                if(actual is null)missingCounts[status]=missingCounts.GetValueOrDefault(status)+1;
                else if(!actual.IsShiny)normalCounts[status]=normalCounts.GetValueOrDefault(status)+1;
                var match=actual is null?null:new LegalityAnalysis(actual).EncounterOriginal;
                int iv=actual is null?0:actual.IV_HP+actual.IV_ATK+actual.IV_DEF+actual.IV_SPA+actual.IV_SPD+actual.IV_SPE;
                log.WriteLine($"{s}\t{f}\t{actual is not null}\t{actual?.IsShiny}\t{iv}\t{encs.Length}\t{eligible.Length}\t{pot.Length}\t{wild}\t{stat}\t{direct}\t{eligible.Length-direct}\t{status}\t{match?.GetType().Name}\t{match?.Shiny}");
                if(actual is null||!actual.IsShiny)foreach(var e in eligible)detail.WriteLine($"{s}\t{f}\t{e.Species}\t{e.Form}\t{e.GetType().Name}\t{e.Shiny}\t{(e is IAlphaReadOnly aa?aa.IsAlpha:false)}\t{e.LevelMin}\t{e.LevelMax}");
            }
        }
        var json=JsonSerializer.Serialize(new {game=save.Version.ToString(),alpha,target,occupied=present.Count,counts,missingCounts,normalCounts,limitation="PKHeX native encounter enumeration across three genders at level 100. All enumerated locked is a bounded database result, not exhaustive gameplay proof; template eligibility does not guarantee legal target evolution or alpha availability."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}