using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

internal static class CrossSourceAudit
{
    static EntityContext Context(string ext)=>ext.ToLowerInvariant() switch{
        ".pb7"=>EntityContext.Gen7b,".pb8"=>EntityContext.Gen8b,".pk8"=>EntityContext.Gen8,
        ".pk9"=>EntityContext.Gen9,".pa8"=>EntityContext.Gen8a,".pa9"=>EntityContext.Gen9a,_=>EntityContext.None};
    static bool Classified(string f)=>f.Split(Path.DirectorySeparatorChar).Any(x=>x is "A-Normal" or "B-Shiny" or "B-PendingLock" or "E-Alpha" or "F-NonAlpha");
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static bool Identity(PKM a,PKM b)=>a.Species==b.Species&&a.Form==b.Form&&a.IsShiny==b.IsShiny&&a.Version==b.Version&&a.ID32==b.ID32&&a.OriginalTrainerName==b.OriginalTrainerName&&a.OriginalTrainerGender==b.OriginalTrainerGender&&a.Language==b.Language&&a.PID==b.PID&&a.EncryptionConstant==b.EncryptionConstant&&a.Nature==b.Nature&&a.IV_HP==b.IV_HP&&a.IV_ATK==b.IV_ATK&&a.IV_DEF==b.IV_DEF&&a.IV_SPA==b.IV_SPA&&a.IV_SPD==b.IV_SPD&&a.IV_SPE==b.IV_SPE;
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    public static int Run(string game,string baseline,string input,string output)
    {
        var v=Enum.Parse<GameVersion>(game);
        var save=BlankSaveFile.Get(v,"CBOX",LanguageID.English);
        EncounterEvent.RefreshMGDB();
        Directory.CreateDirectory(output);
        var targets=File.ReadLines(baseline).Skip(1).Select(l=>l.Split('\t')).Where(a=>a[2] is "MISSING" or "NORMAL_LOCK_UNPROVEN").ToDictionary(a=>(ushort.Parse(a[0]),byte.Parse(a[1])),a=>a[2]);
        var pool=new Dictionary<(ushort,byte),List<PKM>>();
        var unique=new HashSet<string>();int read=0,invalidSource=0,sourceEventsExcluded=0;
        foreach(var file in Directory.EnumerateFiles(input,"*",SearchOption.AllDirectories).Order())
        {
            var ctx=Context(Path.GetExtension(file));
            if(ctx==EntityContext.None||!Classified(file))continue;
            try{
                var b=File.ReadAllBytes(file);
                if(!unique.Add(Convert.ToHexString(SHA256.HashData(b))))continue;
                var p=EntityFormat.GetFromBytes(b,ctx);
                if(p is null||!targets.ContainsKey((p.Species,p.Form))||p.IsEgg)continue;
                read++;
                if(!p.ChecksumValid){invalidSource++;continue;}
                var la=new LegalityAnalysis(p);
                if(!la.Valid){invalidSource++;continue;}
                if(la.EncounterOriginal is MysteryGift){sourceEventsExcluded++;continue;}
                if(!pool.TryGetValue((p.Species,p.Form),out var a))pool[(p.Species,p.Form)]=a=[];
                a.Add(p);
            }catch(Exception){invalidSource++;}
        }
        int attempts=0,shiny=0,normal=0,noSource=0,noSuccess=0,trackerBlocked=0,shiny6=0,sameContext=0,crossContext=0;
        using var log=new StreamWriter(Path.Combine(output,"cross-source.tsv"));
        log.WriteLine("Species\tForm\tPriorStatus\tSourceCandidates\tAttempts\tResult\tOrigin\tIVTotal\tReason");
        foreach(var (k,status) in targets.OrderBy(x=>x.Key.Item1).ThenBy(x=>x.Key.Item2))
        {
            if(!pool.TryGetValue(k,out var list)){noSource++;log.WriteLine($"{k.Item1}\t{k.Item2}\t{status}\t0\t0\tNO_SOURCE");continue;}
            var reasons=new HashSet<string>();int tries=0;PKM? best=null;bool isCross=false,blocked=false;
            foreach(var src in list.Where(x=>x.IsShiny||status=="MISSING").OrderByDescending(x=>x.IsShiny).ThenByDescending(IV).ThenBy(x=>x.CurrentLevel).GroupBy(x=>(x.Context,x.Version,x.IsShiny,x is IHomeTrack {HasTracker:true},IV(x))).Select(x=>x.First()).Take(48))
            {
                if(best?.IsShiny==true&&(!src.IsShiny||IV(best)>=IV(src)))continue;
                tries++;
                try{
                    PKM? p;
                    if(src.GetType()==save.PKMType)p=src.Clone();
                    else{
                        p=EntityConverter.ConvertToType(src.Clone(),save.PKMType,out var result);
                        if(p is null||result is not EntityConverterResult.Success){reasons.Add("CONVERSION:"+result);continue;}
                    }
                    if(!Identity(src,p)||p.GetType()!=save.PKMType||!save.Personal.IsPresentInGame(p.Species,p.Form)){reasons.Add("IDENTITY_OR_FORMAT_CHANGE");continue;}
                    if(p is IHomeTrack {HasTracker:true} && src is not IHomeTrack {HasTracker:true}){reasons.Add("NEW_TRACKER_REJECTED");continue;}
                    if(src is IHomeTrack st && p is IHomeTrack dt && st.HasTracker && st.Tracker!=dt.Tracker){reasons.Add("TRACKER_CHANGED");continue;}
                    p.RefreshChecksum();
                    var la=new LegalityAnalysis(p);
                    if(!la.Valid){var why=Clean(la.Report());reasons.Add(why);if(why.Contains("Tracker",StringComparison.OrdinalIgnoreCase))blocked=true;continue;}
                    if(la.EncounterOriginal is MysteryGift){reasons.Add("EVENT_EXCLUDED");continue;}
                    var b=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(b);
                    var back=EntityFormat.GetFromBytes(b.ToArray(),save.Context);
                    if(back is null||!back.ChecksumValid||!Identity(p,back)||!new LegalityAnalysis(back).Valid)continue;
                    var again=new byte[back.SIZE_PARTY];back.WriteDecryptedDataParty(again);
                    if(!b.SequenceEqual(again))continue;
                    if(best is null||back.IsShiny&&!best.IsShiny||back.IsShiny==best.IsShiny&&IV(back)>IV(best)){best=back;isCross=src.Context!=save.Context;}
                }catch(Exception e){reasons.Add(e.GetType().Name);}
            }
            attempts+=tries;
            if(blocked)trackerBlocked++;
            if(best is null){noSuccess++;log.WriteLine($"{k.Item1}\t{k.Item2}\t{status}\t{list.Count}\t{tries}\tNO_ACCEPTED_SOURCE\t\t\t{string.Join(" | ",reasons.Take(8))}");continue;}
            if(best.IsShiny){shiny++;if(IV(best)==186)shiny6++;}else normal++;
            if(isCross)crossContext++;else sameContext++;
            log.WriteLine($"{k.Item1}\t{k.Item2}\t{status}\t{list.Count}\t{tries}\t{(best.IsShiny?"SHINY_SOURCE_VALID":"NORMAL_SOURCE_LOCK_UNPROVEN")}\t{best.Version}\t{IV(best)}\t{string.Join(" | ",reasons.Take(8))}");
        }
        if(shiny+normal+noSource+noSuccess!=targets.Count)throw new InvalidOperationException("Coverage invariant");
        var json=JsonSerializer.Serialize(new {game,targets=targets.Count,unique_source_files=unique.Count,read,invalidSource,sourceEventsExcluded,attempts,new_shiny=shiny,new_normal=normal,new_shiny_6v=shiny6,no_source=noSource,no_accepted_source=noSuccess,tracker_blocked_targets=trackerBlocked,same_context=sameContext,cross_context=crossContext,final_ready=false,limitation="Offline transfer feasibility audit only. No synthetic trackers, no new customer entities or real saves exported, no cross-game gifts. Same-context candidate acceptance does not prove target-game native origin. Lock proof and complete form coverage pending."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}
