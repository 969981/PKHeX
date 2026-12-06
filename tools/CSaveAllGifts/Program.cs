using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=2)throw new ArgumentException("save output");
var input=args[0];var output=args[1];Directory.CreateDirectory(output);
var raw=File.ReadAllBytes(input);var s=SaveUtil.GetSaveFile(raw.ToArray(),input)??throw new IOException("Unknown save");
if(!s.ChecksumsValid||!s.IsVersionValid()||s.OT!="Cindy"||s.Gender!=1||s.DisplayTID is not(55555 or 555555))throw new IOException("Carrier identity");
EncounterEvent.RefreshMGDB();
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
string Digest(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return Hash(b);}
bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
bool Scope(MysteryGift g){
 var probe=s.BlankPKM;probe.Version=s.Version;
 return g switch{
 WB7 x when s.Context==EntityContext.Gen7b=>!x.IsHOMEGift&&x.CanBeReceivedByVersion(s.Version),
 WC8 x when s.Context==EntityContext.Gen8=>!x.IsHOMEGift&&x.CanBeReceivedByVersion(s.Version),
 WB8 x when s.Context==EntityContext.Gen8b=>!x.IsHOMEGift&&x.CanBeReceivedByVersion(s.Version,probe),
 WA8 x when s.Context==EntityContext.Gen8a=>!x.IsHOMEGift&&x.CanBeReceivedByVersion(s.Version,probe),
 WC9 x when s.Context==EntityContext.Gen9=>!x.IsHOMEGift&&x.CanBeReceivedByVersion(probe),
 WA9 x when s.Context==EntityContext.Gen9a=>!x.IsHOMEGift&&x.CanBeReceivedByVersion(probe),
 _=>false};
}

bool Native(PKM p)=>new LegalityAnalysis(p).EncounterOriginal is MysteryGift g&&Scope(g)&&(s.Context==EntityContext.Gen7b||!HomeTrackerUtil.IsRequired(g,s.Context));
bool Tracker(PKM p)=>p is IHomeTrack{HasTracker:true};

string Key(MysteryGift g)=>$"{g.GetType().Name}:{g.CardID}:{g.Species}:{g.Form}:{g.ID32}:{g.OriginalTrainerName}";
string CardHash(MysteryGift g)=>g is DataMysteryGift d?Hash(d.Write().ToArray()):Key(g);
bool Eligible(MysteryGift g)=>Scope(g)&&(s.Context==EntityContext.Gen7b||!HomeTrackerUtil.IsRequired(g,s.Context))&&s.Personal.IsPresentInGame(g.Species,g.Form);
var cards=EncounterEvent.GetAllEvents().Where(g=>g.IsEntity&&g.Species!=0&&Eligible(g)).ToArray();
var existing=new Dictionary<string,int>();var existingRows=new List<object>();
for(int i=0;i<s.SlotCount;i++){var p=s.GetBoxSlotAtIndex(i);if(p.Species==0)continue;if(!Valid(p))throw new IOException("Invalid input slot "+i);
 if(new LegalityAnalysis(p).EncounterOriginal is MysteryGift g){
 if(!Native(p))throw new IOException("Baseline scope "+i);existing.TryAdd(Key(g),i);existingRows.Add(new{slot=i,key=Key(g),species=p.Species,card=g.CardID,iv=IV(p),shiny=p.IsShiny,egg=p.IsEgg});
 }}
var copy=s.Clone();var changes=new Dictionary<int,string>();var rows=new List<object>();var details=new List<object>();var newBoxes=new HashSet<int>();
var langs=new[]{s.Language,(int)LanguageID.Japanese,(int)LanguageID.English,(int)LanguageID.ChineseS,(int)LanguageID.ChineseT,(int)LanguageID.Korean,(int)LanguageID.French,(int)LanguageID.Italian,(int)LanguageID.German,(int)LanguageID.Spanish}.Distinct().ToArray();
var emptyBoxes=Enumerable.Range(0,s.BoxCount).Where(b=>Enumerable.Range(b*s.BoxSlotCount,s.BoxSlotCount).All(i=>s.GetBoxSlotAtIndex(i).Species==0&&!s.IsBoxSlotOverwriteProtected(i))).ToArray();
var positions=s is SAV7b?Enumerable.Range(0,s.SlotCount).Where(i=>s.GetBoxSlotAtIndex(i).Species==0&&!s.IsBoxSlotOverwriteProtected(i)).ToArray():emptyBoxes.SelectMany(b=>Enumerable.Range(b*s.BoxSlotCount,s.BoxSlotCount)).ToArray();
int cursor=0;
foreach(var group in cards.GroupBy(Key).OrderBy(g=>g.First().CardID).ThenBy(g=>g.First().Species)){
 var key=group.Key;var first=group.First();PKM? best=null;string bestHash="";int exactDuplicates=0;
 var unique=group.GroupBy(CardHash).Select(g=>g.First()).ToArray();exactDuplicates=group.Count()-unique.Length;
 foreach(var g in unique){
  PKM? cb=null;int tries=0;var failures=new HashSet<string>();
  foreach(var lang in langs){
   var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=lang};
   foreach(var criteria in new[]{EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31},EncounterCriteria.Unrestricted})
   for(int j=0;j<2;j++){
    tries++;
    try{var p=g.ConvertToPKM(tr,criteria);p.RefreshChecksum();
     if(p.GetType()!=s.PKMType||p.Species!=g.Species||p.Form!=g.Form||Tracker(p)){failures.Add("FORMAT_FORM_TRACKER");continue;}
     var la=new LegalityAnalysis(p);
     if(!p.ChecksumValid||!la.Valid){failures.Add("LEGALITY:"+la.Report());continue;}
     if(la.EncounterOriginal is not MysteryGift m||!Eligible(m)||Key(m)!=key){failures.Add("CARD_MATCH:"+(la.EncounterOriginal is MysteryGift mg?Key(mg):la.EncounterOriginal.GetType().Name));continue;}
     if(cb is null||IV(p)>IV(cb))cb=p;
     if(IV(p)==186)break;
    }catch(Exception ex){failures.Add(ex.GetType().Name);}
   }
   if(cb is not null&&IV(cb)==186)break;
  }
  details.Add(new{key,card=g.CardID,species=g.Species,form=g.Form,raw_hash=CardHash(g),tries,valid=cb is not null,iv=cb is null?0:IV(cb),shiny=cb?.IsShiny,egg=cb?.IsEgg,failures=failures.Take(8).ToArray()});
  if(cb is not null&&(best is null||IV(cb)>IV(best)||IV(cb)==IV(best)&&cb.CurrentLevel<best.CurrentLevel)){best=cb;bestHash=CardHash(g);}
 }
 if(existing.TryGetValue(key,out int oldSlot)){rows.Add(new{key,card=first.CardID,species=first.Species,form=first.Form,records=group.Count(),exactDuplicates,variants=unique.Length,status="EXISTING_CARD",slot=oldSlot,iv=IV(s.GetBoxSlotAtIndex(oldSlot))});continue;}
 if(best is null){rows.Add(new{key,card=first.CardID,species=first.Species,form=first.Form,records=group.Count(),exactDuplicates,variants=unique.Length,status="UNRESOLVED"});continue;}
 if(cursor>=positions.Length){rows.Add(new{key,card=first.CardID,species=first.Species,form=first.Form,records=group.Count(),exactDuplicates,variants=unique.Length,status="CAPACITY_BLOCKED"});continue;}
 int slot=positions[cursor];var trial=copy.Clone();trial.SetBoxSlotAtIndex(best.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
 var q=trial.GetBoxSlotAtIndex(slot);
 if(!Valid(q)||!Native(q)||Tracker(q)||q.Species!=best.Species||q.Form!=best.Form||q.IsShiny!=best.IsShiny||q.IsEgg!=best.IsEgg||q.ID32!=best.ID32||q.OriginalTrainerName!=best.OriginalTrainerName||q.OriginalTrainerGender!=best.OriginalTrainerGender||q.Language!=best.Language||IV(q)!=IV(best)||new LegalityAnalysis(q).EncounterOriginal is not MysteryGift matched||Key(matched)!=key){rows.Add(new{key,card=first.CardID,species=first.Species,form=first.Form,records=group.Count(),exactDuplicates,variants=unique.Length,status="WRITE_REJECTED"});continue;}
 copy=trial;changes[slot]=Digest(q);cursor++;newBoxes.Add(slot/s.BoxSlotCount);
 rows.Add(new{key,card=first.CardID,species=first.Species,form=first.Form,records=group.Count(),exactDuplicates,variants=unique.Length,status="ADDED",slot,box=slot/s.BoxSlotCount+1,boxSlot=slot%s.BoxSlotCount+1,iv=IV(q),shiny=q.IsShiny,egg=q.IsEgg,level=q.CurrentLevel,ot=q.OriginalTrainerName,id=q.ID32,language=q.Language,tracker=Tracker(q),origin=q.Version.ToString(),raw_hash=bestHash});
}
var names=new List<object>();
if(copy is IBoxDetailName n&&s is IBoxDetailName before&&s is not SAV7b){int seq=0;foreach(int b in newBoxes.Order()){
 var prior=before.GetBoxName(b);var name=$"Gift {++seq:D2}";n.SetBoxName(b,name);names.Add(new{box=b+1,previous=prior,name=n.GetBoxName(b)});
 }}
if(copy is SAV7b gg&&changes.Count>0)gg.FixStoragePreWrite();
var data=changes.Count==0?raw:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||read.Version!=s.Version)throw new IOException("Identity");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p)||!Native(p)||Tracker(p))throw new IOException("New slot "+i);}else if(Digest(p)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated slot "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
var report=new{game=s.Version.ToString(),native_cards=cards.Length,groups=rows.Count,existing_gifts=existingRows,added=changes.Count,rows,details,names,sha256=Hash(data)};
File.WriteAllText(Path.Combine(output,"all-gifts-audit.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{report.game,report.native_cards,report.groups,existing=existingRows.Count,report.added,boxes=newBoxes.Count}));
