using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=3)throw new ArgumentException("save missing-tsv output");
var input=args[0];var output=args[2];Directory.CreateDirectory(output);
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
var cards=EncounterEvent.GetAllEvents().Where(g=>g.IsEntity&&g.Species!=0).ToArray();
var native=cards.Where(g=>Scope(g)&&(s.Context==EntityContext.Gen7b||!HomeTrackerUtil.IsRequired(g,s.Context))&&s.Personal.IsPresentInGame(g.Species,g.Form)).ToArray();
var all=Enumerable.Range(0,s.SlotCount).Where(i=>s.GetBoxSlotAtIndex(i).Species!=0).ToArray();
var existing=all.Select(i=>(slot:i,p:s.GetBoxSlotAtIndex(i))).Where(x=>new LegalityAnalysis(x.p).EncounterOriginal is MysteryGift).Select(x=>new{slot=x.slot,species=x.p.Species,form=x.p.Form,card=((MysteryGift)new LegalityAnalysis(x.p).EncounterOriginal).CardID,origin=x.p.Version.ToString(),native=Native(x.p),tracker=Tracker(x.p),valid=Valid(x.p),shiny=x.p.IsShiny,iv=IV(x.p)}).ToArray();
if(existing.Any(x=>!x.native||!x.valid))throw new IOException("Existing gift scope failed");
var targets=File.ReadLines(args[1]).Skip(1).Where(l=>!string.IsNullOrWhiteSpace(l)).Select(l=>ushort.Parse(l.Split('\t')[0])).Distinct().ToArray();
var copy=s.Clone();var changes=new Dictionary<int,string>();var records=new List<object>();var attempts=new List<object>();
var langs=new[]{s.Language,(int)LanguageID.Japanese,(int)LanguageID.English,(int)LanguageID.ChineseS,(int)LanguageID.ChineseT,(int)LanguageID.Korean,(int)LanguageID.French,(int)LanguageID.German,(int)LanguageID.Italian,(int)LanguageID.Spanish}.Distinct().ToArray();
foreach(var species in targets){
 var candidates=native.Where(g=>g.Species==species&&g.Form==0).ToArray();PKM? best=null;int bestCard=0;bool bestShiny=true;
 foreach(var g in candidates){
  PKM? cardBest=null;int tries=0;
  foreach(var lang in langs){
   var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=lang};
   foreach(var criteria in new[]{EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31},EncounterCriteria.Unrestricted})
   for(int j=0;j<8;j++){
    tries++;
    try{
     var p=g.ConvertToPKM(tr,criteria);p.RefreshChecksum();
     if(p.GetType()!=s.PKMType||p.Species!=species||p.Form!=0||p.IsEgg||!Valid(p)||!Native(p)||Tracker(p)||new LegalityAnalysis(p).EncounterOriginal is not MysteryGift m||m.CardID!=g.CardID||m.GetType()!=g.GetType())continue;
     if(cardBest is null||IV(p)>IV(cardBest))cardBest=p;
     if(IV(p)==186)break;
    }catch{}
   }
   if(cardBest is not null&&IV(cardBest)==186)break;
  }
  attempts.Add(new{species,card=g.CardID,type=g.GetType().Name,tries,valid=cardBest is not null,iv=cardBest is null?0:IV(cardBest),shiny=cardBest?.IsShiny});
  if(cardBest is not null&&(best is null||bestShiny&&!cardBest.IsShiny||bestShiny==cardBest.IsShiny&&(IV(cardBest)>IV(best)||IV(cardBest)==IV(best)&&cardBest.CurrentLevel<best.CurrentLevel))){best=cardBest;bestCard=g.CardID;bestShiny=cardBest.IsShiny;}
 }
 if(best is null){records.Add(new{species,cards=candidates.Length,status="NO_NATIVE_CARD_CANDIDATE"});continue;}
 // Native gift fallback is placed in an unused box slot; shiny-only card is reported separately, not counted as normal-color target.
 if(all.Any(i=>s.GetBoxSlotAtIndex(i).Species==species)){records.Add(new{species,cards=candidates.Length,status="ALREADY_PRESENT"});continue;}
 int slot=Enumerable.Range(0,copy.SlotCount).FirstOrDefault(i=>copy.GetBoxSlotAtIndex(i).Species==0&&!copy.IsBoxSlotOverwriteProtected(i),-1);
 if(slot<0)throw new IOException("No empty box slot");
 var trial=copy.Clone();trial.SetBoxSlotAtIndex(best.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
 var q=trial.GetBoxSlotAtIndex(slot);
 if(!Valid(q)||!Native(q)||Tracker(q)||q.Species!=best.Species||q.Form!=best.Form||q.IsShiny!=best.IsShiny||q.ID32!=best.ID32||q.OriginalTrainerName!=best.OriginalTrainerName||IV(q)!=IV(best)||new LegalityAnalysis(q).EncounterOriginal is not MysteryGift matched||matched.CardID!=bestCard){records.Add(new{species,cards=candidates.Length,status="WRITE_REJECTED"});continue;}
 copy=trial;changes[slot]=Digest(q);
 records.Add(new{species,cards=candidates.Length,status=q.IsShiny?"ADDED_NATIVE_SHINY_FALLBACK":"ADDED_NATIVE_NORMAL",slot,card=bestCard,shiny=q.IsShiny,iv=IV(q),level=q.CurrentLevel,ot=q.OriginalTrainerName,tracker=Tracker(q),origin=q.Version.ToString()});
}
var data=changes.Count==0?raw:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||read.Version!=s.Version)throw new IOException("Identity");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p)||!Native(p)||Tracker(p))throw new IOException("New slot "+i);}else if(Digest(p)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated slot "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
var report=new{game=s.Version.ToString(),native_cards=native.Length,existing_gifts=existing,targets=targets.Length,added=changes.Count,records,attempts,sha256=Hash(data)};
File.WriteAllText(Path.Combine(output,"native-gift-audit.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{report.game,report.native_cards,existing_gifts=existing.Length,report.targets,report.added,records}));
