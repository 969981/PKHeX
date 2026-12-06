using PKHeX.Core;
using System.Text.Json;

internal static class RealEvents
{
    static bool SameFamily(GameVersion a,GameVersion b)=>a==b || (a is GameVersion.SW or GameVersion.SH && b is GameVersion.SW or GameVersion.SH) || (a is GameVersion.SL or GameVersion.VL && b is GameVersion.SL or GameVersion.VL);
    public static int Run(string game,string template,string output)
    {
        var v=Enum.Parse<GameVersion>(game);
        var save=RealCarrier.Load(template);if(save.Version!=v)throw new IOException("Version mismatch");
        var selection=new List<PKM>();
        Directory.CreateDirectory(output);
        EncounterEvent.RefreshMGDB();
        var cards=EncounterEvent.GetAllEvents().ToArray();
        var langs=new[]{LanguageID.ChineseS,LanguageID.Japanese,LanguageID.English,LanguageID.ChineseT,LanguageID.Korean,LanguageID.French,LanguageID.German,LanguageID.Italian,LanguageID.Spanish};
        int total=0,passed=0,home=0,homePass=0;
        using var log=new StreamWriter(Path.Combine(output,"card-attempts.tsv"));
        log.WriteLine("Index\tType\tCardID\tSpecies\tForm\tScope\tStatus\tLanguage\tLevel\tShiny\tIVTotal\tNature\tReason");
        for(int i=0;i<cards.Length;i++)
        {
            var g=cards[i];
            if(!g.IsEntity || g.Species==0 || !CandidateAudit.InScope(g,v)) continue;
            bool isHome=g is WC8 {IsHOMEGift:true};
            if(isHome && !save.Personal.IsPresentInGame(g.Species,g.Form)) continue;
            total++;if(isHome) home++;
            PKM? best=null;string reason="no legal candidate matching indexed card key"; var reasons=new HashSet<string>();
            foreach(var lang in langs)
            {
                try
                {
                    var tr=new SimpleTrainerInfo(v){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=(int)lang};
                    var p=g.ConvertToPKM(tr);
                    if(p.GetType()!=save.PKMType || p.Species!=g.Species || p.Form!=g.Form || !save.Personal.IsPresentInGame(p.Species,p.Form)){reasons.Add("FORMAT_OR_FORM_MISMATCH");continue;}
                    if(!isHome && !SameFamily(p.Version,v)){reasons.Add("OUTSIDE_FAMILY_ORIGIN:"+p.Version);continue;}
                    p.RefreshChecksum();
                    var la=new LegalityAnalysis(p);
                    if(!la.Valid){reasons.Add(la.Report().Replace('\t',' ').Replace('\r',' ').Replace('\n',' '));continue;}
                    if(la.EncounterMatch is not MysteryGift m || m.GetType()!=g.GetType() || m.CardID!=g.CardID || m.Species!=g.Species || m.Form!=g.Form || !CandidateAudit.InScope(m,v)){reasons.Add("CARD_MATCH:"+la.EncounterMatch.GetType().Name);continue;}
                    var b=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(b);
                    var q=EntityFormat.GetFromBytes(b.ToArray(),save.Context);
                    if(q is null || !q.ChecksumValid || !new LegalityAnalysis(q).Valid) continue;
                    var b2=new byte[q.SIZE_PARTY];q.WriteDecryptedDataParty(b2);if(!b.SequenceEqual(b2)) continue;
                    best=q;break;
                }
                catch(Exception e){reasons.Add(e.GetType().Name);}

            }
            string scope=isHome?"HOME_COMPATIBILITY_CANDIDATE":"NATIVE_CARD";
            if(best is null){reason=reasons.Count==0?reason:string.Join(" | ",reasons.Order());Console.WriteLine($"UNRESOLVED {game} {i} {g.CardID} {g.Species}: {reason}");log.WriteLine($"{i}\t{g.GetType().Name}\t{g.CardID}\t{g.Species}\t{g.Form}\t{scope}\tUNRESOLVED\t\t\t\t\t\t{reason}");continue;}
            passed++;if(isHome)homePass++;selection.Add(best);
            int iv=best.IV_HP+best.IV_ATK+best.IV_DEF+best.IV_SPA+best.IV_SPD+best.IV_SPE;
            log.WriteLine($"{i}\t{g.GetType().Name}\t{g.CardID}\t{g.Species}\t{g.Form}\t{scope}\tLEGAL_FAMILY_CARD_KEY_READBACK\t{best.Language}\t{best.CurrentLevel}\t{best.IsShiny}\t{iv}\t{best.Nature}\t");
        }
        var packing=RealCarrier.Pack(template,save,selection,output);
        var json=JsonSerializer.Serialize(new {game,packing,total,passed,unresolved=total-passed,native_total=total-home,native_passed=passed-homePass,home_total=home,home_passed=homePass,final_ready=false,limitation="Separate real carrier event set; one per scoped database card record, not deduplicated historical distributions. Fixed gift attributes preserved; HOME server acceptance not proven."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);
        return 0;
    }
}
