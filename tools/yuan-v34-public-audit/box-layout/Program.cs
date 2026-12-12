using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using PKHeX.Core;
using PKHeX.Core.Bulk;

var sexSpecies=new HashSet<ushort>(new ushort[]{3,12,19,20,25,26,41,42,44,45,64,65,84,85,97,111,112,118,119,123,129,130,154,165,166,178,185,186,190,194,195,198,202,203,207,208,212,214,215,217,221,224,229,232,255,256,257,267,269,272,274,275,307,308,315,316,317,322,323,332,350,369,396,397,398,399,400,401,402,403,404,405,406,407,415,417,418,419,424,443,444,445,449,450,453,454,456,457,459,460,461,464,465,473,521,592,593,668,678});
bool Totem(PK7 p)=>FormInfo.IsTotemForm(p.Species,p.Form);
byte VisibleForm(PK7 p)=>p.Species is 414 or 664 or 665?(byte)0:p.Form;
bool Legal(PK7 p){var a=new LegalityAnalysis(p);return a.Parsed&&a.Valid&&a.Info.FrameMatches&&a.Info.PIDIVMatches&&p.ChecksumValid;}
byte[] Bytes(PK7 p){byte[] b=new byte[232];p.WriteDecryptedDataStored(b);return b;}
bool demo=args.Length==1&&args[0]=="--selftest";
if(!demo&&args.Length!=3)throw new ArgumentException("Usage: baseline_main variants_main output_main");
SAV7USUM target;
List<PK7> all;
if(demo){
 target=new SAV7USUM();
 uint serial=1;
 PK7 New(ushort s,byte f,byte g)=>new(){Species=s,Form=f,Gender=g,PID=serial,EncryptionConstant=serial++,CurrentLevel=50};
 all=new(){New(3,0,0),New(3,0,1),New(19,0,0),New(19,0,1),New(19,1,1),New(201,0,2),New(201,1,2),New(735,0,0),New(735,1,1),New(678,0,0),New(678,1,1)};
}else{
 var baseline=new SAV7USUM(File.ReadAllBytes(args[0]));
 var variants=new SAV7USUM(File.ReadAllBytes(args[1]));
 target=new SAV7USUM(variants.Write().ToArray());
 RecentTrainerCache.SetRecentTrainer(target);
 IEnumerable<PK7> Entries(SAV7USUM s)=>Enumerable.Range(0,s.SlotCount).Select(i=>(PK7)s.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0);
 var b=Entries(baseline).ToList();var v=Entries(variants).ToList();
 if(b.Count!=834||v.Count!=286)throw new Exception("Expected verified 834 and 286 input entries");
 if(b.Any(p=>!Legal(p))||v.Any(p=>!Legal(p)))throw new Exception("Input legality gate failed");
 all=v.Concat(b).ToList();
}
var selected=new HashSet<uint>();
var groups=new List<(string Section,ushort Species,List<PK7> Members)>();
var missing=new List<string>();
var duplicates=new List<string>();
foreach(var species in all.Select(p=>p.Species).Distinct().Order()){
 var entries=all.Where(p=>p.Species==species).ToList();
 var ordinary=entries.Where(p=>!Totem(p)).ToList();
 var totems=entries.Where(Totem).GroupBy(p=>p.Form).Select(g=>g.First()).ToList();
 bool sex=sexSpecies.Contains(species);
 bool form=species!=678&&ordinary.Select(VisibleForm).Distinct().Count()>1;
 // Treat overlapping species as one complete group, avoiding duplicate PID/EC copies between sections.
 var chosen=new List<PK7>();
 if(sex){
  for(byte g=0;g<2;g++){
   byte f=species==678?g:(byte)0;
   var p=ordinary.FirstOrDefault(x=>x.Gender==g&&VisibleForm(x)==f);
   if(p==null){if(!demo)missing.Add($"sex {species}/{f}/{g}");}else chosen.Add(p);
  }
 }
 if(form){
  foreach(var g in ordinary.GroupBy(VisibleForm).OrderBy(g=>g.Key)){
   if(sex&&chosen.Any(p=>VisibleForm(p)==g.Key))continue;
   chosen.Add(g.First());
  }
 }
 if(!sex&&!form&&totems.Count>0&&ordinary.Count>0)chosen.Add(ordinary.First());
 if(chosen.Count>0){
  var section=sex&&form?"性别兼形态":sex?"公母差异":form?"全形态":"霸主原型";
  groups.Add((section,species,chosen));
 }
 if(totems.Count>0)groups.Add(("霸主收藏",species,totems));
}
if(missing.Count>0)throw new Exception("Missing required pair: "+string.Join("; ",missing));
var sections=new[]{"公母差异","性别兼形态","全形态","霸主原型","霸主收藏"};
var boxes=new List<(string Name,List<PK7> Members)>();
foreach(var section in sections){
 int n=0;
 foreach(var g in groups.Where(g=>g.Section==section).OrderBy(g=>g.Species)){
  if(g.Members.Count>30)throw new Exception("Group exceeds box size");
  if(n==0||boxes[^1].Members.Count+g.Members.Count>30){
   n++;boxes.Add((section=="霸主收藏"?section:section+n.ToString("00"),new List<PK7>()));
  }
  foreach(var p in g.Members){
   if(!selected.Add(p.PID)){duplicates.Add($"{p.Species}/{p.Form}/{p.Gender}");}
   boxes[^1].Members.Add(p);
  }
 }
 if(section=="霸主收藏"&&n>1)throw new Exception("Totem collection must be one box");
}
if(duplicates.Count>0)throw new Exception("Selected PID collision: "+string.Join(";",duplicates));
if(boxes.SelectMany(b=>b.Members).Select(p=>p.EncryptionConstant).Distinct().Count()!=selected.Count)throw new Exception("Selected EC collision");
if(boxes.Count>32)throw new Exception("Box capacity exceeded");
var manifest=boxes.Select((b,i)=>new{box=i+1,name=b.Name,count=b.Members.Count,entries=b.Members.Select((p,j)=>new{slot=j+1,species=p.Species,form=p.Form,gender=p.Gender})}).ToArray();
Console.WriteLine(JsonSerializer.Serialize(manifest,new JsonSerializerOptions{WriteIndented=true}));
if(demo){
 if(boxes.Count!=5||boxes[^1].Members.Count!=1||boxes.Sum(b=>b.Members.Count)!=all.Count)throw new Exception("Layout selftest failed");
 return;
}
for(int i=0;i<target.SlotCount;i++)target.SetBoxSlotAtIndex(new PK7(),i,EntityImportSettings.Verbatim);
for(int i=0;i<target.BoxCount;i++)target.SetBoxName(i,i<boxes.Count?boxes[i].Name:$"预留{i+1:00}");
target.CurrentBox=0;target.BoxesUnlocked=target.BoxCount;
for(int b=0;b<boxes.Count;b++)for(int j=0;j<boxes[b].Members.Count;j++)target.SetBoxSlotAtIndex(boxes[b].Members[j],b*30+j,EntityImportSettings.Verbatim);
var data=target.Write().ToArray();var check=new SAV7USUM(data);
RecentTrainerCache.SetRecentTrainer(check);
int count=0;
for(int b=0;b<boxes.Count;b++){
 if(check.GetBoxName(b)!=boxes[b].Name)throw new Exception("Box name roundtrip failed");
 for(int j=0;j<boxes[b].Members.Count;j++){
  var p=(PK7)check.GetBoxSlotAtIndex(b*30+j);
  if(!Legal(p)||!Bytes(p).SequenceEqual(Bytes(boxes[b].Members[j])))throw new Exception($"Readback mismatch {b}/{j}");
  count++;
 }
}
if(Enumerable.Range(0,check.SlotCount).Count(i=>check.GetBoxSlotAtIndex(i).Species!=0)!=count)throw new Exception("Unexpected extra box entries");
File.WriteAllBytes(args[2],data);
File.WriteAllText(args[2]+".layout.json",JsonSerializer.Serialize(manifest,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"Verified layout entries={count}, boxes={boxes.Count}");
