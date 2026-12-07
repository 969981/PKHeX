using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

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
