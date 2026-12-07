using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
internal static class V74Rng {
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static void Six(PKM p){p.IV_HP=p.IV_ATK=p.IV_DEF=p.IV_SPA=p.IV_SPD=p.IV_SPE=31;if(p is IHyperTrain ht)ht.HyperTrainFlags=0;if(p is PB7 b)b.ResetCalculatedValues();p.ResetPartyStats();}
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var occupied=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  if(Environment.GetEnvironmentVariable("CBOX_GLOBAL") is {} global)foreach(var row in File.ReadLines(global)){var x=row.Split('\t');occupied.Add((Convert.ToUInt32(x[0],16),Convert.ToUInt32(x[1],16)));}
  var scope=File.ReadLines(Environment.GetEnvironmentVariable("CBOX_SCOPE")??throw new IOException("Missing scope")).Select(int.Parse).ToHashSet();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var changes=new Dictionary<int,PKM>();var c=EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
  var counts=new Dictionary<string,int>();using var log=new StreamWriter(Path.Combine(output,"rng74.tsv"));log.WriteLine("Slot\tSpecies\tForm\tOrigin\tCardID\tRawCardIVs\tBeforeIV\tAfterIV\tStatus\tModel\tWitnessEC\tWitnessPID\tOldHash\tNewHash\tTrials");
  foreach(int i in scope.Order()){
   var old=prior[i];var a=new LegalityAnalysis(old);if(old.Species==0||old.IVTotal==186||!a.Valid||!old.ChecksumValid)throw new IOException("Baseline");
   var e=a.EncounterOriginal;var q=old.Clone();string status="UNSUPPORTED",model="",card="",raw="",wec="",wpid="";int trials=0;
   bool protectedSlot=old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||old is IHomeTrack{HasTracker:true};
   if(e is MysteryGift gift){
    var iv=new int[6];gift.GetIVs(iv);raw=string.Join(",",iv);card=gift.CardID.ToString();
    model="CARD_TEMPLATE_IV";
    if(iv.Any(v=>v>=0&&v<31))status="FIXED_CARD_IV";
    else if(iv.Any(v=>v!=31&&v is <252 or >255))status="UNKNOWN_CARD_ENCODING";
    else if(protectedSlot)status="PROTECTED_TRACKER_OR_SLOT";
    else if(gift is WC8 or WC9 or WB7){
     var tr=new SimpleTrainerInfo(old.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=old.Language};
     try{
      trials++;var g=gift.ConvertToPKM(tr,c);wec=g.EncryptionConstant.ToString("X8");wpid=g.PID.ToString("X8");
      if(g.IVTotal!=186)status="GENERATOR_NO_6V";
      else{Six(q);status=Valid(q,e)?"PASS":"TEMPLATE_CLONE_REJECTED";}
     }catch(Exception ex){status="GENERATOR_EXCEPTION";model+=":"+ex.GetType().Name;}
    }
    }else if(e is EncounterSlot9a za&&old is PA9){
    model="ZA_NATIVE_GF2_EXPLICIT_ORIGIN";
    status="BOUNDED_NO_HIT";
    var param=za.GetParams(PersonalTable.ZA[za.Species,za.Form],false,false);
    var criteria=c with{Shiny=old.IsShiny?Shiny.Always:Shiny.Never,Gender=(Gender)old.Gender};
    int cap=20000;int ivPass=0,seedPass=0,legalPass=0;string last="";
    var rng=new Xoroshiro128Plus(((ulong)old.EncryptionConstant<<32)|old.PID);
    for(int j=0;j<cap&&!protectedSlot;j++){
      ulong seed=rng.Next();int start=3+(param.Correlation==LumioseCorrelation.PreApplyIVs?0:param.FlawlessIVs);
      if(!LAReverse6V.TrySample(start,seed,out seed,6-param.FlawlessIVs))continue;
      trials++;
      var g=(PA9)old.Clone();
      if(!LumioseRNG.GenerateData(g,param,criteria,seed)||g.IVTotal!=186)continue;
      ivPass++;
      if(g.Gender!=old.Gender||g.IsShiny!=old.IsShiny||g.AbilityNumber!=old.AbilityNumber||g.Nature!=old.Nature)continue;
      if(old is IScaledSize3{Scale:255}&&g.Scale!=255)continue;
      if(!LumioseRNG.Verify(g,param,seed))continue;seedPass++;
      if(occupied.Contains((g.EncryptionConstant,g.PID)))continue;
      var candidate=(PA9)old.Clone();Six(candidate);candidate.EncryptionConstant=g.EncryptionConstant;candidate.PID=g.PID;candidate.Scale=g.Scale;candidate.ResetPartyStats();candidate.RefreshChecksum();
      var check=new LegalityAnalysis(candidate);if(!check.Valid){last=check.Report().Replace('\n',' ').Replace('\r',' ');continue;}legalPass++;
      if(!Equals(e,check.EncounterOriginal)){last="SELECTED_OTHER_ORIGIN:"+check.EncounterOriginal.LongName;continue;}
      q=candidate;status="PASS";wec=seed.ToString("X16");wpid=g.PID.ToString("X8");break;
    }
    Console.WriteLine($"ZA DIAG slot={i} species={old.Species} origin={za.Species} IV={ivPass} seed={seedPass} legal={legalPass} last={last}");
   }else if(e is EncounterEgg8 or EncounterEgg8b or EncounterEgg9 or EncounterFixed9){
    model=e is EncounterEgg8b?"BDSP_EGG_PARENT_INHERITANCE_MODEL":e is EncounterFixed9?"SV_FIXED_INDEPENDENT_IV_MODEL":"EGG_INHERITANCE_MODEL";
    if(protectedSlot||!RealCarrier.Own(old,save))status="PROTECTED_TRACKER_OR_SLOT";
    else if(e is IEncounterConvertible conv){
     var tr=new SimpleTrainerInfo(old.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=old.Language};
     var criteria=c with{Shiny=old.IsShiny?Shiny.Always:Shiny.Never,Gender=(Gender)old.Gender,Nature=old.Nature};
     status="NO_ACCEPTED_GENERATOR";
     for(int j=0;j<128;j++){
      trials++;PKM g;try{g=conv.ConvertToPKM(tr,criteria);}catch{continue;}
      if(g.IVTotal!=186)continue;
      q=old.Clone();Six(q);
      // BDSP egg EC is produced by the egg model. Keep PID, which the model explicitly treats separately.
      if(e is EncounterEgg8b){if(g.Gender!=old.Gender||g.Nature!=old.Nature)continue;q.EncryptionConstant=g.EncryptionConstant;if(occupied.Contains((q.EncryptionConstant,q.PID)))continue;}
      if(!Valid(q,e))continue;
      wec=g.EncryptionConstant.ToString("X8");wpid=g.PID.ToString("X8");status="PASS";break;
     }
    }
   }
   if(status=="PASS"){
    if(q.IVTotal!=186||!Valid(q,e)||(e is not EncounterSlot9a&&q.PID!=old.PID)||q.Species!=old.Species||q.Form!=old.Form||q.Gender!=old.Gender||q.Nature!=old.Nature||q.AbilityNumber!=old.AbilityNumber||q.ID32!=old.ID32||q.CurrentLevel!=old.CurrentLevel||q.MetLevel!=old.MetLevel)throw new IOException("Invariant");
    copy.SetBoxSlotAtIndex(q,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(q))||!Valid(back,e))throw new IOException("Write");changes[i]=back;occupied.Add((q.EncryptionConstant,q.PID));
   }else q=old;
   counts[status]=counts.GetValueOrDefault(status)+1;log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{e.GetType().Name}\t{card}\t{raw}\t{old.IVTotal}\t{q.IVTotal}\t{status}\t{model}\t{wec}\t{wpid}\t{H(old)}\t{H(q)}\t{trials}");
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Version!=save.Version||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i]))||p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Readback slot");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Original changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{target=scope.Count,changed=changes.Count,counts,limitation="Card template generator witness, not actual redemption history. Egg parent inheritance assumptions; BDSP EC model witness, not actual parent or console seed proof. No HOME validation."},new JsonSerializerOptions{WriteIndented=true}));return 0;
 }
}
