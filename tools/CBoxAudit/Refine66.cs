using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
internal static class Refine66
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Alpha(PKM p)=>p is IAlphaReadOnly{IsAlpha:true};
 static void Refresh(PKM p){if(p is PA8 la){la.ResetHeight();la.ResetWeight();}p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
 static bool Valid(PKM p,IEncounterable e){Refresh(p);var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool Same(PKM p,PKM old)=>p.Species==old.Species&&p.Form==old.Form&&p.Gender==old.Gender&&p.IsShiny==old.IsShiny&&(!p.IsShiny||(p.ShinyXor==0)==(old.ShinyXor==0))&&Alpha(p)==Alpha(old)&&p.CurrentLevel==old.CurrentLevel&&p.ID32==old.ID32&&p.OriginalTrainerName==old.OriginalTrainerName;
 static bool Size(PKM p,PKM old)=>p is not IScaledSize3 s||old is not IScaledSize3 o||o.Scale!=255||s.Scale==255;
 static void GV(PKM p){if(p is IGanbaru g){g.GV_HP=(byte)(10-GanbaruExtensions.GetBias(p.IV_HP));g.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(p.IV_ATK));g.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(p.IV_DEF));g.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPA));g.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPD));g.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPE));}}
 static PKM? Search(PKM old,IEncounterable enc,HashSet<(uint,uint)> used,int cap,out ulong hit,out int trials,out string model){
  hit=0;trials=0;model="UNSUPPORTED";if(old.IVTotal==186)return null;
  var c=EncounterCriteria.Unrestricted with{Shiny=old.IsShiny?Shiny.Always:Shiny.Never,Gender=(Gender)old.Gender,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
  var stream=new Xoroshiro128Plus(Util.Rand.Rand64());
  if(old is PA8 orig&&enc is EncounterSlot8a e){
   var type=e.Type.ToString();byte rolls=(byte)(7+(type=="MassOutbreakMassive"?12:type=="MassOutbreakRegular"?25:0));
   byte ratio=e.Gender switch{Gender.Male=>PersonalInfo.RatioMagicMale,Gender.Female=>PersonalInfo.RatioMagicFemale,_=>PersonalTable.LA[e.Species,e.Form].Gender};
   var param=new OverworldParam8a(e.IsAlpha,ratio,e.FlawlessIVCount,rolls,e.Shiny);model="LA_WILD";
   for(int j=0;j<cap;j++){ulong seed=stream.Next();int count=6-param.FlawlessIVs;
    int extra=param.FlawlessIVs==0?0:param.FlawlessIVs+(j/Math.Max(1,rolls-1))%8;
    int first=(old.IsShiny?3+j%Math.Max(1,rolls-1):rolls+2)+extra;
    if(count>0&&param.Shiny==Shiny.Random&&!LAReverse6V.TrySample(first,seed,out seed,count))continue;trials++;
    var q=orig.Clone();if(!Overworld8aRNG.TryApplyFromSeed(q,c,param,seed)||q.IVTotal!=186)continue;
    q.StatAlignment=orig.StatAlignment;q.Scale=q.HeightScalar;GV(q);Refresh(q);
    if(!Same(q,old)||!Size(q,old)||used.Contains((q.EncryptionConstant,q.PID))||!Overworld8aRNG.Verify(q,seed,param)||!Valid(q,enc))continue;hit=seed;return q;
   }
  }else if(old is PA8 staticOld&&enc is EncounterStatic8a se){
   byte ratio=se.Gender switch{0=>PersonalInfo.RatioMagicMale,1=>PersonalInfo.RatioMagicFemale,_=>PersonalTable.LA[se.Species,se.Form].Gender};
   var param=new OverworldParam8a(se.IsAlpha,ratio,se.FlawlessIVCount,1,se.Shiny);
   bool independent=se.Method==EncounterStatic8aCorrelation.Fixed;
   model=independent?"LA_STATIC_INDEPENDENT_EC_MODEL":"LA_STATIC_CORRELATED";
   if(se.Shiny.IsShiny()!=old.IsShiny&&se.Shiny!=Shiny.Random)return null;
   for(int j=0;j<cap;j++){
    ulong seed=stream.Next();int count=6-param.FlawlessIVs;
    int first=3+param.FlawlessIVs+(param.FlawlessIVs==0?0:j%12);
    if(count>0&&!LAReverse6V.TrySample(first,seed,out seed,count))continue;
    trials++;
    var q=staticOld.Clone();
    if(!Overworld8aRNG.TryApplyFromSeed(q,c,param,seed)||q.IVTotal!=186)continue;
    if(se.HasFixedHeight)q.HeightScalar=se.HeightScalar;
    if(se.HasFixedWeight)q.WeightScalar=se.WeightScalar;
    q.Scale=q.HeightScalar;q.StatAlignment=staticOld.StatAlignment;GV(q);Refresh(q);
    if(!Overworld8aRNG.Verify(q,seed,param,se.HasFixedHeight,se.HasFixedWeight))continue;
    if(independent)q.EncryptionConstant=old.EncryptionConstant;
    Refresh(q);
    if(!Same(q,old)||!Size(q,old)||(!independent&&used.Contains((q.EncryptionConstant,q.PID)))||!Valid(q,enc))continue;
    if(independent&&q.PID==old.PID)continue;
    if(used.Contains((q.EncryptionConstant,q.PID)))continue;
    hit=seed;return q;
   }
  }else if(old is PA9 pa&&enc is EncounterSlot9a or EncounterStatic9a or EncounterGift9a){
   var pi=PersonalTable.ZA[enc.Species,enc.Form];
   var param=enc switch{EncounterSlot9a x=>x.GetParams(pi,old.IsShiny,old.IsShiny),EncounterStatic9a x=>x.GetParams(pi,old.IsShiny,old.IsShiny),EncounterGift9a x=>x.GetParams(pi),_=>throw new IOException("Unsupported")};
   model=param.Correlation.ToString();var test=old.Clone();test.IV_HP=test.IV_ATK=test.IV_DEF=test.IV_SPA=test.IV_SPD=test.IV_SPE=31;
   if(param.IVs.IsSpecified&&!Legal.GetIsFixedIVSequenceValidSkipRand(param.IVs,test)){model="FIXED_IV";return null;}
   for(int j=0;j<cap;j++){ulong seed=stream.Next();
    if(param.Correlation is (LumioseCorrelation.Normal or LumioseCorrelation.PreApplyIVs or LumioseCorrelation.SkipTrainer)&&!param.IVs.IsSpecified&&param.FlawlessIVs<6){
     int first=param.Correlation==LumioseCorrelation.SkipTrainer?2:3;if(param.Shiny==Shiny.Random)first+=old.IsShiny?j%Math.Max(1,(int)param.RollCount):param.RollCount-1;
     int extra=param.Correlation==LumioseCorrelation.PreApplyIVs||param.FlawlessIVs==0?0:param.FlawlessIVs+(j/Math.Max(1,(int)param.RollCount))%8;
     if(!LAReverse6V.TrySample(first+extra,seed,out seed,6-param.FlawlessIVs))continue;
    }trials++;var q=pa.Clone();if(!LumioseRNG.GenerateData(q,param,c,seed)||q.IVTotal!=186)continue;
    q.StatAlignment=pa.StatAlignment;q.HyperTrainFlags=0;
    if(q.Species==666&&q.Form==8&&enc is EncounterGift9a{Species:665,Form:8,Location:30029}){q.Ability=pa.Ability;q.AbilityNumber=pa.AbilityNumber;}
    Refresh(q);if(!Same(q,old)||!Size(q,old)||used.Contains((q.EncryptionConstant,q.PID))||!LumioseRNG.Verify(q,param,seed)||!Valid(q,enc))continue;hit=seed;return q;
   }
  }
  return null;
 }
 static PKM? EvolveGift(SaveFile save,PKM source,HashSet<(uint,uint)> used){
  var enc=new LegalityAnalysis(source).EncounterOriginal;
  if(enc is not IEncounterConvertible conv||enc is not (WA9 or EncounterGift9a))return null;
  var tr=new SimpleTrainerInfo(source.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=source.Language};
  for(int i=0;i<12;i++){
   try{var p=conv.ConvertToPKM(tr,EncounterCriteria.Unrestricted with{Shiny=Shiny.Never});if(p is not PA9 z||z.IsShiny||z.Species!=665||z.Form!=source.Form||used.Contains((z.EncryptionConstant,z.PID)))continue;
    z.MetDate=source.MetDate;z.Species=666;z.Form=source.Form;z.CurrentLevel=(byte)Math.Max(12,(int)z.CurrentLevel);z.Nickname=SpeciesName.GetSpeciesNameGeneration(666,z.Language,z.Generation);z.IsNicknamed=false;
    z.SetMoveset();z.HealPP();z.SetPlusFlags(z.PersonalInfo,PlusRecordApplicatorOption.LegalCurrentTM);
    if(Valid(z,enc))return z;
    z.RefreshAbility(z.AbilityNumber==4?2:z.AbilityNumber==2?1:0);if(Valid(z,enc))return z;
   }catch(Exception){}
  }return null;
 }
 public static int Run(string path,string mode,string pool,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);var copy=save.Clone();Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var used=File.ReadLines(pool).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Split('\t')).Select(x=>(Convert.ToUInt32(x[0],16),Convert.ToUInt32(x[1],16))).ToHashSet();
  var expected=prior.ToArray();var scope=Environment.GetEnvironmentVariable("CBOX_REFINE_NEW") is {} f?File.ReadLines(f).ToHashSet():null;
  var inv=copy.Inventory;int cap=int.Parse(Environment.GetEnvironmentVariable("CBOX_REFINE_BUDGET")??"5000");
  int targets=0,iv=0,ht=0,ev=0,gv=0,av=0,items=0,changed=0,viv=0,vivFail=0;long trials=0;
  using var log=new StreamWriter(Path.Combine(output,"refine.tsv"));log.WriteLine("Slot\tSpecies\tForm\tGender\tShiny\tOldIV\tNewIV\tSeed\tModel\tTrials\tChanges");
  for(int i=0;i<prior.Length;i++){
   var old=prior[i];if(old.Species==0)continue;var a=new LegalityAnalysis(old);if(!old.ChecksumValid||!a.Valid)throw new IOException("Baseline");
   if(scope is not null&&!scope.Contains($"{old.EncryptionConstant:X8}\t{old.PID:X8}")||save.IsBoxSlotOverwriteProtected(i)||old.IsEgg||!RealCarrier.Own(old,save)||old is IHomeTrack{HasTracker:true}||a.EncounterOriginal is MysteryGift or IFixedTrainer{IsFixedTrainer:true})continue;
   targets++;var e=a.EncounterOriginal;var p=old.Clone();var edits=new List<string>();ulong seed=0;int n=0;string model="";
   if(p.IVTotal!=186&&p is PA8 or PA9){var q=Search(p,e,used,cap,out seed,out n,out model);trials+=n;if(q is not null){p=q;iv++;used.Add((p.EncryptionConstant,p.PID));edits.Add("NATIVE6V");}}
   void Try(string name,Action<PKM> change){var q=p.Clone();try{change(q);if(!Same(q,old)||!Valid(q,e)||Stored(q).SequenceEqual(Stored(p)))return;p=q;edits.Add(name);}catch(Exception){}}
   if(Environment.GetEnvironmentVariable("CBOX_REFINE_IV_ONLY")=="1"&&edits.Count==0)continue;
   if(Environment.GetEnvironmentVariable("CBOX_REFINE_IV_ONLY")!="1"&&p is IHyperTrain&&p.IVTotal!=186&&p is not PA8)Try("HT",q=>{var t=(IHyperTrain)q;t.HT_HP=q.IV_HP!=31;t.HT_ATK=q.IV_ATK!=31;t.HT_DEF=q.IV_DEF!=31;t.HT_SPA=q.IV_SPA!=31;t.HT_SPD=q.IV_SPD!=31;t.HT_SPE=q.IV_SPE!=31;});
   if(Environment.GetEnvironmentVariable("CBOX_REFINE_IV_ONLY")!="1"){
   if(p is IAwakened)Try("AV200",q=>((IAwakened)q).AwakeningMaximize());
   if(p is IGanbaru)Try("GV10",GV);
   if(p is PK8 or PB8 or PK9 or PA9&&p.EVTotal!=510)Try("EV510",q=>{q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;var pi=q.PersonalInfo;if(pi.ATK>=pi.SPA)q.EV_ATK=252;else q.EV_SPA=252;if(pi.SPE>=75){q.EV_SPE=252;q.EV_HP=6;}else{q.EV_HP=252;q.EV_DEF=6;}});
   if(p is not PB7)Try("NATURE",q=>{var pi=q.PersonalInfo;q.StatAlignment=pi.ATK>=pi.SPA?(pi.SPE>=90?Nature.Jolly:Nature.Adamant):(pi.SPE>=90?Nature.Timid:Nature.Modest);});
   if(p is IDynamaxLevel&&p.Context==EntityContext.Gen8)Try("DYNAMAX",q=>((IDynamaxLevel)q).DynamaxLevel=10);
   if(p is IGigantamax&&p.Context==EntityContext.Gen8)Try("GMAX",q=>((IGigantamax)q).CanGigantamax=true);
   Try("FRIENDSHIP",q=>q.CurrentFriendship=255);
   Try("RELEARN",q=>{Span<ushort> m=stackalloc ushort[4];m.Clear();new LegalityAnalysis(q).GetSuggestedRelearnMovesFromEncounter(m);q.SetRelearnMoves(m);});
   if(p.MoveCount<4)Try("MOVES",q=>{Span<ushort> m=stackalloc ushort[4];m.Clear();new LegalityAnalysis(q).GetSuggestedCurrentMoves(m);var list=new[]{q.Move1,q.Move2,q.Move3,q.Move4}.Where(x=>x!=0).Concat(m.ToArray().Where(x=>x!=0)).Distinct().Take(4).ToList();while(list.Count<4)list.Add(0);q.SetMoves(list.ToArray());q.HealPP();});
   if(p.HeldItem==0&&save.Context is not (EntityContext.Gen7b or EntityContext.Gen8a)){
    foreach(var id in CoverageRefine.Items(p,save)){if(id==0||save.Version==GameVersion.ZA&&ItemStorage9ZA.IsUniqueHeldItem((ushort)id))continue;if(!inv.Pouches.Any(x=>x.CanContain((ushort)id)&&inv.IsLegal(x.Type,(ushort)id,1)))continue;Try("ITEM",q=>q.HeldItem=id);if(p.HeldItem!=0)break;}
   }
   }
   if(edits.Contains("HT"))ht++;if(edits.Contains("EV510"))ev++;if(edits.Contains("GV10"))gv++;if(edits.Contains("AV200"))av++;if(edits.Contains("ITEM"))items++;
   if(edits.Count==0)continue;
   copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));expected[i]=copy.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(expected[i]))||!Valid(expected[i],e))throw new IOException("Write");changed++;
   log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.Gender}\t{p.IsShiny}\t{old.IVTotal}\t{p.IVTotal}\t{(seed==0?"":seed.ToString("X16"))}\t{model}\t{n}\t{string.Join(",",edits)}");
  }
  if(save.Version==GameVersion.ZA&&mode!="no-viv"){
   using var vl=new StreamWriter(Path.Combine(output,"vivillon.tsv"));vl.WriteLine("Form\tStatus\tSlot\tEC\tPID");
   var free=new Queue<int>(Enumerable.Range(0,prior.Length).Where(i=>prior[i].Species==0&&!save.IsBoxSlotOverwriteProtected(i)));
   for(byte form=0;form<20;form++){
    if(expected.Any(p=>p.Species==666&&p.Form==form)){vl.WriteLine($"{form}\tPRESENT");continue;}
    var src=expected.FirstOrDefault(p=>p.Species==665&&p.Form==form);if(src is null||free.Count==0){vivFail++;vl.WriteLine($"{form}\tNO_NATIVE_SOURCE");continue;}
    var q=EvolveGift(save,src,used);if(q is null){vivFail++;vl.WriteLine($"{form}\tUNRESOLVED");continue;}
    int slot=free.Dequeue();copy.SetBoxSlotAtIndex(q,slot,EntityImportSettings.FromFlags(EntityImportFlags.Checksum|EntityImportFlags.Dex));expected[slot]=copy.GetBoxSlotAtIndex(slot);if(!Stored(q).SequenceEqual(Stored(expected[slot]))||!Valid(expected[slot],new LegalityAnalysis(q).EncounterOriginal))throw new IOException("Vivillon");used.Add((q.EncryptionConstant,q.PID));viv++;vl.WriteLine($"{form}\tADDED\t{slot}\t{q.EncryptionConstant:X8}\t{q.PID:X8}");
   }
  }
  if(copy is SAV7b gg)gg.FixStoragePreWrite();
  var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  var final=Enumerable.Range(0,read.SlotCount).Select(i=>read.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();if(final.Any(p=>!p.ChecksumValid||!new LegalityAnalysis(p).Valid)||!final.Select(H).Order().SequenceEqual(expected.Where(p=>p.Species!=0).Select(H).Order()))throw new IOException("Readback");
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var summary=new{targets,changed,iv,ht,ev,gv,av,items,trials,viv,vivFail,occupied=final.Length,true6v=final.Count(x=>x.IVTotal==186),shiny=final.Count(x=>x.IsShiny),limitation="Bounded LA/ZA native 6V seed search, verified training fields and native event evolution. No game/HOME proof. Existing level and gender retained."};
  var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}