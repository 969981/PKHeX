using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
internal static class Album65
{
 static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
 static string H(PKM p)=>Convert.ToHexString(SHA256.HashData(Stored(p)));
 static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
 static bool Alpha(PKM p)=>p is IAlphaReadOnly{IsAlpha:true};
 static readonly HashSet<ushort> Dimorphic=[3,12,19,20,25,26,41,42,44,45,64,65,84,85,97,111,112,118,119,123,129,130,133,154,165,166,178,185,186,190,194,195,198,202,203,207,208,212,214,215,217,221,224,229,232,255,256,257,267,269,272,274,275,307,308,315,316,317,322,323,332,350,369,396,397,398,399,400,401,402,403,404,405,406,407,415,417,418,419,424,443,444,445,449,450,453,454,456,457,459,460,461,464,465,473,521,592,593,667,668,678,876,902,916];
 static (ushort S,byte F,uint A,byte G) Key(PKM p)=>(p.Species,p.Form,p.Species==869&&p is IFormArgument fa?fa.FormArgument:0,Visual(p)?p.Gender:(byte)2);
 static bool Visual(PKM p)=>Dimorphic.Contains(p.Species)&&p.PersonalInfo.Gender is >0 and <254&&!(p.Species==25&&p.Form!=0)&&!(p.Species is 678 or 876 or 902 or 916)&&!(p.Species==133&&p.Context!=EntityContext.Gen7b);
 static bool Native(MysteryGift g)=>g switch{WB7 x=>!x.IsHOMEGift,WC8 x=>!x.IsHOMEGift,WB8 x=>!x.IsHOMEGift,WA8 x=>!x.IsHOMEGift,WC9 x=>!x.IsHOMEGift,WA9 x=>!x.IsHOMEGift,_=>false};
 static void Refresh(PKM p){if(p is PA8 la){la.ResetHeight();la.ResetWeight();}p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
 static PKM? GiftForm(SaveFile save,PKM src,byte form,HashSet<(uint,uint)> used){
  if(new LegalityAnalysis(src).EncounterOriginal is not MysteryGift g||!Native(g))return null;
  for(int j=0;j<32;j++){try{
   var tr=new SimpleTrainerInfo(src.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=src.Language};
   var p=g.ConvertToPKM(tr);if(p.GetType()!=save.PKMType||p.IsEgg||p.IsShiny!=src.IsShiny||p.Species!=src.Species||used.Contains((p.EncryptionConstant,p.PID)))continue;
   p.MetDate=src.MetDate;p.Form=form;var n=p.AbilityNumber;p.RefreshAbility(n==4?2:n==2?1:0);
   if(p.Species==649)p.HeldItem=FormItem.GetItemGenesect(form);
   else if(p.Species==386)p.HeldItem=0;
   else if(p.Species==647&&form==1&&!p.HasMove((int)Move.SecretSword))p.Move1=(ushort)Move.SecretSword;
   else if(p.Species==493)p.HeldItem=FormItem.GetItemArceus(form,p.Format);
   else continue;
   p.HealPP();Refresh(p);if(Valid(p)&&Equals(g,new LegalityAnalysis(p).EncounterOriginal))return p;
  }catch(Exception){}}
  return null;
 }
 public static int Run(string path,string category,string output){
  var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);var copy=save.Clone();Directory.CreateDirectory(output);
  EncounterEvent.RefreshMGDB();ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
  var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
  if(prior.Any(p=>p.Species!=0&&!Valid(p)))throw new IOException("Baseline");
  var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
  var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
  var present=prior.Where(p=>p.Species!=0).GroupBy(Key).ToDictionary(x=>x.Key,x=>x.First());
  var used=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
  var targets=new Dictionary<(ushort S,byte F,uint A,byte G),PKM>();
  bool supplement=category=="supplement";
  bool collection=category is "collection" or "alpha" or "nonalpha" or "supplement";
  if(collection){
   foreach(var p in present.Values){
    if(p.Species is 649 or 386 or 647 or 493){
     int count=p.Species switch{649=>5,386=>4,647=>2,493=>18,_=>1};
     for(byte f=0;f<count;f++)if(save.Personal.IsPresentInGame(p.Species,f))targets.TryAdd((p.Species,f,0,2),p);
    }
    if(p.Species is 665 or 666&&save.Context is EntityContext.Gen9 or EntityContext.Gen9a)
     for(byte f=0;f<20;f++)if(save.Personal.IsPresentInGame(p.Species,f))targets.TryAdd((p.Species,f,0,2),p);
    if(Visual(p))for(byte g=0;g<2;g++)targets.TryAdd((p.Species,p.Form,0,g),p);
   }
   if(save.Context==EntityContext.Gen9||save.Context==EntityContext.Gen9a){
    var viv=present.Values.FirstOrDefault(p=>p.Species==666);
    if(viv is not null&&save.Personal.IsPresentInGame(666,19))targets.TryAdd((666,19,0,2),viv);
   }
  }
  int added=0,unresolved=0,attempts=0,normal=0,fallback=0;
  var expected=prior.ToArray();
  var free=new Queue<int>(Enumerable.Range(0,prior.Length).Where(i=>prior[i].Species==0&&!save.IsBoxSlotOverwriteProtected(i)));
  if(supplement){if(save.Context!=EntityContext.Gen9||Enumerable.Range(0,prior.Length).Any(i=>prior[i].Species!=0&&save.IsBoxSlotOverwriteProtected(i)))throw new IOException("Supplement scope");free.Clear();for(int i=0;i<prior.Length;i++){if(save.IsBoxSlotOverwriteProtected(i))continue;copy.SetBoxSlotAtIndex(save.BlankPKM,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));expected[i]=copy.GetBoxSlotAtIndex(i);free.Enqueue(i);}}
  using var audit=new StreamWriter(Path.Combine(output,"forms.tsv"));audit.WriteLine("Species\tForm\tArg\tGender\tStatus\tShiny\tAlpha\tIVTotal\tAttempts\tSource");
  foreach(var (k,src) in targets.OrderBy(x=>x.Key.G==2?0:1).ThenBy(x=>x.Key.S).ThenBy(x=>x.Key.F).ThenBy(x=>x.Key.G)){
   if(present.ContainsKey(k)){audit.WriteLine($"{k.S}\t{k.F}\t{k.A}\t{k.G}\tPRESENT");continue;}
   if(free.Count==0){unresolved++;audit.WriteLine($"{k.S}\t{k.F}\t{k.A}\t{k.G}\tCAPACITY");continue;}
   PKM? q=null;int tries=0;
   if(k.G==2&&k.S==src.Species&&k.F!=src.Form)q=GiftForm(save,src,k.F,used);
   if(q is null){
    foreach(bool a in category=="alpha"?new[]{true,false}:new[]{false}){
     foreach(bool sh in new[]{true,false}){
      q=CoverageRefine.Generate(save,src,k.S,k.F,k.A,a,sh,used,out int n,k.G==2?null:k.G);tries+=n;
      if(q is not null&&Key(q)!=k)q=null;
      if(q is null&&k.S==26&&save.Context==EntityContext.Gen7b){var pre=present.Values.FirstOrDefault(p=>p.Species==25&&p.Form==0&&p.Gender==k.G);if(pre is not null){q=CoverageRefine.Generate(save,pre,k.S,k.F,k.A,a,sh,used,out int retry,k.G);tries+=retry;if(q is not null&&Key(q)!=k)q=null;}}
      if(q is not null)break;
     }
     if(q is not null)break;
    }
   }
   attempts+=tries;
   if(q is null||!Valid(q)||Key(q)!=k||used.Contains((q.EncryptionConstant,q.PID))){unresolved++;audit.WriteLine($"{k.S}\t{k.F}\t{k.A}\t{k.G}\tUNRESOLVED\t\t\t\t{tries}");audit.Flush();continue;}
   int slot=free.Dequeue();copy.SetBoxSlotAtIndex(q,slot,EntityImportSettings.FromFlags(EntityImportFlags.Checksum|EntityImportFlags.Dex));var back=copy.GetBoxSlotAtIndex(slot);if(!Valid(back)||!Stored(back).SequenceEqual(Stored(q)))throw new IOException("Insert mismatch");
   expected[slot]=back;present[k]=back;used.Add((back.EncryptionConstant,back.PID));added++;if(!back.IsShiny)normal++;if(category=="alpha"&&!Alpha(back))fallback++;
   audit.WriteLine($"{k.S}\t{k.F}\t{k.A}\t{k.G}\tADDED\t{back.IsShiny}\t{Alpha(back)}\t{back.IVTotal}\t{tries}\t{new LegalityAnalysis(back).EncounterOriginal.GetType().Name}");audit.Flush();
  }
  // Sort movable slots only; preserve protected references and exact individual bytes.
  var movable=Enumerable.Range(0,copy.SlotCount).Where(i=>!copy.IsBoxSlotOverwriteProtected(i)).ToArray();
  var unsorted=movable.Select(i=>copy.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0);
  var sorted=(category=="events"?unsorted.OrderBy(p=>p.IsEgg?p.EggMetDate:p.MetDate).ThenBy(p=>p.Species).ThenBy(p=>p.Form):unsorted.OrderBy(p=>p.Species).ThenBy(p=>p.Form).ThenBy(p=>p.Species==869&&p is IFormArgument a?a.FormArgument:0).ThenBy(p=>p.Gender)).ToArray();
  int sortCount=0;
  // LGPE storage has no native customizable box names, and storage pointers require special care.
  if(save is not SAV7b){
   for(int j=0;j<movable.Length;j++){int i=movable[j];var p=j<sorted.Length?sorted[j]:save.BlankPKM;copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));expected[i]=copy.GetBoxSlotAtIndex(i);if(p.Species!=0&&!Stored(p).SequenceEqual(Stored(expected[i])))throw new IOException("Sort write");}
   sortCount=sorted.Length;
  }
  var names=new Dictionary<int,string>();
  using var boxlog=new StreamWriter(Path.Combine(output,"boxes.tsv"));boxlog.WriteLine("Box\tOldName\tNewName\tCount\tSpeciesFirst\tSpeciesLast\tMode");
  for(int b=0;b<copy.BoxCount;b++){
   var entries=Enumerable.Range(b*copy.BoxSlotCount,copy.BoxSlotCount).Select(i=>copy.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();
   string prefix=category switch{"events"=>"配信","alpha"=>"头目","nonalpha"=>"普通","mixed_reference"=>"参考","supplement"=>"补充",_=>"图鉴"};
   string label=entries.Length==0?$"空盒{b+1:D2}":category=="events"?$"配信{b+1:D2}":$"{prefix}{b+1:D2}";
   string mode="VIRTUAL_ONLY";string old="";
   if(copy is IBoxDetailName n){old=n.GetBoxName(b);n.SetBoxName(b,label);label=n.GetBoxName(b);names[b]=label;mode="NATIVE";}
   boxlog.WriteLine($"{b+1}\t{old}\t{label}\t{entries.Length}\t{entries.FirstOrDefault()?.Species}\t{entries.LastOrDefault()?.Species}\t{mode}");
  }
  var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
  if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
  for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
  var final=Enumerable.Range(0,read.SlotCount).Select(i=>read.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();
  if(final.Any(p=>!Valid(p))||!final.Select(H).Order().SequenceEqual(expected.Where(p=>p.Species!=0).Select(H).Order()))throw new IOException("Readback");
  if(read is IBoxDetailName rn)foreach(var (b,n) in names)if(rn.GetBoxName(b)!=n)throw new IOException("Name mismatch");
  if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
  File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
  var summary=new{game=save.Version.ToString(),category,targets=targets.Count,added,unresolved,attempts,normal,fallback,occupied=final.Length,sortCount,nativeBoxNames=names.Count,boxCount=copy.BoxCount,limitation="Bounded coverage, native gift-derived form attempts and visible gender differences. No artificial HOME tracker. No game or HOME validation. LGPE names virtual only."};
  var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
 }
}