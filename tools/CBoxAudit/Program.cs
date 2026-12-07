using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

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
