using PKHeX.Core;
using System.Text.Json;
using System.Globalization;

internal static class CandidateAudit
{
    static string Value(PKM p,string name) => p.GetType().GetProperty(name)?.GetValue(p)?.ToString() ?? "NA";
    static string Fields(PKM p,params string[] names) => string.Join(",",names.Select(n=>Value(p,n)));
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    internal static bool InScope(MysteryGift g,GameVersion v) => g switch {
        WC8 w when v is GameVersion.SW or GameVersion.SH => w.IsHOMEGift || w.CanBeReceivedByVersion(v),
        WC9 w when v is GameVersion.SL or GameVersion.VL => !w.IsHOMEGift && (w.RestrictVersion is 0 or 3 || (v==GameVersion.SL && w.RestrictVersion==1) || (v==GameVersion.VL && w.RestrictVersion==2)),
        WA9 w when v==GameVersion.ZA => !w.IsHOMEGift,
        _ => false
    };
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    static string Group(string path) => path.Split(Path.DirectorySeparatorChar).FirstOrDefault(x=> x.StartsWith("A-Normal")||x.StartsWith("B-Shiny")||x.StartsWith("B-PendingLock")||x.StartsWith("D-Events")||x.StartsWith("E-Alpha")||x.StartsWith("F-NonAlpha")) ?? "";
    public static int Run(string game,string input,string output)
    {
        var v=Enum.Parse<GameVersion>(game);
        var save=BlankSaveFile.Get(v,"CBOX",LanguageID.English);
        Directory.CreateDirectory(output);
        EncounterEvent.RefreshMGDB();
        var targets=new HashSet<(ushort,byte)>();
        for(ushort s=1;s<=save.MaxSpeciesID;s++)
        {
            if(!save.Personal.IsSpeciesInGame(s)) continue;
            for(byte f=0;f<save.Personal[s].FormCount;f++)
                if(save.Personal.IsPresentInGame(s,f) && !FormInfo.IsLordForm(s,f,save.Context) && !FormInfo.IsBattleOnlyForm(s,f,save.Generation) && !FormInfo.IsFusedForm(s,f,save.Generation)) targets.Add((s,f));
        }
        var pool=new Dictionary<(ushort,byte),List<PKM>>();
        var events=new HashSet<(string,int,ushort,byte)>();
        int files=0,valid=0,invalid=0,roundtrip=0,excludedEvent=0,acceptedEvent=0,other=0;
        using var report=new StreamWriter(Path.Combine(output,"individual-audit.tsv"));
        report.WriteLine("FileIndex\tGroup\tSpecies\tForm\tGender\tOrigin\tShiny\tNature\tStatNature\tLevel\tIVs\tMoves\tRelearn\tEV\tAV\tGV\tOTMemory\tHTMemory\tDynamax\tGmax\tTera\tItem\tEventScope\tResult");
        foreach(var file in Directory.EnumerateFiles(input,"*",SearchOption.AllDirectories).Order())
        {
            if(Path.GetExtension(file).ToLowerInvariant() is not (".pk8" or ".pk9" or ".pa8" or ".pa9" or ".pb7" or ".pb8")) continue;
            var group=Group(file);
            if(group=="") continue; // Exclude CUST and unclassified files.
            files++;
            try
            {
                var p=EntityFormat.GetFromBytes(File.ReadAllBytes(file),save.Context);
                if(p is null || p.GetType()!=save.PKMType || !p.ChecksumValid || p.Species==0) { invalid++;continue; }
                var la=new LegalityAnalysis(p);
                if(!la.Valid){ invalid++;report.WriteLine($"{files}\t{group}\t{p.Species}\t{p.Form}\tINVALID:{Clean(la.Report())}");continue; }
                var bytes=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(bytes);
                var back=EntityFormat.GetFromBytes(bytes.ToArray(),save.Context);
                if(back is null || !back.ChecksumValid || !new LegalityAnalysis(back).Valid) { invalid++;continue; }
                var again=new byte[back.SIZE_PARTY];back.WriteDecryptedDataParty(again);
                if(!bytes.SequenceEqual(again)){invalid++;continue;}
                valid++;roundtrip++;
                string es="NA";
                if(group.StartsWith("D-Events"))
                {
                    if(la.EncounterMatch is MysteryGift g && InScope(g,v) && targets.Contains((p.Species,p.Form)))
                    {
                        acceptedEvent++;events.Add((g.GetType().Name,g.CardID,g.Species,g.Form));
                        es="IN_SCOPE_CARD_MATCH_PROVISIONAL";
                    }
                    else {excludedEvent++;es="OUT_OF_SCOPE_OR_UNRESOLVED";}
                }
                else if(!p.IsEgg && targets.Contains((p.Species,p.Form)))
                {
                    var key=(p.Species,p.Form);
                    if(!pool.TryGetValue(key,out var list)) pool[key]=list=[];
                    list.Add(p);
                }
                else other++;
                report.WriteLine(string.Join("\t",new object[]{files,group,p.Species,p.Form,p.Gender,p.Version,p.IsShiny,p.Nature,Value(p,"StatNature"),p.CurrentLevel,Fields(p,"IV_HP","IV_ATK","IV_DEF","IV_SPA","IV_SPD","IV_SPE"),Fields(p,"Move1","Move2","Move3","Move4"),Fields(p,"RelearnMove1","RelearnMove2","RelearnMove3","RelearnMove4"),Fields(p,"EV_HP","EV_ATK","EV_DEF","EV_SPA","EV_SPD","EV_SPE"),Fields(p,"AV_HP","AV_ATK","AV_DEF","AV_SPA","AV_SPD","AV_SPE"),Fields(p,"GV_HP","GV_ATK","GV_DEF","GV_SPA","GV_SPD","GV_SPE"),Fields(p,"OriginalTrainerMemory","OriginalTrainerMemoryIntensity","OriginalTrainerMemoryFeeling","OriginalTrainerMemoryVariable"),Fields(p,"HandlingTrainerMemory","HandlingTrainerMemoryIntensity","HandlingTrainerMemoryFeeling","HandlingTrainerMemoryVariable"),Value(p,"DynamaxLevel"),Value(p,"CanGigantamax"),Fields(p,"TeraTypeOriginal","TeraTypeOverride"),p.HeldItem,es,"VALID_READBACK"}));
            }
            catch(Exception e){invalid++;report.WriteLine($"{files}\t{group}\tERROR:{Clean(e.GetType().Name)}");}
        }
        if(files==0) throw new InvalidOperationException("No classified candidate entities");
        int shiny=0,normal=0,missing=0,shiny6v=0,normal6v=0,nativeShiny=0;
        using(var coverage=new StreamWriter(Path.Combine(output,"form-gap.tsv")))
        {
            coverage.WriteLine("Species\tForm\tStatus\tShinyCandidates\tNormalCandidates\tBestIVTotal\tGenderCandidates");
            foreach(var k in targets.OrderBy(x=>x.Item1).ThenBy(x=>x.Item2))
            {
                var a=pool.GetValueOrDefault(k) ?? [];
                var s=a.Where(p=>p.IsShiny).ToArray();var n=a.Where(p=>!p.IsShiny).ToArray();
                string status;
                if(s.Length>0){shiny++;if(s.Any(p=>IV(p)==186))shiny6v++;if(s.Any(p=>p.Version==v))nativeShiny++;status="SHINY_VALID_CANDIDATE";}
                else if(n.Length>0){normal++;if(n.Any(p=>IV(p)==186))normal6v++;status="NORMAL_ONLY_LOCK_PROOF_PENDING";}
                else{missing++;status="NO_VALID_CANDIDATE";}
                coverage.WriteLine($"{k.Item1}\t{k.Item2}\t{status}\t{s.Length}\t{n.Length}\t{(a.Count==0?0:(s.Length>0?s.Max(IV):n.Max(IV)))}\t{string.Join(",",a.Select(p=>p.Gender).Distinct().Order())}");
            }
        }
        if(shiny+normal+missing!=targets.Count) throw new InvalidOperationException("Coverage invariant");
        var result=new {game,targets=targets.Count,files,valid,invalid,roundtrip,shiny,nativeShiny,normal_only_unproven=normal,missing,shiny_true6v=shiny6v,normal_true6v=normal6v,accepted_event_candidates=acceptedEvent,distinct_card_keys=events.Count,excluded_event_candidates=excludedEvent,other,final_ready=false,limitations="Historical candidate files only; mixed levels and source batches; no lock proof, no gender target denominator, no official event reconciliation, no modification or real save readback. Attribute values observed, not optimality certified."};
        var json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);
        return 0;
    }
}
