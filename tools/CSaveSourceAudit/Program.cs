using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=4)throw new ArgumentException("save previous-scope-report candidate-root output");
var input=args[0];var root=args[2];var output=args[3];Directory.CreateDirectory(output);
var bytes=File.ReadAllBytes(input);var sav=SaveUtil.GetSaveFile(bytes.ToArray(),input)??throw new IOException("Unknown save");
if(!sav.ChecksumsValid||!sav.IsVersionValid()||sav.OT!="Cindy"||sav.Gender!=1)throw new IOException("Unexpected carrier");
EncounterEvent.RefreshMGDB();
string Hash(byte[] x)=>Convert.ToHexString(SHA256.HashData(x));
string Digest(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return Hash(b);}
int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
bool Alpha(PKM p)=>p is IAlphaReadOnly a&&a.IsAlpha;
bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
bool Own(PKM p)=>p.OriginalTrainerName==sav.OT&&p.ID32==sav.ID32&&p.OriginalTrainerGender==sav.Gender&&p.Language==sav.Language;
EntityContext Context(string f)=>Path.GetExtension(f).ToLowerInvariant() switch{".pb7"=>EntityContext.Gen7b,".pk8"=>EntityContext.Gen8,".pb8"=>EntityContext.Gen8b,".pa8"=>EntityContext.Gen8a,".pk9"=>EntityContext.Gen9,".pa9"=>EntityContext.Gen9a,_=>EntityContext.None};
var targets=new List<(ushort species,byte form,bool shiny,bool? alpha,int slot)>();
for(int i=0;i<sav.SlotCount;i++){var p=sav.GetBoxSlotAtIndex(i);if(p.Species!=0&&IV(p)<186&&Valid(p))targets.Add((p.Species,p.Form,p.IsShiny,sav.Context is EntityContext.Gen8a or EntityContext.Gen9a?Alpha(p):null,i));}
using var doc=JsonDocument.Parse(File.ReadAllText(args[1]));
foreach(var r in doc.RootElement.GetProperty("rows").EnumerateArray()){
 if(r.GetProperty("status").GetString()!="MISSING_UNRESOLVED")continue;
 bool? a=r.TryGetProperty("alpha",out var e)&&e.ValueKind is JsonValueKind.True or JsonValueKind.False?e.GetBoolean():null;
 targets.Add((r.GetProperty("species").GetUInt16(),0,false,a,-1));
}
var pool=new List<PKM>();
foreach(var f in Directory.EnumerateFiles(root,"*",SearchOption.AllDirectories)){
 var ctx=Context(f);if(ctx==EntityContext.None||ctx==sav.Context)continue;
 try{var p=EntityFormat.GetFromBytes(File.ReadAllBytes(f),ctx);if(p is not null&&targets.Any(t=>t.species==p.Species)&&Valid(p)&&new LegalityAnalysis(p).EncounterOriginal is not MysteryGift)pool.Add(p);}catch{}
}
var copy=sav.Clone();var changed=new Dictionary<int,string>();
var details=new List<object>();int frogTries=0,frog6=0,transferred=0;
foreach(var t in targets){
 var probe=sav.BlankPKM;probe.Species=t.species;probe.Form=t.form;
 var tr=new SimpleTrainerInfo(sav.Version){OT=sav.OT,ID32=sav.ID32,Gender=sav.Gender,Language=sav.Language};
 var templates=EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),sav.Version).OfType<IEncounterTemplate>().Where(e=>e.Species==t.species&&e.Context==sav.Context&&e is not MysteryGift).Distinct().ToArray();
 bool? TemplateAlpha(IEncounterTemplate e)=>e switch{EncounterStatic9a a=>a.IsAlpha,EncounterGift9a a=>a.IsAlpha,EncounterSlot9a a=>a.IsAlpha,IAlphaReadOnly a=>a.IsAlpha,_=>null};
 var matching=templates.Where(e=>t.alpha is null||TemplateAlpha(e)==t.alpha).ToArray();
 var existing=t.slot>=0?sav.GetBoxSlotAtIndex(t.slot):null;
 int cross=0,trackerRequired=0,tracked=0,compatible=0;
 foreach(var p in pool.Where(p=>p.Species==t.species&&p.Form==t.form&&p.IsShiny==t.shiny)){
 if(t.slot>=0&&IV(p)!=186)continue;
 if(t.alpha==true&&!Alpha(p))continue;
 cross++;var enc=new LegalityAnalysis(p).EncounterOriginal;
 if(HomeTrackerUtil.IsRequired(enc,sav.Context)&&p is not IHomeTrack{HasTracker:true}){trackerRequired++;continue;}
 if(p is IHomeTrack{HasTracker:true})tracked++;
 try{var q=EntityConverter.ConvertToType(p.Clone(),sav.PKMType,out var result);if(q is null||result!=EntityConverterResult.Success)continue;q.RefreshChecksum();if(Valid(q)&&q.Species==t.species&&q.Form==t.form&&q.IsShiny==t.shiny&&(t.alpha is null||Alpha(q)==t.alpha)&&new LegalityAnalysis(q).EncounterOriginal is not MysteryGift)compatible++;}catch{}
 }
 if(sav.Version==GameVersion.ZA&&t.species==656&&t.slot>=0&&existing is not null){
 var strict=EncounterCriteria.Unrestricted with {Shiny=Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
 PKM? best=null;
 foreach(var enc in matching.OfType<EncounterSlot9a>().Where(e=>!e.IsAlpha).OrderBy(e=>e.LevelMin).Take(12)){
 for(int attempt=0;attempt<24;attempt++){
 frogTries++;var p=enc.ConvertToPKM(tr,strict);if(IV(p)!=186||!Own(p)||p.IsShiny||Alpha(p))continue;
 p.StatAlignment=Nature.Timid;p.HealPP();p.ResetPartyStats();p.RefreshChecksum();
 if(!Valid(p))continue;
 if(best is null||p.CurrentLevel<best.CurrentLevel)best=p;break;
 }
 if(best is not null)break;
 }
 if(best is not null&&!sav.IsBoxSlotOverwriteProtected(t.slot)){
 var trial=copy.Clone();trial.SetBoxSlotAtIndex(best,t.slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
 var back=trial.GetBoxSlotAtIndex(t.slot);
 if(Valid(back)&&IV(back)==186&&Own(back)&&!Alpha(back)&&back.Species==656&&!back.IsShiny){copy=trial;changed[t.slot]=Digest(back);frog6++;}
 }
 }
 details.Add(new{species=t.species,form=t.form,required_alpha=t.alpha,slot=t.slot,old_iv=existing is null?0:IV(existing),native_templates=templates.Length,matching_alpha_templates=matching.Length,templates=matching.Select(e=>new{type=e.GetType().Name,species=e.Species,form=e.Form,level=e.LevelMin,alpha=TemplateAlpha(e),fixed_iv=e is IFixedIVSet x&&x.IVs.IsSpecified,description=e is IEncounterable a?a.Name:""}),cross_candidates=cross,blocked_missing_tracker=trackerRequired,tracked,offline_compatible=compatible});
}
if(changed.Count>0){
 if(copy is SAV7b gg)gg.FixStoragePreWrite();
 var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
 if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=sav.ID32||read.OT!=sav.OT||read.Gender!=sav.Gender||read.Language!=sav.Language||read.Version!=sav.Version)throw new IOException("Identity");
 for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changed.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p)||IV(p)!=186)throw new IOException("Changed slot");}else if(Digest(p)!=Digest(sav.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated slot");}
 if(!Enumerable.Range(0,sav.PartyCount).Select(i=>Digest(sav.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
 if(!sav.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
 File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
}
if(Hash(File.ReadAllBytes(input))!=Hash(bytes))throw new IOException("Input changed");
var summary=new{game=sav.Version.ToString(),targets=targets.Count,frogTries,frog6,transferred,changed=changed.Count,details};
File.WriteAllText(Path.Combine(output,"source-audit.json"),JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{summary.game,summary.targets,frogTries,frog6,transferred,summary.changed}));
