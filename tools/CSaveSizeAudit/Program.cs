using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=2)throw new ArgumentException("save output");
var input=args[0];var output=args[1];Directory.CreateDirectory(output);
var raw=File.ReadAllBytes(input);var s=SaveUtil.GetSaveFile(raw.ToArray(),input)??throw new IOException("Unknown save");
if(!s.ChecksumsValid||!s.IsVersionValid()||s.OT!="Cindy"||s.Gender!=1||s.DisplayTID is not(55555 or 555555))throw new IOException("Carrier identity");
EncounterEvent.RefreshMGDB();
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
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
bool Tracker(PKM p)=>p is IHomeTrack{HasTracker:true};
bool Eligible(MysteryGift g)=>g.IsEntity&&g.Species!=0&&Scope(g)&&(s.Context==EntityContext.Gen7b||!HomeTrackerUtil.IsRequired(g,s.Context))&&s.Personal.IsPresentInGame(g.Species,g.Form);
string Key(MysteryGift g)=>$"{g.GetType().Name}:{g.CardID}:{g.Species}:{g.Form}:{g.ID32}:{g.OriginalTrainerName}";
string CardHash(MysteryGift g)=>g is DataMysteryGift d?Hash(d.Write().ToArray()):Key(g);
var cards=EncounterEvent.GetAllEvents().Where(Eligible).ToArray();
var entries=Enumerable.Range(0,s.SlotCount).Select(i=>(Slot:i,P:s.GetBoxSlotAtIndex(i))).Where(x=>x.P.Species!=0).Select(x=>(x.Slot,x.P,A:new LegalityAnalysis(x.P))).ToArray();
if(entries.Any(x=>!x.P.ChecksumValid||!x.A.Valid))throw new IOException("Invalid baseline");
var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=s.Language};
var legend=new List<object>();var cardRows=new List<object>();var dex=new List<object>();
for(ushort sp=1;sp<=s.MaxSpeciesID;sp++){
 if(!(SpeciesCategory.IsLegendary(sp)||SpeciesCategory.IsSubLegendary(sp)||SpeciesCategory.IsMythical(sp)||SpeciesCategory.IsUltraBeast(sp))||!s.Personal.IsSpeciesInGame(sp))continue;
 var present=entries.Where(x=>x.P.Species==sp).ToArray();
 var templates=new List<IEncounterTemplate>();
 for(byte form=0;form<s.Personal[sp].FormCount;form++){
 if(!s.Personal.IsPresentInGame(sp,form)||FormInfo.IsBattleOnlyForm(sp,form,s.Generation)||FormInfo.IsFusedForm(sp,form,s.Generation)||FormInfo.IsLordForm(sp,form,s.Context))continue;
 var probe=s.BlankPKM;probe.Species=sp;probe.Form=form;
 try{templates.AddRange(EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),s.Version).OfType<IEncounterTemplate>().Where(e=>e.Context==s.Context&&e is not MysteryGift&&!HomeTrackerUtil.IsRequired(e,s.Context)));}catch(Exception ex){Console.Error.WriteLine($"Template {sp}:{form}: {ex.Message}");}
 }
 var ownCards=cards.Where(g=>g.Species==sp).ToArray();
 var source=templates.Distinct().Select(e=>new{species=e.Species,form=e.Form,type=e.GetType().Name,level=e.LevelMin,description=e.ToString()}).ToArray();
 legend.Add(new{species=sp,name=((Species)sp).ToString(),category=SpeciesCategory.IsMythical(sp)?"MYTHICAL":SpeciesCategory.IsUltraBeast(sp)?"ULTRA_BEAST":SpeciesCategory.IsLegendary(sp)?"LEGENDARY":"SUBLEGENDARY",existing=present.Select(x=>new{slot=x.Slot,form=x.P.Form,shiny=x.P.IsShiny,iv=x.P.IVTotal,origin=x.P.Version.ToString(),native=x.A.EncounterOriginal.Context==s.Context&&!Tracker(x.P),gift=x.A.EncounterOriginal is MysteryGift,own=x.P.OriginalTrainerName==s.OT&&x.P.ID32==s.ID32}),direct=source.Count(e=>e.species==sp),evolution=source.Count(e=>e.species!=sp),templates=source,cardGroups=ownCards.Select(Key).Distinct().Count()});
}
foreach(var group in cards.GroupBy(Key)){
 var records=group.GroupBy(CardHash).Select(x=>x.First()).ToArray();
 var matching=entries.Where(x=>x.A.EncounterOriginal is MysteryGift m&&Key(m)==group.Key&&!Tracker(x.P)).ToArray();
 cardRows.Add(new{key=group.Key,species=group.First().Species,form=group.First().Form,rawRecords=group.Count(),uniqueRecords=records.Length,slots=matching.Select(x=>new{slot=x.Slot,hash=CardHash((MysteryGift)x.A.EncounterOriginal),iv=x.P.IVTotal,shiny=x.P.IsShiny}),hashes=records.Select(CardHash)});
}
var baseBytes=s.Clone().Write().ToArray();
foreach(var group in entries.Where(x=>!x.P.IsEgg).GroupBy(x=>(x.P.Species,x.P.Form,x.P.Gender,x.P.IsShiny,Alpha:x.P is IAlphaReadOnly a&&a.IsAlpha))){
 var x=group.First();var p=x.P;
 string status="UNASSESSED";bool? exact=null;bool? registerChanges=null;
 if(s is SAV8SWSH sw){
 if(!sw.Zukan.GetEntry(p.Species,out _))status="OUTSIDE_REGIONAL_DEX";
 else{byte form=p.Form;if(p.Species==869)form=(byte)(form*7+((PK8)p).FormArgument);int region=(p.Gender&1)|(p.IsShiny?2:0);exact=sw.Zukan.GetSeenRegion(p.Species,form,region)&&sw.GetCaught(p.Species);status=exact==true?"FORM_FLAG_PRESENT":"FORM_FLAG_MISSING";}
 }else if(s is SAV8LA la){
 exact=la.PokedexSave.HasAnyPokeObtainFlags(p.Species,p.Form);status=exact==true?"FORM_OBTAIN_FLAG_PRESENT":"FORM_OBTAIN_FLAG_MISSING";
 }else{
 try{var trial=s.Clone();trial.SetBoxSlotAtIndex(p.Clone(),x.Slot,EntityImportSettings.FromFlags(EntityImportFlags.Dex));registerChanges=!baseBytes.SequenceEqual(trial.Write().ToArray());status=registerChanges==true?"REGISTRATION_REPLAY_CHANGES_BYTES":"REGISTRATION_REPLAY_NO_CHANGE";}catch(Exception ex){status="REPLAY_ERROR:"+ex.Message;}
 }
 dex.Add(new{species=p.Species,form=p.Form,gender=p.Gender,shiny=p.IsShiny,alpha=group.Key.Alpha,count=group.Count(),slot=x.Slot,caught=s.GetCaught(p.Species),exact,registerChanges,status});
}
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
File.WriteAllText(Path.Combine(output,"coverage-audit.json"),JsonSerializer.Serialize(new{game=s.Version.ToString(),sha256=Hash(raw),entries=entries.Length,legend,cardRows,dex},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{game=s.Version.ToString(),entries=entries.Length,legend=legend.Count,cardGroups=cardRows.Count,dexGroups=dex.Count}));
