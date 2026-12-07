using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

if(args.Length == 1 && args[0] == "max-size-constraint-test"){Console.WriteLine($"Joint constraint self-tests: {MaxSizeConstraint.SelfTest()}");return 0;}
if(args.Length == 4 && args[0] == "native-size-replay") return NativeSizeReplay.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "la-static-size-refine") return LAStaticSizeRefine.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "za-size-constraint-audit") return ZASizeConstraintAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "native-size-seed-audit") return NativeSizeSeedAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "training-refine") return TrainingSizeAudit.Run(args[1],args[2],true);
if(args.Length == 3 && args[0] == "training-size-audit") return TrainingSizeAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "final-quality-refine") return FinalQualityRefine.Run(args[1],args[2]);
if(args.Length == 4 && args[0] == "delivery-level-refine") return DeliveryLevelRefine.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "skill-record-refine") return SkillRecordRefine.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "home-dual-mode") return FinalExtrasAudit.Home(args[1],args[2]);
if(args.Length == 3 && args[0] == "friendship-ribbon-refine") return FriendshipRibbonRefine.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "achievement-refine") return AchievementRefine.Run(args[1],args[2]);
if(args.Length == 4 && args[0] == "native-training-refine") return NativeTrainingRefine.Run(args[1],args[2],args[3]);
if(args.Length == 5 && args[0] == "refine66") return Refine66.Run(args[1],args[2],args[3],args[4]);
if(args.Length == 5 && args[0] == "normal66") return Normal66.Run(args[1],args[2],args[3],args[4]);
if(args.Length == 4 && args[0] == "album65") return Album65.Run(args[1],args[2],args[3]);
if(args.Length == 5 && args[0] == "native-event64") return NativeEvent64.Run(args[1],args[2],args[3],args[4]);
if(args.Length == 4 && args[0] == "coverage-refine") return CoverageRefine.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "sv-six-refine") return SVSixRefine.Run(args[1],args[2]);
if(args.Length == 4 && args[0] == "bdsp-initializer-audit") return BDSPInitializerAudit.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "raid-six-audit") return RaidSixAudit.Run(args[1],args[2]);
if(args.Length == 4 && args[0] == "seed32-refine-audit") return Seed32RefineAudit.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "native-iv-constraint-audit") return NativeIVConstraintAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "native-training-audit") return NativeTrainingAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "final-extras-audit") return FinalExtrasAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "delivery-audit") return DeliveryAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "final-quality-audit") return FinalQualityAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "dex-flag-refine") return DexFlagRefine.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "za-fixed-iv-audit") return ZAFixedIVSourceAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "za-form8-audit") return ZAVivillonAudit.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "za-nonalpha-refine") return ZANonAlphaRefine.Run(args[1],args[2]);
if(args.Length == 4 && args[0] == "za-unique-items") return ZAUniqueItems.Run(args[1],args[2],args[3]);
if(args.Length == 4 && args[0] == "held-item-refine") return HeldItemRefine.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "la-static-refine") return LAStaticRefine.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "za-special") return TargetRefine.Run(args[1],args[2],false,true,true);
if(args.Length == 4 && args[0] == "za-gaps") return TargetRefine.Run(args[1],args[2],bool.Parse(args[3]),true);
if(args.Length == 3 && args[0] == "za-seed-refine") return ZASeedRefine.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "la-six-refine") return LASeedRefine.Run(args[1],args[2],false,true);
if(args.Length == 4 && args[0] == "target-refine") return TargetRefine.Run(args[1],args[2],bool.Parse(args[3]));
if(args.Length == 4 && args[0] == "la-scope") return LAScope.Run(args[1],args[2],bool.Parse(args[3]));
if(args.Length == 3 && args[0] == "dex-real") return RealDexAudit.Run(args[1],args[2]);
if(args.Length == 4 && args[0] == "la-seed-refine") return LASeedRefine.Run(args[1],args[2],bool.Parse(args[3]));
if(args.Length == 4 && args[0] == "la-refine") return LARefine.Run(args[1],args[2],bool.Parse(args[3]));
if(args.Length == 6 && args[0] == "real-alpha") return QualityAudit.Run(args[1],args[2],args[3],args[4],bool.Parse(args[5]));
if(args.Length == 4 && args[0] == "real-events") return RealEvents.Run(args[1],args[2],args[3]);
if(args.Length == 2 && args[0] == "inspect-real") return RealCarrier.Inspect(args[1]);
if(args.Length == 5 && args[0] == "real-pack") return QualityAudit.Run(args[1],args[2],args[3],args[4]);
if(args.Length == 5 && args[0] == "cross-source") return CrossSourceAudit.Run(args[1],args[2],args[3],args[4]);
if(args.Length == 4 && args[0] == "quality") return QualityAudit.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "family-events") return FamilyEventAudit.Run(args[1],args[2]);
if(args.Length == 5 && args[0] == "evolution") return EvolutionGapAudit.Run(args[1],args[2],args[3],args[4]);
if(args.Length == 4 && args[0] == "gaps") return GapAudit.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "events") return EventAudit.Run(args[1],args[2]);
if(args.Length == 3) return CandidateAudit.Run(args[0],args[1],args[2]);
if(args.Length != 1) return 2;
var root = args[0];
Directory.CreateDirectory(root);
EncounterEvent.RefreshMGDB();
var cards = EncounterEvent.GetAllEvents().ToArray();
GameVersion[] games = [GameVersion.GE,GameVersion.GP,GameVersion.BD,GameVersion.SP,GameVersion.SW,GameVersion.SH,GameVersion.SL,GameVersion.VL,GameVersion.PLA,GameVersion.ZA];
var summary = new List<object>();
foreach(var version in games)
{
    // Blank save used solely for personal table and native format introspection.
    var save = BlankSaveFile.Get(version,"CBOX",LanguageID.English);
    var dir=Path.Combine(root,version.ToString());
    Directory.CreateDirectory(dir);
    var targets=new HashSet<(ushort,byte)>();
    using(var t=new StreamWriter(Path.Combine(dir,"forms.tsv")))
    {
        t.WriteLine("Species\tForm\tShinyStatus\tGenderVariantReview");
        for(ushort species=1;species<=save.MaxSpeciesID;species++)
        {
            if(!save.Personal.IsSpeciesInGame(species)) continue;
            for(byte form=0;form<save.Personal[species].FormCount;form++)
            {
                if(!save.Personal.IsPresentInGame(species,form)) continue;
                if(FormInfo.IsLordForm(species,form,save.Context) || FormInfo.IsBattleOnlyForm(species,form,save.Generation) || FormInfo.IsFusedForm(species,form,save.Generation)) continue;
                if(targets.Add((species,form))) t.WriteLine($"{species}\t{form}\tUNRESOLVED\tREVIEW");
            }
        }
    }
    if(targets.Count==0) throw new InvalidOperationException($"Empty target table: {version}");
    var eventCount=0; var homeCount=0; var nativeCount=0; var scopeReview=0;
    using(var t=new StreamWriter(Path.Combine(dir,"event-cards.tsv")))
    {
        t.WriteLine("Index\tCardType\tCardID\tSpecies\tForm\tOriginVersion\tScope\tStatus");
        for(int i=0;i<cards.Length;i++)
        {
            var g=cards[i];
            if(!g.IsEntity || g.Species==0) continue;
            string? scope=null;
            if(version is GameVersion.SW or GameVersion.SH && g is WC8 w8)
            {
                if(w8.IsHOMEGift)
                {
                    if(targets.Contains((g.Species,g.Form))) scope="HOME_COMPATIBILITY_REVIEW";
                }
                else if(w8.CanBeReceivedByVersion(version)) scope="NATIVE";
            }
            else if(version is GameVersion.SL or GameVersion.VL && g is WC9 w9 && !w9.IsHOMEGift)
            {
                if(w9.RestrictVersion is 0 or 3 || (w9.RestrictVersion==1 && version==GameVersion.SL) || (w9.RestrictVersion==2 && version==GameVersion.VL)) scope="NATIVE";
            }
            else if(version==GameVersion.ZA && g is WA9 a9 && !a9.IsHOMEGift) scope="NATIVE";
            if(scope is null) continue;
            if(scope=="NATIVE") nativeCount++;
            else homeCount++;
            if(!targets.Contains((g.Species,g.Form))) scopeReview++;
            eventCount++;
            t.WriteLine($"{i}\t{g.GetType().Name}\t{g.CardID}\t{g.Species}\t{g.Form}\t{g.Version}\t{scope}\t{(targets.Contains((g.Species,g.Form))?"CARD_CANDIDATE_NOT_VERIFIED":"FORM_SCOPE_REVIEW")}");
        }
    }
    if(version is GameVersion.GE or GameVersion.GP or GameVersion.BD or GameVersion.SP or GameVersion.PLA && eventCount!=0) throw new InvalidOperationException("Unexpected gift scope");
    if(version is GameVersion.SL or GameVersion.VL or GameVersion.ZA && homeCount!=0) throw new InvalidOperationException("HOME scope violation");
    summary.Add(new {game=version.ToString(),species=targets.Select(x=>x.Item1).Distinct().Count(),personal_form_candidates=targets.Count,native_card_candidates=nativeCount,home_card_review=homeCount,event_form_review=scopeReview,verified_individuals=0,shiny_lock_proof="pending",gender_form_audit="pending",coverage_status="provisional"});
}
File.WriteAllText(Path.Combine(root,"summary.json"),JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(File.ReadAllText(Path.Combine(root,"summary.json")));
return 0;
