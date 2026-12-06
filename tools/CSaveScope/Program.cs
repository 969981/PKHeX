using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

if(args.Length!=3)throw new ArgumentException("input-save candidate-summary.json output-dir");
var input=args[0];var output=args[2];Directory.CreateDirectory(output);
var raw=File.ReadAllBytes(input);var s=SaveUtil.GetSaveFile(raw.ToArray(),input)??throw new IOException("Unknown save");
if(!s.ChecksumsValid||!s.IsVersionValid()||s.OT!="Cindy"||s.Gender!=1||s.DisplayTID is not (55555 or 555555))throw new IOException("Unexpected carrier");
EncounterEvent.RefreshMGDB();
var copy=s.Clone();var cards=EncounterEvent.GetAllEvents().Where(x=>x.IsEntity).ToArray();
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
string Digest(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return Hash(b);}
bool Valid(PKM p){p.RefreshChecksum();return p.ChecksumValid&&new LegalityAnalysis(p).Valid;}
bool Own(PKM p)=>p.OriginalTrainerName==s.OT&&p.ID32==s.ID32&&p.OriginalTrainerGender==s.Gender&&p.Language==s.Language;
int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
bool Alpha(PKM p)=>p is IAlphaReadOnly a&&a.IsAlpha;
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
bool Allowed(PKM p)=>new LegalityAnalysis(p).EncounterOriginal is not MysteryGift g||Scope(g);
var party=Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).ToArray();
var before=Enumerable.Range(0,s.SlotCount).Select(i=>Digest(s.GetBoxSlotAtIndex(i))).ToArray();
var changed=new Dictionary<int,string>();var rows=new List<object>();int removed=0,replaced=0,upgraded=0,added=0,scopeOk=0,unresolved=0;
SimpleTrainerInfo Trainer(GameVersion v)=>new(v){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=s.Language};
Nature Preferred(PKM p)=>p.PersonalInfo.ATK>=p.PersonalInfo.SPA?(p.PersonalInfo.SPE>=90?Nature.Jolly:Nature.Adamant):(p.PersonalInfo.SPE>=90?Nature.Timid:Nature.Modest);
EncounterCriteria Criteria(bool shiny,Nature n)=>EncounterCriteria.Unrestricted with{Shiny=shiny?Shiny.Always:Shiny.Never,Nature=n,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
void Finish(PKM p){p.HealPP();p.ResetPartyStats();if(p is PB7 b)b.ResetCalculatedValues();p.RefreshChecksum();}
bool Write(int slot,PKM p){
 try{var trial=copy.Clone();trial.SetBoxSlotAtIndex(p.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));var q=trial.GetBoxSlotAtIndex(slot);
 if(q.Species!=p.Species||q.Form!=p.Form||q.IsShiny!=p.IsShiny||Alpha(q)!=Alpha(p)||IV(q)!=IV(p)||q.ID32!=p.ID32||q.OriginalTrainerName!=p.OriginalTrainerName||q.HeldItem!=p.HeldItem||!Valid(q)||!Allowed(q))return false;
 copy=trial;changed[slot]=Digest(q);return true;}catch{return false;}}
void Clear(int slot){copy.SetBoxSlotAtIndex(s.BlankPKM,slot,EntityImportSettings.Verbatim);if(copy.GetBoxSlotAtIndex(slot).Species!=0)throw new IOException("Clear failed");changed[slot]=Digest(copy.GetBoxSlotAtIndex(slot));}
GameVersion[] origins=s.Version switch {GameVersion.GE or GameVersion.GP=>[s.Version,s.Version==GameVersion.GE?GameVersion.GP:GameVersion.GE],GameVersion.BD or GameVersion.SP=>[s.Version,s.Version==GameVersion.BD?GameVersion.SP:GameVersion.BD],GameVersion.SW or GameVersion.SH=>[s.Version,s.Version==GameVersion.SW?GameVersion.SH:GameVersion.SW],GameVersion.SL or GameVersion.VL=>[s.Version,s.Version==GameVersion.SL?GameVersion.VL:GameVersion.SL],_=>[s.Version]};
PKM? Search(ushort species,byte form,bool shiny,bool? alpha,PKM? old,out int tested,out int eventCards){
 tested=0;eventCards=0;PKM? best=null;
 var probe=s.BlankPKM;probe.Species=species;probe.Form=form;
 var desired=old?.StatAlignment??Preferred(probe);
 var candidates=new List<(IEncounterTemplate enc,GameVersion origin)>();
 foreach(var v in origins){
 try{candidates.AddRange(EncounterMovesetGenerator.GenerateEncounters(probe,Trainer(v),Array.Empty<ushort>(),v).Where(e=>e.Context==s.Context&&e.Species==species&&e.Form==form&&e is not MysteryGift).OfType<IEncounterTemplate>().Distinct().Select(e=>(e,v)));}catch{}
 }
 if(old is not null){var e=new LegalityAnalysis(old).EncounterOriginal;if(e.Context==s.Context&&e is not MysteryGift)candidates.Insert(0,(e,old.Version));}
 foreach(var g in cards.Where(g=>g.Species==species&&g.Form==form)){try{if(Scope(g)){eventCards++;candidates.Add((g,s.Version));}}catch{}}
 foreach(var (e,v) in candidates){
 if(e is not IEncounterConvertible conv||e is EncounterStatic9{StarterBoxLegend:true}||(!shiny&&e.Shiny.IsShiny())||(shiny&&e.Shiny==Shiny.Never))continue;
 if(alpha==true&&e is not IAlphaReadOnly{IsAlpha:true})continue;
 if(alpha==false&&e is IAlphaReadOnly{IsAlpha:true})continue;
 foreach(var crit in new[]{Criteria(shiny,desired),Criteria(shiny,old?.Nature??desired),EncounterCriteria.Unrestricted with{Shiny=shiny?Shiny.Always:Shiny.Never}})
 for(int j=0;j<(e is EncounterStatic8U?24:3);j++){
 tested++;try{
 var p=conv.ConvertToPKM(Trainer(v),crit);
 if(p.GetType()!=s.PKMType||p.Species!=species||p.IsEgg||p.IsShiny!=shiny||(alpha.HasValue&&Alpha(p)!=alpha.Value))continue;
 if(p.Form!=form){if(old is null)continue;p.Form=form;p.RefreshAbility(old.AbilityNumber switch{2=>1,4=>2,_=>0});}
 if(old is not null&&p.CurrentLevel>old.CurrentLevel)continue;
 if(old is not null&&e is not MysteryGift){
 p.HeldItem=old.HeldItem;p.EV_HP=old.EV_HP;p.EV_ATK=old.EV_ATK;p.EV_DEF=old.EV_DEF;p.EV_SPA=old.EV_SPA;p.EV_SPD=old.EV_SPD;p.EV_SPE=old.EV_SPE;
 p.StatAlignment=old.StatAlignment;
 if(p is IDynamaxLevel d&&old is IDynamaxLevel od)d.DynamaxLevel=od.DynamaxLevel;
 if(p is IGigantamax g&&old is IGigantamax og)g.CanGigantamax=og.CanGigantamax;
 // Keep generated encounter moves first; do not inherit a move set that invalidated the previous Zygarde search.
 if(old.CurrentLevel>p.CurrentLevel)p.CurrentLevel=old.CurrentLevel;
 }
 Finish(p);
 if(!Valid(p)||!Allowed(p)||p.Form!=form)continue;
 if(best is null||IV(p)>IV(best)||IV(p)==IV(best)&&Own(p)&&!Own(best)||IV(p)==IV(best)&&Own(p)==Own(best)&&p.CurrentLevel<best.CurrentLevel)best=p;
 if(IV(p)==186)break;
 }catch{}
 }
 if(best is not null&&IV(best)==186&&Own(best))break;
 }
 return best;
}
var removedKeys=new HashSet<(ushort,byte,bool,bool)>();
for(int i=0;i<s.SlotCount;i++){
 var p=s.GetBoxSlotAtIndex(i);if(p.Species==0)continue;
 if(!Valid(p)||s.IsBoxSlotOverwriteProtected(i))throw new IOException("Unexpected baseline slot "+i);
 var enc=new LegalityAnalysis(p).EncounterOriginal;
 bool ok=Allowed(p);
 if(enc is MysteryGift g&&ok)scopeOk++;
 if(ok&&IV(p)==186)continue;
 var q=Search(p.Species,p.Form,p.IsShiny,s.Context is EntityContext.Gen8a or EntityContext.Gen9a?Alpha(p):null,p,out int tested,out int eventCards);
 if(q is not null&&(!ok||IV(q)>IV(p))&&Write(i,q)){
 if(!ok)replaced++;if(IV(q)>IV(p))upgraded++;
 rows.Add(new{slot=i,species=p.Species,form=p.Form,status=ok?"IV_UPGRADED":"OUT_OF_SCOPE_REPLACED",oldIV=IV(p),newIV=IV(q),oldEncounter=enc.GetType().Name,oldCard=enc is MysteryGift mg?mg.CardID:0,newEncounter=new LegalityAnalysis(q).EncounterOriginal.GetType().Name,tested,eventCards});continue;}
 if(!ok){Clear(i);removed++;removedKeys.Add((p.Species,p.Form,p.IsShiny,Alpha(p)));rows.Add(new{slot=i,species=p.Species,form=p.Form,alpha=Alpha(p),status="OUT_OF_SCOPE_REMOVED",oldIV=IV(p),oldEncounter=enc.GetType().Name,oldCard=enc is MysteryGift mg?mg.CardID:0,tested,eventCards});}
 else{unresolved++;rows.Add(new{slot=i,species=p.Species,form=p.Form,status="IV_UNRESOLVED",oldIV=IV(p),oldEncounter=enc.GetType().Name,tested,eventCards});}
}
using var doc=JsonDocument.Parse(File.ReadAllText(args[1]));
foreach(var row in doc.RootElement.GetProperty("rows").EnumerateArray()){
 if(row.GetProperty("status").GetString()=="LEGAL_CANDIDATE")continue;
 ushort species=row.GetProperty("species").GetUInt16();bool shiny=row.GetProperty("shiny").GetBoolean();
 bool? alpha=row.TryGetProperty("required_alpha",out var ae)&&ae.ValueKind is JsonValueKind.True or JsonValueKind.False?ae.GetBoolean():null;
 var q=Search(species,0,shiny,alpha,null,out int tested,out int eventCards);
 if(q is not null){
 var slot=Enumerable.Range(0,copy.SlotCount).FirstOrDefault(i=>copy.GetBoxSlotAtIndex(i).Species==0&&!copy.IsBoxSlotOverwriteProtected(i),-1);
 if(slot>=0&&Write(slot,q)){added++;rows.Add(new{slot,species,alpha,status="MISSING_RECOVERED",iv=IV(q),tested,eventCards});continue;}
 }
 rows.Add(new{species,alpha,status="MISSING_UNRESOLVED",tested,eventCards});
}
if(copy is SAV7b gg)gg.FixStoragePreWrite();
var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback failed");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=s.Version||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||!Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i))).SequenceEqual(party))throw new IOException("Identity or party changed");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag changed");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changed.TryGetValue(i,out var hash)){if(Digest(p)!=hash||(p.Species!=0&&(!Valid(p)||!Allowed(p))))throw new IOException("Changed slot readback "+i);}else if(Digest(p)!=before[i])throw new IOException("Unrelated slot "+i);}
if(Hash(File.ReadAllBytes(input))!=Hash(raw))throw new IOException("Input modified");
var all=Enumerable.Range(0,read.SlotCount).Select(i=>read.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).ToArray();
if(all.Any(p=>!Valid(p)||!Allowed(p)))throw new IOException("Final scope or legality failed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
var gifts=all.Select(p=>new{p,enc=new LegalityAnalysis(p).EncounterOriginal}).Where(x=>x.enc is MysteryGift).Select(x=>new{species=x.p.Species,card=((MysteryGift)x.enc).CardID,type=x.enc.GetType().Name,origin=x.p.Version.ToString(),iv=IV(x.p)}).ToArray();
var summary=new{game=s.Version.ToString(),total=all.Length,true6v=all.Count(p=>IV(p)==186),own_ot=all.Count(Own),valid=all.Length,removed,replaced,upgraded,added,unresolved,allowed_gifts=gifts,sha256=Hash(data),rows};
File.WriteAllText(Path.Combine(output,"scope-recovery.json"),JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{summary.game,summary.total,summary.true6v,summary.own_ot,summary.valid,removed,replaced,upgraded,added,unresolved,allowed_gifts=gifts.Length}));
