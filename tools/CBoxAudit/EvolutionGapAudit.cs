using PKHeX.Core;
using System.Text.Json;

internal static class EvolutionGapAudit
{
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static GameVersion[] Origins(GameVersion v)=> v switch {
        GameVersion.GE or GameVersion.GP => [v,v==GameVersion.GE?GameVersion.GP:GameVersion.GE],
        GameVersion.BD or GameVersion.SP => [v,v==GameVersion.BD?GameVersion.SP:GameVersion.BD],
        GameVersion.SW or GameVersion.SH => [v,v==GameVersion.SW?GameVersion.SH:GameVersion.SW],
        GameVersion.SL or GameVersion.VL => [v,v==GameVersion.SL?GameVersion.VL:GameVersion.SL],
        _ => [v]
    };
    public static int Run(string game,string input,string previous,string output)
    {
        var v=Enum.Parse<GameVersion>(game);
        var save=BlankSaveFile.Get(v,"CBOX",LanguageID.English);
        EncounterEvent.RefreshMGDB();
        Directory.CreateDirectory(output);
        var prior=File.ReadLines(previous).Skip(1).Select(l=>l.Split('\t')).ToDictionary(a=>(a[0],a[1]),a=>a[6]);
        var rows=File.ReadLines(input).Skip(1).Select(l=>l.Split('\t')).Where(a=>a[2]!="SHINY_VALID_CANDIDATE" && prior.GetValueOrDefault((a[0],a[1]))!="NEW_SHINY_VALID").ToArray();
        int shiny=0,normal=0,missing=0,six=0,attempts=0,unlockedTemplates=0,noExactTemplate=0;
        using var report=new StreamWriter(Path.Combine(output,"gap-probe.tsv"));
        report.WriteLine("Species\tForm\tPriorStatus\tChainTemplates\tPotentialShinyTemplates\tAttempts\tResult\tIVTotal\tOrigin\tReason");
        foreach(var a in rows)
        {
            ushort species=ushort.Parse(a[0]);byte form=byte.Parse(a[1]);
            if(!save.Personal.IsPresentInGame(species,form)) throw new InvalidOperationException("Target no longer present");
            int exact=0,possible=0,tries=0;PKM? best=null;var reasons=new HashSet<string>();
            foreach(var origin in Origins(v))
            {
                var tr=new SimpleTrainerInfo(origin){OT="CBOX",ID32=123456789u,Gender=1,Language=(int)LanguageID.English};
                var probe=save.BlankPKM;probe.Species=species;probe.Form=form;probe.CurrentLevel=100;
                try{
                    var encs=new[]{(byte)0,(byte)1,(byte)2}.SelectMany(gender=>{
                        var q=probe.Clone();q.Gender=gender;
                        return EncounterMovesetGenerator.GenerateEncounters(q,tr,Array.Empty<ushort>(),origin).ToArray();
                    }).Where(e=>e.Context==save.Context&&e is not MysteryGift).Distinct().ToArray();
                    exact+=encs.Length;possible+=encs.Count(e=>e.Shiny!=Shiny.Never);
                    foreach(bool want in new[]{true,false})
                    {
                        if(best?.IsShiny==true || (!want && (a[2]=="NORMAL_ONLY_LOCK_PROOF_PENDING" || prior.GetValueOrDefault((a[0],a[1]))=="NEW_NORMAL_VALID_LOCK_UNPROVEN"))) continue;
                        foreach(var enc in encs.Where(e=>want?e.Shiny!=Shiny.Never:!e.Shiny.IsShiny()).OrderBy(e=>e.Species==species&&e.Form==form?0:e.IsEgg?1:2).ThenByDescending(e=>e is IFlawlessIVCount x?x.FlawlessIVCount:0).Take(24))
                        {
                            if(enc is not IEncounterConvertible conv || enc is EncounterStatic9 {StarterBoxLegend:true}) continue;
                            var criteria=EncounterCriteria.Unrestricted with {Shiny=want?Shiny.Always:Shiny.Never};
                            var strict=criteria with {IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
                            foreach(var c in new[]{strict,criteria})
                            {
                                tries++;try{
                                    var p=conv.ConvertToPKM(tr,c);
                                    if(p.IsEgg || p.IsShiny!=want || p.GetType()!=save.PKMType) {reasons.Add("ENTITY_MISMATCH");continue;}
                                    if(p.Species!=species || p.Form!=form)
                                    {
                                        // Only templates returned by PKHeX's target evolution-chain search are used.
                                        // This is a hypothetical evolution; final legality must accept the actual encounter.
                                        var ability=p.AbilityNumber;
                                        p.Species=species;p.Form=form;p.CurrentLevel=100;
                                        p.Nickname=SpeciesName.GetSpeciesNameGeneration(species,p.Language,p.Generation);
                                        p.IsNicknamed=false;
                                        p.RefreshAbility(ability==4?2:ability==2?1:0);
                                        p.SetMoveset();p.HealPP();p.ResetPartyStats();
                                    }
                                    p.RefreshChecksum();
                                    var la=new LegalityAnalysis(p);
                                    if(!la.Valid){reasons.Add(la.Report().Replace('\t',' ').Replace('\r',' ').Replace('\n',' '));continue;}
                                    var b=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(b);
                                    var q=EntityFormat.GetFromBytes(b.ToArray(),save.Context);
                                    if(q is null || !q.ChecksumValid || !new LegalityAnalysis(q).Valid)continue;
                                    var b2=new byte[q.SIZE_PARTY];q.WriteDecryptedDataParty(b2);if(!b.SequenceEqual(b2))continue;
                                    if(best is null || q.IsShiny&&!best.IsShiny || q.IsShiny==best.IsShiny&&IV(q)>IV(best))best=q;
                                    if(best.IsShiny&&IV(best)==186)break;
                                }catch(Exception ex){reasons.Add(ex.GetType().Name);}
                            }
                            if(best?.IsShiny==true&&IV(best)==186)break;
                        }
                    }
                }catch(Exception ex){reasons.Add(ex.GetType().Name);}
                if(best?.IsShiny==true&&IV(best)==186)break;
            }
            attempts+=tries;if(exact==0)noExactTemplate++;if(possible>0)unlockedTemplates++;
            string status;
            if(best is null){missing++;status="NO_NEW_CANDIDATE";}
            else {
                if(best.IsShiny){shiny++;status="NEW_SHINY_VALID";if(IV(best)==186)six++;}
                else{normal++;status="NEW_NORMAL_VALID_LOCK_UNPROVEN";}
                var dir=Path.Combine(output,best.IsShiny?"B-Shiny":"B-PendingLock");Directory.CreateDirectory(dir);
                var b=new byte[best.SIZE_PARTY];best.WriteDecryptedDataParty(b);
                File.WriteAllBytes(Path.Combine(dir,$"{species:D4}-{form:D2}."+best.GetType().Name.ToLowerInvariant()),b);
            }
            report.WriteLine($"{species}\t{form}\t{a[2]}\t{exact}\t{possible}\t{tries}\t{status}\t{(best is null?0:IV(best))}\t{best?.Version}\t{string.Join(" | ",reasons.Take(8))}");report.Flush();
        }
        var json=JsonSerializer.Serialize(new {game,targets=rows.Length,attempts,new_shiny=shiny,new_normal=normal,no_new_candidate=missing,new_shiny_6v=six,targets_with_potential_shiny_templates=unlockedTemplates,no_exact_template=noExactTemplate,final_ready=false,limitation="Bounded native evolution-chain and hatched egg template probe; same-context sibling versions allowed. No cross-context transfer or complete shiny lock proof. Evolution results are legality-screened hypotheses, not gameplay proof. Neutral trainer proof candidates only."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}
