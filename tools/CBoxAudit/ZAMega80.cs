using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
internal static class ZAMega80 {
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
 static bool Valid(PKM p,IEncounterable enc){p.RefreshChecksum();var l=new LegalityAnalysis(p);return p.ChecksumValid&&l.Valid&&Equals(enc,l.EncounterOriginal);}
 static bool SameShiny(PKM a,PKM b)=>a.IsShiny==b.IsShiny&&(!a.IsShiny||(a.ShinyXor==0)==(b.ShinyXor==0));
 static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
 public static int Run(string path,string output,string manifest){
  var raw=File.ReadAllBytes(path);var sav=RealCarrier.Load(path);if(sav.Version!=GameVersion.ZA)throw new IOException("ZA only");
  var copy=sav.Clone();Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,sav.SlotCount).Select(i=>sav.GetBoxSlotAtIndex(i)).ToArray();var bag=sav.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).ToArray();var party=Enumerable.Range(0,sav.PartyCount).Select(i=>Stored(sav.GetPartySlotAtIndex(i))).ToArray();
  var used=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  var gp=Environment.GetEnvironmentVariable("CBOX_GLOBAL");if(gp!=null)foreach(var l in File.ReadLines(gp)){var a=l.Split('\t');used.Add((Convert.ToUInt32(a[0],16),Convert.ToUInt32(a[1],16)));}
  var changes=new Dictionary<int,PKM>();var seeds=new Dictionary<int,(GenerateParam9a param,ulong seed)>();int next=Array.FindIndex(prior,p=>p.Species==0),added=0,edited=0;long trials=0;
  var src=File.ReadLines(manifest).Skip(1).Select(x=>x.Split('\t')).ToArray();
  using var log=new StreamWriter(Path.Combine(output,"mega-edits.tsv"));log.WriteLine("Slot\tSourceSlot\tSpecies\tForm\tBeforeItem\tAfterItem\tShiny\tIVTotal\tScale\tEC\tPID\tSeed\tMethod\tHash\tLegal");
  foreach(var r in src){
   int index=int.Parse(r[0]),item=int.Parse(r[1]);string method=r[2];var old=(PA9)prior[index];var enc=new LegalityAnalysis(old).EncounterOriginal;
   if(old.Species==0||old.IsAlpha||!Valid(old,enc)||old is IHomeTrack{HasTracker:true})throw new IOException("Baseline "+index);
   var q=(PA9)old.Clone();int dest=index;ulong chosen=0;string proof="";
   if(method=="alternate"){
    var s=RealCarrier.Load(r[3]);q=(PA9)s.GetBoxSlotAtIndex(int.Parse(r[4]));
    if(q.Species!=old.Species||q.Form!=old.Form||q.IsAlpha||!SameShiny(q,old)||q.IVTotal!=old.IVTotal||q.CurrentLevel!=old.CurrentLevel||!Valid(q,enc)||used.Contains((q.EncryptionConstant,q.PID)))throw new IOException("Alternate not compatible");
    dest=next++;added++;
   }else if(method=="native"){
    var pi=PersonalTable.ZA[enc.Species,enc.Form];var param=enc switch{EncounterSlot9a x=>x.GetParams(pi,old.IsShiny,old.IsShiny),EncounterStatic9a x=>x.GetParams(pi,old.IsShiny,old.IsShiny),EncounterGift9a x=>x.GetParams(pi),_=>throw new IOException("Unsupported native")};
    var c=EncounterCriteria.Unrestricted with{Shiny=old.IsShiny?Shiny.Always:Shiny.Never,IV_HP=(sbyte)old.IV_HP,IV_ATK=(sbyte)old.IV_ATK,IV_DEF=(sbyte)old.IV_DEF,IV_SPA=(sbyte)old.IV_SPA,IV_SPD=(sbyte)old.IV_SPD,IV_SPE=(sbyte)old.IV_SPE};
    var stream=new Xoroshiro128Plus((((ulong)old.EncryptionConstant<<32)|old.PID)^0xABCD803179CD0F32UL);bool ok=false;
    for(int j=0;j<1200000;j++){
     ulong seed=stream.Next();int count=6-param.FlawlessIVs;int first=param.Correlation==LumioseCorrelation.SkipTrainer?2:3;
     if(param.Shiny==Shiny.Random)first+=old.IsShiny?(j/32)%param.RollCount:param.RollCount-1;
     if(param.Correlation!=LumioseCorrelation.PreApplyIVs&&param.FlawlessIVs>0)first+=param.FlawlessIVs+(j/128)%12;
     int gd=param.GenderRatio is PersonalInfo.RatioMagicGenderless or PersonalInfo.RatioMagicFemale or PersonalInfo.RatioMagicMale?0:1;int ad=param.Ability is AbilityPermission.Any12 or AbilityPermission.Any12H?1:0;int nd=param.Nature.IsFixed?0:1;
     if(count>0&&old.IVTotal==186&&!param.IVs.IsSpecified){
      if(old.Scale==255&&param.SizeType==SizeType9.RANDOM){if(!MaxSizeConstraint.TrySample(first,count,first+count+gd+ad+nd+(j/8)%4,j%8,seed,out seed))continue;}
      else if(!LAReverse6V.TrySample(first,seed,out seed,count))continue;
     }
     trials++;var g=(PA9)old.Clone();if(!LumioseRNG.GenerateData(g,param,c,seed)||g.IVTotal!=old.IVTotal||g.IsAlpha||g.Gender!=old.Gender||!SameShiny(g,old)||g.AbilityNumber!=old.AbilityNumber||g.Scale!=old.Scale||used.Contains((g.EncryptionConstant,g.PID)))continue;
     q=(PA9)old.Clone();q.PID=g.PID;q.EncryptionConstant=g.EncryptionConstant;q.Nature=g.Nature;q.Scale=g.Scale;q.HeldItem=item;q.ResetPartyStats();q.RefreshChecksum();
     if(!LumioseRNG.Verify(q,param,seed)||!Valid(q,enc))continue;chosen=seed;proof=seed.ToString("X16");dest=next++;seeds[dest]=(param,seed);added++;ok=true;break;
    }
    if(!ok)throw new IOException("No native seed for "+old.Species+" / "+item);
   }else if(method=="item")edited++;
   else throw new IOException("Unknown method");
   q.HeldItem=item;q.ResetPartyStats();q.RefreshChecksum();
   if(!Valid(q,enc)||q.IsAlpha||q.Species!=old.Species||q.Form!=old.Form||q.IVTotal!=old.IVTotal||q.CurrentLevel!=old.CurrentLevel||q.Scale!=old.Scale||!SameShiny(q,old)||dest>=copy.SlotCount||copy.IsBoxSlotOverwriteProtected(dest))throw new IOException("Invalid candidate "+index+" "+item+" "+new LegalityAnalysis(q).Report());
   if(method!="item"&&!used.Add((q.EncryptionConstant,q.PID)))throw new IOException("Duplicate new identity");
   copy.SetBoxSlotAtIndex(q,dest,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));var back=copy.GetBoxSlotAtIndex(dest);if(!Stored(back).SequenceEqual(Stored(q)))throw new IOException("Slot write");changes[dest]=back;
   log.WriteLine($"{dest}\t{index}\t{q.Species}\t{q.Form}\t{old.HeldItem}\t{q.HeldItem}\t{q.IsShiny}\t{q.IVTotal}\t{q.Scale}\t{q.EncryptionConstant:X8}\t{q.PID:X8}\t{proof}\t{method}\t{Hash(Stored(q))}\tTrue");
  }
  var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=sav.Version||read.ID32!=sav.ID32||read.OT!=sav.OT||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  int occupied=0,legal=0,shiny=0,alpha=0;var seen=new HashSet<(uint,uint)>();
  using var audit=new StreamWriter(Path.Combine(output,"entities.tsv"));audit.WriteLine("Slot\tSpecies\tForm\tShiny\tHeldItem\tEC\tPID\tHash\tLegal\tReport");
  for(int i=0;i<prior.Length;i++){var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Readback "+i);if(p.Species==0)continue;if(!p.ChecksumValid||!seen.Add((p.EncryptionConstant,p.PID)))throw new IOException("Identity");
   var la=new LegalityAnalysis(p);occupied++;if(la.Valid)legal++;if(p.IsShiny)shiny++;if(p is IAlpha{IsAlpha:true})alpha++;
   if(changes.ContainsKey(i)&&!la.Valid)throw new IOException("Changed illegal");if(seeds.TryGetValue(i,out var proof2)&&!LumioseRNG.Verify((PA9)p,proof2.param,proof2.seed))throw new IOException("Seed replay");
   audit.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.IsShiny}\t{p.HeldItem}\t{p.EncryptionConstant:X8}\t{p.PID:X8}\t{Hash(Stored(p))}\t{la.Valid}\t{Clean(la.Report())}");
  }
  if(!raw.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllBytes(Path.Combine(output,"main"),data);
  File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{occupied,legal,shiny,alpha,added,edited,seedProven=seeds.Count,trials,sourceSha256=Hash(raw),outputSha256=Hash(data)},new JsonSerializerOptions{WriteIndented=true}));return 0;
 }
}
