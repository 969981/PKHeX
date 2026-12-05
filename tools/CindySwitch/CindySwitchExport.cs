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
    private static uint Argument(PKM p) => p.Species==(ushort)Species.Alcremie && p is IFormArgument a ? a.FormArgument : 0;
    private static string Key(ushort species,byte form,uint arg) => $"{species:D4}-{form:D2}-{arg:D2}";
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
        Console.WriteLine($"STRICT_NATIVE={Environment.GetEnvironmentVariable("CINDY_STRICT_NATIVE")} version={version} low={low}");
        var normal=new Dictionary<(ushort,byte,uint),PKM>();
        var shiny=new Dictionary<(ushort,byte,uint),PKM>();
        var seeded=Environment.GetEnvironmentVariable("CINDY_SEED_ROOT");
        if(!string.IsNullOrWhiteSpace(seeded))
        {
            if(low)throw new InvalidOperationException("Seeded ordinary export requires max mode; derive low separately.");
            foreach(var manifest in Directory.GetFiles(seeded,"manifest.tsv",SearchOption.AllDirectories))
            {
                var baseDir=Path.GetDirectoryName(manifest)!;
                var lines=File.ReadAllLines(manifest);
                var columns=lines[0].Split('\t');
                foreach(var line in lines.Skip(1))
                {
                    var cells=line.Split('\t');
                    if(cells.Length!=columns.Length)throw new IOException("Seed manifest width mismatch");
                    string Get(string col)=>cells[Array.IndexOf(columns,col)];
                    var group=Get("Collection");
                    if(group is not ("E-Alpha/Normal" or "E-Alpha/Shiny" or "F-NonAlpha/Normal" or "F-NonAlpha/Shiny"))continue;
                    var key=Get("Key");
                    var path=Directory.GetFiles(Path.Combine(baseDir,group),key+".*").Single();
                    var p=EntityFormat.GetFromBytes(File.ReadAllBytes(path),save.Context)??throw new IOException("Unreadable seed");
                    bool wantShiny=group.EndsWith("/Shiny");
                    if(!p.ChecksumValid||p.IsEgg||!Valid(p,save)||!Own(p,save)||p.IsShiny!=wantShiny||p.CurrentLevel!=100||p.Language!=(int)LanguageID.ChineseS||Key(p.Species,p.Form,Argument(p))!=key||p is not IAlphaReadOnly a||a.IsAlpha!=group.StartsWith("E-Alpha/"))
                        throw new IOException("Invalid seed "+group+"/"+key);
                    var map=wantShiny?shiny:normal;
                    var k=(p.Species,p.Form,Argument(p));
                    int Score(PKM q)=>q.Nature==LivingDexRecommendedBuild.GetProfile(q).Nature?1:0;
                    bool Prefer(PKM q,PKM prior)=>(Score(q),IVTotal(q),!((IAlphaReadOnly)q).IsAlpha).CompareTo((Score(prior),IVTotal(prior),!((IAlphaReadOnly)prior).IsAlpha))>0;
                    if(!map.TryGetValue(k,out var prior)||Prefer(p,prior))map[k]=p;
                }
            }
            if(normal.Count==0||shiny.Count==0)throw new IOException("Seeded collection missing normal or shiny targets");
            Console.WriteLine($"Seeded ordinary union: Normal={normal.Count} Shiny={shiny.Count}");
        }
        else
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
            int accepted=0,filtered=0;
            var result=save.GenerateLivingDex(save.Personal,cfg,p=>{
                if(p.IsEgg || !Valid(p,save) || !Own(p,save) || p.Language!=(int)LanguageID.ChineseS || p.IsShiny!=wantShiny) {
                    filtered++;
                    var reason=p.Version!=save.Version?"ORIGIN_"+p.Version:!Own(p,save)?"TRAINER_MISMATCH":p.Language!=(int)LanguageID.ChineseS?"LANGUAGE_MISMATCH":p.IsShiny!=wantShiny?"SHINY_MISMATCH":p.IsEgg?"EGG":"FORMAT_OR_LEGALITY";
                    rejected.WriteLine($"{group}\t{p.Species:D4}-{p.Form:D2}\t{reason}"); return;
                }
                var candidate=p.Clone();
                if(!low) candidate.CurrentLevel=100;
                candidate.ResetPartyStats(); candidate.RefreshChecksum();
                if(!Valid(candidate,save)) { rejected.WriteLine($"{group}\t{p.Species:D4}-{p.Form:D2}\tLEVEL_CHANGE_INVALID"); return; }
                candidate=Tune(candidate,save);
                candidate=TryTrue6V(candidate,save);
                accepted++;
                var k=(candidate.Species,candidate.Form,Argument(candidate));
                if(!map.TryGetValue(k,out var prior) || (low && candidate.CurrentLevel<prior.CurrentLevel) || (candidate.CurrentLevel==prior.CurrentLevel && IVTotal(candidate)>IVTotal(prior))) map[k]=candidate;
            },CancellationToken.None);
            Console.WriteLine($"{group}: accepted={accepted} filtered={filtered} unique={map.Count}");
            File.WriteAllText(Path.Combine(root,group+"-diagnostics.json"),JsonSerializer.Serialize(result));
            foreach(var failure in result.FailedTargets)
                rejected.WriteLine($"{group}\t{failure.Species:D4}-{failure.Form:D2}\tENGINE_TARGET_FAILED");
        }
        foreach(var k in normal.Keys.Concat(shiny.Keys).Distinct().OrderBy(x=>x.Item1).ThenBy(x=>x.Item2))
        {
            var key=Key(k.Item1,k.Item2,k.Item3);
            if(normal.TryGetValue(k,out var n)) Write(n,save,root,"A-Normal",key,"CANDIDATE",log);
            else rejected.WriteLine($"A-Normal\t{key}\tNO_NATIVE_NORMAL_CANDIDATE");
            if(shiny.TryGetValue(k,out var s)) Write(s,save,root,"B-Shiny",key,"CANDIDATE",log);
            else if(n!=null) { Write(n,save,root,"B-PendingLock",key,"NONSHINY_FALLBACK_REQUIRES_LOCK_PROOF",log); rejected.WriteLine($"B-Shiny\t{key}\tUNRESOLVED_SHINY_NOT_PROVEN_LOCKED"); }
            else rejected.WriteLine($"B-Shiny\t{key}\tNO_NATIVE_CANDIDATE");
        }
        var eventCandidates=new List<PKM>();
        var gifts=EncounterEvent.GetAllEvents().Where(x=>x.Context==save.Context && x.IsEntity).ToArray();
        using var eventAudit=new StreamWriter(Path.Combine(root,"event-coverage.tsv"));
        eventAudit.WriteLine("Index\tCardID\tType\tSpecies\tForm\tStatus");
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
            if(best is null) { eventAudit.WriteLine($"{i}\t{gift.CardID}\t{gift.Type}\t{gift.Species}\t{gift.Form}\tNOT_APPLICABLE_OR_UNRESOLVED"); rejected.WriteLine($"D-Events\t{key}\tNOT_APPLICABLE_OR_UNRESOLVED_REQUIRES_EVENT_SCOPE_AUDIT"); continue; }
            if(!low && best.IsEgg) { eventAudit.WriteLine($"{i}\t{gift.CardID}\t{gift.Type}\t{gift.Species}\t{gift.Form}\tEGG_REQUIRES_HATCHED_VARIANT"); rejected.WriteLine($"D-Events\t{key}\tEGG_REQUIRES_SEPARATE_HATCHED_VARIANT"); continue; }
            eventAudit.WriteLine($"{i}\t{gift.CardID}\t{gift.Type}\t{gift.Species}\t{gift.Form}\tCANDIDATE");
            eventCandidates.Add(best);
            Write(best,save,root,"D-Events",key,best.Language==(int)LanguageID.ChineseS?"EVENT_CANDIDATE":"EVENT_ORIGINAL_LANGUAGE_EXCEPTION",log);
        }
        WriteCustomer(save,low,root,normal,shiny,eventCandidates,log,rejected);
        WriteCoverage(save,root,normal,shiny,eventCandidates);
        File.WriteAllText(Path.Combine(root,"STATUS.txt"),"CANDIDATES ONLY. A/B native-origin and legality filtered; lock proof, independent full form coverage, global minimum-level proof, C customer set completeness, gift-region coverage, original save insertion and post-write verification are pending. Never treat this as final delivery.");
    }


    // Customer-specific opening roster. Does not regenerate unrelated living dex entries.
    public static void CustomerRun(GameVersion version,string source,string output)
    {
        Directory.CreateDirectory(output);
        var save=BlankSaveFile.Get(version,"Cindy",LanguageID.ChineseS);
        save.OT="Cindy";save.Gender=1;save.Language=(int)LanguageID.ChineseS;save.DisplayTID=555555;
        using var scope=APILegality.EnterSettingsScope();
        APILegality.UseTrainerData=false;
        APILegality.GameVersionPriority=GameVersionPriorityType.PriorityOrder;
        APILegality.PriorityOrder=[version];
        APILegality.MatchRequestedBuild=true;
        APILegality.RequestedNatureMatchPolicy=RequestedNatureMatchPolicy.NativeOnly;
        APILegality.ConstrainedIVStrategy=CorrelationConstrainedIVStrategy.PreferHighestLegalIVs;
        Legalizer.EnableEasterEggs=false;
        RecentTrainerCache.SetRecentTrainer(save);
        EncounterEvent.RefreshMGDB();
        bool Legal(PKM p)=>p.Species!=0&&!p.IsEgg&&p.GetType()==save.PKMType&&save.Personal.IsPresentInGame(p.Species,p.Form)&&p.ChecksumValid&&new LegalityAnalysis(p).Valid;
        bool FixedSource(IEncounterTemplate enc)=>enc is MysteryGift or IFixedTrainer {IsFixedTrainer:true};
        bool IdentityOK(PKM p)=>Own(p,save)&&p.Language==(int)LanguageID.ChineseS||FixedSource(new LegalityAnalysis(p).EncounterOriginal);
        var seed=new List<PKM>();
        using var cross=new StreamWriter(Path.Combine(output,"cross-format-audit.tsv"));
        cross.WriteLine("Species\tForm\tSource\tDestination\tStage\tDetail");
        void Cross(PKM p,string stage,string detail){cross.WriteLine($"{p.Species}\t{p.Form}\t{p.Version}\t{version}\t{stage}\t{detail.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ')}");cross.Flush();}
        foreach(var manifest in Directory.GetFiles(source,"manifest.tsv",SearchOption.AllDirectories))
        {
            var root=Path.GetDirectoryName(manifest)!;var lines=File.ReadAllLines(manifest);var columns=lines[0].Split('\t');
            foreach(var line in lines.Skip(1))
            {
                var row=line.Split('\t');string Get(string key)=>row[Array.IndexOf(columns,key)];
                var group=Get("Collection");
                if(group is not ("A-Normal" or "B-Shiny" or "C-Customer/01-Opening" or "D-Events"))continue;
                var files=Directory.GetFiles(Path.Combine(root,group),Get("Key")+".*");
                if(files.Length!=1)throw new IOException("Seed file missing or ambiguous");
                var context=Path.GetExtension(files[0]).ToLowerInvariant() switch {".pb7"=>EntityContext.Gen7b,".pk8"=>EntityContext.Gen8,".pb8"=>EntityContext.Gen8b,".pa8"=>EntityContext.Gen8a,".pk9"=>EntityContext.Gen9,".pa9"=>EntityContext.Gen9a,_=>EntityContext.None};
                var p=EntityFormat.GetFromBytes(File.ReadAllBytes(files[0]),context);
                if(p is null||!p.ChecksumValid||p.IsEgg)continue;
                bool relevant=SpeciesCategory.IsLegendary(p.Species)||SpeciesCategory.IsSubLegendary(p.Species)||SpeciesCategory.IsMythical(p.Species);
                if(!new LegalityAnalysis(p).Valid||!IdentityOK(p)){if(relevant)Cross(p,"SOURCE_REJECTED","source legality or trainer mismatch");continue;}
                if(p.GetType()!=save.PKMType)
                {
                    if(save.Context==EntityContext.Gen7b||!save.Personal.IsPresentInGame(p.Species,p.Form)||!(SpeciesCategory.IsLegendary(p.Species)||SpeciesCategory.IsSubLegendary(p.Species)||SpeciesCategory.IsMythical(p.Species)))continue;
                    var origin=p.Version;var trainer=p.OriginalTrainerName;var id=p.ID32;var gender=p.OriginalTrainerGender;var wasShiny=p.IsShiny;
                    var original=p;
                    try
                    {
                        p=EntityConverter.ConvertToType(p,save.PKMType,out var result);
                        if(p is null){Cross(original,"NO_CONVERSION",result.ToString());continue;}
                        if(result is not EntityConverterResult.Success){Cross(original,"CONVERSION_REJECTED",result.ToString());continue;}
                    }
                    catch(Exception ex){Cross(original,"CONVERSION_ERROR",ex.GetType().Name+" "+ex.Message);continue;}
                    if(p.Version!=origin||p.OriginalTrainerName!=trainer||p.ID32!=id||p.OriginalTrainerGender!=gender||p.IsShiny!=wasShiny){Cross(original,"IDENTITY_CHANGED","origin/OT/ID/gender/shiny mismatch");continue;}
                    p.RefreshChecksum();
                    var check=new LegalityAnalysis(p);
                    if(!check.Valid)
                    {
                        Cross(original,"DESTINATION_INVALID",check.Report());continue;
                    }
                    if(!Legal(p)||!IdentityOK(p)){Cross(original,"DESTINATION_REJECTED","context or trainer mismatch");continue;}
                    Cross(original,"DESTINATION_VALID","native HOME-format conversion; actual HOME transfer not verified");
                }
                if(Legal(p)&&IdentityOK(p))seed.Add(p);
            }
        }
        if(seed.Count==0)throw new IOException("No valid seed pool");
        var targets=new List<(ushort Species,string Key,bool Shiny,Nature? Nature,int Item,ushort Move)>();
        void Add(ushort id,bool shiny=false,Nature? nature=null,int item=0,ushort move=0,string? tag=null)
            =>targets.Add((id,$"{id:D4}"+(tag is null?"":"-"+tag),shiny,nature,item,move));
        bool lg=save.Context==EntityContext.Gen7b;
        if(lg)
        {
            Add(1);Add(7);Add(4,false,Nature.Adamant,0,0,"physical");Add(4,false,Nature.Modest,0,0,"special");
            Add(130,true);Add(147);Add(144);Add(145);Add(146);Add(150);Add(151,true);Add(808);Add(809);
        }
        else
        {
            ushort[] starters=[1,4,7,152,155,158,252,255,258,387,390,393,495,498,501,650,653,656,722,725,728,810,813,816,906,909,912];
            ushort[] pseudo=[147,246,371,374,443,633,704,782,885,996];
            foreach(var id in starters.Concat(pseudo).Concat(Enumerable.Range(1,save.MaxSpeciesID).Select(i=>(ushort)i).Where(i=>SpeciesCategory.IsLegendary(i)||SpeciesCategory.IsSubLegendary(i)||SpeciesCategory.IsMythical(i))).Distinct().Where(i=>i<=save.MaxSpeciesID&&save.Personal.IsSpeciesInGame(i)).Order())
                Add(id);
            if(save.Context is EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen9)Add(448);
            if(save.Context is EntityContext.Gen8 or EntityContext.Gen9)Add(865);
            if(save.Context==EntityContext.Gen9){Add(935,item:2344,tag:"item2344");Add(935,item:1861,tag:"item1861");}
        }
        using var log=new StreamWriter(Path.Combine(output,"customer-audit.tsv"));
        log.WriteLine("Key\tSpecies\tShiny\tRequiredNature\tRequiredItem\tRequiredMove\tStatus\tLevel\tIVTotal\tNature\tItem\tOrigin\tOT\tOTGender\tID32\tFixedGift\tAttempts\tReason");
        int complete=0,review=0,missing=0,unsupported=0;
        foreach(var t in targets.DistinctBy(t=>t.Key))
        {
            Nature desired=t.Nature??Nature.Serious;
            if(t.Species>save.MaxSpeciesID||!save.Personal.IsSpeciesInGame(t.Species))
            {
                unsupported++;log.WriteLine($"{t.Key}\t{t.Species}\t{t.Shiny}\t{desired}\t{t.Item}\t{t.Move}\tUNSUPPORTED_SPECIES\t\t\t\t\t\t\t\t\t\t0\tNOT_PRESENT_IN_GAME");continue;
            }
            byte targetForm=save.Context==EntityContext.Gen9a&&t.Species==718?(byte)2:(byte)0;
            var probe=save.BlankPKM;probe.Species=t.Species;probe.Form=targetForm;
            desired=t.Nature??LivingDexRecommendedBuild.GetProfile(probe).Nature;
            PKM? best=null;int attempts=0;
            bool Matches(PKM p)=>Legal(p)&&IdentityOK(p)&&p.Species==t.Species&&p.IsShiny==t.Shiny&&p.Form==targetForm&&p is not PK9 {Species:1007 or 1008,FormArgument:not 0};
            bool MoveOK(PKM p)=>t.Move==0||p.Move1==t.Move||p.Move2==t.Move||p.Move3==t.Move||p.Move4==t.Move;
            bool Required(PKM p)=>(t.Item==0||p.HeldItem==t.Item)&&MoveOK(p);
            bool Full(PKM p)=>Required(p)&&p.Nature==desired&&IVTotal(p)==186;
            (bool,bool,int,int,bool) Rank(PKM p)=>(Required(p),p.Nature==desired,IVTotal(p),-p.CurrentLevel,p.Version==save.Version);
            void Offer(PKM p)
            {
                if(!Matches(p))return;
                var q=p.Clone();
                if(t.Item!=0)q.HeldItem=t.Item;
                else if(new LegalityAnalysis(q).EncounterOriginal is not MysteryGift)
                {
                    int item=q.Species switch {888=>1103,889=>1104,483=>135,484=>136,487=>112,380 or 381=>225,_=>0};
                    if(item!=0&&q.HeldItem==0){var withItem=q.Clone();withItem.HeldItem=item;withItem.RefreshChecksum();if(Matches(withItem))q=withItem;}
                }
                if(t.Move!=0)q.SetMoves(new ushort[]{t.Move,0,0,0});
                q.HealPP();q.ResetPartyStats();q.RefreshChecksum();
                if(!Matches(q)||!Required(q))return;
                var enc=new LegalityAnalysis(q).EncounterOriginal;
                // Do not rewrite fixed distribution nature/IVs.
                if(!FixedSource(enc))
                {
                    var tuned=q.Clone();tuned.Nature=desired;tuned.IV_HP=tuned.IV_ATK=tuned.IV_DEF=tuned.IV_SPA=tuned.IV_SPD=tuned.IV_SPE=31;
                    tuned.ResetPartyStats();tuned.RefreshChecksum();
                    if(Matches(tuned)&&Required(tuned)&&Equals(enc,new LegalityAnalysis(tuned).EncounterOriginal))q=tuned;
                    else
                    {
                        // Test nature and real IVs independently; a combined failure does not prove both are constrained.
                        foreach(bool natureOnly in new[]{true,false})
                        {
                            var single=q.Clone();
                            if(natureOnly)single.Nature=desired;
                            else single.IV_HP=single.IV_ATK=single.IV_DEF=single.IV_SPA=single.IV_SPD=single.IV_SPE=31;
                            single.ResetPartyStats();single.RefreshChecksum();
                            if(Matches(single)&&Required(single)&&Equals(enc,new LegalityAnalysis(single).EncounterOriginal)&&Rank(single).CompareTo(Rank(q))>0)q=single;
                        }
                    }
                    if(q is IDynamaxLevel||q is IGigantamax)
                    {
                        var trial=q.Clone();if(trial is IDynamaxLevel d)d.DynamaxLevel=10;if(trial is IGigantamax g)g.CanGigantamax=true;
                        trial.RefreshChecksum();if(Matches(trial)&&Required(trial))q=trial;
                        else if(q is IDynamaxLevel){trial=q.Clone();((IDynamaxLevel)trial).DynamaxLevel=10;trial.RefreshChecksum();if(Matches(trial)&&Required(trial))q=trial;}
                    }
                }
                for(int lvl=Math.Max(1,(int)q.MetLevel);lvl<q.CurrentLevel;lvl++)
                {
                    var trial=q.Clone();trial.CurrentLevel=(byte)lvl;trial.ResetPartyStats();trial.RefreshChecksum();
                    if(Matches(trial)&&Required(trial)&&Equals(enc,new LegalityAnalysis(trial).EncounterOriginal)){q=trial;break;}
                    if(t.Move!=0||FixedSource(enc))continue;
                    trial.SetMoveset();trial.HealPP();trial.ResetPartyStats();trial.RefreshChecksum();
                    if(Matches(trial)&&Required(trial)&&Equals(enc,new LegalityAnalysis(trial).EncounterOriginal)){q=trial;break;}
                }
                if(best is null||Rank(q).CompareTo(Rank(best))>0)best=q;
            }
            foreach(var p in seed.Where(p=>p.Species==t.Species&&p.IsShiny==t.Shiny&&p.Form==targetForm).OrderBy(p=>p.CurrentLevel))Offer(p);
            if(best is null||!Full(best))
            {
                // Reroll native encounter correlations rather than editing nature/IVs on a fixed PID.
                var nativeProbe=save.BlankPKM;nativeProbe.Species=t.Species;nativeProbe.Form=targetForm;
                foreach(var origin in seed.Where(p=>p.Species==t.Species&&p.Context==save.Context).Select(p=>p.Version).Prepend(version).Concat(t.Species switch {1007=>new[]{GameVersion.SL},1008=>new[]{GameVersion.VL},_=>Array.Empty<GameVersion>()}).Distinct())
                {
                    if(best is not null&&Full(best))break;
                    var trainer=new SimpleTrainerInfo(origin){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
                    var encounters=EncounterMovesetGenerator.GenerateEncounters(nativeProbe,trainer,Array.Empty<ushort>(),origin)
                        .Where(e=>e.Context==save.Context&&e.Species==t.Species&&e.Form==targetForm&&!e.IsEgg&&e is not MysteryGift&&(t.Shiny?e.Shiny!=Shiny.Never:!e.Shiny.IsShiny()))
                        .Distinct().OrderByDescending(e=>e is IFlawlessIVCount x?x.FlawlessIVCount:0).Take(48).ToArray();
                    foreach(var enc in encounters)
                    {
                        if(enc is not IEncounterConvertible conv)continue;
                        if(enc is EncounterStatic9 {StarterBoxLegend:true})continue;
                        var crit=EncounterCriteria.Unrestricted with {Shiny=t.Shiny?Shiny.Always:Shiny.Never,Nature=desired};
                        var strict=crit with {IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
                        foreach(var criteria in new[]{strict,crit})
                        for(int trial=0;trial<8;trial++)
                        {
                            attempts++;
                            try{var p=conv.ConvertToPKM(trainer,criteria);p.RefreshChecksum();Offer(p);}catch(Exception ex){Console.WriteLine($"{t.Key} encounter {ex.GetType().Name}");}
                            if(best is not null&&Full(best))break;
                        }
                        if(best is not null&&Full(best))break;
                    }
                }
            }
            if(best is null||!Full(best))
            {
                var name=SpeciesName.GetSpeciesName(t.Species,(int)LanguageID.English);
                // Bounded requests: a failed search is not evidence of impossibility.
                foreach(var level in new[]{1,5,10,20,50,100}.Concat(best is null?Array.Empty<int>():new[]{(int)best.CurrentLevel}).Distinct().Order())
                {
                    if(best is not null&&Full(best))break;
                    foreach(bool strict in new[]{true,false})
                    {
                        attempts++;
                        try
                        {
                            string text=$"{name}\nLevel: {level}\n{desired} Nature"+(t.Shiny?"\nShiny: Yes":"")+(strict?"\nIVs: 31 HP / 31 Atk / 31 Def / 31 SpA / 31 SpD / 31 Spe":"")+(t.Move==10?"\n- Scratch":t.Move==52?"\n- Ember":"");
                            var result=save.GetLegalFromSet(new RegenTemplate(new ShowdownSet(text),save.Generation));
                            if(result.Status==LegalizationResult.Regenerated){var candidate=result.Created;candidate.RefreshChecksum();Offer(candidate);}
                        }
                        catch(Exception ex){Console.WriteLine($"{t.Key} level={level}: {ex.GetType().Name}");}
                        if(best is not null&&Full(best))break;
                    }
                }
            }
            if(best is null)
            {
                missing++;log.WriteLine($"{t.Key}\t{t.Species}\t{t.Shiny}\t{desired}\t{t.Item}\t{t.Move}\tUNRESOLVED\t\t\t\t\t\t\t\t\t\t{attempts}\tBOUNDED_SEARCH_NO_VALID_MATCH");log.Flush();continue;
            }
            var pbest=best;bool gift=FixedSource(new LegalityAnalysis(pbest).EncounterOriginal);
            bool full=Full(pbest);if(full)complete++;else review++;
            string status=full?"QUALITY_MATCH":"LEGAL_QUALITY_EXCEPTION";
            var dir=Path.Combine(output,"01-Opening");Directory.CreateDirectory(dir);
            var bytes=new byte[pbest.SIZE_PARTY];pbest.WriteDecryptedDataParty(bytes);
            var read=EntityFormat.GetFromBytes(bytes.ToArray(),save.Context);
            if(read is null||!Matches(read)||!Required(read)||!CindySwitchFingerprint.Same(pbest,read))throw new IOException("Customer candidate readback "+t.Key);
            File.WriteAllBytes(Path.Combine(dir,t.Key+"."+pbest.GetType().Name.ToLowerInvariant()),bytes);
            log.WriteLine($"{t.Key}\t{t.Species}\t{t.Shiny}\t{desired}\t{t.Item}\t{t.Move}\t{status}\t{pbest.CurrentLevel}\t{IVTotal(pbest)}\t{pbest.Nature}\t{pbest.HeldItem}\t{pbest.Version}\t{pbest.OriginalTrainerName}\t{pbest.OriginalTrainerGender}\t{pbest.ID32}\t{gift}\t{attempts}\t{(full?"":"NATURE_OR_IV_CONSTRAINT_REVIEW")}");
            log.Flush();
        }
        string summary=$"Game={version} Targets={targets.DistinctBy(t=>t.Key).Count()} QualityMatch={complete} Review={review} Unresolved={missing} Unsupported={unsupported}";
        File.WriteAllText(Path.Combine(output,"STATUS.txt"),summary+"\nIndividual candidates only; fixed gift OT preserved, bounded level search and no global impossibility proof. Real save packaging and bag separate.");
        Console.WriteLine(summary);
    }

    private static void WriteCustomer(SaveFile save,bool low,string root,Dictionary<(ushort,byte,uint),PKM> normal,Dictionary<(ushort,byte,uint),PKM> shiny,List<PKM> gifts,StreamWriter log,StreamWriter rejected)
    {
        const string roster="C-Customer/01-Opening";
        bool lg=save.Context==EntityContext.Gen7b;
        bool pla=save.Context==EntityContext.Gen8a;
        ushort[] starters=[1,4,7,152,155,158,252,255,258,387,390,393,495,498,501,650,653,656,722,725,728,810,813,816,906,909,912];
        ushort[] pseudo=[147,246,371,374,443,633,704,782,885,996];
        var wanted=lg ? new ushort[]{1,7,130,147,144,145,146,150,151,808,809} :
            starters.Concat(pseudo).Concat(Enumerable.Range(1,save.MaxSpeciesID).Select(i=>(ushort)i).Where(i=>SpeciesCategory.IsLegendary(i)||SpeciesCategory.IsSubLegendary(i)||SpeciesCategory.IsMythical(i)))
            .Concat(save.Context==EntityContext.Gen8 ? new ushort[]{448,865} : save.Context==EntityContext.Gen8b ? new ushort[]{448} : save.Context==EntityContext.Gen9 ? new ushort[]{448,865,935} : Array.Empty<ushort>())
            .Distinct().Where(i=>i<=save.MaxSpeciesID && save.Personal.IsSpeciesInGame(i)).ToArray();
        if(save.Context==EntityContext.Gen9 && !save.Personal.IsSpeciesInGame(865)) rejected.WriteLine($"{roster}\t0865\tREQUESTED_SPECIES_NOT_PRESENT_IN_GAME");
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
            if(save.Context==EntityContext.Gen9 && species==935)
            {
                foreach(var item in new[]{2344,1861})
                {
                    var p=pool[0].Clone();p.HeldItem=item;p.RefreshChecksum();
                    if(Valid(p,save)) Write(p,save,root,roster,$"0935-item{item}","CUSTOMER_EVOLUTION_ITEM",log);
                    else rejected.WriteLine($"{roster}\t0935-item{item}\tEVOLUTION_ITEM_INVALID");
                }
            }
            else
            {
                var p=pool[0];
                if(new LegalityAnalysis(p).EncounterMatch is not MysteryGift) p=CustomerItem(p,save);
                Write(p,save,root,roster,$"{species:D4}-{p.Form:D2}", "CUSTOMER_CANDIDATE",log);
            }
        }
        if(lg)
        {
            foreach(var (nature,move,maxMove,tag) in new[]{(Nature.Adamant,"Scratch","Flare Blitz","physical"),(Nature.Modest,"Ember","Flamethrower","special")})
            {
                var level=low && normal.TryGetValue(((ushort)4,(byte)0,0u),out var baseline)?baseline.CurrentLevel:(byte)100;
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
        foreach(var (key,p) in shiny.OrderBy(x=>x.Key.Item1).ThenBy(x=>x.Key.Item2).ThenBy(x=>x.Key.Item3))
            Write(p,save,root,"C-Customer/02-ShinyDex",Key(key.Item1,key.Item2,key.Item3),"CUSTOMER_SHINY_CANDIDATE",log);
        foreach(var key in normal.Keys.Except(shiny.Keys))
            rejected.WriteLine($"C-Customer/02-ShinyDex\t{Key(key.Item1,key.Item2,key.Item3)}\tSHINY_OR_LOCK_PROOF_PENDING");
    }
    private static void WriteCoverage(SaveFile save,string root,Dictionary<(ushort,byte,uint),PKM> normal,Dictionary<(ushort,byte,uint),PKM> shiny,List<PKM> gifts)
    {
        using var coverage=new StreamWriter(Path.Combine(root,"personal-form-coverage.tsv"));
        coverage.WriteLine("Species\tForm\tArgument\tNormal\tShiny\tFixedGift\tStatus");
        for(ushort species=1;species<=save.MaxSpeciesID;species++)
        {
            if(!save.Personal.IsSpeciesInGame(species)) continue;
            for(byte form=0;form<save.Personal[species].FormCount;form++)
            {
                if(!save.Personal.IsPresentInGame(species,form)) continue;
                if(FormInfo.IsLordForm(species,form,save.Context) || FormInfo.IsBattleOnlyForm(species,form,save.Generation) || FormInfo.IsFusedForm(species,form,save.Generation)) continue;
                uint count=species==(ushort)Species.Alcremie?7u:1u;
                for(uint arg=0;arg<count;arg++)
                {
                    var k=(species,form,arg);
                    bool n=normal.ContainsKey(k),s=shiny.ContainsKey(k),g=gifts.Any(p=>p.Species==species && p.Form==form && Argument(p)==arg);
                    coverage.WriteLine($"{species}\t{form}\t{arg}\t{n}\t{s}\t{g}\t{(n&&s?"CANDIDATES_PRESENT":"REVIEW_NATIVE_ENCOUNTER_SCOPE_OR_GAP")}");
                }
            }
        }
    }

    private static PKM Tune(PKM p,SaveFile save)
    {
        if(new LegalityAnalysis(p).EncounterMatch is MysteryGift) return p;
        if(p is IDynamaxLevel)
        {
            var trial=p.Clone(); ((IDynamaxLevel)trial).DynamaxLevel=10; trial.RefreshChecksum();
            if(Valid(trial,save)) p=trial;
        }
        if(p is IGigantamax)
        {
            var trial=p.Clone(); ((IGigantamax)trial).CanGigantamax=true; trial.RefreshChecksum();
            if(Valid(trial,save)) p=trial;
        }
        if(p is ITeraType && TeraTypeUtil.CanChangeTeraType(p.Species))
        {
            var trial=p.Clone();
            ((ITeraType)trial).SetTeraType(TeraTypeUtil.GetTeraTypeImport(p.PersonalInfo.Type1,p.PersonalInfo.Type2));
            trial.RefreshChecksum();
            if(Valid(trial,save)) p=trial;
        }
        return p;
    }
    private static PKM CustomerItem(PKM p,SaveFile save)
    {
        int item=p.Species switch { 888=>1103,889=>1104,483=>135,484=>136,487=>112,380 or 381=>225, _=>0 };
        if(item==0 || p.HeldItem!=0) return p;
        var trial=p.Clone();trial.HeldItem=item;trial.RefreshChecksum();
        return Valid(trial,save)?trial:p;
    }

    private static PKM TryTrue6V(PKM p,SaveFile save)
    {
        if(IVTotal(p)==186 || new LegalityAnalysis(p).EncounterMatch is MysteryGift) return p;
        var trial=p.Clone();
        trial.IV_HP=trial.IV_ATK=trial.IV_DEF=trial.IV_SPA=trial.IV_SPD=trial.IV_SPE=31;
        trial.ResetPartyStats();trial.RefreshChecksum();
        return Valid(trial,save)?trial:p;
    }
}
