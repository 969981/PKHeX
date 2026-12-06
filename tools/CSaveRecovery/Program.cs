using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=3)throw new ArgumentException("save candidate-summary.json output");
var input=args[0];var output=args[2];Directory.CreateDirectory(output);
var raw=File.ReadAllBytes(input);var s=SaveUtil.GetSaveFile(raw.ToArray(),input)??throw new IOException("Unknown save");
if(!s.ChecksumsValid||!s.IsVersionValid()||s.OT!="Cindy"||s.Gender!=1||s.DisplayTID is not (55555 or 555555))throw new IOException("Unexpected carrier");
EncounterEvent.RefreshMGDB();
var copy=s.Clone();
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
string Digest(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return Hash(b);}
bool Valid(PKM p){p.RefreshChecksum();return p.ChecksumValid&&new LegalityAnalysis(p).Valid;}
bool Own(PKM p)=>p.OriginalTrainerName==s.OT&&p.ID32==s.ID32&&p.OriginalTrainerGender==s.Gender&&p.Language==s.Language;
int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
bool Alpha(PKM p)=>p is IAlphaReadOnly a&&a.IsAlpha;
bool Fixed(IEncounterTemplate e)=>e is IFixedTrainer{IsFixedTrainer:true};
var party=Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).ToArray();
var before=Enumerable.Range(0,s.SlotCount).Select(i=>Digest(s.GetBoxSlotAtIndex(i))).ToArray();
var changed=new Dictionary<int,string>();
int own=0,fixedCount=0,rejected=0,regenerated=0,direct=0,added=0,missing=0,upgraded=0;
var rows=new List<object>();
GameVersion[] origins=s.Version switch {GameVersion.GE or GameVersion.GP=>[s.Version,s.Version==GameVersion.GE?GameVersion.GP:GameVersion.GE],GameVersion.BD or GameVersion.SP=>[s.Version,s.Version==GameVersion.BD?GameVersion.SP:GameVersion.BD],GameVersion.SW or GameVersion.SH=>[s.Version,s.Version==GameVersion.SW?GameVersion.SH:GameVersion.SW],GameVersion.SL or GameVersion.VL=>[s.Version,s.Version==GameVersion.SL?GameVersion.VL:GameVersion.SL],_=>[s.Version]};
SimpleTrainerInfo Trainer(GameVersion v)=>new(v){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=s.Language};
EncounterCriteria Criteria(bool shiny,Nature n)=>EncounterCriteria.Unrestricted with{Shiny=shiny?Shiny.Always:Shiny.Never,Nature=n,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
Nature Preferred(PKM p)=>p.PersonalInfo.ATK>=p.PersonalInfo.SPA?(p.PersonalInfo.SPE>=90?Nature.Jolly:Nature.Adamant):(p.PersonalInfo.SPE>=90?Nature.Timid:Nature.Modest);
void Finish(PKM p){p.HealPP();p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
bool Same(PKM a,PKM b)=>a.Species==b.Species&&a.Form==b.Form&&a.IsShiny==b.IsShiny&&Alpha(a)==Alpha(b)&&a.CurrentLevel<=b.CurrentLevel&&IV(a)>=IV(b);
bool Write(int slot,PKM p){var trial=copy.Clone();try{trial.SetBoxSlotAtIndex(p.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));var q=trial.GetBoxSlotAtIndex(slot);if(!Valid(q)||!Same(q,p)||q.ID32!=p.ID32||q.OriginalTrainerName!=p.OriginalTrainerName||q.OriginalTrainerGender!=p.OriginalTrainerGender||q.Language!=p.Language||q.HeldItem!=p.HeldItem)return false;copy=trial;changed[slot]=Digest(q);return true;}catch{return false;}}
for(int i=0;i<s.SlotCount;i++){
 var p=s.GetBoxSlotAtIndex(i);if(p.Species==0||s.IsBoxSlotOverwriteProtected(i)||!Valid(p))continue;
 var enc=new LegalityAnalysis(p).EncounterOriginal;
 if(Own(p)){own++;continue;}
 if(Fixed(enc)||enc is MysteryGift){fixedCount++;rows.Add(new{slot=i,species=p.Species,status="FIXED_OR_EVENT_SOURCE_PRESERVED",iv=IV(p)});continue;}
 var q=p.Clone();q.OriginalTrainerName=s.OT;q.ID32=s.ID32;q.OriginalTrainerGender=s.Gender;q.Language=s.Language;
 Finish(q);
 if(Same(q,p)&&Own(q)&&Valid(q)&&Equals(enc,new LegalityAnalysis(q).EncounterOriginal)&&Write(i,q)){direct++;rows.Add(new{slot=i,species=p.Species,status="OT_MATCHED",iv=IV(q)});continue;}
 if(enc is IEncounterConvertible conv&&enc.Context==s.Context&&p is not IHomeTrack{HasTracker:true}){
  PKM? best=null;
  foreach(var c in new[]{Criteria(p.IsShiny,p.Nature),EncounterCriteria.Unrestricted with{Shiny=p.IsShiny?Shiny.Always:Shiny.Never,Nature=p.Nature}})
  for(int k=0;k<12;k++){
   try{var n=conv.ConvertToPKM(Trainer(p.Version),c);if(n.GetType()!=s.PKMType||n.IsEgg||!Own(n)||n.IsShiny!=p.IsShiny||Alpha(n)!=Alpha(p)||n.Species!=p.Species||n.Form!=p.Form||n.CurrentLevel>p.CurrentLevel||IV(n)<IV(p))continue;
   n.CurrentLevel=p.CurrentLevel;n.HeldItem=p.HeldItem;n.SetMoves(new ushort[]{p.Move1,p.Move2,p.Move3,p.Move4});n.EV_HP=p.EV_HP;n.EV_ATK=p.EV_ATK;n.EV_DEF=p.EV_DEF;n.EV_SPA=p.EV_SPA;n.EV_SPD=p.EV_SPD;n.EV_SPE=p.EV_SPE;n.StatAlignment=p.StatAlignment;
   if(n is IDynamaxLevel d&&p is IDynamaxLevel pd)d.DynamaxLevel=pd.DynamaxLevel;if(n is IGigantamax g&&p is IGigantamax pg)g.CanGigantamax=pg.CanGigantamax;
   Finish(n);if(!Valid(n)||!Same(n,p)||!Equals(enc,new LegalityAnalysis(n).EncounterOriginal))continue;
   if(best is null||IV(n)>IV(best))best=n;if(IV(n)==186)break;
   }catch{}
  }
  if(best is not null&&Write(i,best)){regenerated++;if(IV(best)>IV(p))upgraded++;rows.Add(new{slot=i,species=p.Species,status="OT_REGENERATED",iv=IV(best)});continue;}
 }
 rejected++;rows.Add(new{slot=i,species=p.Species,status="OT_UNRESOLVED",iv=IV(p)});
}
using var doc=JsonDocument.Parse(File.ReadAllText(args[1]));
foreach(var row in doc.RootElement.GetProperty("rows").EnumerateArray()){
 if(row.GetProperty("status").GetString()=="LEGAL_CANDIDATE")continue;
 ushort species=row.GetProperty("species").GetUInt16();bool shiny=row.GetProperty("shiny").GetBoolean();
 bool? alpha=row.TryGetProperty("required_alpha",out var ae)&&ae.ValueKind is JsonValueKind.True or JsonValueKind.False?ae.GetBoolean():null;
 var slot=Enumerable.Range(0,copy.SlotCount).FirstOrDefault(i=>copy.GetBoxSlotAtIndex(i).Species==0&&!copy.IsBoxSlotOverwriteProtected(i),-1);
 if(slot<0)throw new IOException("No free slots");
 PKM? best=null;int templates=0,alphaTemplates=0,attempts=0;
 foreach(var v in origins){
  var tr=Trainer(v);var probe=s.BlankPKM;probe.Species=species;probe.Form=0;
  try{
   var encs=EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),v).Where(e=>e.Context==s.Context&&e.Species==species&&e.Form==0).Distinct().ToArray();templates+=encs.Length;
   foreach(var e in encs){
    if(alpha==true&&e is not IAlphaReadOnly{IsAlpha:true})continue;
    if(alpha==false&&e is IAlphaReadOnly{IsAlpha:true})continue;alphaTemplates++;
    if(e is not IEncounterConvertible c||e is EncounterStatic9{StarterBoxLegend:true}||(!shiny&&e.Shiny.IsShiny())||(shiny&&e.Shiny==Shiny.Never))continue;
    foreach(var crit in new[]{Criteria(shiny,Preferred(probe)),EncounterCriteria.Unrestricted with{Shiny=shiny?Shiny.Always:Shiny.Never}})
    for(int j=0;j<4;j++){
     attempts++;try{var p=c.ConvertToPKM(tr,crit);if(p.GetType()!=s.PKMType||p.Species!=species||p.Form!=0||p.IsEgg||p.IsShiny!=shiny||(alpha.HasValue&&Alpha(p)!=alpha.Value))continue;Finish(p);if(!Valid(p))continue;
     if(best is null||IV(p)>IV(best)||IV(p)==IV(best)&&p.CurrentLevel<best.CurrentLevel)best=p;if(IV(p)==186)break;}catch{}
    }
   }
  }catch{}
 }
 if(best is not null&&Write(slot,best)){added++;rows.Add(new{slot,species,alpha,status="MISSING_RECOVERED",iv=IV(best),own=Own(best),templates,alphaTemplates,attempts});}
 else{missing++;rows.Add(new{species,alpha,status="UNRESOLVED_SOURCE",templates,alphaTemplates,attempts});}
}
var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback failed");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=s.Version||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||!Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i))).SequenceEqual(party))throw new IOException("Identity or party changed");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag changed");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changed.TryGetValue(i,out var hash)){if(Digest(p)!=hash||!Valid(p))throw new IOException("Changed slot readback "+i);}else if(Digest(p)!=before[i])throw new IOException("Unrelated slot "+i);}
if(Hash(File.ReadAllBytes(input))!=Hash(raw))throw new IOException("Input modified");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
var all=Enumerable.Range(0,read.SlotCount).Select(i=>read.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();
var summary=new{game=s.Version.ToString(),total=all.Length,true6v=all.Count(p=>IV(p)==186),own_ot=all.Count(Own),valid=all.Count(Valid),own_before=own,direct,regenerated,fixedCount,rejected,added,missing,upgraded,sha256=Hash(data),rows};
File.WriteAllText(Path.Combine(output,"recovery.json"),JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{summary.game,summary.total,summary.true6v,summary.own_ot,summary.valid,direct,regenerated,fixedCount,rejected,added,missing,upgraded}));
