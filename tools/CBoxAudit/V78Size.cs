using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
using System.Reflection;
internal static class V78Size{
 static byte[] Bytes(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Bytes(p)));
 static bool Valid(PKM p,IEncounterable e){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(e,a.EncounterOriginal);}
 static bool SameShiny(PKM a,PKM b)=>a.IsShiny==b.IsShiny&&(!a.IsShiny||(a.ShinyXor==0)==(b.ShinyXor==0));
 static string Clean(string s)=>s.Replace('\t',' ').Replace('\n',' ').Replace('\r',' ');
 static string Template(IEncounterable e){
  var fields=e.GetType().GetProperties(BindingFlags.Instance|BindingFlags.Public).Where(x=>x.CanRead&&x.GetIndexParameters().Length==0&&(x.PropertyType.IsPrimitive||x.PropertyType.IsEnum||x.PropertyType==typeof(string))).OrderBy(x=>x.Name);
  return e.GetType().Name+";"+string.Join(";",fields.Select(x=>{try{return x.Name+"="+Clean(x.GetValue(e)?.ToString()??"");}catch{return x.Name+"=?";}}));
 }
 static void Refresh(PKM p){if(p is PA8 a){a.ResetHeight();a.ResetWeight();}p.ResetPartyStats();p.RefreshChecksum();}
 static bool SameCore(PKM a,PKM b)=>a.Species==b.Species&&a.Form==b.Form&&a.Gender==b.Gender&&SameShiny(a,b)&&a.ID32==b.ID32&&a.OriginalTrainerName==b.OriginalTrainerName&&a.CurrentLevel==b.CurrentLevel&&a.MetLevel==b.MetLevel&&a.IV_HP==b.IV_HP&&a.IV_ATK==b.IV_ATK&&a.IV_DEF==b.IV_DEF&&a.IV_SPA==b.IV_SPA&&a.IV_SPD==b.IV_SPD&&a.IV_SPE==b.IV_SPE&&a.Ability==b.Ability&&a.AbilityNumber==b.AbilityNumber&&a.StatAlignment==b.StatAlignment&&a.HeldItem==b.HeldItem&&a.Move1==b.Move1&&a.Move2==b.Move2&&a.Move3==b.Move3&&a.Move4==b.Move4;
 public static int Run(string path,string output){
  var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
  var used=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  if(Environment.GetEnvironmentVariable("CBOX_GLOBAL") is {} gpath)foreach(var row in File.ReadLines(gpath)){var v=row.Split('\t');used.Add((Convert.ToUInt32(v[0],16),Convert.ToUInt32(v[1],16)));}
  var pool=Environment.GetEnvironmentVariable("CBOX_SV_POOL") is {} fpath?File.ReadLines(fpath).Skip(1).Select(x=>x.Split('\t')).Select(x=>(F:int.Parse(x[0]),Seed:Convert.ToUInt32(x[1],16),Xor:int.Parse(x[2]))).ToArray():[];
  int budget=int.Parse(Environment.GetEnvironmentVariable("CBOX_SIZE_BUDGET")??"24000");
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();var party=Enumerable.Range(0,save.PartyCount).Select(i=>Bytes(save.GetPartySlotAtIndex(i))).ToArray();
  var changes=new Dictionary<int,PKM>();var counts=new Dictionary<string,int>();void Inc(string s)=>counts[s]=counts.GetValueOrDefault(s)+1;
  using var log=new StreamWriter(Path.Combine(output,"size78.tsv"));
  log.WriteLine("Slot\tSpecies\tForm\tOrigin\tOriginSpecies\tOriginForm\tTemplate\tBeforeScale\tAfterScale\tStatus\tModel\tFixedSize\tAttempts\tSixHits\tMaxHits\tPreserveHits\tSeed\tModelEC\tOldHash\tNewHash\tNatureBefore\tNatureAfter\tAddedJumbo");
  foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
   if(old.Species==0)continue;var a=new LegalityAnalysis(old);if(!old.ChecksumValid||!a.Valid)throw new IOException("Baseline");
   var e=a.EncounterOriginal;var p=old.Clone();string status="NOT_SIZE_FIELD",model="",fix="",seedText="",modelEC="";int attempts=0,six=0,max=0,preserved=0;bool jumbo=false;
   int before=old is IScaledSize3 s?s.Scale:-1;bool protect=old.IsEgg||save.IsBoxSlotOverwriteProtected(i)||old is IHomeTrack{HasTracker:true}||!RealCarrier.Own(old,save)||e is MysteryGift or IFixedTrainer{IsFixedTrainer:true};
   var stream=new Xoroshiro128Plus((((ulong)old.EncryptionConstant<<32)|old.PID)^0x783756A4B1C99217UL);
   var c=EncounterCriteria.Unrestricted with{Shiny=old.IsShiny?Shiny.Always:Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
   if(before>=0){
    status=before==255?"ALREADY_MAX":before==0?"PRESERVE_MIN":"NOT_IMPLEMENTED";
    if(old is PA8&&e is EncounterStatic8a la&&la.HasFixedHeight){fix=la.HeightScalar.ToString();if(la.HeightScalar!=255&&before!=255)status="FIXED_TEMPLATE_SIZE";}
    GenerateParam9a? zp=old is PA9?e switch{EncounterSlot9a x=>x.GetParams(PersonalTable.ZA[e.Species,e.Form],old.IsShiny,old.IsShiny),EncounterStatic9a x=>x.GetParams(PersonalTable.ZA[e.Species,e.Form],old.IsShiny,old.IsShiny),EncounterGift9a x=>x.GetParams(PersonalTable.ZA[e.Species,e.Form]),_=>null}:null;
    if(zp is {} zfix&&zfix.SizeType==SizeType9.VALUE){fix=zfix.Scale.ToString();if(zfix.Scale!=255&&before!=255)status="FIXED_TEMPLATE_SIZE";}
    if(e is EncounterStatic9 st&&st.ScaleType==SizeType9.VALUE&&st.Size!=255&&before!=255){fix=st.Size.ToString();status="FIXED_TEMPLATE_SIZE";}
    if(e is WA9 wa&&wa.Scale<255&&before!=255){fix=wa.Scale.ToString();status="FIXED_TEMPLATE_SIZE";}
    if(e is WC9 wc&&wc.Scale<255&&before!=255&&wc.CardID is not (1 or 6 or 501 or 1501)){fix=wc.Scale.ToString();status="FIXED_TEMPLATE_SIZE";}
    if(e is EncounterDist9 dist&&dist.ScaleType==SizeType9.VALUE&&dist.Scale!=255&&before!=255){fix=dist.Scale.ToString();status="FIXED_TEMPLATE_SIZE";}
    if(e is EncounterMight9 might&&might.ScaleType==SizeType9.VALUE&&might.Scale!=255&&before!=255){fix=might.Scale.ToString();status="FIXED_TEMPLATE_SIZE";}
    if(before is >0 and <255&&status!="FIXED_TEMPLATE_SIZE"){
     if(protect)status="PROTECTED_SOURCE";
     else if(old.IVTotal!=186)status="PRESERVE_NON6V";
     else if(old is PA8 laOld&&e is EncounterStatic8a se){
      model=se.Method==EncounterStatic8aCorrelation.Fixed?"LA_STATIC_INDEPENDENT_EC":"LA_STATIC_CORRELATED";status="BOUNDED_NO_HIT";
      byte ratio=se.Gender switch{0=>PersonalInfo.RatioMagicMale,1=>PersonalInfo.RatioMagicFemale,_=>PersonalTable.LA[se.Species,se.Form].Gender};
      var param=new OverworldParam8a(se.IsAlpha,ratio,se.FlawlessIVCount,1,se.Shiny);
      for(int j=0;j<budget;j++){
       ulong seed=stream.Next();int count=6-param.FlawlessIVs,first=3+param.FlawlessIVs+(param.FlawlessIVs==0?0:(j/32)%12);
       int gd=ratio is PersonalInfo.RatioMagicGenderless or PersonalInfo.RatioMagicFemale or PersonalInfo.RatioMagicMale?0:1;
       if(count>0&&!se.HasFixedHeight&&!MaxSizeConstraint.TrySample(first,count,first+count+2+gd+(j/8)%4,j%8,seed,out seed))continue;
       if(count>0&&se.HasFixedHeight&&!LAReverse6V.TrySample(first,seed,out seed,count))continue;
       attempts++;var g=(PA8)laOld.Clone();if(!Overworld8aRNG.TryApplyFromSeed(g,c,param,seed)||g.IVTotal!=186)continue;six++;
       if(se.HasFixedHeight)g.HeightScalar=se.HeightScalar;if(se.HasFixedWeight)g.WeightScalar=se.WeightScalar;g.Scale=g.HeightScalar;if(g.Scale!=255)continue;max++;
       if(g.Gender!=old.Gender||!SameShiny(g,old)||g.AbilityNumber!=old.AbilityNumber||!Overworld8aRNG.Verify(g,seed,param,se.HasFixedHeight,se.HasFixedWeight))continue;
       var q=(PA8)old.Clone();q.EncryptionConstant=se.Method==EncounterStatic8aCorrelation.Fixed?old.EncryptionConstant:g.EncryptionConstant;q.PID=g.PID;q.Nature=g.Nature;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.Scale=g.Scale;Refresh(q);
       if(!SameCore(q,old)||used.Contains((q.EncryptionConstant,q.PID)))continue;preserved++;
       var projection=q.Clone();projection.EncryptionConstant=g.EncryptionConstant;if(!Overworld8aRNG.Verify(projection,seed,param,se.HasFixedHeight,se.HasFixedWeight)||!Valid(q,e))continue;
       p=q;status="PASS";seedText=seed.ToString("X16");modelEC=g.EncryptionConstant.ToString("X8");break;
      }
     }else if(old is PA9&&zp is {} param){
      model="ZA_"+param.Correlation;status="BOUNDED_NO_HIT";
      if(param.SizeType!=SizeType9.RANDOM||param.IVs.IsSpecified||param.Correlation==LumioseCorrelation.ReApplyIVs){status="UNIMPLEMENTED_MODEL";}
      else for(int j=0;j<budget;j++){
       ulong seed=stream.Next();int count=6-param.FlawlessIVs;int first=param.Correlation==LumioseCorrelation.SkipTrainer?2:3;
       if(param.Shiny==Shiny.Random)first+=old.IsShiny?(j/32)%param.RollCount:param.RollCount-1;
       if(param.Correlation!=LumioseCorrelation.PreApplyIVs&&param.FlawlessIVs>0)first+=param.FlawlessIVs+(j/128)%12;
       int gd=param.GenderRatio is PersonalInfo.RatioMagicGenderless or PersonalInfo.RatioMagicFemale or PersonalInfo.RatioMagicMale?0:1;int ad=param.Ability is AbilityPermission.Any12 or AbilityPermission.Any12H?1:0;int nd=param.Nature.IsFixed?0:1;
       if(count>0&&!MaxSizeConstraint.TrySample(first,count,first+count+gd+ad+nd+(j/8)%4,j%8,seed,out seed))continue;
       attempts++;var g=(PA9)old.Clone();if(!LumioseRNG.GenerateData(g,param,c,seed)||g.IVTotal!=186)continue;six++;if(g.Scale!=255)continue;max++;
       if(!SameShiny(g,old)||g.Gender!=old.Gender||g.AbilityNumber!=old.AbilityNumber||used.Contains((g.EncryptionConstant,g.PID)))continue;preserved++;
       var q=(PA9)old.Clone();q.PID=g.PID;q.EncryptionConstant=g.EncryptionConstant;q.Nature=g.Nature;q.Scale=255;Refresh(q);
       if(!SameCore(q,old)||!LumioseRNG.Verify(q,param,seed)||!Valid(q,e))continue;p=q;status="PASS";seedText=seed.ToString("X16");break;
      }
      }else if(old is PK9 ps&&e is EncounterStatic9 st9){
      model="SV_STATIC64";status="BOUNDED_NO_HIT";
      var pi=PersonalTable.SV[st9.Species,st9.Form];
      var param64=new GenerateParam9(st9.Species,pi.Gender,st9.FlawlessIVCount,1,0,0,st9.ScaleType,st9.Size,st9.Ability,st9.Shiny);
      if(st9.IVs.IsSpecified){status="FIXED_IV_TEMPLATE_REVIEW";}
      else if(st9.ScaleType==SizeType9.RANDOM)for(int j=0;j<budget;j++){
       ulong seed=stream.Next();int count=6-param64.FlawlessIVs;int first=3+param64.FlawlessIVs+(param64.FlawlessIVs==0?0:(j/64)%12);
       int gd=param64.GenderRatio is PersonalInfo.RatioMagicGenderless or PersonalInfo.RatioMagicFemale or PersonalInfo.RatioMagicMale?0:1;
       int ad=param64.Ability is AbilityPermission.Any12 or AbilityPermission.Any12H?1:0;
       // Height and weight consume four accepted draws before Scale; rejection offsets sampled.
       if(count>0&&!MaxSizeConstraint.TrySample(first,count,first+count+gd+ad+1+4+(j/8)%8,j%8,seed,out seed))continue;
       attempts++;var g=(PK9)old.Clone();if(!Encounter9RNG.GenerateData(g,param64,c,seed)||g.IVTotal!=186)continue;six++;if(g.Scale!=255)continue;max++;
       if(!SameShiny(g,old)||g.Gender!=old.Gender||used.Contains((g.EncryptionConstant,g.PID)))continue;
       if(!Encounter9RNG.IsMatch(g,param64,seed))continue;preserved++;
       var q=(PK9)old.Clone();q.PID=g.PID;q.EncryptionConstant=g.EncryptionConstant;q.Nature=st9.Nature.IsFixed?st9.Nature:g.Nature;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.Scale=255;q.TeraTypeOriginal=(MoveType)Tera9RNG.GetTeraType(seed,st9.TeraType,st9.Species,st9.Form);if(q.TeraType!=ps.TeraType)q.TeraTypeOverride=ps.TeraType;Refresh(q);
       if(!SameCore(q,old)||!Valid(q,e))continue;p=q;status="PASS";seedText=seed.ToString("X16");break;
      }
     }else if(old is PK9 pk&&(e is EncounterTera9 or EncounterDist9)){
      var pi=PersonalTable.SV[e.Species,e.Form];var f=((IFlawlessIVCount)e).FlawlessIVCount;
      var t=e as EncounterTera9;var d=e as EncounterDist9;
      var raidParam=t is not null?new GenerateParam9(e.Species,pi.Gender,f,1,0,0,0,0,t.Ability,t.Shiny):new GenerateParam9(e.Species,pi.Gender,f,1,0,0,d!.ScaleType,d.Scale,d.Ability,d.Shiny,d.Nature);
      model="SV_RAID32";status="BOUNDED_NO_HIT";
      if(d is not null&&d.ScaleType==SizeType9.VALUE&&d.Scale!=255){fix=d.Scale.ToString();status="FIXED_TEMPLATE_SIZE";}
      else if(d is not null&&d.GetType().GetProperty("IVs")?.GetValue(d) is IndividualValueSet ivs&&ivs.IsSpecified){status="UNIMPLEMENTED_FIXED_IV_MODEL";}
      else{
       var selected=pool.Where(x=>x.F==f&&(raidParam.Shiny!=Shiny.Random||(old.IsShiny?x.Xor<16:x.Xor>=16))).Select(x=>x.Seed).ToArray();
       for(int j=0;j<selected.Length+budget;j++){
        uint seed=j<selected.Length?selected[j]:(uint)stream.Next();if(seed==uint.MaxValue)continue;attempts++;
        if(t is not null&&!t.CanBeEncountered(seed)||d is not null&&!d.CanBeEncountered(seed))continue;
        var g=(PK9)old.Clone();if(!Encounter9RNG.GenerateData(g,raidParam,c,seed)||g.IVTotal!=186)continue;six++;if(g.Scale!=255)continue;max++;
        if(!SameShiny(g,old)||g.Gender!=old.Gender||used.Contains((g.EncryptionConstant,g.PID)))continue;preserved++;
        var q=(PK9)old.Clone();q.EncryptionConstant=g.EncryptionConstant;q.PID=g.PID;q.Nature=g.Nature;q.HeightScalar=g.HeightScalar;q.WeightScalar=g.WeightScalar;q.Scale=255;q.TeraTypeOriginal=(MoveType)Tera9RNG.GetTeraType(seed,((IGemType)e).TeraType,e.Species,e.Form);if(q.TeraType!=pk.TeraType)q.TeraTypeOverride=pk.TeraType;Refresh(q);
        if(!SameCore(q,old)||!Encounter9RNG.IsMatch(q,raidParam,seed)||!Valid(q,e))continue;
        p=q;status="PASS";seedText=seed.ToString("X8");break;
       }
      }
     }
    }
   }
   if(status=="PASS"){
    if(p is PK9 z&&!z.RibbonMarkJumbo){var q=z.Clone();q.RibbonMarkJumbo=true;if(Valid(q,e)){p=q;jumbo=true;Inc("jumbo");}}
    if(!SameCore(p,old)||!Valid(p,e)||p is not IScaledSize3{Scale:255})throw new IOException("Invariant");
    copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(i);if(!Bytes(back).SequenceEqual(Bytes(p))||!Valid(back,e))throw new IOException("Write");changes[i]=back;used.Add((p.EncryptionConstant,p.PID));Inc("changed");
   }
   Inc(status);log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{e.GetType().Name}\t{e.Species}\t{e.Form}\t{Template(e)}\t{before}\t{(p is IScaledSize3 qsize?qsize.Scale:-1)}\t{status}\t{model}\t{fix}\t{attempts}\t{six}\t{max}\t{preserved}\t{seedText}\t{modelEC}\t{H(old)}\t{H(p)}\t{old.Nature}\t{p.Nature}\t{jumbo}");
  }
  var data=changes.Count==0?bytes:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.ID32!=save.ID32||read.OT!=save.OT||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Bytes(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  for(int i=0;i<prior.Length;i++){var q=read.GetBoxSlotAtIndex(i);if(!Bytes(q).SequenceEqual(Bytes(changes.GetValueOrDefault(i)??prior[i]))||q.Species!=0&&(!q.ChecksumValid||!new LegalityAnalysis(q).Valid))throw new IOException("Readback");}
  if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Original changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{counts,budget,limitation="Bounded native seed search; independent EC model explicitly labelled. Fixed size only where source explicitly defines it. No HOME or real gameplay proof."},new JsonSerializerOptions{WriteIndented=true}));return 0;
 }
}
