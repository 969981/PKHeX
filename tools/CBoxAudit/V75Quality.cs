using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
internal static class V75Quality {
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static string Clean(string x)=>x.Replace('\t',' ').Replace('\n',' ').Replace('\r',' ');
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Effective(PKM p)=>p.IVTotal==186||p is IHyperTrain h&&(p.IV_HP==31||h.HT_HP)&&(p.IV_ATK==31||h.HT_ATK)&&(p.IV_DEF==31||h.HT_DEF)&&(p.IV_SPA==31||h.HT_SPA)&&(p.IV_SPD==31||h.HT_SPD)&&(p.IV_SPE==31||h.HT_SPE);
 static string RM(PKM p)=>$"{p.RelearnMove1},{p.RelearnMove2},{p.RelearnMove3},{p.RelearnMove4}";
 static void Refresh(PKM p){if(p is PA8 la){la.ResetHeight();la.ResetWeight();}p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
 static void HT(PKM p){var h=(IHyperTrain)p;h.HT_HP=p.IV_HP!=31;h.HT_ATK=p.IV_ATK!=31;h.HT_DEF=p.IV_DEF!=31;h.HT_SPA=p.IV_SPA!=31;h.HT_SPD=p.IV_SPD!=31;h.HT_SPE=p.IV_SPE!=31;}
 static bool SameShiny(PKM p,PKM q)=>p.IsShiny==q.IsShiny&&(!p.IsShiny||(p.ShinyXor==0)==(q.ShinyXor==0));
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();
  var occupied=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  if(Environment.GetEnvironmentVariable("CBOX_GLOBAL") is {} global)foreach(var row in File.ReadLines(global)){var x=row.Split('\t');occupied.Add((Convert.ToUInt32(x[0],16),Convert.ToUInt32(x[1],16)));}
  var pool=File.ReadLines(Environment.GetEnvironmentVariable("CBOX_SV_POOL")??throw new IOException("Missing pool")).Skip(1).Select(l=>l.Split('\t')).Select(x=>(F:int.Parse(x[0]),Seed:Convert.ToUInt32(x[1],16),Xor:int.Parse(x[2]))).ToArray();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var changes=new Dictionary<int,PKM>();var counts=new Dictionary<string,int>();void Inc(string s)=>counts[s]=counts.GetValueOrDefault(s)+1;
  int budget=int.Parse(Environment.GetEnvironmentVariable("CBOX_SIZE_BUDGET")??"10000");
  using var log=new StreamWriter(Path.Combine(output,"quality75.tsv"));log.WriteLine("Slot\tSpecies\tForm\tLevel\tOrigin\tBeforeIV\tAfterIV\tBeforeEffective\tAfterEffective\tBeforeScale\tAfterScale\tBeforeRelearn\tAfterRelearn\tHTStatus\tRelearnStatus\tSizeStatus\tRNGStatus\tSeed\tOldHash\tNewHash");
  using var raidlog=new StreamWriter(Path.Combine(output,"rare-tera.tsv"));raidlog.WriteLine("Slot\tSpecies\tForm\tOriginSpecies\tOriginForm\tStars\tFlawless\tMap\tWeight\tMinSL\tMinVL\tCandidates\tEncounterHits\tSixHits\tShinyHits\tFormHits\tGenderHits\tNativeHits\tLegalHits\tSameTemplateHits\tStatus\tLastReport");
  using var sizeLog=new StreamWriter(Path.Combine(output,"size75.tsv"));sizeLog.WriteLine("Slot\tSpecies\tForm\tShiny\tAttempts\tNative6V\tMaxSize\tPreservationHits\tStatus\tSeed");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;Inc("occupied");var la=new LegalityAnalysis(old);if(!old.ChecksumValid||!la.Valid)throw new IOException("Baseline");
   var e=la.EncounterOriginal;var p=old.Clone();string ht="NOT_NEEDED",relearn="UNCHANGED",size="NOT_TARGET",rng="NOT_TARGET",seedText="";
   bool protectedSlot=old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||old is IHomeTrack{HasTracker:true};bool self=RealCarrier.Own(old,save)&&e is not (MysteryGift or IFixedTrainer{IsFixedTrainer:true});
   var criteria=EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
   // Full candidate pool replay, retaining native template and actual rare form. No forced EC or form conversion.
   if(!protectedSlot&&self&&old is PK9 pk9&&old.IVTotal!=186&&e is EncounterTera9 t&&old.Species is 925 or 982){
    var pi=PersonalTable.SV[t.Species,t.Form];var param=new GenerateParam9(t.Species,pi.Gender,t.FlawlessIVCount,1,0,0,0,0,t.Ability,t.Shiny);
    var selected=pool.Where(x=>x.F==t.FlawlessIVCount&&(old.IsShiny?x.Xor<16&&(x.Xor==0)==(old.ShinyXor==0):x.Xor>=16)).ToArray();
    int encHit=0,sixHit=0,shinyHit=0,formHit=0,genderHit=0,nativeHit=0,legalHit=0,sameHit=0;string last="";rng="POOL_NO_MATCH";
    foreach(var row in selected){
     if(!t.CanBeEncountered(row.Seed))continue;encHit++;
     var g=(PK9)old.Clone();if(!Encounter9RNG.GenerateData(g,param,criteria,row.Seed)||g.IVTotal!=186)continue;sixHit++;
     if(!SameShiny(g,old))continue;shinyHit++;
     bool rare=old.Species==925?old.Form==0:old.Form==1;
     if(t.Species!=old.Species&&((g.EncryptionConstant%100==0)!=rare))continue;formHit++;
     if(g.Gender!=old.Gender)continue;genderHit++;
     if(pk9.Scale is 0 or 255&&g.Scale!=pk9.Scale)continue;
     if(occupied.Contains((g.EncryptionConstant,g.PID)))continue;
     var q=(PK9)old.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.IV_HP=q.IV_ATK=q.IV_DEF=q.IV_SPA=q.IV_SPD=q.IV_SPE=31;q.HyperTrainFlags=0;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.Scale=g.Scale;q.Nature=g.Nature;q.TeraTypeOriginal=(MoveType)Tera9RNG.GetTeraType(row.Seed,t.TeraType,t.Species,t.Form);if(q.TeraType!=pk9.TeraType)q.TeraTypeOverride=pk9.TeraType;Refresh(q);
     if(!Encounter9RNG.IsMatch(q,param,row.Seed))continue;nativeHit++;
     var check=new LegalityAnalysis(q);if(!check.Valid){last=Clean(check.Report());continue;}legalHit++;
     if(!Equals(e,check.EncounterOriginal)){last="Other encounter: "+check.EncounterOriginal.LongName;continue;}sameHit++;
     p=q;rng="PASS";seedText=row.Seed.ToString("X8");Inc("rng_pass");occupied.Add((p.EncryptionConstant,p.PID));break;
    }
    raidlog.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{t.Species}\t{t.Form}\t{t.Stars}\t{t.FlawlessIVCount}\t{t.Map}\t{t.RandRate}\t{t.RandRateMinScarlet}\t{t.RandRateMinViolet}\t{selected.Length}\t{encHit}\t{sixHit}\t{shinyHit}\t{formHit}\t{genderHit}\t{nativeHit}\t{legalHit}\t{sameHit}\t{rng}\t{last}");
   }
   if(!Effective(p)&&p is IHyperTrain&&p.Context!=EntityContext.Gen8a){
    Inc("ht_target");ht="PROTECTED";
    if(!protectedSlot){var q=p.Clone();HT(q);Refresh(q);if(Valid(q,e)&&q.CurrentLevel==old.CurrentLevel){p=q;ht="PASS";Inc("ht_pass");}else{ht="REJECT:"+Clean(new LegalityAnalysis(q).Report());Inc("ht_reject");}}
   }
   if(!protectedSlot&&self){
    // Only fill an entirely absent relearn set from the original encounter; never erase inherited or event moves.
    if(RM(p)=="0,0,0,0"){
     Span<ushort> moves=stackalloc ushort[4];moves.Clear();new LegalityAnalysis(p).GetSuggestedRelearnMovesFromEncounter(moves);
     if(moves.ToArray().Any(x=>x!=0)){Inc("relearn_target");var q=p.Clone();q.SetRelearnMoves(moves);if(Valid(q,e)){p=q;relearn="PASS";Inc("relearn_pass");}else{relearn="REJECT";Inc("relearn_reject");}}
    }
    if(p is PA9 z&&e is EncounterSlot9a wild&&p.IVTotal==186&&z.Scale!=255&&z.Scale!=0&&wild.Correlation==LumioseCorrelation.Normal){
     Inc("size_target");int tries=0,six=0,max=0,keep=0;size="BOUNDED_NO_HIT";
     var pi=PersonalTable.ZA[wild.Species,wild.Form];var param=wild.GetParams(pi,false,false);
     if(param.SizeType==SizeType9.RANDOM&&param.FlawlessIVs==0){
      var stream=new Xoroshiro128Plus(((ulong)old.EncryptionConstant<<32)|old.PID);var c=criteria with{Shiny=old.IsShiny?Shiny.Always:Shiny.Never,Gender=(Gender)old.Gender};
      int gender=param.GenderRatio is PersonalInfo.RatioMagicGenderless or PersonalInfo.RatioMagicFemale or PersonalInfo.RatioMagicMale?0:1;
      int ability=param.Ability is AbilityPermission.Any12 or AbilityPermission.Any12H?1:0;
      int nature=param.Nature.IsFixed?0:1;
      for(int j=0;j<budget;j++){
       var raw=stream.Next();int shift=(j/8)%4;int carry=j%8;
       if(!MaxSizeConstraint.TrySample(3,6,9+gender+ability+nature+shift,carry,raw,out ulong seed))continue;tries++;
       var g=(PA9)p.Clone();if(!LumioseRNG.GenerateData(g,param,c,seed)||g.IVTotal!=186)continue;six++;
       if(g.Scale!=255)continue;max++;
       if(!SameShiny(g,p)||g.Gender!=p.Gender||g.Nature!=p.Nature||g.AbilityNumber!=p.AbilityNumber||occupied.Contains((g.EncryptionConstant,g.PID)))continue;keep++;
       var q=(PA9)p.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.Scale=g.Scale;Refresh(q);
       if(!LumioseRNG.Verify(q,param,seed)||!Valid(q,e))continue;
       p=q;occupied.Add((p.EncryptionConstant,p.PID));size="PASS";seedText=seed.ToString("X16");Inc("size_pass");break;
      }
     }
     sizeLog.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.IsShiny}\t{tries}\t{six}\t{max}\t{keep}\t{size}\t{(size=="PASS"?seedText:"")}");
    }
   }
   if(!Stored(p).SequenceEqual(Stored(old))){
    if(!Valid(p,e)||p.Species!=old.Species||p.Form!=old.Form||!SameShiny(p,old)||p.CurrentLevel!=old.CurrentLevel||p.MetLevel!=old.MetLevel||p.ID32!=old.ID32||p.Ability!=old.Ability||p.AbilityNumber!=old.AbilityNumber||p.Gender!=old.Gender||p.HeldItem!=old.HeldItem||p.StatAlignment!=old.StatAlignment||p.Move1!=old.Move1||p.Move2!=old.Move2||p.Move3!=old.Move3||p.Move4!=old.Move4)throw new IOException("Invariant");
    copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;Inc("changed");
   }
   log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{e.GetType().Name}\t{old.IVTotal}\t{p.IVTotal}\t{Effective(old)}\t{Effective(p)}\t{(old is IScaledSize3 a?a.Scale:-1)}\t{(p is IScaledSize3 b?b.Scale:-1)}\t{RM(old)}\t{RM(p)}\t{ht}\t{relearn}\t{size}\t{rng}\t{seedText}\t{H(old)}\t{H(p)}");
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Version!=save.Version||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i]))||p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Readback");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Original changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{counts,budget,limitation="Rare tera original template pool replay; legal hyper-training without level increase; empty relearn set native suggestions; bounded ZA normal wild joint IV/size search. No real gameplay history, HOME or competitive verification."},new JsonSerializerOptions{WriteIndented=true}));return 0;
 }
}
