using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using PKHeX.Core;

namespace PKHeX.Core.AutoMod;

public static class CindySwitchExport
{
    private static int IVTotal(PKM p) => p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    private static bool Own(PKM p, SaveFile s) => p.OriginalTrainerName.Normalize(System.Text.NormalizationForm.FormKC) == s.OT.Normalize(System.Text.NormalizationForm.FormKC) && p.ID32 == s.ID32 && p.OriginalTrainerGender == s.Gender;
    private static bool Valid(PKM p, SaveFile s) => p.Species != 0 && p.GetType()==s.PKMType && s.Personal.IsPresentInGame(p.Species,p.Form) && p.Version==s.Version && new LegalityAnalysis(p).Valid;
    private static void Write(PKM p, SaveFile s, string root, string group, string key, string status, StreamWriter log)
    {
        p.RefreshChecksum();
        if (!Valid(p,s)) throw new InvalidOperationException("Invalid candidate: "+key);
        var dir=Path.Combine(root,group);
        Directory.CreateDirectory(dir);
        p.RefreshChecksum();
        var bytes=new byte[p.SIZE_PARTY];
        p.WriteDecryptedDataParty(bytes);
        var read=EntityFormat.GetFromBytes(bytes.ToArray(),s.Context);
        if(read is null || !read.ChecksumValid || !Valid(read,s) || !CindySwitchFingerprint.Same(p,read))
            throw new InvalidOperationException("Serialized individual readback failed: "+group+"/"+key);
        File.WriteAllBytes(Path.Combine(dir,key+"."+p.GetType().Name.ToLowerInvariant()),bytes);
        var preferred=LivingDexRecommendedBuild.GetProfile(p).Nature;
        log.WriteLine($"{group}\t{key}\t{status}\t{p.Version}\t{p.Species}\t{p.Form}\t{p.CurrentLevel}\t{p.MetLevel}\t{p.IsShiny}\t{p.Language}\t{p.OriginalTrainerName}\t{p.OriginalTrainerGender}\t{p.ID32}\t{p.Nature}\t{preferred}\t{IVTotal(p)}\t{p.IV_HP},{p.IV_ATK},{p.IV_DEF},{p.IV_SPA},{p.IV_SPD},{p.IV_SPE}\t{p.Move1},{p.Move2},{p.Move3},{p.Move4}\t{p.EV_HP},{p.EV_ATK},{p.EV_DEF},{p.EV_SPA},{p.EV_SPD},{p.EV_SPE}\t{p.HeldItem}");
        log.Flush();
    }
    public static void Run(GameVersion version,bool low,string root)
    {
        Directory.CreateDirectory(root);
        var save=BlankSaveFile.Get(version,"Cindy",LanguageID.ChineseS);
        save.OT="Cindy"; save.Gender=1; save.Language=(int)LanguageID.ChineseS;
        save.DisplayTID=555555;
        using var log=new StreamWriter(Path.Combine(root,"manifest.tsv"));
        log.WriteLine("Collection\tKey\tStatus\tOrigin\tSpecies\tForm\tLevel\tMetLevel\tShiny\tLanguage\tOT\tOTGender\tID32\tNature\tRecommendedNature\tIVTotal\tIVs\tMoves\tEVs\tItem");
        using var rejected=new StreamWriter(Path.Combine(root,"exceptions.tsv"));
        rejected.WriteLine("Collection\tKey\tReason");
        using var scope=APILegality.EnterSettingsScope();
        APILegality.UseTrainerData=false;
        APILegality.GameVersionPriority=GameVersionPriorityType.PriorityOrder;
        APILegality.PriorityOrder=[version];
        APILegality.MatchRequestedBuild=true;
        APILegality.RequestedNatureMatchPolicy=RequestedNatureMatchPolicy.NativeOnly;
        APILegality.ConstrainedIVStrategy=CorrelationConstrainedIVStrategy.PreferHighestLegalIVs;
        Legalizer.EnableEasterEggs=false;
        EncounterEvent.RefreshMGDB();
        var normal=new Dictionary<(ushort,byte),PKM>();
        var shiny=new Dictionary<(ushort,byte),PKM>();
        foreach(var wantShiny in new[]{false,true})
        {
            var group=wantShiny?"B-Shiny":"A-Normal";
            var cfg=new LivingDexConfig {
                IncludeForms=true, SetShiny=wantShiny, UseRecommendedBattleBuild=true,
                UseRecommendedBattleNature=true, UseRecommendedBattleIVs=true,
                UseRecommendedBattleEVs=true, UseRecommendedBattleMoves=true,
                LivingDexTargetGeneration=save.Generation, LivingDexTargetVersion=version,
                UseLivingDexMinimumLevel=low,
                LivingDexMinimumLevelPriority=LivingDexMinimumLevelPriority.PreferMinimumLevel
            };
            RecentTrainerCache.SetRecentTrainer(save);
            var map=wantShiny?shiny:normal;
            var result=save.GenerateLivingDex(save.Personal,cfg,p=>{
                if(p.IsEgg || !Valid(p,save) || !Own(p,save) || p.Language!=(int)LanguageID.ChineseS || p.IsShiny!=wantShiny) {
                    rejected.WriteLine($"{group}\t{p.Species:D4}-{p.Form:D2}\tFILTERED_ORIGIN_ID_LANGUAGE_SHINY_OR_LEGALITY"); return;
                }
                var candidate=p.Clone();
                if(!low) candidate.CurrentLevel=100;
                candidate.ResetPartyStats(); candidate.RefreshChecksum();
                if(!Valid(candidate,save)) { rejected.WriteLine($"{group}\t{p.Species:D4}-{p.Form:D2}\tLEVEL_CHANGE_INVALID"); return; }
                var k=(candidate.Species,candidate.Form);
                if(!map.TryGetValue(k,out var prior) || (low && candidate.CurrentLevel<prior.CurrentLevel) || (candidate.CurrentLevel==prior.CurrentLevel && IVTotal(candidate)>IVTotal(prior))) map[k]=candidate;
            },CancellationToken.None);
            File.WriteAllText(Path.Combine(root,group+"-diagnostics.json"),JsonSerializer.Serialize(result));
            foreach(var failure in result.FailedTargets)
                rejected.WriteLine($"{group}\t{failure.Species:D4}-{failure.Form:D2}\tENGINE_TARGET_FAILED");
        }
        foreach(var k in normal.Keys.Concat(shiny.Keys).Distinct().OrderBy(x=>x.Item1).ThenBy(x=>x.Item2))
        {
            var key=$"{k.Item1:D4}-{k.Item2:D2}";
            if(normal.TryGetValue(k,out var n)) Write(n,save,root,"A-Normal",key,"CANDIDATE",log);
            else rejected.WriteLine($"A-Normal\t{key}\tNO_NATIVE_NORMAL_CANDIDATE");
            if(shiny.TryGetValue(k,out var s)) Write(s,save,root,"B-Shiny",key,"CANDIDATE",log);
            else if(n!=null) { Write(n,save,root,"B-PendingLock",key,"NONSHINY_FALLBACK_REQUIRES_LOCK_PROOF",log); rejected.WriteLine($"B-Shiny\t{key}\tUNRESOLVED_SHINY_NOT_PROVEN_LOCKED"); }
            else rejected.WriteLine($"B-Shiny\t{key}\tNO_NATIVE_CANDIDATE");
        }
        var eventCandidates=new List<PKM>();
        var gifts=EncounterEvent.GetAllEvents().Where(x=>x.Generation==save.Generation).ToArray();
        for(int i=0;i<gifts.Length;i++)
        {
            var gift=gifts[i];
            var key=$"{i:D5}-card{gift.CardID:D5}-species{gift.Species:D4}";
            PKM? best=null;
            foreach(var lang in new[]{LanguageID.ChineseS,LanguageID.Japanese,LanguageID.English,LanguageID.ChineseT,LanguageID.Korean,LanguageID.French,LanguageID.German,LanguageID.Italian,LanguageID.Spanish})
            {
                try {
                    var tr=BlankSaveFile.Get(version,"Cindy",lang);
                    tr.OT="Cindy";tr.Gender=1;tr.DisplayTID=555555;
                    var p=gift.ConvertToPKM(tr);
                    if(!Valid(p,save) || p.Species!=gift.Species || p.Form!=gift.Form || new LegalityAnalysis(p).EncounterMatch is not MysteryGift m || m.CardID!=gift.CardID || m.GetType()!=gift.GetType()) continue;
                    if(!low && !p.IsEgg) p.CurrentLevel=100;
                    p.ResetPartyStats(); p.RefreshChecksum();
                    if(!Valid(p,save)) continue;
                    best=p;break;
                }catch(Exception){ /* Per language candidate only. */ }
            }
            if(best is null) { rejected.WriteLine($"D-Events\t{key}\tNOT_APPLICABLE_OR_UNRESOLVED_REQUIRES_EVENT_SCOPE_AUDIT"); continue; }
            if(!low && best.IsEgg) { rejected.WriteLine($"D-Events\t{key}\tEGG_REQUIRES_SEPARATE_HATCHED_VARIANT"); continue; }
            eventCandidates.Add(best);
            Write(best,save,root,"D-Events",key,best.Language==(int)LanguageID.ChineseS?"EVENT_CANDIDATE":"EVENT_ORIGINAL_LANGUAGE_EXCEPTION",log);
        }
        WriteCustomer(save,low,root,normal,shiny,eventCandidates,log,rejected);
        WriteCoverage(save,root,normal,shiny,eventCandidates);
        File.WriteAllText(Path.Combine(root,"STATUS.txt"),"CANDIDATES ONLY. A/B native-origin and legality filtered; lock proof, independent full form coverage, global minimum-level proof, C customer set completeness, gift-region coverage, original save insertion and post-write verification are pending. Never treat this as final delivery.");
    }

    private static void WriteCustomer(SaveFile save,bool low,string root,Dictionary<(ushort,byte),PKM> normal,Dictionary<(ushort,byte),PKM> shiny,List<PKM> gifts,StreamWriter log,StreamWriter rejected)
    {
        const string roster="C-Customer/01-Opening";
        bool lg=save.Context==EntityContext.Gen7b;
        bool pla=save.Context==EntityContext.Gen8a;
        if(!lg && !pla) return;
        ushort[] wanted=lg ? [1,7,130,147,144,145,146,150,151,808,809] : [155,387,390,393,501,722,443,704,480,481,482,483,484,485,486,487,488,489,490,491,492,493,641,642,645,905];
        foreach(var species in wanted)
        {
            var wantShiny=lg && (species==130 || species==151);
            var pool=(wantShiny?shiny:normal).Values.Concat(gifts.Where(p=>!p.IsEgg && p.IsShiny==wantShiny)).Where(p=>p.Species==species && p.IsShiny==wantShiny && Valid(p,save)).OrderBy(p=>p.CurrentLevel).ThenByDescending(IVTotal).ToArray();
            if(pool.Length==0)
            {
                if(lg && species==151)
                {
                    // Original gift only; no fabricated shiny Mew. A normal replacement remains explicitly exceptional.
                    var fallback=gifts.FirstOrDefault(p=>p.Species==151 && !p.IsShiny && !p.IsEgg && Valid(p,save));
                    if(fallback!=null) Write(fallback,save,root,"C-Customer/03-Exceptions","0151-Mew-normal", "REQUESTED_SHINY_UNAVAILABLE_REQUIRES_LOCK_PROOF",log);
                }
                rejected.WriteLine($"{roster}\t{species:D4}\tCUSTOMER_TARGET_UNRESOLVED");
                continue;
            }
            Write(pool[0],save,root,roster,$"{species:D4}-{pool[0].Form:D2}", "CUSTOMER_CANDIDATE",log);
        }
        if(lg)
        {
            foreach(var (nature,move,maxMove,tag) in new[]{(Nature.Adamant,"Scratch","Flare Blitz","physical"),(Nature.Modest,"Ember","Flamethrower","special")})
            {
                var level=low && normal.TryGetValue(((ushort)4,(byte)0),out var baseline)?baseline.CurrentLevel:(byte)100;
                var set=new ShowdownSet($"Charmander\nLevel: {level}\n{nature} Nature\nIVs: 31 HP / 31 Atk / 31 Def / 31 SpA / 31 SpD / 31 Spe\n- {(low?move:maxMove)}");
                var result=save.GetLegalFromSet(new RegenTemplate(set,save.Generation));
                var p=result.Created;
                if(result.Status!=LegalizationResult.Regenerated || !Own(p,save) || !Valid(p,save) || p.Species!=4 || p.Form!=0 || p.IsShiny || p.Language!=(int)LanguageID.ChineseS || p.Nature!=nature || p.CurrentLevel!=level)
                {
                    rejected.WriteLine($"{roster}\t0004-{tag}\tCUSTOM_BUILD_UNRESOLVED"); continue;
                }
                p.RefreshChecksum();
                Write(p,save,root,roster,"0004-"+tag,"CUSTOMER_CANDIDATE",log);
            }
        }
        // Same-game living dex is a separate subset, so opening duplicates do not replace the collection.
        foreach(var (key,p) in shiny.OrderBy(x=>x.Key.Item1).ThenBy(x=>x.Key.Item2))
            Write(p,save,root,"C-Customer/02-ShinyDex",$"{key.Item1:D4}-{key.Item2:D2}","CUSTOMER_SHINY_CANDIDATE",log);
        foreach(var key in normal.Keys.Except(shiny.Keys))
            rejected.WriteLine($"C-Customer/02-ShinyDex\t{key.Item1:D4}-{key.Item2:D2}\tSHINY_OR_LOCK_PROOF_PENDING");
    }
    private static void WriteCoverage(SaveFile save,string root,Dictionary<(ushort,byte),PKM> normal,Dictionary<(ushort,byte),PKM> shiny,List<PKM> gifts)
    {
        using var coverage=new StreamWriter(Path.Combine(root,"personal-form-coverage.tsv"));
        coverage.WriteLine("Species\tForm\tNormal\tShiny\tFixedGift\tStatus");
        for(ushort species=1;species<=save.MaxSpeciesID;species++)
        {
            if(!save.Personal.IsSpeciesInGame(species)) continue;
            for(byte form=0;form<save.Personal[species].FormCount;form++)
            {
                if(!save.Personal.IsPresentInGame(species,form)) continue;
                if(FormInfo.IsLordForm(species,form,save.Context) || FormInfo.IsBattleOnlyForm(species,form,save.Generation) || FormInfo.IsFusedForm(species,form,save.Generation)) continue;
                var k=(species,form);
                bool n=normal.ContainsKey(k),s=shiny.ContainsKey(k),g=gifts.Any(p=>p.Species==species && p.Form==form);
                coverage.WriteLine($"{species}\t{form}\t{n}\t{s}\t{g}\t{(n&&s?"CANDIDATES_PRESENT":"REVIEW_NATIVE_ENCOUNTER_SCOPE_OR_GAP")}");
            }
        }
    }
}
