using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

if(args.Length == 3 && args[0] == "v74-variants") return V74Variants.Run(args[1],args[2]);
if(args.Length == 4 && args[0] == "za-mega80") return ZAMega80.Run(args[1],args[2],args[3]);
if(args.Length == 4 && args[0] == "home-merge80") return HomeMerge80.Run(args[1],args[2],args[3]);
if(args.Length == 3 && args[0] == "home-base-form80") return HomeBaseForm80.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v80-joint") return V80Joint.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v80-personal") return V80Knowledge.Audit(args[1],args[2]);
if(args.Length == 3 && args[0] == "v79-joint") return V79Joint.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v78-size") return V78Size.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v77-size") return V77Size.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v76-quality") return V76Quality.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v75-quality") return V75Quality.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v74-rng") return V74Rng.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v73-builds") return V73Builds.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v72-builds") return V72Builds.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v71-builds") return V71Builds.Run(args[1],args[2]);
if(args.Length == 3 && args[0] == "v69-items") return V69Items.Run(args[1],args[2]);
if(args.Length == 5 && args[0] == "v68") return V68Refine.Run(args[1],args[2],args[3],args[4]);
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

internal static class V68Refine
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Alpha(PKM p)=>p is IAlphaReadOnly {IsAlpha:true};
 static bool Same(PKM p,PKM o)=>p.Species==o.Species&&p.Form==o.Form&&p.Gender==o.Gender&&Alpha(p)==Alpha(o)&&p.IsShiny==o.IsShiny&&p.CurrentLevel==o.CurrentLevel&&p.MetLevel==o.MetLevel&&p.ID32==o.ID32&&p.OriginalTrainerName==o.OriginalTrainerName&&p.OriginalTrainerGender==o.OriginalTrainerGender&&p.Language==o.Language&&p.MetDate==o.MetDate;
 static IEnumerable<int> Items(PKM p,SaveFile s){
  if(p.Species==25)yield return 236;
  if(p.Species is 104 or 105)yield return 258;
  if(p.Species is 83 or 865)yield return 259;
  if(p.Species is 380 or 381)yield return 225;
  if(p.Species==132)yield return 287;
  if(p.Species is 113 or 133 or 137 or 233 or 356 or 112 or 444 or 625)yield return 538;
  if(s.Version==GameVersion.ZA)foreach(int id in CoverageRefine.Items(p,s))if(ItemStorage9ZA.IsUniqueHeldItem((ushort)id))yield return id;
  var pi=p.PersonalInfo;
  if((pi.DEF>=90||pi.SPD>=90)&&p.EV_HP>=200||pi.HP>=100&&Math.Max(pi.ATK,pi.SPA)<100)yield return 234;
  if(pi.HP<70&&Math.Max(pi.DEF,pi.SPD)<75&&pi.SPE>=70)yield return 275;
  if(p.EV_ATK>=200||p.EV_SPA>=200)yield return 268;
  if(pi.HP>=80&&pi.SPE<60)yield return 234;
  if(pi.ATK>=pi.SPA){yield return 270;yield return 220;}else{yield return 270;yield return 297;}
  yield return 234;yield return 275;yield return 217;
 }
 public static int Run(string path,string mode,string pool,string output){
  var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);var copy=save.Clone();Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var inv=copy.Inventory;var used=File.ReadLines(pool).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Split('\t')).Select(x=>(Convert.ToUInt32(x[0],16),Convert.ToUInt32(x[1],16))).ToHashSet();
  var held=prior.Concat(Enumerable.Range(0,save.PartyCount).Select(i=>save.GetPartySlotAtIndex(i))).Where(x=>x.Species!=0&&x.HeldItem!=0).Select(x=>x.HeldItem).ToHashSet();
  var changes=new Dictionary<int,PKM>();var seeds=new Dictionary<int,ulong>();int eligible=0,items=0,filled=0,uniqueTransferred=0,gifts=0,giftFixed=0,giftHome=0,giftFail=0,giftSix=0;long trials=0;
  int cap=int.Parse(Environment.GetEnvironmentVariable("CBOX_GIFT_CAP")??"50000");
  using var il=new StreamWriter(Path.Combine(output,"items68.tsv"));il.WriteLine("Slot\tSpecies\tForm\tBefore\tAfter\tStatus");
  using var gl=new StreamWriter(Path.Combine(output,"gift68.tsv"));gl.WriteLine("Slot\tSpecies\tForm\tCardID\tTemplateIVs\tFlawless\tCorrelation\tBeforeIV\tAfterIV\tSeed\tStatus");
  for(int i=0;i<prior.Length;i++){
   var old=prior[i];if(old.Species==0)continue;var a=new LegalityAnalysis(old);if(!old.ChecksumValid||!a.Valid)throw new IOException("Baseline");
   if(old.IsEgg||save.IsBoxSlotOverwriteProtected(i))continue;var e=a.EncounterOriginal;var p=old.Clone();
   if(mode!="items"&&p is PA9 pa&&p.IVTotal!=186&&e is WA9 w){
    gifts++;var param=w.GetParams(PersonalTable.ZA[w.Species,w.Form]);string state="BOUNDED_NO_HIT";ulong hit=0;
    if(w.IsHOMEGift){giftHome++;state="HOME_SOURCE_PRESERVED";}
    else if(w.FlawlessIVCount==0&&w.IVs.Any(x=>x>=0&&x<31)){giftFixed++;state="FIXED_IV_TEMPLATE";}
    else{
     var c=EncounterCriteria.Unrestricted with{Shiny=old.IsShiny?Shiny.Always:Shiny.Never,Gender=(Gender)old.Gender,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
     var rng=new Xoroshiro128Plus(Util.Rand.Rand64());var count=6-param.FlawlessIVs;
     for(int j=0;j<cap;j++){ulong seed=rng.Next();
      if(j%16!=15&&count>0&&!LAReverse6V.TrySample(j%16,seed,out seed,count))continue;
      trials++;var q=(PA9)pa.Clone();if(!LumioseRNG.GenerateData(q,param,c,seed)||q.IVTotal!=186)continue;
      q.StatAlignment=pa.StatAlignment;q.HyperTrainFlags=0;
      if(q.Species!=w.Species){q.Ability=pa.Ability;q.AbilityNumber=pa.AbilityNumber;}
      q.ResetPartyStats();
      if(!Same(q,old)||q.IsShiny&&(q.ShinyXor==0)!=(old.ShinyXor==0)||old is IScaledSize3 {Scale:255}&&q.Scale!=255||used.Contains((q.EncryptionConstant,q.PID))||!Valid(q,e)||!LumioseRNG.Verify(q,param,seed))continue;
      p=q;used.Add((p.EncryptionConstant,p.PID));hit=seed;seeds[i]=seed;state="NATIVE_SEED_VERIFIED";giftSix++;break;
     }
     if(hit==0)giftFail++;
    }
    gl.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{w.CardID}\t{string.Join(",",w.IVs)}\t{w.FlawlessIVCount}\t{param.Correlation}\t{old.IVTotal}\t{p.IVTotal}\t{hit:X16}\t{state}");
   }
   if(mode!="gifts"&&save.Context is not (EntityContext.Gen7b or EntityContext.Gen8a)){
    eligible++;string status="PRESERVE_EXISTING";
    if(p.HeldItem is 0 or 1 or 270){
     status="NO_ACCEPTED_CANDIDATE";
     foreach(int item in Items(p,save).Distinct()){
      if(item==0)continue;
      var pouch=inv.Pouches.FirstOrDefault(x=>x.CanContain((ushort)item)&&inv.IsLegal(x.Type,(ushort)item,1));
      if(pouch is null)continue;
      bool unique=save.Version==GameVersion.ZA&&ItemStorage9ZA.IsUniqueHeldItem((ushort)item);
      var entry=unique?pouch.Items.FirstOrDefault(x=>x.Index==item&&x.Count>0):null;
      if(unique&&(held.Contains(item)||entry is null))continue;
      var q=p.Clone();q.HeldItem=item;
      if(!Valid(q,e)||!Same(q,old))continue;
      if(unique){if(entry!.Count==1)entry.Clear();else entry.Count--;held.Add(item);uniqueTransferred++;}
      if(q.HeldItem!=p.HeldItem){items++;if(p.HeldItem==0)filled++;p=q;status=unique?"UNIQUE_FROM_BAG":"ROLE_CANDIDATE";}else status="KEEP_ROLE_CANDIDATE";
      break;
     }
    }
    il.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{old.HeldItem}\t{p.HeldItem}\t{status}");
   }
   if(Stored(p).SequenceEqual(Stored(old)))continue;
   if(!Same(p,old)||!Valid(p,e))throw new IOException("Candidate");
   copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;
  }
  if(uniqueTransferred>0)inv.CopyTo(copy);
  var expectedBag=uniqueTransferred>0?copy.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray():bag;
  var data=changes.Count==0?source:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(expectedBag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  int occupied=0,six=0,carrying=0;for(int i=0;i<prior.Length;i++){
   var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Slot");
   if(p.Species==0)continue;occupied++;var e=new LegalityAnalysis(prior[i]).EncounterOriginal;if(!Valid(p,e)||!Same(p,prior[i]))throw new IOException("Final legality");
   if(seeds.TryGetValue(i,out ulong seed)&&e is WA9 w&&!LumioseRNG.Verify(p,w.GetParams(PersonalTable.ZA[w.Species,w.Form]),seed))throw new IOException("Gift replay");
   if(p.IVTotal==186)six++;if(p.HeldItem!=0)carrying++;
  }
  if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var json=JsonSerializer.Serialize(new{occupied,six,eligible,carrying,items,filled,uniqueTransferred,gifts,giftFixed,giftHome,giftFail,giftSix,trials,changed=changes.Count,limitation="Item roles use species/base stats/EV heuristics, not competitive team optimization. Unique items transferred from existing bag only. Native WA9 bounded seed search, no HOME/game proof."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}

internal static class V69Items
{
 // PokeAPI data/v2/csv/moves.csv: damage_class_id (1 status,2 physical,3 special) and base power.
 // Z-A type is read from PKHeX MoveInfo for the active context; unknown moves are flagged, not guessed.
 static readonly Dictionary<int,(int Cat,int Power)> MoveData="1:2:40,2:2:50,3:2:15,4:2:18,5:2:80,6:2:40,7:2:75,8:2:75,9:2:75,10:2:40,11:2:55,12:2:0,13:3:80,14:1:0,15:2:50,16:3:40,17:2:60,18:1:0,19:2:90,20:2:15,21:2:80,22:2:45,23:2:65,24:2:30,25:2:120,26:2:100,27:2:60,28:1:0,29:2:70,30:2:65,31:2:15,32:2:0,33:2:40,34:2:85,35:2:15,36:2:90,37:2:120,38:2:120,39:1:0,40:2:15,41:2:25,42:2:25,43:1:0,44:2:60,45:1:0,46:1:0,47:1:0,48:1:0,49:3:0,50:1:0,51:3:40,52:3:40,53:3:90,54:1:0,55:3:40,56:3:110,57:3:90,58:3:90,59:3:110,60:3:65,61:3:65,62:3:65,63:3:150,64:2:35,65:2:80,66:2:80,67:2:0,68:2:0,69:2:0,70:2:80,71:3:20,72:3:40,73:1:0,74:1:0,75:2:55,76:3:120,77:1:0,78:1:0,79:1:0,80:3:120,81:1:0,82:3:0,83:3:35,84:3:40,85:3:90,86:1:0,87:3:110,88:2:50,89:2:100,90:2:0,91:2:80,92:1:0,93:3:50,94:3:90,95:1:0,96:1:0,97:1:0,98:2:40,99:2:20,100:1:0,101:3:0,102:1:0,103:1:0,104:1:0,105:1:0,106:1:0,107:1:0,108:1:0,109:1:0,110:1:0,111:1:0,112:1:0,113:1:0,114:1:0,115:1:0,116:1:0,117:2:0,118:1:0,119:1:0,120:2:200,121:2:100,122:2:30,123:3:30,124:3:65,125:2:65,126:3:110,127:2:80,128:2:35,129:3:60,130:2:130,131:2:20,132:2:10,133:1:0,134:1:0,135:1:0,136:2:130,137:1:0,138:3:100,139:1:0,140:2:15,141:2:80,142:1:0,143:2:140,144:1:0,145:3:40,146:2:70,147:1:0,148:1:0,149:3:0,150:1:0,151:1:0,152:2:100,153:2:250,154:2:18,155:2:50,156:1:0,157:2:75,158:2:80,159:1:0,160:1:0,161:3:80,162:2:0,163:2:70,164:1:0,165:2:50,166:1:0,167:2:10,168:2:60,169:1:0,170:1:0,171:1:0,172:2:60,173:3:50,174:1:0,175:2:0,176:1:0,177:3:100,178:1:0,179:2:0,180:1:0,181:3:40,182:1:0,183:2:40,184:1:0,185:2:60,186:1:0,187:1:0,188:3:90,189:3:20,190:3:65,191:1:0,192:3:120,193:1:0,194:1:0,195:1:0,196:3:55,197:1:0,198:2:25,199:1:0,200:2:120,201:1:0,202:3:75,203:1:0,204:1:0,205:2:30,206:2:40,207:1:0,208:1:0,209:2:65,210:2:40,211:2:70,212:1:0,213:1:0,214:1:0,215:1:0,216:2:0,217:2:0,218:2:0,219:1:0,220:1:0,221:2:100,222:2:0,223:2:100,224:2:120,225:3:60,226:1:0,227:1:0,228:2:40,229:2:50,230:1:0,231:2:100,232:2:50,233:2:70,234:1:0,235:1:0,236:1:0,237:3:60,238:2:100,239:3:40,240:1:0,241:1:0,242:2:80,243:3:0,244:1:0,245:2:80,246:3:60,247:3:80,248:3:120,249:2:40,250:3:35,251:2:0,252:2:40,253:3:90,254:1:0,255:3:0,256:1:0,257:3:95,258:1:0,259:1:0,260:1:0,261:1:0,262:1:0,263:2:70,264:2:150,265:2:70,266:1:0,267:1:0,268:1:0,269:1:0,270:1:0,271:1:0,272:1:0,273:1:0,274:1:0,275:1:0,276:2:120,277:1:0,278:1:0,279:2:60,280:2:75,281:1:0,282:2:65,283:2:0,284:3:150,285:1:0,286:1:0,287:1:0,288:1:0,289:1:0,290:2:70,291:2:80,292:2:15,293:1:0,294:1:0,295:3:95,296:3:95,297:1:0,298:1:0,299:2:85,300:1:0,301:2:30,302:2:60,303:1:0,304:3:90,305:2:50,306:2:75,307:3:150,308:3:150,309:2:90,310:2:30,311:3:50,312:1:0,313:1:0,314:3:60,315:3:130,316:1:0,317:2:60,318:3:60,319:1:0,320:1:0,321:1:0,322:1:0,323:3:150,324:3:75,325:2:60,326:3:80,327:2:85,328:2:35,329:3:0,330:3:90,331:2:25,332:2:60,333:2:25,334:1:0,335:1:0,336:1:0,337:2:80,338:3:150,339:1:0,340:2:85,341:3:55,342:2:50,343:2:60,344:2:120,345:3:60,346:1:0,347:1:0,348:2:90,349:1:0,350:2:25,351:3:60,352:3:60,353:3:140,354:3:140,355:1:0,356:1:0,357:1:0,358:2:70,359:2:100,360:2:0,361:1:0,362:3:65,363:2:0,364:2:30,365:2:60,366:1:0,367:1:0,368:2:0,369:2:70,370:2:120,371:2:50,372:2:60,373:1:0,374:2:0,375:1:0,376:3:0,377:1:0,378:3:0,379:1:0,380:1:0,381:1:0,382:1:0,383:1:0,384:1:0,385:1:0,386:2:0,387:2:140,388:1:0,389:2:70,390:1:0,391:1:0,392:1:0,393:1:0,394:2:120,395:2:60,396:3:80,397:1:0,398:2:80,399:3:80,400:2:70,401:2:90,402:2:80,403:3:75,404:2:80,405:3:90,406:3:85,407:2:100,408:3:80,409:2:75,410:3:40,411:3:120,412:3:90,413:2:120,414:3:90,415:1:0,416:2:150,417:1:0,418:2:40,419:2:60,420:2:40,421:2:70,422:2:65,423:2:65,424:2:65,425:2:40,426:3:65,427:2:70,428:2:80,429:3:65,430:3:80,431:2:90,432:1:0,433:1:0,434:3:130,435:3:80,436:3:80,437:3:130,438:2:120,439:2:150,440:2:70,441:2:120,442:2:80,443:2:60,444:2:100,445:1:0,446:1:0,447:3:0,448:3:65,449:3:100,450:2:60,451:3:50,452:2:120,453:2:40,454:2:90,455:1:0,456:1:0,457:2:150,458:2:35,459:3:150,460:3:100,461:1:0,462:2:0,463:3:100,464:1:0,465:3:120,466:3:60,467:2:120,468:1:0,469:1:0,470:1:0,471:1:0,472:1:0,473:3:80,474:3:65,475:1:0,476:1:0,477:1:0,478:1:0,479:2:50,480:2:60,481:3:70,482:3:95,483:1:0,484:2:0,485:3:120,486:3:0,487:1:0,488:2:50,489:1:0,490:2:65,491:3:40,492:2:95,493:1:0,494:1:0,495:1:0,496:3:60,497:3:40,498:2:70,499:3:50,500:3:20,501:1:0,502:1:0,503:3:80,504:1:0,505:1:0,506:3:65,507:2:60,508:1:0,509:2:60,510:3:60,511:1:0,512:2:55,513:1:0,514:2:70,515:3:0,516:1:0,517:3:100,518:3:80,519:3:80,520:3:80,521:3:70,522:3:50,523:2:60,524:3:60,525:2:60,526:1:0,527:3:55,528:2:90,529:2:80,530:2:40,531:2:60,532:2:75,533:2:90,534:2:75,535:2:0,536:3:65,537:2:65,538:1:0,539:3:85,540:3:100,541:2:25,542:3:110,543:2:120,544:2:50,545:3:100,546:3:120,547:3:75,548:3:85,549:3:65,550:2:130,551:3:130,552:3:80,553:2:140,554:3:140,555:3:55,556:2:85,557:2:180,558:3:100,559:2:100,560:2:100,561:1:0,562:3:120,563:1:0,564:1:0,565:2:50,566:2:90,567:1:0,568:1:0,569:1:0,570:3:65,571:1:0,572:2:90,573:3:70,574:3:40,575:1:0,576:1:0,577:3:50,578:1:0,579:1:0,580:1:0,581:1:0,582:1:0,583:2:90,584:3:40,585:3:95,586:3:140,587:1:0,588:1:0,589:1:0,590:1:0,591:2:100,592:3:110,593:3:80,594:3:15,595:3:75,596:1:0,597:1:0,598:1:0,599:1:0,600:1:0,601:1:0,602:1:0,603:1:0,604:1:0,605:3:80,606:1:0,607:1:0,608:1:0,609:2:20,610:2:40,611:3:20,612:2:40,613:3:80,614:2:90,615:2:90,616:2:90,617:3:140,618:3:110,619:2:120,620:2:120,621:2:100,622:2:0,623:3:0,624:2:0,625:3:0,626:2:0,627:3:0,628:2:0,629:3:0,630:2:0,631:3:0,632:2:0,633:3:0,634:2:0,635:3:0,636:2:0,637:3:0,638:2:0,639:3:0,640:2:0,641:3:0,642:2:0,643:3:0,644:2:0,645:3:0,646:2:0,647:3:0,648:2:0,649:3:0,650:2:0,651:3:0,652:2:0,653:3:0,654:2:0,655:3:0,656:2:0,657:3:0,658:2:210,659:1:0,660:2:90,661:1:0,662:2:80,663:2:85,664:3:90,665:2:100,666:1:0,667:2:95,668:1:0,669:2:125,670:2:40,671:1:0,672:1:0,673:1:0,674:1:0,675:2:80,676:3:90,677:2:80,678:1:0,679:2:80,680:2:80,681:2:20,682:3:130,683:1:0,684:2:70,685:1:0,686:3:90,687:3:100,688:2:70,689:1:0,690:2:100,691:3:110,692:2:90,693:2:60,694:1:0,695:2:180,696:2:180,697:3:195,698:3:0,699:2:195,700:3:175,701:2:210,702:1:0,703:3:185,704:3:150,705:3:130,706:2:85,707:2:75,708:2:85,709:2:40,710:2:85,711:3:160,712:2:90,713:2:100,714:3:100,715:1:0,716:2:80,717:3:0,718:2:120,719:3:195,720:3:150,721:2:100,722:3:100,723:3:200,724:2:200,725:3:200,726:2:190,727:2:190,728:3:185,729:2:80,730:3:90,731:2:90,732:3:0,733:3:60,734:3:60,735:2:60,736:3:80,737:3:80,738:2:100,739:3:100,740:3:120,741:2:0,742:2:60,743:1:0,744:3:100,745:3:80,746:2:80,747:1:0,748:1:0,749:1:0,750:1:0,751:2:50,752:1:0,753:1:0,754:2:85,755:2:85,756:1:0,757:2:100,758:2:10,759:2:10,760:2:10,761:2:10,762:2:10,763:2:10,764:2:10,765:2:10,766:2:10,767:2:10,768:2:10,769:2:10,770:2:10,771:2:10,772:2:10,773:2:10,774:2:10,775:1:0,776:2:80,777:1:0,778:2:80,779:2:35,780:2:120,781:2:100,782:2:100,783:2:110,784:2:60,785:2:40,786:3:80,787:3:80,788:2:80,789:2:75,790:3:90,791:1:0,792:1:0,793:2:80,794:2:150,795:3:160,796:3:140,797:3:80,798:2:130,799:2:25,800:3:120,801:3:90,802:3:100,803:2:55,804:3:70,805:3:50,806:2:70,807:3:70,808:2:75,809:2:110,810:1:0,811:1:0,812:2:60,813:2:20,814:2:40,815:3:70,816:1:0,817:2:75,818:2:25,819:3:80,820:3:150,821:3:90,822:3:90,823:2:90,824:2:120,825:3:120,826:3:80,827:2:80,828:2:70,829:1:0,830:2:65,831:3:100,832:3:70,833:2:120,834:2:120,835:3:150,836:2:100,837:1:0,838:2:120,839:2:60,840:3:80,841:3:75,842:1:0,843:2:90,844:3:60,845:2:65,846:3:100,847:3:100,848:3:100,849:1:0,850:1:0,851:3:80,852:1:0,853:2:120,854:2:50,855:3:80,856:2:80,857:2:60,858:1:0,859:2:100,860:2:20,861:2:80,862:2:120,863:1:0,864:2:40,865:2:30,866:2:30,867:1:0,868:1:0,869:2:85,870:2:70,871:3:80,872:2:80,873:2:90,874:3:120,875:2:80,876:3:80,877:3:1,878:2:100,879:3:100,880:1:0,881:1:0,882:1:0,883:1:0,884:2:50,885:2:50,886:3:50,887:2:100,888:3:40,889:2:50,890:3:120,891:2:90,892:2:120,893:2:160,894:2:1,895:2:70,896:2:80,897:2:80,898:2:100,899:2:100,900:2:100,901:3:140,902:3:80,903:3:60,904:2:100,905:3:130,906:3:120,907:3:80,908:1:0,909:3:70,910:2:95,911:3:50,912:2:0,913:1:0,914:3:80,915:2:75,916:2:100,917:3:75,918:2:65,919:3:100,920:3:100".Split(',').Select(x=>x.Split(':')).ToDictionary(x=>int.Parse(x[0]),x=>(int.Parse(x[1]),int.Parse(x[2])));
 static readonly HashSet<int> Generic=new(){268,234,275,270,220,287,297,640};
 static readonly HashSet<int> Setup=new(){14,97,104,106,110,112,116,133,151,159,164,187,200,254,268,322,334,339,347,349,397,417,433,455,468,475,483,489,504,526,538,574,602,659,673,694,741,747,775,800,811,837,852,872,873,887,889,900};
 static readonly HashSet<int> Recovery=new(){105,135,156,208,234,235,236,273,303,355,456,461,659,668,803,849};
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();
  var inv=copy.Inventory;var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var changes=new Dictionary<int,PKM>();var counts=new Dictionary<int,int>();
  int occupied=0,eligible=0,unknown=0,protectedItems=0,rejected=0,unchanged=0;bool za=save.Version==GameVersion.ZA;
  using var log=new StreamWriter(Path.Combine(output,"items69.tsv"));log.WriteLine("Slot\tSpecies\tForm\tOldItem\tNewItem\tAbility\tNature\tEV\tMoves\tPhysical\tSpecial\tStatus\tAttackTypes\tUnknownMoves\tReason");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;occupied++;var a=new LegalityAnalysis(old);if(!old.ChecksumValid||!a.Valid)throw new IOException("Baseline invalid");
   if(save.Context is EntityContext.Gen7b or EntityContext.Gen8a||old.IsEgg||save.IsBoxSlotOverwriteProtected(i))continue;
   eligible++;var e=a.EncounterOriginal;var pi=old.PersonalInfo;
   ushort[] moves=[old.Move1,old.Move2,old.Move3,old.Move4];
   var usable=moves.Where(m=>m!=0&&!MoveInfo.IsDummiedMove(old,m)).ToArray();
   var known=usable.Where(m=>MoveData.ContainsKey(m)).ToArray();
   var attack=known.Where(m=>MoveData[m].Cat>=2).ToArray();int ph=attack.Count(m=>MoveData[m].Cat==2),sp=attack.Count(m=>MoveData[m].Cat==3),st=known.Length-attack.Length,un=usable.Length-known.Length;
   int types=attack.Select(m=>MoveInfo.GetType(m,old.Context)).Distinct().Count();
   bool setup=known.Any(m=>MoveData[m].Cat==1&&Setup.Contains(m)),recovery=known.Any(m=>Recovery.Contains(m));
   string nature=old.StatAlignment.ToString();int atk=pi.ATK+old.EV_ATK/4+(nature is "Adamant" or "Brave" or "Lonely" or "Naughty"?20:0),spa=pi.SPA+old.EV_SPA/4+(nature is "Modest" or "Quiet" or "Mild" or "Rash"?20:0);
   int speed=pi.SPE+old.EV_SPE/4+(nature is "Jolly" or "Timid" or "Hasty" or "Naive"?20:0);
   int bulk=pi.HP+(pi.DEF+pi.SPD)/2+old.EV_HP/4+(old.EV_DEF+old.EV_SPD)/8;
   var score=new Dictionary<int,(int Value,string Reason)>();
   void Offer(int id,int value,string why){if(!score.TryGetValue(id,out var x)||value>x.Value)score[id]=(value,why);}
   void Log(int item,string why){log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.HeldItem}\t{item}\t{old.Ability}\t{nature}\t{old.EV_HP},{old.EV_ATK},{old.EV_DEF},{old.EV_SPA},{old.EV_SPD},{old.EV_SPE}\t{string.Join(",",moves)}\t{ph}\t{sp}\t{st}\t{types}\t{un}\t{why}");counts[item]=counts.GetValueOrDefault(item)+1;}
   if(!Generic.Contains(old.HeldItem)&&old.HeldItem!=0){protectedItems++;Log(old.HeldItem,"PRESERVE_SPECIAL_OR_NON_GENERIC");continue;}
   if(un>0){unknown++;}
   if(known.Length==0||un>0){unchanged++;Log(old.HeldItem,"PRESERVE_INCOMPLETE_MOVE_METADATA");continue;}
   Offer(234,35+Math.Min(35,bulk/6)+st*8+(recovery?15:0),"bulk/recovery/status");
   Offer(275,30+(bulk<130?30:0)+(speed>=100?12:0)+(setup?15:0)+(st>=2?5:0),"frail setup or lead");
   Offer(270,35+attack.Length*8+Math.Max(atk,spa)/12+(setup?12:0)-(recovery?8:0),"flexible damage");
   Offer(268,18+types*16+attack.Length*3,"multiple attacking types");
   if(!za){
    if(st==0&&un==0&&attack.Length>=3){
     if(ph>=3&&atk>=spa)Offer(220,92+ph*4+atk/15,"physical attacks and physical investment");
     if(sp>=3&&spa>=atk)Offer(297,92+sp*4+spa/15,"special attacks and special investment");
     if(speed>=90&&speed<=190)Offer(287,75+(speed>=130?10:0)+attack.Length*3,"speed and all attacking moves");
     if(bulk>=160&&pi.SPD>=65)Offer(640,85+bulk/20,"all attacks and special bulk");
    }
    if(old.Ability==62&&ph>0)Offer(273,145,"Guts physical attacks");
    if(old.Ability==90)Offer(272,150,"Poison Heal");
    if(old.Ability==98&&attack.Length>0)Offer(270,145,"Magic Guard avoids recoil");
    if(old.Ability==125&&attack.Length>=2)Offer(270,132,"Sheer Force potential; flexible damage");
    if(old.Ability==5)Offer(275,-100,"Sturdy already provides survival");
   }
   // Do not assume ZA implements the same turn-based ability/choice mechanics.
   if(za&&st>=2)Offer(234,95,"ZA status/recovery utility");
   int chosen=old.HeldItem;string reason="NO_ACCEPTED_CANDIDATE";
   foreach(var (id,v) in score.OrderByDescending(k=>k.Value.Value).ThenBy(k=>k.Key)){
    if(save.Version==GameVersion.ZA&&ItemStorage9ZA.IsUniqueHeldItem((ushort)id))continue;
    if(!inv.Pouches.Any(x=>x.CanContain((ushort)id)&&inv.IsLegal(x.Type,(ushort)id,1)))continue;
    var q=old.Clone();q.HeldItem=id;if(!Valid(q,e)) {rejected++;continue;}
    chosen=id;reason=v.Reason;
    if(chosen!=old.HeldItem){
     var undo=q.Clone();undo.HeldItem=old.HeldItem;undo.RefreshChecksum();
     if(!Stored(undo).SequenceEqual(Stored(old)))throw new IOException("Unapproved data change");
     copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);
     if(!Stored(back).SequenceEqual(Stored(q))||!Valid(back,e))throw new IOException("Slot write");changes[i]=back;
    }else unchanged++;
    break;
   }
   if(chosen==0)throw new IOException("Empty held item");Log(chosen,reason);
  }
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Readback");if(p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Legal");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var summary=new{occupied,eligible,changed=changes.Count,unknown,protectedItems,rejected,unchanged,counts,limitation="Four actual moves, damage classes, coverage, effective nature, EV, base stats and selected abilities. Heuristic single-entity scoring, not competitive team optimization; unknown move metadata and non-generic existing items preserved. No game or HOME proof."};
  var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}

internal static class V71Builds
{
 static readonly Dictionary<int,(int Cat,int Pow,int Acc,int Priority)> Data="1:2:40:100:0,2:2:50:100:0,3:2:15:85:0,4:2:18:85:0,5:2:80:85:0,6:2:40:100:0,7:2:75:100:0,8:2:75:100:0,9:2:75:100:0,10:2:40:100:0,11:2:55:100:0,12:2:0:30:0,13:3:80:100:0,14:1:0:100:0,15:2:50:95:0,16:3:40:100:0,17:2:60:100:0,18:1:0:100:-6,19:2:90:95:0,20:2:15:85:0,21:2:80:75:0,22:2:45:100:0,23:2:65:100:0,24:2:30:100:0,25:2:120:75:0,26:2:100:95:0,27:2:60:85:0,28:1:0:100:0,29:2:70:100:0,30:2:65:100:0,31:2:15:85:0,32:2:0:30:0,33:2:40:100:0,34:2:85:100:0,35:2:15:90:0,36:2:90:85:0,37:2:120:100:0,38:2:120:100:0,39:1:0:100:0,40:2:15:100:0,41:2:25:100:0,42:2:25:95:0,43:1:0:100:0,44:2:60:100:0,45:1:0:100:0,46:1:0:100:-6,47:1:0:55:0,48:1:0:55:0,49:3:0:90:0,50:1:0:100:0,51:3:40:100:0,52:3:40:100:0,53:3:90:100:0,54:1:0:100:0,55:3:40:100:0,56:3:110:80:0,57:3:90:100:0,58:3:90:100:0,59:3:110:70:0,60:3:65:100:0,61:3:65:100:0,62:3:65:100:0,63:3:150:90:0,64:2:35:100:0,65:2:80:100:0,66:2:80:80:0,67:2:0:100:0,68:2:0:100:-5,69:2:0:100:0,70:2:80:100:0,71:3:20:100:0,72:3:40:100:0,73:1:0:90:0,74:1:0:100:0,75:2:55:95:0,76:3:120:100:0,77:1:0:75:0,78:1:0:75:0,79:1:0:75:0,80:3:120:100:0,81:1:0:95:0,82:3:0:100:0,83:3:35:85:0,84:3:40:100:0,85:3:90:100:0,86:1:0:90:0,87:3:110:70:0,88:2:50:90:0,89:2:100:100:0,90:2:0:30:0,91:2:80:100:0,92:1:0:90:0,93:3:50:100:0,94:3:90:100:0,95:1:0:60:0,96:1:0:100:0,97:1:0:100:0,98:2:40:100:1,99:2:20:100:0,100:1:0:100:-6,101:3:0:100:0,102:1:0:100:0,103:1:0:85:0,104:1:0:100:0,105:1:0:100:0,106:1:0:100:0,107:1:0:100:0,108:1:0:100:0,109:1:0:100:0,110:1:0:100:0,111:1:0:100:0,112:1:0:100:0,113:1:0:100:0,114:1:0:100:0,115:1:0:100:0,116:1:0:100:0,117:2:0:100:1,118:1:0:100:0,119:1:0:100:0,120:2:200:100:0,121:2:100:75:0,122:2:30:100:0,123:3:30:70:0,124:3:65:100:0,125:2:65:85:0,126:3:110:85:0,127:2:80:100:0,128:2:35:85:0,129:3:60:100:0,130:2:130:100:0,131:2:20:100:0,132:2:10:100:0,133:1:0:100:0,134:1:0:80:0,135:1:0:100:0,136:2:130:90:0,137:1:0:100:0,138:3:100:100:0,139:1:0:90:0,140:2:15:85:0,141:2:80:100:0,142:1:0:75:0,143:2:140:90:0,144:1:0:100:0,145:3:40:100:0,146:2:70:100:0,147:1:0:100:0,148:1:0:100:0,149:3:0:100:0,150:1:0:100:0,151:1:0:100:0,152:2:100:90:0,153:2:250:100:0,154:2:18:80:0,155:2:50:90:0,156:1:0:100:0,157:2:75:90:0,158:2:80:90:0,159:1:0:100:0,160:1:0:100:0,161:3:80:100:0,162:2:0:90:0,163:2:70:100:0,164:1:0:100:0,165:2:50:100:0,166:1:0:100:0,167:2:10:90:0,168:2:60:100:0,169:1:0:100:0,170:1:0:100:0,171:1:0:100:0,172:2:60:100:0,173:3:50:100:0,174:1:0:100:0,175:2:0:100:0,176:1:0:100:0,177:3:100:95:0,178:1:0:100:0,179:2:0:100:0,180:1:0:100:0,181:3:40:100:0,182:1:0:100:4,183:2:40:100:1,184:1:0:100:0,185:2:60:100:0,186:1:0:75:0,187:1:0:100:0,188:3:90:100:0,189:3:20:100:0,190:3:65:85:0,191:1:0:100:0,192:3:120:50:0,193:1:0:100:0,194:1:0:100:0,195:1:0:100:0,196:3:55:95:0,197:1:0:100:4,198:2:25:90:0,199:1:0:100:0,200:2:120:100:0,201:1:0:100:0,202:3:75:100:0,203:1:0:100:4,204:1:0:100:0,205:2:30:90:0,206:2:40:100:0,207:1:0:85:0,208:1:0:100:0,209:2:65:100:0,210:2:40:95:0,211:2:70:90:0,212:1:0:100:0,213:1:0:100:0,214:1:0:100:0,215:1:0:100:0,216:2:0:100:0,217:2:0:90:0,218:2:0:100:0,219:1:0:100:0,220:1:0:100:0,221:2:100:95:0,222:2:0:100:0,223:2:100:50:0,224:2:120:85:0,225:3:60:100:0,226:1:0:100:0,227:1:0:100:0,228:2:40:100:0,229:2:50:100:0,230:1:0:100:0,231:2:100:75:0,232:2:50:95:0,233:2:70:100:-1,234:1:0:100:0,235:1:0:100:0,236:1:0:100:0,237:3:60:100:0,238:2:100:80:0,239:3:40:100:0,240:1:0:100:0,241:1:0:100:0,242:2:80:100:0,243:3:0:100:-5,244:1:0:100:0,245:2:80:100:2,246:3:60:100:0,247:3:80:100:0,248:3:120:100:0,249:2:40:100:0,250:3:35:85:0,251:2:0:100:0,252:2:40:100:3,253:3:90:100:0,254:1:0:100:0,255:3:0:100:0,256:1:0:100:0,257:3:95:90:0,258:1:0:100:0,259:1:0:100:0,260:1:0:100:0,261:1:0:85:0,262:1:0:100:0,263:2:70:100:0,264:2:150:100:-3,265:2:70:100:0,266:1:0:100:2,267:1:0:100:0,268:1:0:100:0,269:1:0:100:0,270:1:0:100:5,271:1:0:100:0,272:1:0:100:0,273:1:0:100:0,274:1:0:100:0,275:1:0:100:0,276:2:120:100:0,277:1:0:100:4,278:1:0:100:0,279:2:60:100:-4,280:2:75:100:0,281:1:0:100:0,282:2:65:100:0,283:2:0:100:0,284:3:150:100:0,285:1:0:100:0,286:1:0:100:0,287:1:0:100:0,288:1:0:100:0,289:1:0:100:4,290:2:70:100:0,291:2:80:100:0,292:2:15:100:0,293:1:0:100:0,294:1:0:100:0,295:3:95:100:0,296:3:95:100:0,297:1:0:100:0,298:1:0:100:0,299:2:85:90:0,300:1:0:100:0,301:2:30:90:0,302:2:60:100:0,303:1:0:100:0,304:3:90:100:0,305:2:50:100:0,306:2:75:95:0,307:3:150:90:0,308:3:150:90:0,309:2:90:90:0,310:2:30:100:0,311:3:50:100:0,312:1:0:100:0,313:1:0:100:0,314:3:60:95:0,315:3:130:90:0,316:1:0:100:0,317:2:60:95:0,318:3:60:100:0,319:1:0:85:0,320:1:0:55:0,321:1:0:100:0,322:1:0:100:0,323:3:150:100:0,324:3:75:100:0,325:2:60:100:0,326:3:80:100:0,327:2:85:90:0,328:2:35:85:0,329:3:0:30:0,330:3:90:85:0,331:2:25:100:0,332:2:60:100:0,333:2:25:100:0,334:1:0:100:0,335:1:0:100:0,336:1:0:100:0,337:2:80:100:0,338:3:150:90:0,339:1:0:100:0,340:2:85:85:0,341:3:55:95:0,342:2:50:100:0,343:2:60:100:0,344:2:120:100:0,345:3:60:100:0,346:1:0:100:0,347:1:0:100:0,348:2:90:100:0,349:1:0:100:0,350:2:25:90:0,351:3:60:100:0,352:3:60:100:0,353:3:140:100:0,354:3:140:90:0,355:1:0:100:0,356:1:0:100:0,357:1:0:100:0,358:2:70:100:0,359:2:100:90:0,360:2:0:100:0,361:1:0:100:0,362:3:65:100:0,363:2:0:100:0,364:2:30:100:2,365:2:60:100:0,366:1:0:100:0,367:1:0:100:0,368:2:0:100:0,369:2:70:100:0,370:2:120:100:0,371:2:50:100:0,372:2:60:100:0,373:1:0:100:0,374:2:0:100:0,375:1:0:100:0,376:3:0:100:0,377:1:0:100:0,378:3:0:100:0,379:1:0:100:0,380:1:0:100:0,381:1:0:100:0,382:1:0:100:0,383:1:0:100:0,384:1:0:100:0,385:1:0:100:0,386:2:0:100:0,387:2:140:100:0,388:1:0:100:0,389:2:70:100:1,390:1:0:100:0,391:1:0:100:0,392:1:0:100:0,393:1:0:100:0,394:2:120:100:0,395:2:60:100:0,396:3:80:100:0,397:1:0:100:0,398:2:80:100:0,399:3:80:100:0,400:2:70:100:0,401:2:90:90:0,402:2:80:100:0,403:3:75:95:0,404:2:80:100:0,405:3:90:100:0,406:3:85:100:0,407:2:100:75:0,408:3:80:100:0,409:2:75:100:0,410:3:40:100:1,411:3:120:70:0,412:3:90:100:0,413:2:120:100:0,414:3:90:100:0,415:1:0:100:0,416:2:150:90:0,417:1:0:100:0,418:2:40:100:1,419:2:60:100:-4,420:2:40:100:1,421:2:70:100:0,422:2:65:95:0,423:2:65:95:0,424:2:65:95:0,425:2:40:100:1,426:3:65:85:0,427:2:70:100:0,428:2:80:90:0,429:3:65:85:0,430:3:80:100:0,431:2:90:85:0,432:1:0:100:0,433:1:0:100:-7,434:3:130:90:0,435:3:80:100:0,436:3:80:100:0,437:3:130:90:0,438:2:120:85:0,439:2:150:90:0,440:2:70:100:0,441:2:120:80:0,442:2:80:100:0,443:2:60:100:0,444:2:100:80:0,445:1:0:100:0,446:1:0:100:0,447:3:0:100:0,448:3:65:100:0,449:3:100:100:0,450:2:60:100:0,451:3:50:90:0,452:2:120:100:0,453:2:40:100:1,454:2:90:100:0,455:1:0:100:0,456:1:0:100:0,457:2:150:80:0,458:2:35:90:0,459:3:150:90:0,460:3:100:95:0,461:1:0:100:0,462:2:0:100:0,463:3:100:75:0,464:1:0:50:0,465:3:120:85:0,466:3:60:100:0,467:2:120:100:0,468:1:0:100:0,469:1:0:100:3,470:1:0:100:0,471:1:0:100:0,472:1:0:100:0,473:3:80:100:0,474:3:65:100:0,475:1:0:100:0,476:1:0:100:2,477:1:0:100:0,478:1:0:100:0,479:2:50:100:0,480:2:60:100:0,481:3:70:100:0,482:3:95:100:0,483:1:0:100:0,484:2:0:100:0,485:3:120:100:0,486:3:0:100:0,487:1:0:100:0,488:2:50:100:0,489:1:0:100:0,490:2:65:100:0,491:3:40:100:0,492:2:95:100:0,493:1:0:100:0,494:1:0:100:0,495:1:0:100:0,496:3:60:100:0,497:3:40:100:0,498:2:70:100:0,499:3:50:100:0,500:3:20:100:0,501:1:0:100:3,502:1:0:100:2,503:3:80:100:0,504:1:0:100:0,505:1:0:100:0,506:3:65:100:0,507:2:60:100:0,508:1:0:100:0,509:2:60:90:-6,510:3:60:100:0,511:1:0:100:0,512:2:55:100:0,513:1:0:100:0,514:2:70:100:0,515:3:0:100:0,516:1:0:100:0,517:3:100:50:0,518:3:80:100:0,519:3:80:100:0,520:3:80:100:0,521:3:70:100:0,522:3:50:100:0,523:2:60:100:0,524:3:60:90:0,525:2:60:90:-6,526:1:0:100:0,527:3:55:95:0,528:2:90:100:0,529:2:80:95:0,530:2:40:90:0,531:2:60:100:0,532:2:75:100:0,533:2:90:100:0,534:2:75:95:0,535:2:0:100:0,536:3:65:90:0,537:2:65:100:0,538:1:0:100:0,539:3:85:95:0,540:3:100:100:0,541:2:25:85:0,542:3:110:70:0,543:2:120:100:0,544:2:50:85:0,545:3:100:100:0,546:3:120:100:0,547:3:75:100:0,548:3:85:100:0,549:3:65:95:0,550:2:130:85:0,551:3:130:85:0,552:3:80:100:0,553:2:140:90:0,554:3:140:90:0,555:3:55:95:0,556:2:85:90:0,557:2:180:95:0,558:3:100:100:0,559:2:100:100:0,560:2:100:95:0,561:1:0:100:0,562:3:120:90:0,563:1:0:100:0,564:1:0:100:0,565:2:50:100:0,566:2:90:100:0,567:1:0:100:0,568:1:0:100:0,569:1:0:100:1,570:3:65:100:0,571:1:0:100:0,572:2:90:100:0,573:3:70:100:0,574:3:40:100:0,575:1:0:100:0,576:1:0:100:0,577:3:50:100:0,578:1:0:100:3,579:1:0:100:0,580:1:0:100:0,581:1:0:100:0,582:1:0:100:0,583:2:90:90:0,584:3:40:100:0,585:3:95:100:0,586:3:140:100:0,587:1:0:100:0,588:1:0:100:4,589:1:0:100:0,590:1:0:100:0,591:2:100:95:0,592:3:110:95:0,593:3:80:100:0,594:3:15:100:1,595:3:75:100:0,596:1:0:100:4,597:1:0:100:0,598:1:0:100:0,599:1:0:100:0,600:1:0:100:1,601:1:0:100:0,602:1:0:100:0,603:1:0:100:0,604:1:0:100:0,605:3:80:100:0,606:1:0:100:0,607:1:0:100:0,608:1:0:100:1,609:2:20:100:0,610:2:40:100:0,611:3:20:100:0,612:2:40:100:0,613:3:80:100:0,614:2:90:100:0,615:2:90:100:0,616:2:90:100:0,617:3:140:90:0,618:3:110:85:0,619:2:120:85:0,620:2:120:100:0,621:2:100:100:0,622:2:0:100:0,623:3:0:100:0,624:2:0:100:0,625:3:0:100:0,626:2:0:100:0,627:3:0:100:0,628:2:0:100:0,629:3:0:100:0,630:2:0:100:0,631:3:0:100:0,632:2:0:100:0,633:3:0:100:0,634:2:0:100:0,635:3:0:100:0,636:2:0:100:0,637:3:0:100:0,638:2:0:100:0,639:3:0:100:0,640:2:0:100:0,641:3:0:100:0,642:2:0:100:0,643:3:0:100:0,644:2:0:100:0,645:3:0:100:0,646:2:0:100:0,647:3:0:100:0,648:2:0:100:0,649:3:0:100:0,650:2:0:100:0,651:3:0:100:0,652:2:0:100:0,653:3:0:100:0,654:2:0:100:0,655:3:0:100:0,656:2:0:100:0,657:3:0:100:0,658:2:210:100:0,659:1:0:100:0,660:2:90:100:2,661:1:0:100:4,662:2:80:100:0,663:2:85:100:0,664:3:90:100:0,665:2:100:90:0,666:1:0:100:0,667:2:95:95:0,668:1:0:100:0,669:2:125:100:0,670:2:40:100:0,671:1:0:100:3,672:1:0:100:0,673:1:0:100:0,674:1:0:100:0,675:2:80:100:0,676:3:90:100:0,677:2:80:100:0,678:1:0:100:0,679:2:80:100:0,680:2:80:100:0,681:2:20:100:0,682:3:130:100:0,683:1:0:100:0,684:2:70:100:0,685:1:0:100:0,686:3:90:100:0,687:3:100:100:0,688:2:70:100:0,689:1:0:100:0,690:2:100:100:-3,691:3:110:100:0,692:2:90:100:0,693:2:60:100:0,694:1:0:100:0,695:2:180:100:0,696:2:180:100:0,697:3:195:100:0,698:3:0:100:0,699:2:195:100:0,700:3:175:100:0,701:2:210:100:0,702:1:0:100:0,703:3:185:100:0,704:3:150:100:-3,705:3:130:90:0,706:2:85:100:0,707:2:75:100:0,708:2:85:100:0,709:2:40:100:1,710:2:85:100:0,711:3:160:100:0,712:2:90:100:0,713:2:100:100:0,714:3:100:100:0,715:1:0:100:0,716:2:80:100:0,717:3:0:90:0,718:2:120:100:0,719:3:195:100:0,720:3:150:100:0,721:2:100:100:0,722:3:100:100:0,723:3:200:100:0,724:2:200:100:0,725:3:200:100:0,726:2:190:100:0,727:2:190:100:0,728:3:185:100:0,729:2:80:100:2,730:3:90:100:0,731:2:90:95:0,732:3:0:100:0,733:3:60:100:0,734:3:60:100:0,735:2:60:100:0,736:3:80:95:0,737:3:80:95:0,738:2:100:90:0,739:3:100:90:0,740:3:120:85:0,741:2:0:100:0,742:2:60:100:0,743:1:0:100:4,744:3:100:100:0,745:3:80:100:0,746:2:80:100:0,747:1:0:100:0,748:1:0:100:0,749:1:0:100:0,750:1:0:100:0,751:2:50:100:0,752:1:0:100:0,753:1:0:100:0,754:2:85:100:0,755:2:85:100:0,756:1:0:100:0,757:2:100:100:0,758:2:10:100:0,759:2:10:100:0,760:2:10:100:0,761:2:10:100:0,762:2:10:100:0,763:2:10:100:0,764:2:10:100:0,765:2:10:100:0,766:2:10:100:0,767:2:10:100:0,768:2:10:100:0,769:2:10:100:0,770:2:10:100:0,771:2:10:100:0,772:2:10:100:0,773:2:10:100:0,774:2:10:100:0,775:1:0:100:0,776:2:80:100:0,777:1:0:100:0,778:2:80:100:0,779:2:35:100:0,780:2:120:90:0,781:2:100:100:0,782:2:100:100:0,783:2:110:100:0,784:2:60:100:0,785:2:40:100:0,786:3:80:100:0,787:3:80:100:0,788:2:80:100:0,789:2:75:100:0,790:3:90:95:0,791:1:0:100:0,792:1:0:100:4,793:2:80:100:0,794:2:150:100:0,795:3:160:90:0,796:3:140:95:0,797:3:80:100:0,798:2:130:100:0,799:2:25:90:0,800:3:120:90:0,801:3:90:100:0,802:3:100:100:0,803:2:55:100:0,804:3:70:100:0,805:3:50:100:0,806:2:70:90:0,807:3:70:100:0,808:2:75:100:0,809:2:110:90:0,810:1:0:100:0,811:1:0:100:0,812:2:60:100:0,813:2:20:90:0,814:2:40:90:0,815:3:70:100:0,816:1:0:100:0,817:2:75:100:0,818:2:25:100:0,819:3:80:90:0,820:3:150:100:0,821:3:90:100:0,822:3:90:100:0,823:2:90:100:0,824:2:120:100:0,825:3:120:100:0,826:3:80:100:0,827:2:80:100:0,828:2:70:90:0,829:1:0:100:0,830:2:65:90:0,831:3:100:80:0,832:3:70:90:0,833:2:120:100:0,834:2:120:100:0,835:3:150:95:0,836:2:100:85:0,837:1:0:100:0,838:2:120:100:0,839:2:60:100:0,840:3:80:100:0,841:3:75:100:0,842:1:0:100:0,843:2:90:100:0,844:3:60:100:0,845:2:65:90:0,846:3:100:80:0,847:3:100:80:0,848:3:100:80:0,849:1:0:100:0,850:1:0:100:0,851:3:80:100:0,852:1:0:100:4,853:2:120:90:0,854:2:50:100:0,855:3:80:100:0,856:2:80:100:0,857:2:60:100:1,858:1:0:100:0,859:2:100:100:0,860:2:20:90:0,861:2:80:100:0,862:2:120:100:0,863:1:0:100:0,864:2:40:100:0,865:2:30:95:0,866:2:30:100:0,867:1:0:100:0,868:1:0:100:0,869:2:85:100:0,870:2:70:100:0,871:3:80:100:0,872:2:80:100:0,873:2:90:100:0,874:3:120:100:0,875:2:80:100:0,876:3:80:100:0,877:3:1:90:0,878:2:100:100:0,879:3:100:100:0,880:1:0:100:0,881:1:0:100:0,882:1:0:100:0,883:1:0:100:0,884:2:50:100:0,885:2:50:100:0,886:3:50:100:0,887:2:100:100:0,888:3:40:100:0,889:2:50:100:0,890:3:120:100:0,891:2:90:100:0,892:2:120:100:0,893:2:160:100:0,894:2:1:100:0,895:2:70:100:0,896:2:80:100:0,897:2:80:100:0,898:2:100:100:0,899:2:100:100:0,900:2:100:100:0,901:3:140:100:0,902:3:80:90:0,903:3:60:85:0,904:2:100:100:0,905:3:130:100:0,906:3:120:100:0,907:3:80:100:0,908:1:0:0:4,909:3:70:100:1,910:2:95:100:0,911:3:50:0:0,912:2:0:100:0,913:1:0:0:0,914:3:80:100:0,915:2:75:100:0,916:2:100:95:0,917:3:75:100:0,918:2:65:100:3,919:3:100:100:0,920:3:100:100:0".Split(',').Select(x=>x.Split(':')).ToDictionary(x=>int.Parse(x[0]),x=>(int.Parse(x[1]),int.Parse(x[2]),int.Parse(x[3]),int.Parse(x[4])));
 static readonly HashSet<int> Generic=new(){268,234,275,270,220,287,297,640};
 static readonly HashSet<int> Setup=new(){14,97,104,106,110,112,116,133,151,159,164,187,200,254,268,322,334,339,347,349,397,417,433,455,468,475,483,489,504,526,538,574,602,659,673,694,741,747,775,800,811,837,852,872,873,887,889,900};
 static readonly HashSet<int> Recovery=new(){105,135,156,208,234,235,236,273,303,355,456,461,659,668,803,849};
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Same(PKM p,PKM o)=>p.Species==o.Species&&p.Form==o.Form&&p.Gender==o.Gender&&p.ID32==o.ID32&&p.OriginalTrainerName==o.OriginalTrainerName&&p.OriginalTrainerGender==o.OriginalTrainerGender&&p.Language==o.Language&&p.Version==o.Version&&p.PID==o.PID&&p.EncryptionConstant==o.EncryptionConstant&&p.Nature==o.Nature&&p.CurrentLevel==o.CurrentLevel&&p.MetLevel==o.MetLevel&&p.IsShiny==o.IsShiny&&p.Ability==o.Ability&&p.AbilityNumber==o.AbilityNumber&&p.IV_HP==o.IV_HP&&p.IV_ATK==o.IV_ATK&&p.IV_DEF==o.IV_DEF&&p.IV_SPA==o.IV_SPA&&p.IV_SPD==o.IV_SPD&&p.IV_SPE==o.IV_SPE;
 static double MoveScore(PKM p,ushort m,bool phys){
  if(m==0||!Data.TryGetValue(m,out var d)||MoveInfo.IsDummiedMove(p,m))return 0;
  if(d.Cat==1)return Recovery.Contains(m)?48:Setup.Contains(m)?43:22;
  double power=d.Pow==0?38:d.Pow;double stab=MoveInfo.GetType(m,p.Context)==p.PersonalInfo.Type1||MoveInfo.GetType(m,p.Context)==p.PersonalInfo.Type2?1.35:1;
  double role=(phys==(d.Cat==2))?1:0.64;
  if(p.Context!=EntityContext.Gen9a&&p.Ability==101&&power<=60)power*=1.5;
  if(p.Context!=EntityContext.Gen9a&&p.Ability==91&&stab>1)stab=1.6;
  return power*d.Acc/100.0*stab*role/2+Math.Max(0,d.Priority)*9;
 }
 static double Score(PKM p,bool phys){
  var m=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)&&!MoveInfo.IsDummiedMove(p,x)).ToArray();
  var a=m.Where(x=>Data[x].Cat>1).ToArray();int st=m.Length-a.Length;
  return m.Sum(x=>MoveScore(p,x,phys))+a.Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count()*12-Math.Max(0,st-2)*20+(a.Length==0?-45:0);
 }
 static string Spread(PKM p)=>$"{p.EV_HP},{p.EV_ATK},{p.EV_DEF},{p.EV_SPA},{p.EV_SPD},{p.EV_SPE}";
 static IEnumerable<int> Items(PKM p,bool phys){
  if(p.Context is EntityContext.Gen7b or EntityContext.Gen8a)yield break;
  if(!Generic.Contains(p.HeldItem)&&p.HeldItem!=0){yield return p.HeldItem;yield break;}
  var a=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int st=a.Count(x=>Data[x].Cat==1),atk=a.Length-st,types=a.Where(x=>Data[x].Cat>1).Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count();
  bool za=p.Context==EntityContext.Gen9a;
  if(!za&&p.Ability==62&&phys&&atk>0)yield return 273;
  if(!za&&p.Ability==90)yield return 272;
  if(!za&&p.Ability==98&&atk>0)yield return 270;
  if(st==0&&atk>=3&&!za&&a.Count(x=>Data[x].Cat==(phys?2:3))>=3){yield return phys?220:297;yield return 640;}
  if(st>0&&(a.Any(x=>Recovery.Contains(x))||p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD>=220))yield return 234;
  if(atk>=3&&types>=3)yield return 268;
  if(p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD<165)yield return 275;
  if(atk>=2)yield return 270;
  yield return 234;yield return p.HeldItem;
 }
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var inv=save.Inventory;
  var learn=GameData.GetLearnSource(save.Version);var changes=new Dictionary<int,PKM>();int occupied=0,eligible=0,protectedCount=0,unknown=0,moveChanged=0,evChanged=0,natureChanged=0,itemChanged=0,tests=0,rejected=0,learnCandidates=0,suggestCandidates=0;
  using var log=new StreamWriter(Path.Combine(output,"builds71.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tAbility\tNatureBefore\tNatureAfter\tEVBefore\tEVAfter\tMovesBefore\tMovesAfter\tItemBefore\tItemAfter\tNativePool\tTests\tRole\tScoreBefore\tScoreAfter\tStatus\tOldHash\tNewHash");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;occupied++;var la=new LegalityAnalysis(old);if(!old.ChecksumValid||!la.Valid)throw new IOException("Baseline illegal");
   var e=la.EncounterOriginal;var p=old.Clone();
   bool phys=old.PersonalInfo.ATK+old.EV_ATK/4>=old.PersonalInfo.SPA+old.EV_SPA/4;
   string role=phys?"PHYSICAL":"SPECIAL";double before=Score(old,phys);int local=0,native=0;string state="UNCHANGED";
   void Log(){log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{old.Ability}\t{old.StatAlignment}\t{p.StatAlignment}\t{Spread(old)}\t{Spread(p)}\t{string.Join(",",Moves(old))}\t{string.Join(",",Moves(p))}\t{old.HeldItem}\t{p.HeldItem}\t{native}\t{local}\t{role}\t{before:F2}\t{Score(p,phys):F2}\t{state}\t{H(old)}\t{H(p)}");}
   if(old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||e is MysteryGift or IFixedTrainer {IsFixedTrainer:true}){protectedCount++;state="PRESERVED_SOURCE";Log();continue;}
   if(Moves(old).Any(x=>x!=0&&!Data.ContainsKey(x))){unknown++;state="PRESERVED_UNKNOWN_METADATA";Log();continue;}
   eligible++;
   var pool=new HashSet<ushort>(Moves(old).Where(x=>x!=0));Span<ushort> temp=stackalloc ushort[4];
   for(int lv=1;lv<=old.CurrentLevel;lv++){temp.Clear();learn.SetEncounterMoves(old.Species,old.Form,(byte)lv,temp);foreach(var m in temp)if(m!=0&&pool.Add(m)){native++;learnCandidates++;}}
   temp.Clear();la.GetSuggestedCurrentMoves(temp);foreach(var m in temp)if(m!=0&&pool.Add(m))suggestCandidates++;
   bool Test(PKM q){local++;tests++;q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();if(!Same(q,old)||!Valid(q,e)){rejected++;return false;}return true;}
   var ranked=pool.Where(m=>Data.ContainsKey(m)&&!MoveInfo.IsDummiedMove(old,m)).OrderByDescending(m=>MoveScore(old,m,phys)).ThenBy(m=>m).Take(16).ToArray();
   for(int round=0;round<3;round++){
    PKM? best=null;double high=Score(p,phys);var now=Moves(p);
    foreach(var m in ranked){if(now.Contains(m))continue;
     for(int j=0;j<4;j++){if(now[j]==0&&j>p.MoveCount)continue;
      var set=now.ToArray();set[j]=m;set=set.Where(x=>x!=0).Concat(Enumerable.Repeat((ushort)0,4)).Take(4).ToArray();
      var q=p.Clone();q.SetMoves(set);q.HealPP();double s=Score(q,phys);if(s<=high+0.01||!Test(q))continue;best=q;high=s;
     }
    }
    if(best is null)break;p=best;
   }
   var mm=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int physical=mm.Count(x=>Data[x].Cat==2),special=mm.Count(x=>Data[x].Cat==3);
   if(p is PK8 or PB8 or PK9 or PA9&&Math.Max(physical,special)>=2&&physical!=special){
    bool dir=physical>special;role=dir?"PHYSICAL":"SPECIAL";var q=p.Clone();q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;
    if(dir)q.EV_ATK=252;else q.EV_SPA=252;
    if(q.PersonalInfo.SPE>=80){q.EV_SPE=252;q.EV_HP=6;q.StatAlignment=dir?Nature.Jolly:Nature.Timid;}else{q.EV_HP=252;q.EV_DEF=6;q.StatAlignment=dir?Nature.Adamant:Nature.Modest;}
    if(Test(q))p=q;
   }
   if(p.Context is not (EntityContext.Gen7b or EntityContext.Gen8a))foreach(var id in Items(p,physical>=special).Distinct()){
    if(id<=0||save.Version==GameVersion.ZA&&ItemStorage9ZA.IsUniqueHeldItem((ushort)id)||!inv.Pouches.Any(x=>x.CanContain((ushort)id)&&inv.IsLegal(x.Type,(ushort)id,1)))continue;
    if(id==p.HeldItem)break;var q=p.Clone();q.HeldItem=id;if(Test(q)){p=q;break;}
   }
   if(!Stored(p).SequenceEqual(Stored(old))){
    if(!Same(p,old)||!Valid(p,e))throw new IOException("Candidate");copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);
    if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;state="VERIFIED_WRITE";
    if(!Moves(old).SequenceEqual(Moves(p)))moveChanged++;if(Spread(old)!=Spread(p))evChanged++;if(old.StatAlignment!=p.StatAlignment)natureChanged++;if(old.HeldItem!=p.HeldItem)itemChanged++;
   }Log();
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Slot");if(q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Readback legality");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var summary=new{occupied,eligible,protectedCount,unknown,changed=changes.Count,moveChanged,evChanged,natureChanged,itemChanged,tests,rejected,learnCandidates,suggestCandidates,limitation="Native level learnset snapshots plus PKHeX current move suggestions; bounded heuristic scoring, preserves ability and original nature, no competitive optimality or game/HOME verification."};var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}

internal static class V72Builds
{
 static readonly Dictionary<int,(int Cat,int Pow,int Acc,int Priority)> Data="1:2:40:100:0,2:2:50:100:0,3:2:15:85:0,4:2:18:85:0,5:2:80:85:0,6:2:40:100:0,7:2:75:100:0,8:2:75:100:0,9:2:75:100:0,10:2:40:100:0,11:2:55:100:0,12:2:0:30:0,13:3:80:100:0,14:1:0:100:0,15:2:50:95:0,16:3:40:100:0,17:2:60:100:0,18:1:0:100:-6,19:2:90:95:0,20:2:15:85:0,21:2:80:75:0,22:2:45:100:0,23:2:65:100:0,24:2:30:100:0,25:2:120:75:0,26:2:100:95:0,27:2:60:85:0,28:1:0:100:0,29:2:70:100:0,30:2:65:100:0,31:2:15:85:0,32:2:0:30:0,33:2:40:100:0,34:2:85:100:0,35:2:15:90:0,36:2:90:85:0,37:2:120:100:0,38:2:120:100:0,39:1:0:100:0,40:2:15:100:0,41:2:25:100:0,42:2:25:95:0,43:1:0:100:0,44:2:60:100:0,45:1:0:100:0,46:1:0:100:-6,47:1:0:55:0,48:1:0:55:0,49:3:0:90:0,50:1:0:100:0,51:3:40:100:0,52:3:40:100:0,53:3:90:100:0,54:1:0:100:0,55:3:40:100:0,56:3:110:80:0,57:3:90:100:0,58:3:90:100:0,59:3:110:70:0,60:3:65:100:0,61:3:65:100:0,62:3:65:100:0,63:3:150:90:0,64:2:35:100:0,65:2:80:100:0,66:2:80:80:0,67:2:0:100:0,68:2:0:100:-5,69:2:0:100:0,70:2:80:100:0,71:3:20:100:0,72:3:40:100:0,73:1:0:90:0,74:1:0:100:0,75:2:55:95:0,76:3:120:100:0,77:1:0:75:0,78:1:0:75:0,79:1:0:75:0,80:3:120:100:0,81:1:0:95:0,82:3:0:100:0,83:3:35:85:0,84:3:40:100:0,85:3:90:100:0,86:1:0:90:0,87:3:110:70:0,88:2:50:90:0,89:2:100:100:0,90:2:0:30:0,91:2:80:100:0,92:1:0:90:0,93:3:50:100:0,94:3:90:100:0,95:1:0:60:0,96:1:0:100:0,97:1:0:100:0,98:2:40:100:1,99:2:20:100:0,100:1:0:100:-6,101:3:0:100:0,102:1:0:100:0,103:1:0:85:0,104:1:0:100:0,105:1:0:100:0,106:1:0:100:0,107:1:0:100:0,108:1:0:100:0,109:1:0:100:0,110:1:0:100:0,111:1:0:100:0,112:1:0:100:0,113:1:0:100:0,114:1:0:100:0,115:1:0:100:0,116:1:0:100:0,117:2:0:100:1,118:1:0:100:0,119:1:0:100:0,120:2:200:100:0,121:2:100:75:0,122:2:30:100:0,123:3:30:70:0,124:3:65:100:0,125:2:65:85:0,126:3:110:85:0,127:2:80:100:0,128:2:35:85:0,129:3:60:100:0,130:2:130:100:0,131:2:20:100:0,132:2:10:100:0,133:1:0:100:0,134:1:0:80:0,135:1:0:100:0,136:2:130:90:0,137:1:0:100:0,138:3:100:100:0,139:1:0:90:0,140:2:15:85:0,141:2:80:100:0,142:1:0:75:0,143:2:140:90:0,144:1:0:100:0,145:3:40:100:0,146:2:70:100:0,147:1:0:100:0,148:1:0:100:0,149:3:0:100:0,150:1:0:100:0,151:1:0:100:0,152:2:100:90:0,153:2:250:100:0,154:2:18:80:0,155:2:50:90:0,156:1:0:100:0,157:2:75:90:0,158:2:80:90:0,159:1:0:100:0,160:1:0:100:0,161:3:80:100:0,162:2:0:90:0,163:2:70:100:0,164:1:0:100:0,165:2:50:100:0,166:1:0:100:0,167:2:10:90:0,168:2:60:100:0,169:1:0:100:0,170:1:0:100:0,171:1:0:100:0,172:2:60:100:0,173:3:50:100:0,174:1:0:100:0,175:2:0:100:0,176:1:0:100:0,177:3:100:95:0,178:1:0:100:0,179:2:0:100:0,180:1:0:100:0,181:3:40:100:0,182:1:0:100:4,183:2:40:100:1,184:1:0:100:0,185:2:60:100:0,186:1:0:75:0,187:1:0:100:0,188:3:90:100:0,189:3:20:100:0,190:3:65:85:0,191:1:0:100:0,192:3:120:50:0,193:1:0:100:0,194:1:0:100:0,195:1:0:100:0,196:3:55:95:0,197:1:0:100:4,198:2:25:90:0,199:1:0:100:0,200:2:120:100:0,201:1:0:100:0,202:3:75:100:0,203:1:0:100:4,204:1:0:100:0,205:2:30:90:0,206:2:40:100:0,207:1:0:85:0,208:1:0:100:0,209:2:65:100:0,210:2:40:95:0,211:2:70:90:0,212:1:0:100:0,213:1:0:100:0,214:1:0:100:0,215:1:0:100:0,216:2:0:100:0,217:2:0:90:0,218:2:0:100:0,219:1:0:100:0,220:1:0:100:0,221:2:100:95:0,222:2:0:100:0,223:2:100:50:0,224:2:120:85:0,225:3:60:100:0,226:1:0:100:0,227:1:0:100:0,228:2:40:100:0,229:2:50:100:0,230:1:0:100:0,231:2:100:75:0,232:2:50:95:0,233:2:70:100:-1,234:1:0:100:0,235:1:0:100:0,236:1:0:100:0,237:3:60:100:0,238:2:100:80:0,239:3:40:100:0,240:1:0:100:0,241:1:0:100:0,242:2:80:100:0,243:3:0:100:-5,244:1:0:100:0,245:2:80:100:2,246:3:60:100:0,247:3:80:100:0,248:3:120:100:0,249:2:40:100:0,250:3:35:85:0,251:2:0:100:0,252:2:40:100:3,253:3:90:100:0,254:1:0:100:0,255:3:0:100:0,256:1:0:100:0,257:3:95:90:0,258:1:0:100:0,259:1:0:100:0,260:1:0:100:0,261:1:0:85:0,262:1:0:100:0,263:2:70:100:0,264:2:150:100:-3,265:2:70:100:0,266:1:0:100:2,267:1:0:100:0,268:1:0:100:0,269:1:0:100:0,270:1:0:100:5,271:1:0:100:0,272:1:0:100:0,273:1:0:100:0,274:1:0:100:0,275:1:0:100:0,276:2:120:100:0,277:1:0:100:4,278:1:0:100:0,279:2:60:100:-4,280:2:75:100:0,281:1:0:100:0,282:2:65:100:0,283:2:0:100:0,284:3:150:100:0,285:1:0:100:0,286:1:0:100:0,287:1:0:100:0,288:1:0:100:0,289:1:0:100:4,290:2:70:100:0,291:2:80:100:0,292:2:15:100:0,293:1:0:100:0,294:1:0:100:0,295:3:95:100:0,296:3:95:100:0,297:1:0:100:0,298:1:0:100:0,299:2:85:90:0,300:1:0:100:0,301:2:30:90:0,302:2:60:100:0,303:1:0:100:0,304:3:90:100:0,305:2:50:100:0,306:2:75:95:0,307:3:150:90:0,308:3:150:90:0,309:2:90:90:0,310:2:30:100:0,311:3:50:100:0,312:1:0:100:0,313:1:0:100:0,314:3:60:95:0,315:3:130:90:0,316:1:0:100:0,317:2:60:95:0,318:3:60:100:0,319:1:0:85:0,320:1:0:55:0,321:1:0:100:0,322:1:0:100:0,323:3:150:100:0,324:3:75:100:0,325:2:60:100:0,326:3:80:100:0,327:2:85:90:0,328:2:35:85:0,329:3:0:30:0,330:3:90:85:0,331:2:25:100:0,332:2:60:100:0,333:2:25:100:0,334:1:0:100:0,335:1:0:100:0,336:1:0:100:0,337:2:80:100:0,338:3:150:90:0,339:1:0:100:0,340:2:85:85:0,341:3:55:95:0,342:2:50:100:0,343:2:60:100:0,344:2:120:100:0,345:3:60:100:0,346:1:0:100:0,347:1:0:100:0,348:2:90:100:0,349:1:0:100:0,350:2:25:90:0,351:3:60:100:0,352:3:60:100:0,353:3:140:100:0,354:3:140:90:0,355:1:0:100:0,356:1:0:100:0,357:1:0:100:0,358:2:70:100:0,359:2:100:90:0,360:2:0:100:0,361:1:0:100:0,362:3:65:100:0,363:2:0:100:0,364:2:30:100:2,365:2:60:100:0,366:1:0:100:0,367:1:0:100:0,368:2:0:100:0,369:2:70:100:0,370:2:120:100:0,371:2:50:100:0,372:2:60:100:0,373:1:0:100:0,374:2:0:100:0,375:1:0:100:0,376:3:0:100:0,377:1:0:100:0,378:3:0:100:0,379:1:0:100:0,380:1:0:100:0,381:1:0:100:0,382:1:0:100:0,383:1:0:100:0,384:1:0:100:0,385:1:0:100:0,386:2:0:100:0,387:2:140:100:0,388:1:0:100:0,389:2:70:100:1,390:1:0:100:0,391:1:0:100:0,392:1:0:100:0,393:1:0:100:0,394:2:120:100:0,395:2:60:100:0,396:3:80:100:0,397:1:0:100:0,398:2:80:100:0,399:3:80:100:0,400:2:70:100:0,401:2:90:90:0,402:2:80:100:0,403:3:75:95:0,404:2:80:100:0,405:3:90:100:0,406:3:85:100:0,407:2:100:75:0,408:3:80:100:0,409:2:75:100:0,410:3:40:100:1,411:3:120:70:0,412:3:90:100:0,413:2:120:100:0,414:3:90:100:0,415:1:0:100:0,416:2:150:90:0,417:1:0:100:0,418:2:40:100:1,419:2:60:100:-4,420:2:40:100:1,421:2:70:100:0,422:2:65:95:0,423:2:65:95:0,424:2:65:95:0,425:2:40:100:1,426:3:65:85:0,427:2:70:100:0,428:2:80:90:0,429:3:65:85:0,430:3:80:100:0,431:2:90:85:0,432:1:0:100:0,433:1:0:100:-7,434:3:130:90:0,435:3:80:100:0,436:3:80:100:0,437:3:130:90:0,438:2:120:85:0,439:2:150:90:0,440:2:70:100:0,441:2:120:80:0,442:2:80:100:0,443:2:60:100:0,444:2:100:80:0,445:1:0:100:0,446:1:0:100:0,447:3:0:100:0,448:3:65:100:0,449:3:100:100:0,450:2:60:100:0,451:3:50:90:0,452:2:120:100:0,453:2:40:100:1,454:2:90:100:0,455:1:0:100:0,456:1:0:100:0,457:2:150:80:0,458:2:35:90:0,459:3:150:90:0,460:3:100:95:0,461:1:0:100:0,462:2:0:100:0,463:3:100:75:0,464:1:0:50:0,465:3:120:85:0,466:3:60:100:0,467:2:120:100:0,468:1:0:100:0,469:1:0:100:3,470:1:0:100:0,471:1:0:100:0,472:1:0:100:0,473:3:80:100:0,474:3:65:100:0,475:1:0:100:0,476:1:0:100:2,477:1:0:100:0,478:1:0:100:0,479:2:50:100:0,480:2:60:100:0,481:3:70:100:0,482:3:95:100:0,483:1:0:100:0,484:2:0:100:0,485:3:120:100:0,486:3:0:100:0,487:1:0:100:0,488:2:50:100:0,489:1:0:100:0,490:2:65:100:0,491:3:40:100:0,492:2:95:100:0,493:1:0:100:0,494:1:0:100:0,495:1:0:100:0,496:3:60:100:0,497:3:40:100:0,498:2:70:100:0,499:3:50:100:0,500:3:20:100:0,501:1:0:100:3,502:1:0:100:2,503:3:80:100:0,504:1:0:100:0,505:1:0:100:0,506:3:65:100:0,507:2:60:100:0,508:1:0:100:0,509:2:60:90:-6,510:3:60:100:0,511:1:0:100:0,512:2:55:100:0,513:1:0:100:0,514:2:70:100:0,515:3:0:100:0,516:1:0:100:0,517:3:100:50:0,518:3:80:100:0,519:3:80:100:0,520:3:80:100:0,521:3:70:100:0,522:3:50:100:0,523:2:60:100:0,524:3:60:90:0,525:2:60:90:-6,526:1:0:100:0,527:3:55:95:0,528:2:90:100:0,529:2:80:95:0,530:2:40:90:0,531:2:60:100:0,532:2:75:100:0,533:2:90:100:0,534:2:75:95:0,535:2:0:100:0,536:3:65:90:0,537:2:65:100:0,538:1:0:100:0,539:3:85:95:0,540:3:100:100:0,541:2:25:85:0,542:3:110:70:0,543:2:120:100:0,544:2:50:85:0,545:3:100:100:0,546:3:120:100:0,547:3:75:100:0,548:3:85:100:0,549:3:65:95:0,550:2:130:85:0,551:3:130:85:0,552:3:80:100:0,553:2:140:90:0,554:3:140:90:0,555:3:55:95:0,556:2:85:90:0,557:2:180:95:0,558:3:100:100:0,559:2:100:100:0,560:2:100:95:0,561:1:0:100:0,562:3:120:90:0,563:1:0:100:0,564:1:0:100:0,565:2:50:100:0,566:2:90:100:0,567:1:0:100:0,568:1:0:100:0,569:1:0:100:1,570:3:65:100:0,571:1:0:100:0,572:2:90:100:0,573:3:70:100:0,574:3:40:100:0,575:1:0:100:0,576:1:0:100:0,577:3:50:100:0,578:1:0:100:3,579:1:0:100:0,580:1:0:100:0,581:1:0:100:0,582:1:0:100:0,583:2:90:90:0,584:3:40:100:0,585:3:95:100:0,586:3:140:100:0,587:1:0:100:0,588:1:0:100:4,589:1:0:100:0,590:1:0:100:0,591:2:100:95:0,592:3:110:95:0,593:3:80:100:0,594:3:15:100:1,595:3:75:100:0,596:1:0:100:4,597:1:0:100:0,598:1:0:100:0,599:1:0:100:0,600:1:0:100:1,601:1:0:100:0,602:1:0:100:0,603:1:0:100:0,604:1:0:100:0,605:3:80:100:0,606:1:0:100:0,607:1:0:100:0,608:1:0:100:1,609:2:20:100:0,610:2:40:100:0,611:3:20:100:0,612:2:40:100:0,613:3:80:100:0,614:2:90:100:0,615:2:90:100:0,616:2:90:100:0,617:3:140:90:0,618:3:110:85:0,619:2:120:85:0,620:2:120:100:0,621:2:100:100:0,622:2:0:100:0,623:3:0:100:0,624:2:0:100:0,625:3:0:100:0,626:2:0:100:0,627:3:0:100:0,628:2:0:100:0,629:3:0:100:0,630:2:0:100:0,631:3:0:100:0,632:2:0:100:0,633:3:0:100:0,634:2:0:100:0,635:3:0:100:0,636:2:0:100:0,637:3:0:100:0,638:2:0:100:0,639:3:0:100:0,640:2:0:100:0,641:3:0:100:0,642:2:0:100:0,643:3:0:100:0,644:2:0:100:0,645:3:0:100:0,646:2:0:100:0,647:3:0:100:0,648:2:0:100:0,649:3:0:100:0,650:2:0:100:0,651:3:0:100:0,652:2:0:100:0,653:3:0:100:0,654:2:0:100:0,655:3:0:100:0,656:2:0:100:0,657:3:0:100:0,658:2:210:100:0,659:1:0:100:0,660:2:90:100:2,661:1:0:100:4,662:2:80:100:0,663:2:85:100:0,664:3:90:100:0,665:2:100:90:0,666:1:0:100:0,667:2:95:95:0,668:1:0:100:0,669:2:125:100:0,670:2:40:100:0,671:1:0:100:3,672:1:0:100:0,673:1:0:100:0,674:1:0:100:0,675:2:80:100:0,676:3:90:100:0,677:2:80:100:0,678:1:0:100:0,679:2:80:100:0,680:2:80:100:0,681:2:20:100:0,682:3:130:100:0,683:1:0:100:0,684:2:70:100:0,685:1:0:100:0,686:3:90:100:0,687:3:100:100:0,688:2:70:100:0,689:1:0:100:0,690:2:100:100:-3,691:3:110:100:0,692:2:90:100:0,693:2:60:100:0,694:1:0:100:0,695:2:180:100:0,696:2:180:100:0,697:3:195:100:0,698:3:0:100:0,699:2:195:100:0,700:3:175:100:0,701:2:210:100:0,702:1:0:100:0,703:3:185:100:0,704:3:150:100:-3,705:3:130:90:0,706:2:85:100:0,707:2:75:100:0,708:2:85:100:0,709:2:40:100:1,710:2:85:100:0,711:3:160:100:0,712:2:90:100:0,713:2:100:100:0,714:3:100:100:0,715:1:0:100:0,716:2:80:100:0,717:3:0:90:0,718:2:120:100:0,719:3:195:100:0,720:3:150:100:0,721:2:100:100:0,722:3:100:100:0,723:3:200:100:0,724:2:200:100:0,725:3:200:100:0,726:2:190:100:0,727:2:190:100:0,728:3:185:100:0,729:2:80:100:2,730:3:90:100:0,731:2:90:95:0,732:3:0:100:0,733:3:60:100:0,734:3:60:100:0,735:2:60:100:0,736:3:80:95:0,737:3:80:95:0,738:2:100:90:0,739:3:100:90:0,740:3:120:85:0,741:2:0:100:0,742:2:60:100:0,743:1:0:100:4,744:3:100:100:0,745:3:80:100:0,746:2:80:100:0,747:1:0:100:0,748:1:0:100:0,749:1:0:100:0,750:1:0:100:0,751:2:50:100:0,752:1:0:100:0,753:1:0:100:0,754:2:85:100:0,755:2:85:100:0,756:1:0:100:0,757:2:100:100:0,758:2:10:100:0,759:2:10:100:0,760:2:10:100:0,761:2:10:100:0,762:2:10:100:0,763:2:10:100:0,764:2:10:100:0,765:2:10:100:0,766:2:10:100:0,767:2:10:100:0,768:2:10:100:0,769:2:10:100:0,770:2:10:100:0,771:2:10:100:0,772:2:10:100:0,773:2:10:100:0,774:2:10:100:0,775:1:0:100:0,776:2:80:100:0,777:1:0:100:0,778:2:80:100:0,779:2:35:100:0,780:2:120:90:0,781:2:100:100:0,782:2:100:100:0,783:2:110:100:0,784:2:60:100:0,785:2:40:100:0,786:3:80:100:0,787:3:80:100:0,788:2:80:100:0,789:2:75:100:0,790:3:90:95:0,791:1:0:100:0,792:1:0:100:4,793:2:80:100:0,794:2:150:100:0,795:3:160:90:0,796:3:140:95:0,797:3:80:100:0,798:2:130:100:0,799:2:25:90:0,800:3:120:90:0,801:3:90:100:0,802:3:100:100:0,803:2:55:100:0,804:3:70:100:0,805:3:50:100:0,806:2:70:90:0,807:3:70:100:0,808:2:75:100:0,809:2:110:90:0,810:1:0:100:0,811:1:0:100:0,812:2:60:100:0,813:2:20:90:0,814:2:40:90:0,815:3:70:100:0,816:1:0:100:0,817:2:75:100:0,818:2:25:100:0,819:3:80:90:0,820:3:150:100:0,821:3:90:100:0,822:3:90:100:0,823:2:90:100:0,824:2:120:100:0,825:3:120:100:0,826:3:80:100:0,827:2:80:100:0,828:2:70:90:0,829:1:0:100:0,830:2:65:90:0,831:3:100:80:0,832:3:70:90:0,833:2:120:100:0,834:2:120:100:0,835:3:150:95:0,836:2:100:85:0,837:1:0:100:0,838:2:120:100:0,839:2:60:100:0,840:3:80:100:0,841:3:75:100:0,842:1:0:100:0,843:2:90:100:0,844:3:60:100:0,845:2:65:90:0,846:3:100:80:0,847:3:100:80:0,848:3:100:80:0,849:1:0:100:0,850:1:0:100:0,851:3:80:100:0,852:1:0:100:4,853:2:120:90:0,854:2:50:100:0,855:3:80:100:0,856:2:80:100:0,857:2:60:100:1,858:1:0:100:0,859:2:100:100:0,860:2:20:90:0,861:2:80:100:0,862:2:120:100:0,863:1:0:100:0,864:2:40:100:0,865:2:30:95:0,866:2:30:100:0,867:1:0:100:0,868:1:0:100:0,869:2:85:100:0,870:2:70:100:0,871:3:80:100:0,872:2:80:100:0,873:2:90:100:0,874:3:120:100:0,875:2:80:100:0,876:3:80:100:0,877:3:1:90:0,878:2:100:100:0,879:3:100:100:0,880:1:0:100:0,881:1:0:100:0,882:1:0:100:0,883:1:0:100:0,884:2:50:100:0,885:2:50:100:0,886:3:50:100:0,887:2:100:100:0,888:3:40:100:0,889:2:50:100:0,890:3:120:100:0,891:2:90:100:0,892:2:120:100:0,893:2:160:100:0,894:2:1:100:0,895:2:70:100:0,896:2:80:100:0,897:2:80:100:0,898:2:100:100:0,899:2:100:100:0,900:2:100:100:0,901:3:140:100:0,902:3:80:90:0,903:3:60:85:0,904:2:100:100:0,905:3:130:100:0,906:3:120:100:0,907:3:80:100:0,908:1:0:0:4,909:3:70:100:1,910:2:95:100:0,911:3:50:0:0,912:2:0:100:0,913:1:0:0:0,914:3:80:100:0,915:2:75:100:0,916:2:100:95:0,917:3:75:100:0,918:2:65:100:3,919:3:100:100:0,920:3:100:100:0".Split(',').Select(x=>x.Split(':')).ToDictionary(x=>int.Parse(x[0]),x=>(int.Parse(x[1]),int.Parse(x[2]),int.Parse(x[3]),int.Parse(x[4])));
 static readonly Dictionary<int,int[]> Evolutions="1:2,2:3,4:5,5:6,7:8,8:9,10:11,11:12,13:14,14:15,16:17,17:18,19:20,21:22,23:24,172:25,25:26,27:28,29:30,30:31,32:33,33:34,173:35,35:36,37:38,174:39,39:40,41:42,43:44,44:45,46:47,48:49,50:51,52:53,54:55,56:57,58:59,60:61,61:62,63:64,64:65,66:67,67:68,69:70,70:71,72:73,74:75,75:76,77:78,79:80,81:82,84:85,86:87,88:89,90:91,92:93,93:94,96:97,98:99,100:101,102:103,104:105,236:106,236:107,109:110,111:112,440:113,116:117,118:119,120:121,439:122,238:124,239:125,240:126,129:130,133:134,133:135,133:136,138:139,140:141,446:143,147:148,148:149,152:153,153:154,155:156,156:157,158:159,159:160,161:162,163:164,165:166,167:168,42:169,170:171,175:176,177:178,179:180,180:181,44:182,298:183,183:184,438:185,61:186,187:188,188:189,191:192,194:195,133:196,133:197,79:199,360:202,204:205,95:208,209:210,123:212,216:217,218:219,220:221,223:224,458:226,228:229,117:230,231:232,137:233,236:237,113:242,246:247,247:248,252:253,253:254,255:256,256:257,258:259,259:260,261:262,263:264,265:266,266:267,265:268,268:269,270:271,271:272,273:274,274:275,276:277,278:279,280:281,281:282,283:284,285:286,287:288,288:289,290:291,290:292,293:294,294:295,296:297,300:301,304:305,305:306,307:308,309:310,406:315,316:317,318:319,320:321,322:323,325:326,328:329,329:330,331:332,333:334,339:340,341:342,343:344,345:346,347:348,349:350,353:354,355:356,433:358,361:362,363:364,364:365,366:367,366:368,371:372,372:373,374:375,375:376,387:388,388:389,390:391,391:392,393:394,394:395,396:397,397:398,399:400,401:402,403:404,404:405,315:407,408:409,410:411,412:413,412:414,415:416,418:419,420:421,422:423,190:424,425:426,427:428,200:429,198:430,431:432,434:435,436:437,443:444,444:445,447:448,449:450,451:452,453:454,456:457,459:460,215:461,82:462,108:463,112:464,114:465,125:466,126:467,176:468,193:469,133:470,133:471,207:472,221:473,233:474,281:475,299:476,356:477,361:478,495:496,496:497,498:499,499:500,501:502,502:503,504:505,506:507,507:508,509:510,511:512,513:514,515:516,517:518,519:520,520:521,522:523,524:525,525:526,527:528,529:530,532:533,533:534,535:536,536:537,540:541,541:542,543:544,544:545,546:547,548:549,551:552,552:553,554:555,557:558,559:560,562:563,564:565,566:567,568:569,570:571,572:573,574:575,575:576,577:578,578:579,580:581,582:583,583:584,585:586,588:589,590:591,592:593,595:596,597:598,599:600,600:601,602:603,603:604,605:606,607:608,608:609,610:611,611:612,613:614,616:617,619:620,622:623,624:625,627:628,629:630,633:634,634:635,636:637,650:651,651:652,653:654,654:655,656:657,657:658,659:660,661:662,662:663,664:665,665:666,667:668,669:670,670:671,672:673,674:675,677:678,679:680,680:681,682:683,684:685,686:687,688:689,690:691,692:693,694:695,696:697,698:699,133:700,704:705,705:706,708:709,710:711,712:713,714:715,722:723,723:724,725:726,726:727,728:729,729:730,731:732,732:733,734:735,736:737,737:738,739:740,742:743,744:745,747:748,749:750,751:752,753:754,755:756,757:758,759:760,761:762,762:763,767:768,769:770,772:773,782:783,783:784,789:790,790:791,790:792,803:804,808:809,810:811,811:812,813:814,814:815,816:817,817:818,819:820,821:822,822:823,824:825,825:826,827:828,829:830,831:832,833:834,835:836,837:838,838:839,840:841,840:842,843:844,846:847,848:849,850:851,852:853,854:855,856:857,857:858,859:860,860:861,264:862,52:863,222:864,83:865,122:866,562:867,868:869,872:873,878:879,885:886,886:887,891:892,234:899,123:900,217:901,550:902,215:903,211:904,906:907,907:908,909:910,910:911,912:913,913:914,915:916,917:918,919:920,921:922,922:923,924:925,926:927,928:929,929:930,932:933,933:934,935:936,935:937,938:939,940:941,942:943,944:945,946:947,948:949,951:952,953:954,955:956,957:958,958:959,960:961,963:964,965:966,969:970,971:972,974:975,57:979,194:980,203:981,206:982,625:983,996:997,997:998,999:1000,840:1011,1012:1013,884:1018,1011:1019".Split(',').Select(x=>x.Split(':')).GroupBy(x=>int.Parse(x[0])).ToDictionary(g=>g.Key,g=>g.Select(x=>int.Parse(x[1])).ToArray());
 static bool CanEvolve(PKM p,SaveFile s)=>Evolutions.TryGetValue(p.Species,out var next)&&next.Any(x=>s.Personal.IsSpeciesInGame((ushort)x));
 static double AbilityScore(PKM p){var a=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int ph=a.Count(x=>Data[x].Cat==2),sp=a.Count(x=>Data[x].Cat==3),at=ph+sp;return p.Ability switch{62 when ph>=2=>25,90=>22,98 when at>0=>24,101=>a.Count(x=>Data[x].Cat>1&&Data[x].Pow>0&&Data[x].Pow<=60)*10,91 when at>0=>15,125 when at>=2=>15,5=>10,144=>14,26=>8,_=>0};}
 static void SetMoveRecord(PKM p,ushort m){
 if(p is ITechRecord r&&p.Context is EntityContext.Gen8 or EntityContext.Gen9){var permit=r.Permit;int j=permit.RecordPermitIndexes.IndexOf(m);if(j>=0&&j<permit.RecordCountUsed&&permit.IsRecordPermitted(j))r.SetMoveRecordFlag(j,true);}
 if(p is PA8&&p is IMoveShop8Mastery la){var permit=la.Permit;int j=permit.RecordPermitIndexes.IndexOf(m);if(j>=0&&j<permit.RecordCountUsed&&permit.IsRecordPermitted(j))la.SetPurchasedRecordFlag(j,true);}
 }
 static readonly HashSet<int> Generic=new(){268,234,275,270,220,287,297,640};
 static readonly HashSet<int> Setup=new(){14,97,104,106,110,112,116,133,151,159,164,187,200,254,268,322,334,339,347,349,397,417,433,455,468,475,483,489,504,526,538,574,602,659,673,694,741,747,775,800,811,837,852,872,873,887,889,900};
 static readonly HashSet<int> Recovery=new(){105,135,156,208,234,235,236,273,303,355,456,461,659,668,803,849};
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Same(PKM p,PKM o)=>p.Species==o.Species&&p.Form==o.Form&&p.Gender==o.Gender&&p.ID32==o.ID32&&p.OriginalTrainerName==o.OriginalTrainerName&&p.OriginalTrainerGender==o.OriginalTrainerGender&&p.Language==o.Language&&p.Version==o.Version&&p.PID==o.PID&&p.EncryptionConstant==o.EncryptionConstant&&p.Nature==o.Nature&&p.CurrentLevel==o.CurrentLevel&&p.MetLevel==o.MetLevel&&p.IsShiny==o.IsShiny&&p.IV_HP==o.IV_HP&&p.IV_ATK==o.IV_ATK&&p.IV_DEF==o.IV_DEF&&p.IV_SPA==o.IV_SPA&&p.IV_SPD==o.IV_SPD&&p.IV_SPE==o.IV_SPE;
 static double MoveScore(PKM p,ushort m,bool phys){
  if(m==0||!Data.TryGetValue(m,out var d)||MoveInfo.IsDummiedMove(p,m))return 0;
  if(d.Cat==1)return Recovery.Contains(m)?48:Setup.Contains(m)?43:22;
  double power=d.Pow==0?38:d.Pow;double stab=MoveInfo.GetType(m,p.Context)==p.PersonalInfo.Type1||MoveInfo.GetType(m,p.Context)==p.PersonalInfo.Type2?1.35:1;
  double role=(phys==(d.Cat==2))?1:0.64;
  if(p.Context!=EntityContext.Gen9a&&p.Ability==101&&power<=60)power*=1.5;
  if(p.Context!=EntityContext.Gen9a&&p.Ability==91&&stab>1)stab=1.6;
  return power*d.Acc/100.0*stab*role/2+Math.Max(0,d.Priority)*9;
 }
 static double Score(PKM p,bool phys){
  var m=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)&&!MoveInfo.IsDummiedMove(p,x)).ToArray();
  var a=m.Where(x=>Data[x].Cat>1).ToArray();int st=m.Length-a.Length;
  return m.Sum(x=>MoveScore(p,x,phys))+a.Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count()*12-Math.Max(0,st-2)*20+(a.Length==0?-45:0);
 }
 static string Spread(PKM p)=>$"{p.EV_HP},{p.EV_ATK},{p.EV_DEF},{p.EV_SPA},{p.EV_SPD},{p.EV_SPE}";
 static IEnumerable<int> Items(PKM p,bool phys,SaveFile save){
  if(p.Context is EntityContext.Gen7b or EntityContext.Gen8a)yield break;
  if(!Generic.Contains(p.HeldItem)&&p.HeldItem!=0){yield return p.HeldItem;yield break;}
  var a=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int st=a.Count(x=>Data[x].Cat==1),atk=a.Length-st,types=a.Where(x=>Data[x].Cat>1).Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count();
  bool za=p.Context==EntityContext.Gen9a;
  if(!za&&CanEvolve(p,save)&&p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD>=155)yield return 538;
  if(p.Species==25)yield return 236;
  if(p.Species is 104 or 105)yield return 258;
  if(p.Species is 83 or 865)yield return 259;
  if(p.Species is 380 or 381)yield return 225;
  if(!za&&p.Ability==62&&phys&&atk>0)yield return 273;
  if(!za&&p.Ability==90)yield return 272;
  if(!za&&p.Ability==98&&atk>0)yield return 270;
  if(st==0&&atk>=3&&!za&&a.Count(x=>Data[x].Cat==(phys?2:3))>=3){yield return phys?220:297;yield return 640;}
  if(st>0&&(a.Any(x=>Recovery.Contains(x))||p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD>=220))yield return 234;
  if(atk>=3&&types>=3)yield return 268;
  if(p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD<165)yield return 275;
  if(atk>=2)yield return 270;
  yield return 234;yield return p.HeldItem;
 }
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var inv=save.Inventory;
  var learn=GameData.GetLearnSource(save.Version);var changes=new Dictionary<int,PKM>();int occupied=0,eligible=0,protectedCount=0,unknown=0,moveChanged=0,evChanged=0,natureChanged=0,itemChanged=0,tests=0,rejected=0,learnCandidates=0,suggestCandidates=0,machineCandidates=0,eggCandidates=0,tutorCandidates=0,abilityTests=0,abilityChanged=0,preEvolutionCandidates=0;
  using var log=new StreamWriter(Path.Combine(output,"builds72.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tAbility\tNatureBefore\tNatureAfter\tEVBefore\tEVAfter\tMovesBefore\tMovesAfter\tItemBefore\tItemAfter\tNativePool\tTests\tRole\tScoreBefore\tScoreAfter\tStatus\tOldHash\tNewHash\tAbilityAfter\tAbilitySlotBefore\tAbilitySlotAfter\tMachinePool\tEggPool\tTutorPool\tPreEvolutionPool\tCanEvolve");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;occupied++;var la=new LegalityAnalysis(old);if(!old.ChecksumValid||!la.Valid)throw new IOException("Baseline illegal");
   var e=la.EncounterOriginal;var p=old.Clone();
   bool phys=old.PersonalInfo.ATK+old.EV_ATK/4>=old.PersonalInfo.SPA+old.EV_SPA/4;
   string role=phys?"PHYSICAL":"SPECIAL";double before=Score(old,phys);int local=0,native=0,machine=0,egg=0,tutor=0,pre=0;string state="UNCHANGED";
   void Log(){log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{old.Ability}\t{old.StatAlignment}\t{p.StatAlignment}\t{Spread(old)}\t{Spread(p)}\t{string.Join(",",Moves(old))}\t{string.Join(",",Moves(p))}\t{old.HeldItem}\t{p.HeldItem}\t{native}\t{local}\t{role}\t{before:F2}\t{Score(p,phys):F2}\t{state}\t{H(old)}\t{H(p)}\t{p.Ability}\t{old.AbilityNumber}\t{p.AbilityNumber}\t{machine}\t{egg}\t{tutor}\t{pre}\t{CanEvolve(old,save)}");}
   if(old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||e is MysteryGift or IFixedTrainer {IsFixedTrainer:true}){protectedCount++;state="PRESERVED_SOURCE";Log();continue;}
   if(Moves(old).Any(x=>x!=0&&!Data.ContainsKey(x))){unknown++;state="PRESERVED_UNKNOWN_METADATA";Log();continue;}
   eligible++;
   var pool=new HashSet<ushort>(Moves(old).Where(x=>x!=0));Span<ushort> temp=stackalloc ushort[4];
   for(int lv=1;lv<=old.CurrentLevel;lv++){temp.Clear();learn.SetEncounterMoves(old.Species,old.Form,(byte)lv,temp);foreach(var m in temp)if(m!=0&&pool.Add(m)){native++;learnCandidates++;}}
   var evos=la.Info.EvoChainsAllGens.Get(old.Context);
   bool[] flags=new bool[2048];
   foreach(var evo in evos){
    foreach(var kind in new[]{MoveSourceType.AllMachines,MoveSourceType.SharedEggMove,MoveSourceType.AllTutors,MoveSourceType.LevelUp|MoveSourceType.Evolve|MoveSourceType.RelearnMoves}){
     Array.Clear(flags);
     learn.GetAllMoves(flags,old,evo,kind);
     for(int j=1;j<flags.Length;j++)if(flags[j]){
      if(kind==MoveSourceType.AllMachines)machine++;else if(kind==MoveSourceType.SharedEggMove)egg++;else if(kind==MoveSourceType.AllTutors)tutor++;
      if(pool.Add((ushort)j)&&evo.Species!=old.Species)pre++;
     }
    }
   }
   machineCandidates+=machine;eggCandidates+=egg;tutorCandidates+=tutor;preEvolutionCandidates+=pre;
   temp.Clear();la.GetSuggestedCurrentMoves(temp);foreach(var m in temp)if(m!=0&&pool.Add(m))suggestCandidates++;
   bool Test(PKM q){local++;tests++;q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();if(!Same(q,old)||!Valid(q,e)){rejected++;return false;}return true;}
   var ranked=pool.Where(m=>Data.ContainsKey(m)&&!MoveInfo.IsDummiedMove(old,m)).OrderByDescending(m=>MoveScore(old,m,phys)).ThenBy(m=>m).Take(24).ToArray();
   for(int round=0;round<3;round++){
    PKM? best=null;double high=Score(p,phys);var now=Moves(p);
    foreach(var m in ranked){if(now.Contains(m))continue;
     for(int j=0;j<4;j++){if(now[j]==0&&j>p.MoveCount)continue;
      var set=now.ToArray();set[j]=m;set=set.Where(x=>x!=0).Concat(Enumerable.Repeat((ushort)0,4)).Take(4).ToArray();
      var q=p.Clone();q.SetMoves(set);q.HealPP();double s=Score(q,phys);if(s<=high+0.01)continue;SetMoveRecord(q,m);if(!Test(q))continue;best=q;high=s;
     }
    }
    if(best is null)break;p=best;
   }
   var mm=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int physical=mm.Count(x=>Data[x].Cat==2),special=mm.Count(x=>Data[x].Cat==3);
   if(p is PK8 or PB8 or PK9 or PA9&&Math.Max(physical,special)>=2&&physical!=special){
    bool dir=physical>special;role=dir?"PHYSICAL":"SPECIAL";var q=p.Clone();q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;
    if(dir)q.EV_ATK=252;else q.EV_SPA=252;
    if(q.PersonalInfo.SPE>=80){q.EV_SPE=252;q.EV_HP=6;q.StatAlignment=dir?Nature.Jolly:Nature.Timid;}else{q.EV_HP=252;q.EV_DEF=6;q.StatAlignment=dir?Nature.Adamant:Nature.Modest;}
    if(Test(q))p=q;
   }
   if(p is PK8 or PB8 or PK9){
    var best=p;double high=AbilityScore(p);
    for(int slot=0;slot<3;slot++){
     if(p.Context==EntityContext.Gen8&&p.AbilityNumber==4&&slot!=2)continue;
     var q=p.Clone();q.RefreshAbility(slot);if(q.Ability==0||q.AbilityNumber==p.AbilityNumber||q.Ability==p.Ability)continue;
     abilityTests++;double score=AbilityScore(q);if(score<=high+0.01||!Test(q))continue;best=q;high=score;
    }
    p=best;
   }
   if(p.Context is not (EntityContext.Gen7b or EntityContext.Gen8a))foreach(var id in Items(p,physical>=special,save).Distinct()){
    if(id<=0||save.Version==GameVersion.ZA&&ItemStorage9ZA.IsUniqueHeldItem((ushort)id)||!inv.Pouches.Any(x=>x.CanContain((ushort)id)&&inv.IsLegal(x.Type,(ushort)id,1)))continue;
    if(id==p.HeldItem)break;var q=p.Clone();q.HeldItem=id;if(Test(q)){p=q;break;}
   }
   if(!Stored(p).SequenceEqual(Stored(old))){
    if(!Same(p,old)||!Valid(p,e))throw new IOException("Candidate");copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);
    if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;state="VERIFIED_WRITE";
    if(!Moves(old).SequenceEqual(Moves(p)))moveChanged++;if(Spread(old)!=Spread(p))evChanged++;if(old.StatAlignment!=p.StatAlignment)natureChanged++;if(old.HeldItem!=p.HeldItem)itemChanged++;if(old.AbilityNumber!=p.AbilityNumber)abilityChanged++;
   }Log();
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Slot");if(q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Readback legality");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var summary=new{occupied,eligible,protectedCount,unknown,changed=changes.Count,moveChanged,evChanged,natureChanged,itemChanged,tests,rejected,learnCandidates,suggestCandidates,machineCandidates,eggCandidates,tutorCandidates,preEvolutionCandidates,abilityTests,abilityChanged,limitation="Native evolution history and per-game machine, shared egg, tutor and level sources; bounded heuristic moves and legal ability probes; original nature, IV, PID, EC and encounter preserved. Evolution-stage heuristics from PokeAPI species data; no competitive optimality or game/HOME verification."};var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}

internal static class V73Builds
{
 static readonly Dictionary<int,(int Cat,int Pow,int Acc,int Priority)> Data="1:2:40:100:0,2:2:50:100:0,3:2:15:85:0,4:2:18:85:0,5:2:80:85:0,6:2:40:100:0,7:2:75:100:0,8:2:75:100:0,9:2:75:100:0,10:2:40:100:0,11:2:55:100:0,12:2:0:30:0,13:3:80:100:0,14:1:0:100:0,15:2:50:95:0,16:3:40:100:0,17:2:60:100:0,18:1:0:100:-6,19:2:90:95:0,20:2:15:85:0,21:2:80:75:0,22:2:45:100:0,23:2:65:100:0,24:2:30:100:0,25:2:120:75:0,26:2:100:95:0,27:2:60:85:0,28:1:0:100:0,29:2:70:100:0,30:2:65:100:0,31:2:15:85:0,32:2:0:30:0,33:2:40:100:0,34:2:85:100:0,35:2:15:90:0,36:2:90:85:0,37:2:120:100:0,38:2:120:100:0,39:1:0:100:0,40:2:15:100:0,41:2:25:100:0,42:2:25:95:0,43:1:0:100:0,44:2:60:100:0,45:1:0:100:0,46:1:0:100:-6,47:1:0:55:0,48:1:0:55:0,49:3:0:90:0,50:1:0:100:0,51:3:40:100:0,52:3:40:100:0,53:3:90:100:0,54:1:0:100:0,55:3:40:100:0,56:3:110:80:0,57:3:90:100:0,58:3:90:100:0,59:3:110:70:0,60:3:65:100:0,61:3:65:100:0,62:3:65:100:0,63:3:150:90:0,64:2:35:100:0,65:2:80:100:0,66:2:80:80:0,67:2:0:100:0,68:2:0:100:-5,69:2:0:100:0,70:2:80:100:0,71:3:20:100:0,72:3:40:100:0,73:1:0:90:0,74:1:0:100:0,75:2:55:95:0,76:3:120:100:0,77:1:0:75:0,78:1:0:75:0,79:1:0:75:0,80:3:120:100:0,81:1:0:95:0,82:3:0:100:0,83:3:35:85:0,84:3:40:100:0,85:3:90:100:0,86:1:0:90:0,87:3:110:70:0,88:2:50:90:0,89:2:100:100:0,90:2:0:30:0,91:2:80:100:0,92:1:0:90:0,93:3:50:100:0,94:3:90:100:0,95:1:0:60:0,96:1:0:100:0,97:1:0:100:0,98:2:40:100:1,99:2:20:100:0,100:1:0:100:-6,101:3:0:100:0,102:1:0:100:0,103:1:0:85:0,104:1:0:100:0,105:1:0:100:0,106:1:0:100:0,107:1:0:100:0,108:1:0:100:0,109:1:0:100:0,110:1:0:100:0,111:1:0:100:0,112:1:0:100:0,113:1:0:100:0,114:1:0:100:0,115:1:0:100:0,116:1:0:100:0,117:2:0:100:1,118:1:0:100:0,119:1:0:100:0,120:2:200:100:0,121:2:100:75:0,122:2:30:100:0,123:3:30:70:0,124:3:65:100:0,125:2:65:85:0,126:3:110:85:0,127:2:80:100:0,128:2:35:85:0,129:3:60:100:0,130:2:130:100:0,131:2:20:100:0,132:2:10:100:0,133:1:0:100:0,134:1:0:80:0,135:1:0:100:0,136:2:130:90:0,137:1:0:100:0,138:3:100:100:0,139:1:0:90:0,140:2:15:85:0,141:2:80:100:0,142:1:0:75:0,143:2:140:90:0,144:1:0:100:0,145:3:40:100:0,146:2:70:100:0,147:1:0:100:0,148:1:0:100:0,149:3:0:100:0,150:1:0:100:0,151:1:0:100:0,152:2:100:90:0,153:2:250:100:0,154:2:18:80:0,155:2:50:90:0,156:1:0:100:0,157:2:75:90:0,158:2:80:90:0,159:1:0:100:0,160:1:0:100:0,161:3:80:100:0,162:2:0:90:0,163:2:70:100:0,164:1:0:100:0,165:2:50:100:0,166:1:0:100:0,167:2:10:90:0,168:2:60:100:0,169:1:0:100:0,170:1:0:100:0,171:1:0:100:0,172:2:60:100:0,173:3:50:100:0,174:1:0:100:0,175:2:0:100:0,176:1:0:100:0,177:3:100:95:0,178:1:0:100:0,179:2:0:100:0,180:1:0:100:0,181:3:40:100:0,182:1:0:100:4,183:2:40:100:1,184:1:0:100:0,185:2:60:100:0,186:1:0:75:0,187:1:0:100:0,188:3:90:100:0,189:3:20:100:0,190:3:65:85:0,191:1:0:100:0,192:3:120:50:0,193:1:0:100:0,194:1:0:100:0,195:1:0:100:0,196:3:55:95:0,197:1:0:100:4,198:2:25:90:0,199:1:0:100:0,200:2:120:100:0,201:1:0:100:0,202:3:75:100:0,203:1:0:100:4,204:1:0:100:0,205:2:30:90:0,206:2:40:100:0,207:1:0:85:0,208:1:0:100:0,209:2:65:100:0,210:2:40:95:0,211:2:70:90:0,212:1:0:100:0,213:1:0:100:0,214:1:0:100:0,215:1:0:100:0,216:2:0:100:0,217:2:0:90:0,218:2:0:100:0,219:1:0:100:0,220:1:0:100:0,221:2:100:95:0,222:2:0:100:0,223:2:100:50:0,224:2:120:85:0,225:3:60:100:0,226:1:0:100:0,227:1:0:100:0,228:2:40:100:0,229:2:50:100:0,230:1:0:100:0,231:2:100:75:0,232:2:50:95:0,233:2:70:100:-1,234:1:0:100:0,235:1:0:100:0,236:1:0:100:0,237:3:60:100:0,238:2:100:80:0,239:3:40:100:0,240:1:0:100:0,241:1:0:100:0,242:2:80:100:0,243:3:0:100:-5,244:1:0:100:0,245:2:80:100:2,246:3:60:100:0,247:3:80:100:0,248:3:120:100:0,249:2:40:100:0,250:3:35:85:0,251:2:0:100:0,252:2:40:100:3,253:3:90:100:0,254:1:0:100:0,255:3:0:100:0,256:1:0:100:0,257:3:95:90:0,258:1:0:100:0,259:1:0:100:0,260:1:0:100:0,261:1:0:85:0,262:1:0:100:0,263:2:70:100:0,264:2:150:100:-3,265:2:70:100:0,266:1:0:100:2,267:1:0:100:0,268:1:0:100:0,269:1:0:100:0,270:1:0:100:5,271:1:0:100:0,272:1:0:100:0,273:1:0:100:0,274:1:0:100:0,275:1:0:100:0,276:2:120:100:0,277:1:0:100:4,278:1:0:100:0,279:2:60:100:-4,280:2:75:100:0,281:1:0:100:0,282:2:65:100:0,283:2:0:100:0,284:3:150:100:0,285:1:0:100:0,286:1:0:100:0,287:1:0:100:0,288:1:0:100:0,289:1:0:100:4,290:2:70:100:0,291:2:80:100:0,292:2:15:100:0,293:1:0:100:0,294:1:0:100:0,295:3:95:100:0,296:3:95:100:0,297:1:0:100:0,298:1:0:100:0,299:2:85:90:0,300:1:0:100:0,301:2:30:90:0,302:2:60:100:0,303:1:0:100:0,304:3:90:100:0,305:2:50:100:0,306:2:75:95:0,307:3:150:90:0,308:3:150:90:0,309:2:90:90:0,310:2:30:100:0,311:3:50:100:0,312:1:0:100:0,313:1:0:100:0,314:3:60:95:0,315:3:130:90:0,316:1:0:100:0,317:2:60:95:0,318:3:60:100:0,319:1:0:85:0,320:1:0:55:0,321:1:0:100:0,322:1:0:100:0,323:3:150:100:0,324:3:75:100:0,325:2:60:100:0,326:3:80:100:0,327:2:85:90:0,328:2:35:85:0,329:3:0:30:0,330:3:90:85:0,331:2:25:100:0,332:2:60:100:0,333:2:25:100:0,334:1:0:100:0,335:1:0:100:0,336:1:0:100:0,337:2:80:100:0,338:3:150:90:0,339:1:0:100:0,340:2:85:85:0,341:3:55:95:0,342:2:50:100:0,343:2:60:100:0,344:2:120:100:0,345:3:60:100:0,346:1:0:100:0,347:1:0:100:0,348:2:90:100:0,349:1:0:100:0,350:2:25:90:0,351:3:60:100:0,352:3:60:100:0,353:3:140:100:0,354:3:140:90:0,355:1:0:100:0,356:1:0:100:0,357:1:0:100:0,358:2:70:100:0,359:2:100:90:0,360:2:0:100:0,361:1:0:100:0,362:3:65:100:0,363:2:0:100:0,364:2:30:100:2,365:2:60:100:0,366:1:0:100:0,367:1:0:100:0,368:2:0:100:0,369:2:70:100:0,370:2:120:100:0,371:2:50:100:0,372:2:60:100:0,373:1:0:100:0,374:2:0:100:0,375:1:0:100:0,376:3:0:100:0,377:1:0:100:0,378:3:0:100:0,379:1:0:100:0,380:1:0:100:0,381:1:0:100:0,382:1:0:100:0,383:1:0:100:0,384:1:0:100:0,385:1:0:100:0,386:2:0:100:0,387:2:140:100:0,388:1:0:100:0,389:2:70:100:1,390:1:0:100:0,391:1:0:100:0,392:1:0:100:0,393:1:0:100:0,394:2:120:100:0,395:2:60:100:0,396:3:80:100:0,397:1:0:100:0,398:2:80:100:0,399:3:80:100:0,400:2:70:100:0,401:2:90:90:0,402:2:80:100:0,403:3:75:95:0,404:2:80:100:0,405:3:90:100:0,406:3:85:100:0,407:2:100:75:0,408:3:80:100:0,409:2:75:100:0,410:3:40:100:1,411:3:120:70:0,412:3:90:100:0,413:2:120:100:0,414:3:90:100:0,415:1:0:100:0,416:2:150:90:0,417:1:0:100:0,418:2:40:100:1,419:2:60:100:-4,420:2:40:100:1,421:2:70:100:0,422:2:65:95:0,423:2:65:95:0,424:2:65:95:0,425:2:40:100:1,426:3:65:85:0,427:2:70:100:0,428:2:80:90:0,429:3:65:85:0,430:3:80:100:0,431:2:90:85:0,432:1:0:100:0,433:1:0:100:-7,434:3:130:90:0,435:3:80:100:0,436:3:80:100:0,437:3:130:90:0,438:2:120:85:0,439:2:150:90:0,440:2:70:100:0,441:2:120:80:0,442:2:80:100:0,443:2:60:100:0,444:2:100:80:0,445:1:0:100:0,446:1:0:100:0,447:3:0:100:0,448:3:65:100:0,449:3:100:100:0,450:2:60:100:0,451:3:50:90:0,452:2:120:100:0,453:2:40:100:1,454:2:90:100:0,455:1:0:100:0,456:1:0:100:0,457:2:150:80:0,458:2:35:90:0,459:3:150:90:0,460:3:100:95:0,461:1:0:100:0,462:2:0:100:0,463:3:100:75:0,464:1:0:50:0,465:3:120:85:0,466:3:60:100:0,467:2:120:100:0,468:1:0:100:0,469:1:0:100:3,470:1:0:100:0,471:1:0:100:0,472:1:0:100:0,473:3:80:100:0,474:3:65:100:0,475:1:0:100:0,476:1:0:100:2,477:1:0:100:0,478:1:0:100:0,479:2:50:100:0,480:2:60:100:0,481:3:70:100:0,482:3:95:100:0,483:1:0:100:0,484:2:0:100:0,485:3:120:100:0,486:3:0:100:0,487:1:0:100:0,488:2:50:100:0,489:1:0:100:0,490:2:65:100:0,491:3:40:100:0,492:2:95:100:0,493:1:0:100:0,494:1:0:100:0,495:1:0:100:0,496:3:60:100:0,497:3:40:100:0,498:2:70:100:0,499:3:50:100:0,500:3:20:100:0,501:1:0:100:3,502:1:0:100:2,503:3:80:100:0,504:1:0:100:0,505:1:0:100:0,506:3:65:100:0,507:2:60:100:0,508:1:0:100:0,509:2:60:90:-6,510:3:60:100:0,511:1:0:100:0,512:2:55:100:0,513:1:0:100:0,514:2:70:100:0,515:3:0:100:0,516:1:0:100:0,517:3:100:50:0,518:3:80:100:0,519:3:80:100:0,520:3:80:100:0,521:3:70:100:0,522:3:50:100:0,523:2:60:100:0,524:3:60:90:0,525:2:60:90:-6,526:1:0:100:0,527:3:55:95:0,528:2:90:100:0,529:2:80:95:0,530:2:40:90:0,531:2:60:100:0,532:2:75:100:0,533:2:90:100:0,534:2:75:95:0,535:2:0:100:0,536:3:65:90:0,537:2:65:100:0,538:1:0:100:0,539:3:85:95:0,540:3:100:100:0,541:2:25:85:0,542:3:110:70:0,543:2:120:100:0,544:2:50:85:0,545:3:100:100:0,546:3:120:100:0,547:3:75:100:0,548:3:85:100:0,549:3:65:95:0,550:2:130:85:0,551:3:130:85:0,552:3:80:100:0,553:2:140:90:0,554:3:140:90:0,555:3:55:95:0,556:2:85:90:0,557:2:180:95:0,558:3:100:100:0,559:2:100:100:0,560:2:100:95:0,561:1:0:100:0,562:3:120:90:0,563:1:0:100:0,564:1:0:100:0,565:2:50:100:0,566:2:90:100:0,567:1:0:100:0,568:1:0:100:0,569:1:0:100:1,570:3:65:100:0,571:1:0:100:0,572:2:90:100:0,573:3:70:100:0,574:3:40:100:0,575:1:0:100:0,576:1:0:100:0,577:3:50:100:0,578:1:0:100:3,579:1:0:100:0,580:1:0:100:0,581:1:0:100:0,582:1:0:100:0,583:2:90:90:0,584:3:40:100:0,585:3:95:100:0,586:3:140:100:0,587:1:0:100:0,588:1:0:100:4,589:1:0:100:0,590:1:0:100:0,591:2:100:95:0,592:3:110:95:0,593:3:80:100:0,594:3:15:100:1,595:3:75:100:0,596:1:0:100:4,597:1:0:100:0,598:1:0:100:0,599:1:0:100:0,600:1:0:100:1,601:1:0:100:0,602:1:0:100:0,603:1:0:100:0,604:1:0:100:0,605:3:80:100:0,606:1:0:100:0,607:1:0:100:0,608:1:0:100:1,609:2:20:100:0,610:2:40:100:0,611:3:20:100:0,612:2:40:100:0,613:3:80:100:0,614:2:90:100:0,615:2:90:100:0,616:2:90:100:0,617:3:140:90:0,618:3:110:85:0,619:2:120:85:0,620:2:120:100:0,621:2:100:100:0,622:2:0:100:0,623:3:0:100:0,624:2:0:100:0,625:3:0:100:0,626:2:0:100:0,627:3:0:100:0,628:2:0:100:0,629:3:0:100:0,630:2:0:100:0,631:3:0:100:0,632:2:0:100:0,633:3:0:100:0,634:2:0:100:0,635:3:0:100:0,636:2:0:100:0,637:3:0:100:0,638:2:0:100:0,639:3:0:100:0,640:2:0:100:0,641:3:0:100:0,642:2:0:100:0,643:3:0:100:0,644:2:0:100:0,645:3:0:100:0,646:2:0:100:0,647:3:0:100:0,648:2:0:100:0,649:3:0:100:0,650:2:0:100:0,651:3:0:100:0,652:2:0:100:0,653:3:0:100:0,654:2:0:100:0,655:3:0:100:0,656:2:0:100:0,657:3:0:100:0,658:2:210:100:0,659:1:0:100:0,660:2:90:100:2,661:1:0:100:4,662:2:80:100:0,663:2:85:100:0,664:3:90:100:0,665:2:100:90:0,666:1:0:100:0,667:2:95:95:0,668:1:0:100:0,669:2:125:100:0,670:2:40:100:0,671:1:0:100:3,672:1:0:100:0,673:1:0:100:0,674:1:0:100:0,675:2:80:100:0,676:3:90:100:0,677:2:80:100:0,678:1:0:100:0,679:2:80:100:0,680:2:80:100:0,681:2:20:100:0,682:3:130:100:0,683:1:0:100:0,684:2:70:100:0,685:1:0:100:0,686:3:90:100:0,687:3:100:100:0,688:2:70:100:0,689:1:0:100:0,690:2:100:100:-3,691:3:110:100:0,692:2:90:100:0,693:2:60:100:0,694:1:0:100:0,695:2:180:100:0,696:2:180:100:0,697:3:195:100:0,698:3:0:100:0,699:2:195:100:0,700:3:175:100:0,701:2:210:100:0,702:1:0:100:0,703:3:185:100:0,704:3:150:100:-3,705:3:130:90:0,706:2:85:100:0,707:2:75:100:0,708:2:85:100:0,709:2:40:100:1,710:2:85:100:0,711:3:160:100:0,712:2:90:100:0,713:2:100:100:0,714:3:100:100:0,715:1:0:100:0,716:2:80:100:0,717:3:0:90:0,718:2:120:100:0,719:3:195:100:0,720:3:150:100:0,721:2:100:100:0,722:3:100:100:0,723:3:200:100:0,724:2:200:100:0,725:3:200:100:0,726:2:190:100:0,727:2:190:100:0,728:3:185:100:0,729:2:80:100:2,730:3:90:100:0,731:2:90:95:0,732:3:0:100:0,733:3:60:100:0,734:3:60:100:0,735:2:60:100:0,736:3:80:95:0,737:3:80:95:0,738:2:100:90:0,739:3:100:90:0,740:3:120:85:0,741:2:0:100:0,742:2:60:100:0,743:1:0:100:4,744:3:100:100:0,745:3:80:100:0,746:2:80:100:0,747:1:0:100:0,748:1:0:100:0,749:1:0:100:0,750:1:0:100:0,751:2:50:100:0,752:1:0:100:0,753:1:0:100:0,754:2:85:100:0,755:2:85:100:0,756:1:0:100:0,757:2:100:100:0,758:2:10:100:0,759:2:10:100:0,760:2:10:100:0,761:2:10:100:0,762:2:10:100:0,763:2:10:100:0,764:2:10:100:0,765:2:10:100:0,766:2:10:100:0,767:2:10:100:0,768:2:10:100:0,769:2:10:100:0,770:2:10:100:0,771:2:10:100:0,772:2:10:100:0,773:2:10:100:0,774:2:10:100:0,775:1:0:100:0,776:2:80:100:0,777:1:0:100:0,778:2:80:100:0,779:2:35:100:0,780:2:120:90:0,781:2:100:100:0,782:2:100:100:0,783:2:110:100:0,784:2:60:100:0,785:2:40:100:0,786:3:80:100:0,787:3:80:100:0,788:2:80:100:0,789:2:75:100:0,790:3:90:95:0,791:1:0:100:0,792:1:0:100:4,793:2:80:100:0,794:2:150:100:0,795:3:160:90:0,796:3:140:95:0,797:3:80:100:0,798:2:130:100:0,799:2:25:90:0,800:3:120:90:0,801:3:90:100:0,802:3:100:100:0,803:2:55:100:0,804:3:70:100:0,805:3:50:100:0,806:2:70:90:0,807:3:70:100:0,808:2:75:100:0,809:2:110:90:0,810:1:0:100:0,811:1:0:100:0,812:2:60:100:0,813:2:20:90:0,814:2:40:90:0,815:3:70:100:0,816:1:0:100:0,817:2:75:100:0,818:2:25:100:0,819:3:80:90:0,820:3:150:100:0,821:3:90:100:0,822:3:90:100:0,823:2:90:100:0,824:2:120:100:0,825:3:120:100:0,826:3:80:100:0,827:2:80:100:0,828:2:70:90:0,829:1:0:100:0,830:2:65:90:0,831:3:100:80:0,832:3:70:90:0,833:2:120:100:0,834:2:120:100:0,835:3:150:95:0,836:2:100:85:0,837:1:0:100:0,838:2:120:100:0,839:2:60:100:0,840:3:80:100:0,841:3:75:100:0,842:1:0:100:0,843:2:90:100:0,844:3:60:100:0,845:2:65:90:0,846:3:100:80:0,847:3:100:80:0,848:3:100:80:0,849:1:0:100:0,850:1:0:100:0,851:3:80:100:0,852:1:0:100:4,853:2:120:90:0,854:2:50:100:0,855:3:80:100:0,856:2:80:100:0,857:2:60:100:1,858:1:0:100:0,859:2:100:100:0,860:2:20:90:0,861:2:80:100:0,862:2:120:100:0,863:1:0:100:0,864:2:40:100:0,865:2:30:95:0,866:2:30:100:0,867:1:0:100:0,868:1:0:100:0,869:2:85:100:0,870:2:70:100:0,871:3:80:100:0,872:2:80:100:0,873:2:90:100:0,874:3:120:100:0,875:2:80:100:0,876:3:80:100:0,877:3:1:90:0,878:2:100:100:0,879:3:100:100:0,880:1:0:100:0,881:1:0:100:0,882:1:0:100:0,883:1:0:100:0,884:2:50:100:0,885:2:50:100:0,886:3:50:100:0,887:2:100:100:0,888:3:40:100:0,889:2:50:100:0,890:3:120:100:0,891:2:90:100:0,892:2:120:100:0,893:2:160:100:0,894:2:1:100:0,895:2:70:100:0,896:2:80:100:0,897:2:80:100:0,898:2:100:100:0,899:2:100:100:0,900:2:100:100:0,901:3:140:100:0,902:3:80:90:0,903:3:60:85:0,904:2:100:100:0,905:3:130:100:0,906:3:120:100:0,907:3:80:100:0,908:1:0:0:4,909:3:70:100:1,910:2:95:100:0,911:3:50:0:0,912:2:0:100:0,913:1:0:0:0,914:3:80:100:0,915:2:75:100:0,916:2:100:95:0,917:3:75:100:0,918:2:65:100:3,919:3:100:100:0,920:3:100:100:0".Split(',').Select(x=>x.Split(':')).ToDictionary(x=>int.Parse(x[0]),x=>(int.Parse(x[1]),int.Parse(x[2]),int.Parse(x[3]),int.Parse(x[4])));
 static readonly Dictionary<int,int[]> Evolutions="1:2,2:3,4:5,5:6,7:8,8:9,10:11,11:12,13:14,14:15,16:17,17:18,19:20,21:22,23:24,172:25,25:26,27:28,29:30,30:31,32:33,33:34,173:35,35:36,37:38,174:39,39:40,41:42,43:44,44:45,46:47,48:49,50:51,52:53,54:55,56:57,58:59,60:61,61:62,63:64,64:65,66:67,67:68,69:70,70:71,72:73,74:75,75:76,77:78,79:80,81:82,84:85,86:87,88:89,90:91,92:93,93:94,96:97,98:99,100:101,102:103,104:105,236:106,236:107,109:110,111:112,440:113,116:117,118:119,120:121,439:122,238:124,239:125,240:126,129:130,133:134,133:135,133:136,138:139,140:141,446:143,147:148,148:149,152:153,153:154,155:156,156:157,158:159,159:160,161:162,163:164,165:166,167:168,42:169,170:171,175:176,177:178,179:180,180:181,44:182,298:183,183:184,438:185,61:186,187:188,188:189,191:192,194:195,133:196,133:197,79:199,360:202,204:205,95:208,209:210,123:212,216:217,218:219,220:221,223:224,458:226,228:229,117:230,231:232,137:233,236:237,113:242,246:247,247:248,252:253,253:254,255:256,256:257,258:259,259:260,261:262,263:264,265:266,266:267,265:268,268:269,270:271,271:272,273:274,274:275,276:277,278:279,280:281,281:282,283:284,285:286,287:288,288:289,290:291,290:292,293:294,294:295,296:297,300:301,304:305,305:306,307:308,309:310,406:315,316:317,318:319,320:321,322:323,325:326,328:329,329:330,331:332,333:334,339:340,341:342,343:344,345:346,347:348,349:350,353:354,355:356,433:358,361:362,363:364,364:365,366:367,366:368,371:372,372:373,374:375,375:376,387:388,388:389,390:391,391:392,393:394,394:395,396:397,397:398,399:400,401:402,403:404,404:405,315:407,408:409,410:411,412:413,412:414,415:416,418:419,420:421,422:423,190:424,425:426,427:428,200:429,198:430,431:432,434:435,436:437,443:444,444:445,447:448,449:450,451:452,453:454,456:457,459:460,215:461,82:462,108:463,112:464,114:465,125:466,126:467,176:468,193:469,133:470,133:471,207:472,221:473,233:474,281:475,299:476,356:477,361:478,495:496,496:497,498:499,499:500,501:502,502:503,504:505,506:507,507:508,509:510,511:512,513:514,515:516,517:518,519:520,520:521,522:523,524:525,525:526,527:528,529:530,532:533,533:534,535:536,536:537,540:541,541:542,543:544,544:545,546:547,548:549,551:552,552:553,554:555,557:558,559:560,562:563,564:565,566:567,568:569,570:571,572:573,574:575,575:576,577:578,578:579,580:581,582:583,583:584,585:586,588:589,590:591,592:593,595:596,597:598,599:600,600:601,602:603,603:604,605:606,607:608,608:609,610:611,611:612,613:614,616:617,619:620,622:623,624:625,627:628,629:630,633:634,634:635,636:637,650:651,651:652,653:654,654:655,656:657,657:658,659:660,661:662,662:663,664:665,665:666,667:668,669:670,670:671,672:673,674:675,677:678,679:680,680:681,682:683,684:685,686:687,688:689,690:691,692:693,694:695,696:697,698:699,133:700,704:705,705:706,708:709,710:711,712:713,714:715,722:723,723:724,725:726,726:727,728:729,729:730,731:732,732:733,734:735,736:737,737:738,739:740,742:743,744:745,747:748,749:750,751:752,753:754,755:756,757:758,759:760,761:762,762:763,767:768,769:770,772:773,782:783,783:784,789:790,790:791,790:792,803:804,808:809,810:811,811:812,813:814,814:815,816:817,817:818,819:820,821:822,822:823,824:825,825:826,827:828,829:830,831:832,833:834,835:836,837:838,838:839,840:841,840:842,843:844,846:847,848:849,850:851,852:853,854:855,856:857,857:858,859:860,860:861,264:862,52:863,222:864,83:865,122:866,562:867,868:869,872:873,878:879,885:886,886:887,891:892,234:899,123:900,217:901,550:902,215:903,211:904,906:907,907:908,909:910,910:911,912:913,913:914,915:916,917:918,919:920,921:922,922:923,924:925,926:927,928:929,929:930,932:933,933:934,935:936,935:937,938:939,940:941,942:943,944:945,946:947,948:949,951:952,953:954,955:956,957:958,958:959,960:961,963:964,965:966,969:970,971:972,974:975,57:979,194:980,203:981,206:982,625:983,996:997,997:998,999:1000,840:1011,1012:1013,884:1018,1011:1019".Split(',').Select(x=>x.Split(':')).GroupBy(x=>int.Parse(x[0])).ToDictionary(g=>g.Key,g=>g.Select(x=>int.Parse(x[1])).ToArray());
 static bool CanEvolve(PKM p,SaveFile s)=>Evolutions.TryGetValue(p.Species,out var next)&&next.Any(x=>s.Personal.IsSpeciesInGame((ushort)x));
 static double AbilityScore(PKM p){var a=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int ph=a.Count(x=>Data[x].Cat==2),sp=a.Count(x=>Data[x].Cat==3),at=ph+sp;return (p.Ability==WeatherAbility(Role(p))?100:0)+(p.Species==132&&p.Ability==150?100:0)+(p.Species==202&&p.Ability==23?50:0)+(p.Ability switch{62 when ph>=2=>25,90=>22,98 when at>0=>24,101=>a.Count(x=>Data[x].Cat>1&&Data[x].Pow>0&&Data[x].Pow<=60)*10,91 when at>0=>15,125 when at>=2=>15,5=>10,144=>14,26=>8,_=>0});}
 static void SetMoveRecord(PKM p,ushort m){
 if(p is ITechRecord r&&p.Context is EntityContext.Gen8 or EntityContext.Gen9){var permit=r.Permit;int j=permit.RecordPermitIndexes.IndexOf(m);if(j>=0&&j<permit.RecordCountUsed&&permit.IsRecordPermitted(j))r.SetMoveRecordFlag(j,true);}
 if(p is PA8&&p is IMoveShop8Mastery la){var permit=la.Permit;int j=permit.RecordPermitIndexes.IndexOf(m);if(j>=0&&j<permit.RecordCountUsed&&permit.IsRecordPermitted(j))la.SetPurchasedRecordFlag(j,true);}
 }
 static readonly HashSet<int> Generic=new(){268,234,275,270,220,287,297,640,538,158,219,269,281,282,283,284,285,540,1120,1885};
 static readonly HashSet<int> Hazard=new(){191,390,446,564,830,849};
 static readonly HashSet<int> Removal=new(){229,432,882};
 static readonly HashSet<int> Pivot=new(){369,521,812,881};
 static readonly HashSet<int> Support=new(){86,92,95,109,113,115,137,138,156,182,186,203,204,212,219,227,256,261,270,271,285,286,289,316,321,355,366,374,390,432,433,446,469,476,478,501,505,566,575,578,581,588,589,597,599,668,671,694,791,812,852,882};
 static readonly HashSet<int> PhysicalSetup=new(){14,104,106,110,112,116,133,151,159,164,187,200,339,349,397,468,504,526,673,747,775,837,872};
 static readonly HashSet<int> SpecialSetup=new(){97,104,106,110,112,116,133,151,159,164,187,254,268,322,334,347,417,433,455,475,483,489,504,538,574,602,659,694,741,747,800,811,852,873,887,889};
 static readonly Dictionary<int,string> SpeciesRole=new(){
 [113]="WALL",[242]="WALL",[143]="WALL",[197]="WALL",[205]="HAZARD",[227]="HAZARD",[437]="ROOM",[233]="SETUP_SPECIAL",[474]="SETUP_SPECIAL",[132]="TRANSFORM",[202]="COUNTER",[195]="WALL",[450]="SAND",[248]="SAND",[279]="RAIN",[324]="SUN",[38]="SUN",[460]="SNOW",[584]="SNOW",[36]="SUPPORT",[468]="SUPPORT",[547]="SUPPORT",[700]="WALL",[778]="SETUP_PHYSICAL",[212]="SETUP_PHYSICAL",[461]="FAST_PHYSICAL",[445]="SETUP_PHYSICAL",[149]="SETUP_PHYSICAL",[130]="SETUP_PHYSICAL",[373]="SETUP_PHYSICAL",[483]="ROOM",[487]="WALL",[479]="PIVOT",[462]="PIVOT",[594]="WALL",[598]="HAZARD",[591]="SUPPORT",[630]="WALL",[645]="PIVOT",[658]="FAST_SPECIAL",[663]="PIVOT",[681]="SETUP_PHYSICAL",[748]="WALL",[752]="WALL",[771]="WALL",[798]="SETUP_PHYSICAL",[812]="PIVOT",[823]="HAZARD",[861]="SUPPORT",[869]="SUPPORT",[887]="FAST_PHYSICAL",[895]="SETUP_SPECIAL",[900]="SETUP_PHYSICAL",[903]="FAST_PHYSICAL",[911]="SETUP_SPECIAL",[923]="SETUP_PHYSICAL",[925]="SUPPORT",[934]="WALL",[937]="SETUP_SPECIAL",[940]="PIVOT",[941]="PIVOT",[944]="SUPPORT",[945]="SUPPORT",[950]="WALL",[962]="PIVOT",[968]="HAZARD",[970]="HAZARD",[973]="FAST_PHYSICAL",[977]="WALL",[980]="WALL",[983]="SETUP_PHYSICAL",[984]="HAZARD",[985]="FAST_SPECIAL",[986]="WALL",[987]="FAST_SPECIAL",[988]="SETUP_PHYSICAL",[989]="PIVOT",[990]="HAZARD",[991]="PIVOT",[993]="FAST_SPECIAL",[995]="SETUP_PHYSICAL",[1000]="SETUP_SPECIAL",[1001]="WALL",[1002]="WALL",[1003]="WALL",[1004]="FAST_SPECIAL",[1015]="SUPPORT",[1020]="SETUP_PHYSICAL",[1021]="SETUP_PHYSICAL",[1022]="FAST_PHYSICAL",[1023]="ROOM"};
 static string Role(PKM p){
  var pi=p.PersonalInfo;
  bool phys=pi.ATK>=pi.SPA;
  if(p.Context is EntityContext.Gen8a or EntityContext.Gen9a)return (phys?"ACTION_PHYSICAL":"ACTION_SPECIAL");
  if(p.Species==38&&p.Form==1)return "SNOW";
  if(SpeciesRole.TryGetValue(p.Species,out var role))return role;
  if(pi.HP+(pi.DEF+pi.SPD)/2>=180&&Math.Max(pi.ATK,pi.SPA)<110)return "WALL";
  if(pi.SPE>=95)return phys?"FAST_PHYSICAL":"FAST_SPECIAL";
  if(pi.SPE<=55&&Math.Max(pi.ATK,pi.SPA)>=105)return phys?"SLOW_PHYSICAL":"SLOW_SPECIAL";
  return phys?"SETUP_PHYSICAL":"SETUP_SPECIAL";
 }
 static bool IsSupport(string role)=>role is "WALL" or "HAZARD" or "SUPPORT" or "ROOM" or "RAIN" or "SUN" or "SAND" or "SNOW" or "PIVOT";
 static bool IsSetup(string role)=>role is "SETUP_PHYSICAL" or "SETUP_SPECIAL";
 static int WeatherAbility(string role)=>role switch{"RAIN"=>2,"SUN"=>70,"SAND"=>45,"SNOW"=>117,_=>-1};
 static int WeatherMove(string role)=>role switch{"RAIN"=>240,"SUN"=>241,"SAND"=>201,"SNOW"=>pSnow,_=>-1};
 const int pSnow=883;
 static bool RoleMove(PKM p,ushort m,string role){
  if(role=="TRANSFORM")return m==144;
  if(role=="COUNTER")return m is 68 or 243 or 194 or 227;
  if(role=="WALL")return Recovery.Contains(m)||m is 92 or 261 or 182 or 114 or 149;
  if(role=="HAZARD")return Hazard.Contains(m)||Removal.Contains(m);
  if(role=="SUPPORT")return Support.Contains(m)||Recovery.Contains(m);
  if(role=="ROOM")return m==433||Recovery.Contains(m);
  if(role=="PIVOT")return Pivot.Contains(m)||Removal.Contains(m);
  if(role is "RAIN" or "SUN" or "SAND" or "SNOW")return m==WeatherMove(role)||role=="SNOW"&&m==258||Pivot.Contains(m)||Recovery.Contains(m)||m==694;
  if(role=="SETUP_PHYSICAL")return PhysicalSetup.Contains(m);
  if(role=="SETUP_SPECIAL")return SpecialSetup.Contains(m);
  return false;
 }
 static readonly HashSet<int> Setup=new(){14,97,104,106,110,112,116,133,151,159,164,187,200,254,268,322,334,339,347,349,397,417,433,455,468,475,483,489,504,526,538,574,602,659,673,694,741,747,775,800,811,837,852,872,873,887,889,900};
 static readonly HashSet<int> Recovery=new(){105,135,156,208,234,235,236,273,303,355,456,461,659,668,803,849};
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Same(PKM p,PKM o)=>p.Species==o.Species&&p.Form==o.Form&&p.Gender==o.Gender&&p.ID32==o.ID32&&p.OriginalTrainerName==o.OriginalTrainerName&&p.OriginalTrainerGender==o.OriginalTrainerGender&&p.Language==o.Language&&p.Version==o.Version&&p.PID==o.PID&&p.EncryptionConstant==o.EncryptionConstant&&p.Nature==o.Nature&&p.CurrentLevel==o.CurrentLevel&&p.MetLevel==o.MetLevel&&p.IsShiny==o.IsShiny&&p.IV_HP==o.IV_HP&&p.IV_ATK==o.IV_ATK&&p.IV_DEF==o.IV_DEF&&p.IV_SPA==o.IV_SPA&&p.IV_SPD==o.IV_SPD&&p.IV_SPE==o.IV_SPE;
 static double MoveScore(PKM p,ushort m,bool phys){
  if(m==0||!Data.TryGetValue(m,out var d)||MoveInfo.IsDummiedMove(p,m))return 0;
  string roleName=Role(p);
  if(d.Cat==1){
   if(RoleMove(p,m,roleName))return roleName=="TRANSFORM"||roleName=="ROOM"?105:IsSupport(roleName)?74:68;
   if(roleName.StartsWith("ACTION"))return Recovery.Contains(m)?53:Setup.Contains(m)?44:20;
   return Recovery.Contains(m)?43:Setup.Contains(m)?39:18;
  }
  double power=d.Pow==0?38:d.Pow;double stab=MoveInfo.GetType(m,p.Context)==p.PersonalInfo.Type1||MoveInfo.GetType(m,p.Context)==p.PersonalInfo.Type2?1.35:1;
  double role=(phys==(d.Cat==2))?1:0.64;
  if(p.Context!=EntityContext.Gen9a&&p.Ability==101&&power<=60)power*=1.5;
  if(p.Context!=EntityContext.Gen9a&&p.Ability==91&&stab>1)stab=1.6;
  return power*d.Acc/100.0*stab*role/2+Math.Max(0,d.Priority)*9+(RoleMove(p,m,roleName)?22:0);
 }
 static double Score(PKM p,bool phys){
  var m=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)&&!MoveInfo.IsDummiedMove(p,x)).ToArray();
  var a=m.Where(x=>Data[x].Cat>1).ToArray();int st=m.Length-a.Length;
  string role=Role(p);int distinct=a.Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count();
  int recovery=m.Count(x=>Recovery.Contains(x));int setup=m.Count(x=>Setup.Contains(x));int roleCount=m.Count(x=>RoleMove(p,x,role));
  double value=m.Sum(x=>MoveScore(p,x,phys))+distinct*12-14*(a.Length-distinct)-Math.Max(0,recovery-1)*55-Math.Max(0,setup-1)*44;
  if(role=="TRANSFORM"||role=="COUNTER")return value+roleCount*70;
  if(IsSupport(role)){value+=Math.Min(roleCount,2)*42;value-=Math.Max(0,st-3)*35;value-=a.Length==0?45:0;}
  else if(IsSetup(role)){value+=roleCount>0?65:0;value-=Math.Max(0,st-1)*45;value-=a.Length<2?70:0;}
  else{value-=Math.Max(0,st-1)*38;value-=a.Length<2?65:0;}
  if(role=="ROOM"&&m.Contains((ushort)433))value+=75;
  if(role=="HAZARD"&&m.Any(x=>Hazard.Contains(x)))value+=50;
  if(role=="PIVOT"&&m.Any(x=>Pivot.Contains(x)))value+=55;
  if(role=="WALL"&&recovery>0)value+=48;
  if(WeatherAbility(role)==p.Ability&&m.Any(x=>x==WeatherMove(role)||role=="SNOW"&&x==258))value-=55;
  return value;
 }
 static string Spread(PKM p)=>$"{p.EV_HP},{p.EV_ATK},{p.EV_DEF},{p.EV_SPA},{p.EV_SPD},{p.EV_SPE}";
 static IEnumerable<int> Items(PKM p,bool phys,SaveFile save){
  if(p.Context is EntityContext.Gen7b or EntityContext.Gen8a)yield break;
  if(!Generic.Contains(p.HeldItem)&&p.HeldItem!=0){yield return p.HeldItem;yield break;}
  var a=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int st=a.Count(x=>Data[x].Cat==1),atk=a.Length-st,types=a.Where(x=>Data[x].Cat>1).Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count();
  bool za=p.Context==EntityContext.Gen9a;
  string role=Role(p);
  if(p.Species==132&&!za){yield return 287;yield return 275;}
  if(p.Species==202&&!za){yield return 234;yield return 158;}
  if(!za&&CanEvolve(p,save)&&IsSupport(role)&&p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD>=150)yield return 538;
  if(p.Species==25)yield return 236;
  if(p.Species is 104 or 105)yield return 258;
  if(p.Species is 83 or 865)yield return 259;
  if(p.Species is 380 or 381)yield return 225;
  if(!za&&p.Ability==62&&phys&&atk>0)yield return 273;
  if(!za&&p.Ability==90)yield return 272;
  if(!za&&p.Ability==98&&atk>0&&!IsSupport(role))yield return 270;
  if(!za&&(role is "RAIN" or "SUN" or "SAND" or "SNOW")&&(p.Ability==WeatherAbility(role)||a.Any(x=>x==WeatherMove(role))))yield return role switch{"RAIN"=>285,"SUN"=>284,"SAND"=>283,_=>282};
  if(!za&&a.Any(x=>x is 113 or 115 or 694))yield return 269;
  if(!za&&role=="ROOM")yield return 219;
  if(!za&&(role is "HAZARD" or "PIVOT"))yield return 1120;
  if(!za&&IsSupport(role)){yield return 234;yield return 540;yield return 158;}
  if(!za&&IsSetup(role)&&st>0){yield return 270;yield return 234;yield return 275;}
  if(st==0&&atk>=3&&!za&&!IsSupport(role)&&a.Count(x=>Data[x].Cat==(phys?2:3))>=3){yield return phys?220:297;yield return 640;}
  if(st>0&&(a.Any(x=>Recovery.Contains(x))||p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD>=220))yield return 234;
  if(atk>=3&&types>=3)yield return 268;
  if(p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD<165)yield return 275;
  if(atk>=2)yield return 270;
  yield return 234;yield return p.HeldItem;
 }
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var inv=save.Inventory;
  var learn=GameData.GetLearnSource(save.Version);var changes=new Dictionary<int,PKM>();int occupied=0,eligible=0,protectedCount=0,unknown=0,moveChanged=0,evChanged=0,natureChanged=0,itemChanged=0,tests=0,rejected=0,learnCandidates=0,suggestCandidates=0,machineCandidates=0,eggCandidates=0,tutorCandidates=0,abilityTests=0,abilityChanged=0,preEvolutionCandidates=0;
  using var log=new StreamWriter(Path.Combine(output,"builds73.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tAbility\tNatureBefore\tNatureAfter\tEVBefore\tEVAfter\tMovesBefore\tMovesAfter\tItemBefore\tItemAfter\tNativePool\tTests\tRole\tScoreBefore\tScoreAfter\tStatus\tOldHash\tNewHash\tAbilityAfter\tAbilitySlotBefore\tAbilitySlotAfter\tMachinePool\tEggPool\tTutorPool\tPreEvolutionPool\tCanEvolve");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;occupied++;var la=new LegalityAnalysis(old);if(!old.ChecksumValid||!la.Valid)throw new IOException("Baseline illegal");
   var e=la.EncounterOriginal;var p=old.Clone();
   bool phys=old.PersonalInfo.ATK+old.EV_ATK/4>=old.PersonalInfo.SPA+old.EV_SPA/4;
   string role=Role(old);if(role.EndsWith("PHYSICAL"))phys=true;else if(role.EndsWith("SPECIAL"))phys=false;double before=Score(old,phys);int local=0,native=0,machine=0,egg=0,tutor=0,pre=0;string state="UNCHANGED";
   void Log(){log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{old.Ability}\t{old.StatAlignment}\t{p.StatAlignment}\t{Spread(old)}\t{Spread(p)}\t{string.Join(",",Moves(old))}\t{string.Join(",",Moves(p))}\t{old.HeldItem}\t{p.HeldItem}\t{native}\t{local}\t{role}\t{before:F2}\t{Score(p,phys):F2}\t{state}\t{H(old)}\t{H(p)}\t{p.Ability}\t{old.AbilityNumber}\t{p.AbilityNumber}\t{machine}\t{egg}\t{tutor}\t{pre}\t{CanEvolve(old,save)}");}
   if(old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||e is MysteryGift or IFixedTrainer {IsFixedTrainer:true}){protectedCount++;state="PRESERVED_SOURCE";Log();continue;}
   if(Moves(old).Any(x=>x!=0&&!Data.ContainsKey(x))){unknown++;state="PRESERVED_UNKNOWN_METADATA";Log();continue;}
   eligible++;
   var pool=new HashSet<ushort>(Moves(old).Where(x=>x!=0));Span<ushort> temp=stackalloc ushort[4];
   for(int lv=1;lv<=old.CurrentLevel;lv++){temp.Clear();learn.SetEncounterMoves(old.Species,old.Form,(byte)lv,temp);foreach(var m in temp)if(m!=0&&pool.Add(m)){native++;learnCandidates++;}}
   var evos=la.Info.EvoChainsAllGens.Get(old.Context);
   bool[] flags=new bool[2048];
   foreach(var evo in evos){
    foreach(var kind in new[]{MoveSourceType.AllMachines,MoveSourceType.SharedEggMove,MoveSourceType.AllTutors,MoveSourceType.LevelUp|MoveSourceType.Evolve|MoveSourceType.RelearnMoves}){
     Array.Clear(flags);
     learn.GetAllMoves(flags,old,evo,kind);
     for(int j=1;j<flags.Length;j++)if(flags[j]){
      if(kind==MoveSourceType.AllMachines)machine++;else if(kind==MoveSourceType.SharedEggMove)egg++;else if(kind==MoveSourceType.AllTutors)tutor++;
      if(pool.Add((ushort)j)&&evo.Species!=old.Species)pre++;
     }
    }
   }
   machineCandidates+=machine;eggCandidates+=egg;tutorCandidates+=tutor;preEvolutionCandidates+=pre;
   temp.Clear();la.GetSuggestedCurrentMoves(temp);foreach(var m in temp)if(m!=0&&pool.Add(m))suggestCandidates++;
   bool Test(PKM q){local++;tests++;q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();if(!Same(q,old)||!Valid(q,e)){rejected++;return false;}return true;}
   var ranked=pool.Where(m=>Data.ContainsKey(m)&&!MoveInfo.IsDummiedMove(old,m)).OrderByDescending(m=>MoveScore(old,m,phys)).ThenBy(m=>m).Take(24).ToArray();
   for(int round=0;round<3;round++){
    PKM? best=null;double high=Score(p,phys);var now=Moves(p);
    foreach(var m in ranked){if(now.Contains(m))continue;
     for(int j=0;j<4;j++){if(now[j]==0&&j>p.MoveCount)continue;
      var set=now.ToArray();set[j]=m;set=set.Where(x=>x!=0).Concat(Enumerable.Repeat((ushort)0,4)).Take(4).ToArray();
      var q=p.Clone();q.SetMoves(set);q.HealPP();double s=Score(q,phys);if(s<=high+0.01)continue;SetMoveRecord(q,m);if(!Test(q))continue;best=q;high=s;
     }
    }
    if(best is null)break;p=best;
   }
   var mm=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int physical=mm.Count(x=>Data[x].Cat==2),special=mm.Count(x=>Data[x].Cat==3);
   if(p is PK8 or PB8 or PK9 or PA9&&(Math.Max(physical,special)>=2&&physical!=special||IsSupport(role))){
    bool dir=physical>special;var q=p.Clone();q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;
    if(IsSupport(role)){
     q.EV_HP=252;
     if(role=="ROOM"){if(dir)q.EV_ATK=252;else q.EV_SPA=252;q.EV_DEF=6;q.StatAlignment=dir?Nature.Brave:Nature.Quiet;}
     else if(q.PersonalInfo.DEF<=q.PersonalInfo.SPD){q.EV_DEF=252;q.EV_SPD=6;q.StatAlignment=dir?Nature.Impish:Nature.Bold;}
     else{q.EV_SPD=252;q.EV_DEF=6;q.StatAlignment=dir?Nature.Careful:Nature.Calm;}
    }else{
     if(dir)q.EV_ATK=252;else q.EV_SPA=252;
     if(q.PersonalInfo.SPE>=80){q.EV_SPE=252;q.EV_HP=6;q.StatAlignment=dir?Nature.Jolly:Nature.Timid;}else{q.EV_HP=252;q.EV_DEF=6;q.StatAlignment=dir?Nature.Adamant:Nature.Modest;}
    }
    if(Test(q))p=q;
   }
   if(p is PK8 or PB8 or PK9){
    var best=p;double high=AbilityScore(p);
    for(int slot=0;slot<3;slot++){
     if(p.Context==EntityContext.Gen8&&p.AbilityNumber==4&&slot!=2)continue;
     var q=p.Clone();q.RefreshAbility(slot);if(q.Ability==0||q.AbilityNumber==p.AbilityNumber||q.Ability==p.Ability)continue;
     abilityTests++;double score=AbilityScore(q);if(score<=high+0.01||!Test(q))continue;best=q;high=score;
    }
    p=best;
   }
   if(p.Context is not (EntityContext.Gen7b or EntityContext.Gen8a))foreach(var id in Items(p,physical>=special,save).Distinct()){
    if(id<=0||save.Version==GameVersion.ZA&&ItemStorage9ZA.IsUniqueHeldItem((ushort)id)||!inv.Pouches.Any(x=>x.CanContain((ushort)id)&&inv.IsLegal(x.Type,(ushort)id,1)))continue;
    if(id==p.HeldItem)break;var q=p.Clone();q.HeldItem=id;if(Test(q)){p=q;break;}
   }
   if(!Stored(p).SequenceEqual(Stored(old))){
    if(!Same(p,old)||!Valid(p,e))throw new IOException("Candidate");copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);
    if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;state="VERIFIED_WRITE";
    if(!Moves(old).SequenceEqual(Moves(p)))moveChanged++;if(Spread(old)!=Spread(p))evChanged++;if(old.StatAlignment!=p.StatAlignment)natureChanged++;if(old.HeldItem!=p.HeldItem)itemChanged++;if(old.AbilityNumber!=p.AbilityNumber)abilityChanged++;
   }Log();
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Slot");if(q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Readback legality");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var summary=new{occupied,eligible,protectedCount,unknown,changed=changes.Count,moveChanged,evChanged,natureChanged,itemChanged,tests,rejected,learnCandidates,suggestCandidates,machineCandidates,eggCandidates,tutorCandidates,preEvolutionCandidates,abilityTests,abilityChanged,limitation="Species-specific tactical role rules plus fallback base-stat roles; native evolution move pools; bounded score search, not competitive optimization. Game-specific legality checks; original RNG fields and source preserved. Z-A and LA use action-role branches."};var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}

internal static class V74Variants
{
 static readonly Dictionary<int,(int Cat,int Pow,int Acc,int Priority)> Data="1:2:40:100:0,2:2:50:100:0,3:2:15:85:0,4:2:18:85:0,5:2:80:85:0,6:2:40:100:0,7:2:75:100:0,8:2:75:100:0,9:2:75:100:0,10:2:40:100:0,11:2:55:100:0,12:2:0:30:0,13:3:80:100:0,14:1:0:100:0,15:2:50:95:0,16:3:40:100:0,17:2:60:100:0,18:1:0:100:-6,19:2:90:95:0,20:2:15:85:0,21:2:80:75:0,22:2:45:100:0,23:2:65:100:0,24:2:30:100:0,25:2:120:75:0,26:2:100:95:0,27:2:60:85:0,28:1:0:100:0,29:2:70:100:0,30:2:65:100:0,31:2:15:85:0,32:2:0:30:0,33:2:40:100:0,34:2:85:100:0,35:2:15:90:0,36:2:90:85:0,37:2:120:100:0,38:2:120:100:0,39:1:0:100:0,40:2:15:100:0,41:2:25:100:0,42:2:25:95:0,43:1:0:100:0,44:2:60:100:0,45:1:0:100:0,46:1:0:100:-6,47:1:0:55:0,48:1:0:55:0,49:3:0:90:0,50:1:0:100:0,51:3:40:100:0,52:3:40:100:0,53:3:90:100:0,54:1:0:100:0,55:3:40:100:0,56:3:110:80:0,57:3:90:100:0,58:3:90:100:0,59:3:110:70:0,60:3:65:100:0,61:3:65:100:0,62:3:65:100:0,63:3:150:90:0,64:2:35:100:0,65:2:80:100:0,66:2:80:80:0,67:2:0:100:0,68:2:0:100:-5,69:2:0:100:0,70:2:80:100:0,71:3:20:100:0,72:3:40:100:0,73:1:0:90:0,74:1:0:100:0,75:2:55:95:0,76:3:120:100:0,77:1:0:75:0,78:1:0:75:0,79:1:0:75:0,80:3:120:100:0,81:1:0:95:0,82:3:0:100:0,83:3:35:85:0,84:3:40:100:0,85:3:90:100:0,86:1:0:90:0,87:3:110:70:0,88:2:50:90:0,89:2:100:100:0,90:2:0:30:0,91:2:80:100:0,92:1:0:90:0,93:3:50:100:0,94:3:90:100:0,95:1:0:60:0,96:1:0:100:0,97:1:0:100:0,98:2:40:100:1,99:2:20:100:0,100:1:0:100:-6,101:3:0:100:0,102:1:0:100:0,103:1:0:85:0,104:1:0:100:0,105:1:0:100:0,106:1:0:100:0,107:1:0:100:0,108:1:0:100:0,109:1:0:100:0,110:1:0:100:0,111:1:0:100:0,112:1:0:100:0,113:1:0:100:0,114:1:0:100:0,115:1:0:100:0,116:1:0:100:0,117:2:0:100:1,118:1:0:100:0,119:1:0:100:0,120:2:200:100:0,121:2:100:75:0,122:2:30:100:0,123:3:30:70:0,124:3:65:100:0,125:2:65:85:0,126:3:110:85:0,127:2:80:100:0,128:2:35:85:0,129:3:60:100:0,130:2:130:100:0,131:2:20:100:0,132:2:10:100:0,133:1:0:100:0,134:1:0:80:0,135:1:0:100:0,136:2:130:90:0,137:1:0:100:0,138:3:100:100:0,139:1:0:90:0,140:2:15:85:0,141:2:80:100:0,142:1:0:75:0,143:2:140:90:0,144:1:0:100:0,145:3:40:100:0,146:2:70:100:0,147:1:0:100:0,148:1:0:100:0,149:3:0:100:0,150:1:0:100:0,151:1:0:100:0,152:2:100:90:0,153:2:250:100:0,154:2:18:80:0,155:2:50:90:0,156:1:0:100:0,157:2:75:90:0,158:2:80:90:0,159:1:0:100:0,160:1:0:100:0,161:3:80:100:0,162:2:0:90:0,163:2:70:100:0,164:1:0:100:0,165:2:50:100:0,166:1:0:100:0,167:2:10:90:0,168:2:60:100:0,169:1:0:100:0,170:1:0:100:0,171:1:0:100:0,172:2:60:100:0,173:3:50:100:0,174:1:0:100:0,175:2:0:100:0,176:1:0:100:0,177:3:100:95:0,178:1:0:100:0,179:2:0:100:0,180:1:0:100:0,181:3:40:100:0,182:1:0:100:4,183:2:40:100:1,184:1:0:100:0,185:2:60:100:0,186:1:0:75:0,187:1:0:100:0,188:3:90:100:0,189:3:20:100:0,190:3:65:85:0,191:1:0:100:0,192:3:120:50:0,193:1:0:100:0,194:1:0:100:0,195:1:0:100:0,196:3:55:95:0,197:1:0:100:4,198:2:25:90:0,199:1:0:100:0,200:2:120:100:0,201:1:0:100:0,202:3:75:100:0,203:1:0:100:4,204:1:0:100:0,205:2:30:90:0,206:2:40:100:0,207:1:0:85:0,208:1:0:100:0,209:2:65:100:0,210:2:40:95:0,211:2:70:90:0,212:1:0:100:0,213:1:0:100:0,214:1:0:100:0,215:1:0:100:0,216:2:0:100:0,217:2:0:90:0,218:2:0:100:0,219:1:0:100:0,220:1:0:100:0,221:2:100:95:0,222:2:0:100:0,223:2:100:50:0,224:2:120:85:0,225:3:60:100:0,226:1:0:100:0,227:1:0:100:0,228:2:40:100:0,229:2:50:100:0,230:1:0:100:0,231:2:100:75:0,232:2:50:95:0,233:2:70:100:-1,234:1:0:100:0,235:1:0:100:0,236:1:0:100:0,237:3:60:100:0,238:2:100:80:0,239:3:40:100:0,240:1:0:100:0,241:1:0:100:0,242:2:80:100:0,243:3:0:100:-5,244:1:0:100:0,245:2:80:100:2,246:3:60:100:0,247:3:80:100:0,248:3:120:100:0,249:2:40:100:0,250:3:35:85:0,251:2:0:100:0,252:2:40:100:3,253:3:90:100:0,254:1:0:100:0,255:3:0:100:0,256:1:0:100:0,257:3:95:90:0,258:1:0:100:0,259:1:0:100:0,260:1:0:100:0,261:1:0:85:0,262:1:0:100:0,263:2:70:100:0,264:2:150:100:-3,265:2:70:100:0,266:1:0:100:2,267:1:0:100:0,268:1:0:100:0,269:1:0:100:0,270:1:0:100:5,271:1:0:100:0,272:1:0:100:0,273:1:0:100:0,274:1:0:100:0,275:1:0:100:0,276:2:120:100:0,277:1:0:100:4,278:1:0:100:0,279:2:60:100:-4,280:2:75:100:0,281:1:0:100:0,282:2:65:100:0,283:2:0:100:0,284:3:150:100:0,285:1:0:100:0,286:1:0:100:0,287:1:0:100:0,288:1:0:100:0,289:1:0:100:4,290:2:70:100:0,291:2:80:100:0,292:2:15:100:0,293:1:0:100:0,294:1:0:100:0,295:3:95:100:0,296:3:95:100:0,297:1:0:100:0,298:1:0:100:0,299:2:85:90:0,300:1:0:100:0,301:2:30:90:0,302:2:60:100:0,303:1:0:100:0,304:3:90:100:0,305:2:50:100:0,306:2:75:95:0,307:3:150:90:0,308:3:150:90:0,309:2:90:90:0,310:2:30:100:0,311:3:50:100:0,312:1:0:100:0,313:1:0:100:0,314:3:60:95:0,315:3:130:90:0,316:1:0:100:0,317:2:60:95:0,318:3:60:100:0,319:1:0:85:0,320:1:0:55:0,321:1:0:100:0,322:1:0:100:0,323:3:150:100:0,324:3:75:100:0,325:2:60:100:0,326:3:80:100:0,327:2:85:90:0,328:2:35:85:0,329:3:0:30:0,330:3:90:85:0,331:2:25:100:0,332:2:60:100:0,333:2:25:100:0,334:1:0:100:0,335:1:0:100:0,336:1:0:100:0,337:2:80:100:0,338:3:150:90:0,339:1:0:100:0,340:2:85:85:0,341:3:55:95:0,342:2:50:100:0,343:2:60:100:0,344:2:120:100:0,345:3:60:100:0,346:1:0:100:0,347:1:0:100:0,348:2:90:100:0,349:1:0:100:0,350:2:25:90:0,351:3:60:100:0,352:3:60:100:0,353:3:140:100:0,354:3:140:90:0,355:1:0:100:0,356:1:0:100:0,357:1:0:100:0,358:2:70:100:0,359:2:100:90:0,360:2:0:100:0,361:1:0:100:0,362:3:65:100:0,363:2:0:100:0,364:2:30:100:2,365:2:60:100:0,366:1:0:100:0,367:1:0:100:0,368:2:0:100:0,369:2:70:100:0,370:2:120:100:0,371:2:50:100:0,372:2:60:100:0,373:1:0:100:0,374:2:0:100:0,375:1:0:100:0,376:3:0:100:0,377:1:0:100:0,378:3:0:100:0,379:1:0:100:0,380:1:0:100:0,381:1:0:100:0,382:1:0:100:0,383:1:0:100:0,384:1:0:100:0,385:1:0:100:0,386:2:0:100:0,387:2:140:100:0,388:1:0:100:0,389:2:70:100:1,390:1:0:100:0,391:1:0:100:0,392:1:0:100:0,393:1:0:100:0,394:2:120:100:0,395:2:60:100:0,396:3:80:100:0,397:1:0:100:0,398:2:80:100:0,399:3:80:100:0,400:2:70:100:0,401:2:90:90:0,402:2:80:100:0,403:3:75:95:0,404:2:80:100:0,405:3:90:100:0,406:3:85:100:0,407:2:100:75:0,408:3:80:100:0,409:2:75:100:0,410:3:40:100:1,411:3:120:70:0,412:3:90:100:0,413:2:120:100:0,414:3:90:100:0,415:1:0:100:0,416:2:150:90:0,417:1:0:100:0,418:2:40:100:1,419:2:60:100:-4,420:2:40:100:1,421:2:70:100:0,422:2:65:95:0,423:2:65:95:0,424:2:65:95:0,425:2:40:100:1,426:3:65:85:0,427:2:70:100:0,428:2:80:90:0,429:3:65:85:0,430:3:80:100:0,431:2:90:85:0,432:1:0:100:0,433:1:0:100:-7,434:3:130:90:0,435:3:80:100:0,436:3:80:100:0,437:3:130:90:0,438:2:120:85:0,439:2:150:90:0,440:2:70:100:0,441:2:120:80:0,442:2:80:100:0,443:2:60:100:0,444:2:100:80:0,445:1:0:100:0,446:1:0:100:0,447:3:0:100:0,448:3:65:100:0,449:3:100:100:0,450:2:60:100:0,451:3:50:90:0,452:2:120:100:0,453:2:40:100:1,454:2:90:100:0,455:1:0:100:0,456:1:0:100:0,457:2:150:80:0,458:2:35:90:0,459:3:150:90:0,460:3:100:95:0,461:1:0:100:0,462:2:0:100:0,463:3:100:75:0,464:1:0:50:0,465:3:120:85:0,466:3:60:100:0,467:2:120:100:0,468:1:0:100:0,469:1:0:100:3,470:1:0:100:0,471:1:0:100:0,472:1:0:100:0,473:3:80:100:0,474:3:65:100:0,475:1:0:100:0,476:1:0:100:2,477:1:0:100:0,478:1:0:100:0,479:2:50:100:0,480:2:60:100:0,481:3:70:100:0,482:3:95:100:0,483:1:0:100:0,484:2:0:100:0,485:3:120:100:0,486:3:0:100:0,487:1:0:100:0,488:2:50:100:0,489:1:0:100:0,490:2:65:100:0,491:3:40:100:0,492:2:95:100:0,493:1:0:100:0,494:1:0:100:0,495:1:0:100:0,496:3:60:100:0,497:3:40:100:0,498:2:70:100:0,499:3:50:100:0,500:3:20:100:0,501:1:0:100:3,502:1:0:100:2,503:3:80:100:0,504:1:0:100:0,505:1:0:100:0,506:3:65:100:0,507:2:60:100:0,508:1:0:100:0,509:2:60:90:-6,510:3:60:100:0,511:1:0:100:0,512:2:55:100:0,513:1:0:100:0,514:2:70:100:0,515:3:0:100:0,516:1:0:100:0,517:3:100:50:0,518:3:80:100:0,519:3:80:100:0,520:3:80:100:0,521:3:70:100:0,522:3:50:100:0,523:2:60:100:0,524:3:60:90:0,525:2:60:90:-6,526:1:0:100:0,527:3:55:95:0,528:2:90:100:0,529:2:80:95:0,530:2:40:90:0,531:2:60:100:0,532:2:75:100:0,533:2:90:100:0,534:2:75:95:0,535:2:0:100:0,536:3:65:90:0,537:2:65:100:0,538:1:0:100:0,539:3:85:95:0,540:3:100:100:0,541:2:25:85:0,542:3:110:70:0,543:2:120:100:0,544:2:50:85:0,545:3:100:100:0,546:3:120:100:0,547:3:75:100:0,548:3:85:100:0,549:3:65:95:0,550:2:130:85:0,551:3:130:85:0,552:3:80:100:0,553:2:140:90:0,554:3:140:90:0,555:3:55:95:0,556:2:85:90:0,557:2:180:95:0,558:3:100:100:0,559:2:100:100:0,560:2:100:95:0,561:1:0:100:0,562:3:120:90:0,563:1:0:100:0,564:1:0:100:0,565:2:50:100:0,566:2:90:100:0,567:1:0:100:0,568:1:0:100:0,569:1:0:100:1,570:3:65:100:0,571:1:0:100:0,572:2:90:100:0,573:3:70:100:0,574:3:40:100:0,575:1:0:100:0,576:1:0:100:0,577:3:50:100:0,578:1:0:100:3,579:1:0:100:0,580:1:0:100:0,581:1:0:100:0,582:1:0:100:0,583:2:90:90:0,584:3:40:100:0,585:3:95:100:0,586:3:140:100:0,587:1:0:100:0,588:1:0:100:4,589:1:0:100:0,590:1:0:100:0,591:2:100:95:0,592:3:110:95:0,593:3:80:100:0,594:3:15:100:1,595:3:75:100:0,596:1:0:100:4,597:1:0:100:0,598:1:0:100:0,599:1:0:100:0,600:1:0:100:1,601:1:0:100:0,602:1:0:100:0,603:1:0:100:0,604:1:0:100:0,605:3:80:100:0,606:1:0:100:0,607:1:0:100:0,608:1:0:100:1,609:2:20:100:0,610:2:40:100:0,611:3:20:100:0,612:2:40:100:0,613:3:80:100:0,614:2:90:100:0,615:2:90:100:0,616:2:90:100:0,617:3:140:90:0,618:3:110:85:0,619:2:120:85:0,620:2:120:100:0,621:2:100:100:0,622:2:0:100:0,623:3:0:100:0,624:2:0:100:0,625:3:0:100:0,626:2:0:100:0,627:3:0:100:0,628:2:0:100:0,629:3:0:100:0,630:2:0:100:0,631:3:0:100:0,632:2:0:100:0,633:3:0:100:0,634:2:0:100:0,635:3:0:100:0,636:2:0:100:0,637:3:0:100:0,638:2:0:100:0,639:3:0:100:0,640:2:0:100:0,641:3:0:100:0,642:2:0:100:0,643:3:0:100:0,644:2:0:100:0,645:3:0:100:0,646:2:0:100:0,647:3:0:100:0,648:2:0:100:0,649:3:0:100:0,650:2:0:100:0,651:3:0:100:0,652:2:0:100:0,653:3:0:100:0,654:2:0:100:0,655:3:0:100:0,656:2:0:100:0,657:3:0:100:0,658:2:210:100:0,659:1:0:100:0,660:2:90:100:2,661:1:0:100:4,662:2:80:100:0,663:2:85:100:0,664:3:90:100:0,665:2:100:90:0,666:1:0:100:0,667:2:95:95:0,668:1:0:100:0,669:2:125:100:0,670:2:40:100:0,671:1:0:100:3,672:1:0:100:0,673:1:0:100:0,674:1:0:100:0,675:2:80:100:0,676:3:90:100:0,677:2:80:100:0,678:1:0:100:0,679:2:80:100:0,680:2:80:100:0,681:2:20:100:0,682:3:130:100:0,683:1:0:100:0,684:2:70:100:0,685:1:0:100:0,686:3:90:100:0,687:3:100:100:0,688:2:70:100:0,689:1:0:100:0,690:2:100:100:-3,691:3:110:100:0,692:2:90:100:0,693:2:60:100:0,694:1:0:100:0,695:2:180:100:0,696:2:180:100:0,697:3:195:100:0,698:3:0:100:0,699:2:195:100:0,700:3:175:100:0,701:2:210:100:0,702:1:0:100:0,703:3:185:100:0,704:3:150:100:-3,705:3:130:90:0,706:2:85:100:0,707:2:75:100:0,708:2:85:100:0,709:2:40:100:1,710:2:85:100:0,711:3:160:100:0,712:2:90:100:0,713:2:100:100:0,714:3:100:100:0,715:1:0:100:0,716:2:80:100:0,717:3:0:90:0,718:2:120:100:0,719:3:195:100:0,720:3:150:100:0,721:2:100:100:0,722:3:100:100:0,723:3:200:100:0,724:2:200:100:0,725:3:200:100:0,726:2:190:100:0,727:2:190:100:0,728:3:185:100:0,729:2:80:100:2,730:3:90:100:0,731:2:90:95:0,732:3:0:100:0,733:3:60:100:0,734:3:60:100:0,735:2:60:100:0,736:3:80:95:0,737:3:80:95:0,738:2:100:90:0,739:3:100:90:0,740:3:120:85:0,741:2:0:100:0,742:2:60:100:0,743:1:0:100:4,744:3:100:100:0,745:3:80:100:0,746:2:80:100:0,747:1:0:100:0,748:1:0:100:0,749:1:0:100:0,750:1:0:100:0,751:2:50:100:0,752:1:0:100:0,753:1:0:100:0,754:2:85:100:0,755:2:85:100:0,756:1:0:100:0,757:2:100:100:0,758:2:10:100:0,759:2:10:100:0,760:2:10:100:0,761:2:10:100:0,762:2:10:100:0,763:2:10:100:0,764:2:10:100:0,765:2:10:100:0,766:2:10:100:0,767:2:10:100:0,768:2:10:100:0,769:2:10:100:0,770:2:10:100:0,771:2:10:100:0,772:2:10:100:0,773:2:10:100:0,774:2:10:100:0,775:1:0:100:0,776:2:80:100:0,777:1:0:100:0,778:2:80:100:0,779:2:35:100:0,780:2:120:90:0,781:2:100:100:0,782:2:100:100:0,783:2:110:100:0,784:2:60:100:0,785:2:40:100:0,786:3:80:100:0,787:3:80:100:0,788:2:80:100:0,789:2:75:100:0,790:3:90:95:0,791:1:0:100:0,792:1:0:100:4,793:2:80:100:0,794:2:150:100:0,795:3:160:90:0,796:3:140:95:0,797:3:80:100:0,798:2:130:100:0,799:2:25:90:0,800:3:120:90:0,801:3:90:100:0,802:3:100:100:0,803:2:55:100:0,804:3:70:100:0,805:3:50:100:0,806:2:70:90:0,807:3:70:100:0,808:2:75:100:0,809:2:110:90:0,810:1:0:100:0,811:1:0:100:0,812:2:60:100:0,813:2:20:90:0,814:2:40:90:0,815:3:70:100:0,816:1:0:100:0,817:2:75:100:0,818:2:25:100:0,819:3:80:90:0,820:3:150:100:0,821:3:90:100:0,822:3:90:100:0,823:2:90:100:0,824:2:120:100:0,825:3:120:100:0,826:3:80:100:0,827:2:80:100:0,828:2:70:90:0,829:1:0:100:0,830:2:65:90:0,831:3:100:80:0,832:3:70:90:0,833:2:120:100:0,834:2:120:100:0,835:3:150:95:0,836:2:100:85:0,837:1:0:100:0,838:2:120:100:0,839:2:60:100:0,840:3:80:100:0,841:3:75:100:0,842:1:0:100:0,843:2:90:100:0,844:3:60:100:0,845:2:65:90:0,846:3:100:80:0,847:3:100:80:0,848:3:100:80:0,849:1:0:100:0,850:1:0:100:0,851:3:80:100:0,852:1:0:100:4,853:2:120:90:0,854:2:50:100:0,855:3:80:100:0,856:2:80:100:0,857:2:60:100:1,858:1:0:100:0,859:2:100:100:0,860:2:20:90:0,861:2:80:100:0,862:2:120:100:0,863:1:0:100:0,864:2:40:100:0,865:2:30:95:0,866:2:30:100:0,867:1:0:100:0,868:1:0:100:0,869:2:85:100:0,870:2:70:100:0,871:3:80:100:0,872:2:80:100:0,873:2:90:100:0,874:3:120:100:0,875:2:80:100:0,876:3:80:100:0,877:3:1:90:0,878:2:100:100:0,879:3:100:100:0,880:1:0:100:0,881:1:0:100:0,882:1:0:100:0,883:1:0:100:0,884:2:50:100:0,885:2:50:100:0,886:3:50:100:0,887:2:100:100:0,888:3:40:100:0,889:2:50:100:0,890:3:120:100:0,891:2:90:100:0,892:2:120:100:0,893:2:160:100:0,894:2:1:100:0,895:2:70:100:0,896:2:80:100:0,897:2:80:100:0,898:2:100:100:0,899:2:100:100:0,900:2:100:100:0,901:3:140:100:0,902:3:80:90:0,903:3:60:85:0,904:2:100:100:0,905:3:130:100:0,906:3:120:100:0,907:3:80:100:0,908:1:0:0:4,909:3:70:100:1,910:2:95:100:0,911:3:50:0:0,912:2:0:100:0,913:1:0:0:0,914:3:80:100:0,915:2:75:100:0,916:2:100:95:0,917:3:75:100:0,918:2:65:100:3,919:3:100:100:0,920:3:100:100:0".Split(',').Select(x=>x.Split(':')).ToDictionary(x=>int.Parse(x[0]),x=>(int.Parse(x[1]),int.Parse(x[2]),int.Parse(x[3]),int.Parse(x[4])));
 static readonly Dictionary<int,int[]> Evolutions="1:2,2:3,4:5,5:6,7:8,8:9,10:11,11:12,13:14,14:15,16:17,17:18,19:20,21:22,23:24,172:25,25:26,27:28,29:30,30:31,32:33,33:34,173:35,35:36,37:38,174:39,39:40,41:42,43:44,44:45,46:47,48:49,50:51,52:53,54:55,56:57,58:59,60:61,61:62,63:64,64:65,66:67,67:68,69:70,70:71,72:73,74:75,75:76,77:78,79:80,81:82,84:85,86:87,88:89,90:91,92:93,93:94,96:97,98:99,100:101,102:103,104:105,236:106,236:107,109:110,111:112,440:113,116:117,118:119,120:121,439:122,238:124,239:125,240:126,129:130,133:134,133:135,133:136,138:139,140:141,446:143,147:148,148:149,152:153,153:154,155:156,156:157,158:159,159:160,161:162,163:164,165:166,167:168,42:169,170:171,175:176,177:178,179:180,180:181,44:182,298:183,183:184,438:185,61:186,187:188,188:189,191:192,194:195,133:196,133:197,79:199,360:202,204:205,95:208,209:210,123:212,216:217,218:219,220:221,223:224,458:226,228:229,117:230,231:232,137:233,236:237,113:242,246:247,247:248,252:253,253:254,255:256,256:257,258:259,259:260,261:262,263:264,265:266,266:267,265:268,268:269,270:271,271:272,273:274,274:275,276:277,278:279,280:281,281:282,283:284,285:286,287:288,288:289,290:291,290:292,293:294,294:295,296:297,300:301,304:305,305:306,307:308,309:310,406:315,316:317,318:319,320:321,322:323,325:326,328:329,329:330,331:332,333:334,339:340,341:342,343:344,345:346,347:348,349:350,353:354,355:356,433:358,361:362,363:364,364:365,366:367,366:368,371:372,372:373,374:375,375:376,387:388,388:389,390:391,391:392,393:394,394:395,396:397,397:398,399:400,401:402,403:404,404:405,315:407,408:409,410:411,412:413,412:414,415:416,418:419,420:421,422:423,190:424,425:426,427:428,200:429,198:430,431:432,434:435,436:437,443:444,444:445,447:448,449:450,451:452,453:454,456:457,459:460,215:461,82:462,108:463,112:464,114:465,125:466,126:467,176:468,193:469,133:470,133:471,207:472,221:473,233:474,281:475,299:476,356:477,361:478,495:496,496:497,498:499,499:500,501:502,502:503,504:505,506:507,507:508,509:510,511:512,513:514,515:516,517:518,519:520,520:521,522:523,524:525,525:526,527:528,529:530,532:533,533:534,535:536,536:537,540:541,541:542,543:544,544:545,546:547,548:549,551:552,552:553,554:555,557:558,559:560,562:563,564:565,566:567,568:569,570:571,572:573,574:575,575:576,577:578,578:579,580:581,582:583,583:584,585:586,588:589,590:591,592:593,595:596,597:598,599:600,600:601,602:603,603:604,605:606,607:608,608:609,610:611,611:612,613:614,616:617,619:620,622:623,624:625,627:628,629:630,633:634,634:635,636:637,650:651,651:652,653:654,654:655,656:657,657:658,659:660,661:662,662:663,664:665,665:666,667:668,669:670,670:671,672:673,674:675,677:678,679:680,680:681,682:683,684:685,686:687,688:689,690:691,692:693,694:695,696:697,698:699,133:700,704:705,705:706,708:709,710:711,712:713,714:715,722:723,723:724,725:726,726:727,728:729,729:730,731:732,732:733,734:735,736:737,737:738,739:740,742:743,744:745,747:748,749:750,751:752,753:754,755:756,757:758,759:760,761:762,762:763,767:768,769:770,772:773,782:783,783:784,789:790,790:791,790:792,803:804,808:809,810:811,811:812,813:814,814:815,816:817,817:818,819:820,821:822,822:823,824:825,825:826,827:828,829:830,831:832,833:834,835:836,837:838,838:839,840:841,840:842,843:844,846:847,848:849,850:851,852:853,854:855,856:857,857:858,859:860,860:861,264:862,52:863,222:864,83:865,122:866,562:867,868:869,872:873,878:879,885:886,886:887,891:892,234:899,123:900,217:901,550:902,215:903,211:904,906:907,907:908,909:910,910:911,912:913,913:914,915:916,917:918,919:920,921:922,922:923,924:925,926:927,928:929,929:930,932:933,933:934,935:936,935:937,938:939,940:941,942:943,944:945,946:947,948:949,951:952,953:954,955:956,957:958,958:959,960:961,963:964,965:966,969:970,971:972,974:975,57:979,194:980,203:981,206:982,625:983,996:997,997:998,999:1000,840:1011,1012:1013,884:1018,1011:1019".Split(',').Select(x=>x.Split(':')).GroupBy(x=>int.Parse(x[0])).ToDictionary(g=>g.Key,g=>g.Select(x=>int.Parse(x[1])).ToArray());
 static bool CanEvolve(PKM p,SaveFile s)=>Evolutions.TryGetValue(p.Species,out var next)&&next.Any(x=>s.Personal.IsSpeciesInGame((ushort)x));
 static double AbilityScore(PKM p){var a=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int ph=a.Count(x=>Data[x].Cat==2),sp=a.Count(x=>Data[x].Cat==3),at=ph+sp;return (p.Ability==WeatherAbility(Role(p))?100:0)+(p.Species==132&&p.Ability==150?100:0)+(p.Species==202&&p.Ability==23?50:0)+(p.Ability switch{62 when ph>=2=>25,90=>22,98 when at>0=>24,101=>a.Count(x=>Data[x].Cat>1&&Data[x].Pow>0&&Data[x].Pow<=60)*10,91 when at>0=>15,125 when at>=2=>15,5=>10,144=>14,26=>8,_=>0});}
 static void SetMoveRecord(PKM p,ushort m){
 if(p is ITechRecord r&&p.Context is EntityContext.Gen8 or EntityContext.Gen9){var permit=r.Permit;int j=permit.RecordPermitIndexes.IndexOf(m);if(j>=0&&j<permit.RecordCountUsed&&permit.IsRecordPermitted(j))r.SetMoveRecordFlag(j,true);}
 if(p is PA8&&p is IMoveShop8Mastery la){var permit=la.Permit;int j=permit.RecordPermitIndexes.IndexOf(m);if(j>=0&&j<permit.RecordCountUsed&&permit.IsRecordPermitted(j))la.SetPurchasedRecordFlag(j,true);}
 }
 static readonly HashSet<int> Generic=new(){268,234,275,270,220,287,297,640,538,158,219,269,281,282,283,284,285,540,1120,1885};
 static readonly HashSet<int> Hazard=new(){191,390,446,564,830,849};
 static readonly HashSet<int> Removal=new(){229,432,882};
 static readonly HashSet<int> Pivot=new(){369,521,812,881};
 static readonly HashSet<int> Support=new(){86,92,95,109,113,115,137,138,156,182,186,203,204,212,219,227,256,261,270,271,285,286,289,316,321,355,366,374,390,432,433,446,469,476,478,501,505,566,575,578,581,588,589,597,599,668,671,694,791,812,852,882};
 static readonly HashSet<int> PhysicalSetup=new(){14,104,106,110,112,116,133,151,159,164,187,200,339,349,397,468,504,526,673,747,775,837,872};
 static readonly HashSet<int> SpecialSetup=new(){97,104,106,110,112,116,133,151,159,164,187,254,268,322,334,347,417,433,455,475,483,489,504,538,574,602,659,694,741,747,800,811,852,873,887,889};
 static readonly Dictionary<int,string> SpeciesRole=new(){
 [113]="WALL",[242]="WALL",[143]="WALL",[197]="WALL",[205]="HAZARD",[227]="HAZARD",[437]="ROOM",[233]="SETUP_SPECIAL",[474]="SETUP_SPECIAL",[132]="TRANSFORM",[202]="COUNTER",[195]="WALL",[450]="SAND",[248]="SAND",[279]="RAIN",[324]="SUN",[38]="SUN",[460]="SNOW",[584]="SNOW",[36]="SUPPORT",[468]="SUPPORT",[547]="SUPPORT",[700]="WALL",[778]="SETUP_PHYSICAL",[212]="SETUP_PHYSICAL",[461]="FAST_PHYSICAL",[445]="SETUP_PHYSICAL",[149]="SETUP_PHYSICAL",[130]="SETUP_PHYSICAL",[373]="SETUP_PHYSICAL",[483]="ROOM",[487]="WALL",[479]="PIVOT",[462]="PIVOT",[594]="WALL",[598]="HAZARD",[591]="SUPPORT",[630]="WALL",[645]="PIVOT",[658]="FAST_SPECIAL",[663]="PIVOT",[681]="SETUP_PHYSICAL",[748]="WALL",[752]="WALL",[771]="WALL",[798]="SETUP_PHYSICAL",[812]="PIVOT",[823]="HAZARD",[861]="SUPPORT",[869]="SUPPORT",[887]="FAST_PHYSICAL",[895]="SETUP_SPECIAL",[900]="SETUP_PHYSICAL",[903]="FAST_PHYSICAL",[911]="SETUP_SPECIAL",[923]="SETUP_PHYSICAL",[925]="SUPPORT",[934]="WALL",[937]="SETUP_SPECIAL",[940]="PIVOT",[941]="PIVOT",[944]="SUPPORT",[945]="SUPPORT",[950]="WALL",[962]="PIVOT",[968]="HAZARD",[970]="HAZARD",[973]="FAST_PHYSICAL",[977]="WALL",[980]="WALL",[983]="SETUP_PHYSICAL",[984]="HAZARD",[985]="FAST_SPECIAL",[986]="WALL",[987]="FAST_SPECIAL",[988]="SETUP_PHYSICAL",[989]="PIVOT",[990]="HAZARD",[991]="PIVOT",[993]="FAST_SPECIAL",[995]="SETUP_PHYSICAL",[1000]="SETUP_SPECIAL",[1001]="WALL",[1002]="WALL",[1003]="WALL",[1004]="FAST_SPECIAL",[1015]="SUPPORT",[1020]="SETUP_PHYSICAL",[1021]="SETUP_PHYSICAL",[1022]="FAST_PHYSICAL",[1023]="ROOM"};
 static string Role(PKM p){
  string? requested=Environment.GetEnvironmentVariable("CBOX_VARIANT_ROLE");if(requested is not null)return requested;
  var pi=p.PersonalInfo;
  bool phys=pi.ATK>=pi.SPA;
  if(p.Context is EntityContext.Gen8a or EntityContext.Gen9a)return (phys?"ACTION_PHYSICAL":"ACTION_SPECIAL");
  if(p.Species==38&&p.Form==1)return "SNOW";
  if(SpeciesRole.TryGetValue(p.Species,out var role))return role;
  if(pi.HP+(pi.DEF+pi.SPD)/2>=180&&Math.Max(pi.ATK,pi.SPA)<110)return "WALL";
  if(pi.SPE>=95)return phys?"FAST_PHYSICAL":"FAST_SPECIAL";
  if(pi.SPE<=55&&Math.Max(pi.ATK,pi.SPA)>=105)return phys?"SLOW_PHYSICAL":"SLOW_SPECIAL";
  return phys?"SETUP_PHYSICAL":"SETUP_SPECIAL";
 }
 static bool IsSupport(string role)=>role is "WALL" or "HAZARD" or "SUPPORT" or "ROOM" or "RAIN" or "SUN" or "SAND" or "SNOW" or "PIVOT";
 static bool IsSetup(string role)=>role is "SETUP_PHYSICAL" or "SETUP_SPECIAL";
 static int WeatherAbility(string role)=>role switch{"RAIN"=>2,"SUN"=>70,"SAND"=>45,"SNOW"=>117,_=>-1};
 static int WeatherMove(string role)=>role switch{"RAIN"=>240,"SUN"=>241,"SAND"=>201,"SNOW"=>pSnow,_=>-1};
 const int pSnow=883;
 static bool RoleMove(PKM p,ushort m,string role){
  if(role=="TRANSFORM")return m==144;
  if(role=="COUNTER")return m is 68 or 243 or 194 or 227;
  if(role=="WALL")return Recovery.Contains(m)||m is 92 or 261 or 182 or 114 or 149;
  if(role=="HAZARD")return Hazard.Contains(m)||Removal.Contains(m);
  if(role=="SUPPORT")return Support.Contains(m)||Recovery.Contains(m);
  if(role=="ROOM")return m==433||Recovery.Contains(m);
  if(role=="PIVOT")return Pivot.Contains(m)||Removal.Contains(m);
  if(role is "RAIN" or "SUN" or "SAND" or "SNOW")return m==WeatherMove(role)||role=="SNOW"&&m==258||Pivot.Contains(m)||Recovery.Contains(m)||m==694;
  if(role=="SETUP_PHYSICAL")return PhysicalSetup.Contains(m);
  if(role=="SETUP_SPECIAL")return SpecialSetup.Contains(m);
  return false;
 }
 static readonly HashSet<int> Setup=new(){14,97,104,106,110,112,116,133,151,159,164,187,200,254,268,322,334,339,347,349,397,417,433,455,468,475,483,489,504,526,538,574,602,659,673,694,741,747,775,800,811,837,852,872,873,887,889,900};
 static readonly HashSet<int> Recovery=new(){105,135,156,208,234,235,236,273,303,355,456,461,659,668,803,849};
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Same(PKM p,PKM o)=>p.Species==o.Species&&p.Form==o.Form&&p.Gender==o.Gender&&p.ID32==o.ID32&&p.OriginalTrainerName==o.OriginalTrainerName&&p.OriginalTrainerGender==o.OriginalTrainerGender&&p.Language==o.Language&&p.Version==o.Version&&p.PID==o.PID&&p.EncryptionConstant==o.EncryptionConstant&&p.Nature==o.Nature&&p.CurrentLevel==o.CurrentLevel&&p.MetLevel==o.MetLevel&&p.IsShiny==o.IsShiny&&p.IV_HP==o.IV_HP&&p.IV_ATK==o.IV_ATK&&p.IV_DEF==o.IV_DEF&&p.IV_SPA==o.IV_SPA&&p.IV_SPD==o.IV_SPD&&p.IV_SPE==o.IV_SPE;
 static double MoveScore(PKM p,ushort m,bool phys){
  if(m==0||!Data.TryGetValue(m,out var d)||MoveInfo.IsDummiedMove(p,m))return 0;
  string roleName=Role(p);
  if(d.Cat==1){
   if(RoleMove(p,m,roleName))return roleName=="TRANSFORM"||roleName=="ROOM"?105:IsSupport(roleName)?74:68;
   if(roleName.StartsWith("ACTION"))return Recovery.Contains(m)?53:Setup.Contains(m)?44:20;
   return Recovery.Contains(m)?43:Setup.Contains(m)?39:18;
  }
  double power=d.Pow==0?38:d.Pow;double stab=MoveInfo.GetType(m,p.Context)==p.PersonalInfo.Type1||MoveInfo.GetType(m,p.Context)==p.PersonalInfo.Type2?1.35:1;
  double role=(phys==(d.Cat==2))?1:0.64;
  if(p.Context!=EntityContext.Gen9a&&p.Ability==101&&power<=60)power*=1.5;
  if(p.Context!=EntityContext.Gen9a&&p.Ability==91&&stab>1)stab=1.6;
  return power*d.Acc/100.0*stab*role/2+Math.Max(0,d.Priority)*9+(RoleMove(p,m,roleName)?22:0);
 }
 static double Score(PKM p,bool phys){
  var m=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)&&!MoveInfo.IsDummiedMove(p,x)).ToArray();
  var a=m.Where(x=>Data[x].Cat>1).ToArray();int st=m.Length-a.Length;
  string role=Role(p);int distinct=a.Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count();
  int recovery=m.Count(x=>Recovery.Contains(x));int setup=m.Count(x=>Setup.Contains(x));int roleCount=m.Count(x=>RoleMove(p,x,role));
  double value=m.Sum(x=>MoveScore(p,x,phys))+distinct*12-14*(a.Length-distinct)-Math.Max(0,recovery-1)*55-Math.Max(0,setup-1)*44;
  if(role=="TRANSFORM"||role=="COUNTER")return value+roleCount*70;
  if(IsSupport(role)){value+=Math.Min(roleCount,2)*42;value-=Math.Max(0,st-3)*35;value-=a.Length==0?45:0;}
  else if(IsSetup(role)){value+=roleCount>0?65:0;value-=Math.Max(0,st-1)*45;value-=a.Length<2?70:0;}
  else{value-=Math.Max(0,st-1)*38;value-=a.Length<2?65:0;}
  if(role=="ROOM"&&m.Contains((ushort)433))value+=75;
  if(role=="HAZARD"&&m.Any(x=>Hazard.Contains(x)))value+=50;
  if(role=="PIVOT"&&m.Any(x=>Pivot.Contains(x)))value+=55;
  if(role=="WALL"&&recovery>0)value+=48;
  if(WeatherAbility(role)==p.Ability&&m.Any(x=>x==WeatherMove(role)||role=="SNOW"&&x==258))value-=55;
  return value;
 }
 static string Spread(PKM p)=>$"{p.EV_HP},{p.EV_ATK},{p.EV_DEF},{p.EV_SPA},{p.EV_SPD},{p.EV_SPE}";
 static IEnumerable<int> Items(PKM p,bool phys,SaveFile save){
  if(p.Context is EntityContext.Gen7b or EntityContext.Gen8a)yield break;
  if(!Generic.Contains(p.HeldItem)&&p.HeldItem!=0){yield return p.HeldItem;yield break;}
  var a=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int st=a.Count(x=>Data[x].Cat==1),atk=a.Length-st,types=a.Where(x=>Data[x].Cat>1).Select(x=>MoveInfo.GetType(x,p.Context)).Distinct().Count();
  bool za=p.Context==EntityContext.Gen9a;
  string role=Role(p);
  if(p.Species==132&&!za){yield return 287;yield return 275;}
  if(p.Species==202&&!za){yield return 234;yield return 158;}
  if(!za&&CanEvolve(p,save)&&IsSupport(role)&&p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD>=150)yield return 538;
  if(p.Species==25)yield return 236;
  if(p.Species is 104 or 105)yield return 258;
  if(p.Species is 83 or 865)yield return 259;
  if(p.Species is 380 or 381)yield return 225;
  if(!za&&p.Ability==62&&phys&&atk>0)yield return 273;
  if(!za&&p.Ability==90)yield return 272;
  if(!za&&p.Ability==98&&atk>0&&!IsSupport(role))yield return 270;
  if(!za&&(role is "RAIN" or "SUN" or "SAND" or "SNOW")&&(p.Ability==WeatherAbility(role)||a.Any(x=>x==WeatherMove(role))))yield return role switch{"RAIN"=>285,"SUN"=>284,"SAND"=>283,_=>282};
  if(!za&&a.Any(x=>x is 113 or 115 or 694))yield return 269;
  if(!za&&role=="ROOM")yield return 219;
  if(!za&&(role is "HAZARD" or "PIVOT"))yield return 1120;
  if(!za&&IsSupport(role)){yield return 234;yield return 540;yield return 158;}
  if(!za&&IsSetup(role)&&st>0){yield return 270;yield return 234;yield return 275;}
  if(st==0&&atk>=3&&!za&&!IsSupport(role)&&a.Count(x=>Data[x].Cat==(phys?2:3))>=3){yield return phys?220:297;yield return 640;}
  if(st>0&&(a.Any(x=>Recovery.Contains(x))||p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD>=220))yield return 234;
  if(atk>=3&&types>=3)yield return 268;
  if(p.PersonalInfo.HP+p.PersonalInfo.DEF+p.PersonalInfo.SPD<165)yield return 275;
  if(atk>=2)yield return 270;
  yield return 234;yield return p.HeldItem;
 }
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var inv=save.Inventory;
  var learn=GameData.GetLearnSource(save.Version);var changes=new Dictionary<int,PKM>();int occupied=0,eligible=0,protectedCount=0,unknown=0,moveChanged=0,evChanged=0,natureChanged=0,itemChanged=0,tests=0,rejected=0,learnCandidates=0,suggestCandidates=0,machineCandidates=0,eggCandidates=0,tutorCandidates=0,abilityTests=0,abilityChanged=0,preEvolutionCandidates=0;
  using var log=new StreamWriter(Path.Combine(output,"variants74.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tAbility\tNatureBefore\tNatureAfter\tEVBefore\tEVAfter\tMovesBefore\tMovesAfter\tItemBefore\tItemAfter\tNativePool\tTests\tRole\tScoreBefore\tScoreAfter\tStatus\tOldHash\tNewHash\tAbilityAfter\tAbilitySlotBefore\tAbilitySlotAfter\tMachinePool\tEggPool\tTutorPool\tPreEvolutionPool\tCanEvolve");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;occupied++;var la=new LegalityAnalysis(old);if(!old.ChecksumValid||!la.Valid)throw new IOException("Baseline illegal");
   var e=la.EncounterOriginal;var p=old.Clone();
   bool phys=old.PersonalInfo.ATK+old.EV_ATK/4>=old.PersonalInfo.SPA+old.EV_SPA/4;
   string role=Role(old);if(role.EndsWith("PHYSICAL"))phys=true;else if(role.EndsWith("SPECIAL"))phys=false;double before=Score(old,phys);int local=0,native=0,machine=0,egg=0,tutor=0,pre=0;string state="UNCHANGED";
   void Log(){log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{old.Ability}\t{old.StatAlignment}\t{p.StatAlignment}\t{Spread(old)}\t{Spread(p)}\t{string.Join(",",Moves(old))}\t{string.Join(",",Moves(p))}\t{old.HeldItem}\t{p.HeldItem}\t{native}\t{local}\t{role}\t{before:F2}\t{Score(p,phys):F2}\t{state}\t{H(old)}\t{H(p)}\t{p.Ability}\t{old.AbilityNumber}\t{p.AbilityNumber}\t{machine}\t{egg}\t{tutor}\t{pre}\t{CanEvolve(old,save)}");}
   if(old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||e is MysteryGift or IFixedTrainer {IsFixedTrainer:true}){protectedCount++;state="PRESERVED_SOURCE";Log();continue;}
   if(Moves(old).Any(x=>x!=0&&!Data.ContainsKey(x))){unknown++;state="PRESERVED_UNKNOWN_METADATA";Log();continue;}
   eligible++;
   var pool=new HashSet<ushort>(Moves(old).Where(x=>x!=0));Span<ushort> temp=stackalloc ushort[4];
   for(int lv=1;lv<=old.CurrentLevel;lv++){temp.Clear();learn.SetEncounterMoves(old.Species,old.Form,(byte)lv,temp);foreach(var m in temp)if(m!=0&&pool.Add(m)){native++;learnCandidates++;}}
   var evos=la.Info.EvoChainsAllGens.Get(old.Context);
   bool[] flags=new bool[2048];
   foreach(var evo in evos){
    foreach(var kind in new[]{MoveSourceType.AllMachines,MoveSourceType.SharedEggMove,MoveSourceType.AllTutors,MoveSourceType.LevelUp|MoveSourceType.Evolve|MoveSourceType.RelearnMoves}){
     Array.Clear(flags);
     learn.GetAllMoves(flags,old,evo,kind);
     for(int j=1;j<flags.Length;j++)if(flags[j]){
      if(kind==MoveSourceType.AllMachines)machine++;else if(kind==MoveSourceType.SharedEggMove)egg++;else if(kind==MoveSourceType.AllTutors)tutor++;
      if(pool.Add((ushort)j)&&evo.Species!=old.Species)pre++;
     }
    }
   }
   machineCandidates+=machine;eggCandidates+=egg;tutorCandidates+=tutor;preEvolutionCandidates+=pre;
   temp.Clear();la.GetSuggestedCurrentMoves(temp);foreach(var m in temp)if(m!=0&&pool.Add(m))suggestCandidates++;
   bool Test(PKM q){local++;tests++;q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();if(!Same(q,old)||!Valid(q,e)){rejected++;return false;}return true;}
   var ranked=pool.Where(m=>Data.ContainsKey(m)&&!MoveInfo.IsDummiedMove(old,m)).OrderByDescending(m=>MoveScore(old,m,phys)+(RoleMove(old,m,role)?35:0)).ThenBy(m=>m).Take(20).ToArray();
   for(int round=0;round<3;round++){
    PKM? best=null;double high=Score(p,phys);var now=Moves(p);
    foreach(var m in ranked){if(now.Contains(m))continue;
     for(int j=0;j<4;j++){if(now[j]==0&&j>p.MoveCount)continue;
      var set=now.ToArray();set[j]=m;set=set.Where(x=>x!=0).Concat(Enumerable.Repeat((ushort)0,4)).Take(4).ToArray();
      var q=p.Clone();q.SetMoves(set);q.HealPP();double s=Score(q,phys);if(s<=high+0.01)continue;SetMoveRecord(q,m);if(!Test(q))continue;best=q;high=s;
     }
    }
    if(best is null)break;p=best;
   }
   var mm=Moves(p).Where(x=>x!=0&&Data.ContainsKey(x)).ToArray();int physical=mm.Count(x=>Data[x].Cat==2),special=mm.Count(x=>Data[x].Cat==3);
   if(p is PK8 or PB8 or PK9 or PA9&&(Math.Max(physical,special)>=2&&physical!=special||IsSupport(role))){
    bool dir=physical>special;var q=p.Clone();q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;
    if(IsSupport(role)){
     q.EV_HP=252;
     if(role=="ROOM"){if(dir)q.EV_ATK=252;else q.EV_SPA=252;q.EV_DEF=6;q.StatAlignment=dir?Nature.Brave:Nature.Quiet;}
     else if(q.PersonalInfo.DEF<=q.PersonalInfo.SPD){q.EV_DEF=252;q.EV_SPD=6;q.StatAlignment=dir?Nature.Impish:Nature.Bold;}
     else{q.EV_SPD=252;q.EV_DEF=6;q.StatAlignment=dir?Nature.Careful:Nature.Calm;}
    }else{
     if(dir)q.EV_ATK=252;else q.EV_SPA=252;
     if(q.PersonalInfo.SPE>=80){q.EV_SPE=252;q.EV_HP=6;q.StatAlignment=dir?Nature.Jolly:Nature.Timid;}else{q.EV_HP=252;q.EV_DEF=6;q.StatAlignment=dir?Nature.Adamant:Nature.Modest;}
    }
    if(Test(q))p=q;
   }
   if(p is PK8 or PB8 or PK9){
    var best=p;double high=AbilityScore(p);
    for(int slot=0;slot<3;slot++){
     if(p.Context==EntityContext.Gen8&&p.AbilityNumber==4&&slot!=2)continue;
     var q=p.Clone();q.RefreshAbility(slot);if(q.Ability==0||q.AbilityNumber==p.AbilityNumber||q.Ability==p.Ability)continue;
     abilityTests++;double score=AbilityScore(q);if(score<=high+0.01||!Test(q))continue;best=q;high=score;
    }
    p=best;
   }
   if(p.Context is not (EntityContext.Gen7b or EntityContext.Gen8a))foreach(var id in Items(p,physical>=special,save).Distinct()){
    if(id<=0||save.Version==GameVersion.ZA&&ItemStorage9ZA.IsUniqueHeldItem((ushort)id)||!inv.Pouches.Any(x=>x.CanContain((ushort)id)&&inv.IsLegal(x.Type,(ushort)id,1)))continue;
    if(id==p.HeldItem)break;var q=p.Clone();q.HeldItem=id;if(Test(q)){p=q;break;}
   }
   bool fit=role switch{
 "FAST_PHYSICAL"=>physical>=2&&physical>=special,
 "FAST_SPECIAL"=>special>=2&&special>=physical,
 "SETUP_PHYSICAL"=>physical>=2&&mm.Any(m=>PhysicalSetup.Contains(m)&&Data[m].Cat==1),
 "SETUP_SPECIAL"=>special>=2&&mm.Any(m=>SpecialSetup.Contains(m)&&Data[m].Cat==1),
 "WALL"=>mm.Any(m=>Recovery.Contains(m))&&mm.Any(m=>Data[m].Cat>1),
 "SUPPORT"=>mm.Any(m=>Data[m].Cat==1&&Support.Contains(m))&&mm.Count(m=>Data[m].Cat==1)>=2,
 _=>false};
   if(!fit){p=old.Clone();state="NO_ROLE_FIT";Log();continue;}
   if(!Stored(p).SequenceEqual(Stored(old))){
    if(!Same(p,old)||!Valid(p,e))throw new IOException("Candidate");copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);
    if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;state="VERIFIED_WRITE";
    if(!Moves(old).SequenceEqual(Moves(p)))moveChanged++;if(Spread(old)!=Spread(p))evChanged++;if(old.StatAlignment!=p.StatAlignment)natureChanged++;if(old.HeldItem!=p.HeldItem)itemChanged++;if(old.AbilityNumber!=p.AbilityNumber)abilityChanged++;
   }else state="VERIFIED_EXISTING_ROLE";Log();
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Stored(q).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Slot");if(q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Readback legality");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var summary=new{occupied,eligible,protectedCount,unknown,changed=changes.Count,moveChanged,evChanged,natureChanged,itemChanged,tests,rejected,learnCandidates,suggestCandidates,machineCandidates,eggCandidates,tutorCandidates,preEvolutionCandidates,abilityTests,abilityChanged,limitation="Species-specific tactical role rules plus fallback base-stat roles; native evolution move pools; bounded score search, not competitive optimization. Game-specific legality checks; original RNG fields and source preserved. Z-A and LA use action-role branches."};var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}
