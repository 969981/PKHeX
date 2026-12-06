using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=3)throw new ArgumentException("save v15-save output");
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

string Key(MysteryGift g)=>$"{g.GetType().Name}:{g.CardID}:{g.Species}:{g.Form}:{g.ID32}:{g.OriginalTrainerName}";
string CardHash(MysteryGift g)=>g is DataMysteryGift d?Hash(d.Write().ToArray()):Key(g);
bool Eligible(MysteryGift g)=>Scope(g)&&(s.Context==EntityContext.Gen7b||!HomeTrackerUtil.IsRequired(g,s.Context))&&s.Personal.IsPresentInGame(g.Species,g.Form);
var baseRaw=File.ReadAllBytes(args[1]);var b=SaveUtil.GetSaveFile(baseRaw.ToArray(),args[1])??throw new IOException("Baseline");
if(!b.ChecksumsValid||b.ID32!=s.ID32||b.OT!=s.OT||b.Version!=s.Version)throw new IOException("Baseline identity");
var cards=EncounterEvent.GetAllEvents().Where(g=>g.IsEntity&&g.Species!=0&&Eligible(g)).ToArray();
var variants=new List<object>();
string[] props=["Shiny","IsEgg","Level","Ball","HeldItem","Gender","Ability","Location","EggLocation","RestrictVersion","RestrictLanguage","Language","Nature","AbilityType","PIDType","PID","EncryptionConstant","OriginalTrainerGender","MetLevel","TeraType","Scale","HeightScalar","WeightScalar","IsAlpha","CanGigantamax","DynamaxLevel","RibbonClassic","RibbonPremier","RibbonEvent","RibbonBirthday","RibbonSpecial","RibbonWishing","RibbonSouvenir","RibbonChampionBattle","RibbonChampionRegional","RibbonChampionNational","RibbonChampionWorld","RibbonOnceInALifetime","RibbonPartner"];
Dictionary<string,string> Attr(MysteryGift g){
 var a=new Dictionary<string,string>();foreach(var n in props){try{var v=g.GetType().GetProperty(n)?.GetValue(g);if(v is not null)a[n]=v.ToString()??"";}catch{}}
 Span<int> iv=stackalloc int[6];iv.Fill(-1);g.GetIVs(iv);a["IVTemplate"]=string.Join(",",iv.ToArray());
 a["Moves"]=string.Join(",",new[]{g.Moves.Move1,g.Moves.Move2,g.Moves.Move3,g.Moves.Move4});return a;
}
foreach(var group in cards.GroupBy(Key).Where(g=>g.Count()>1)){
 var rawVariants=group.GroupBy(CardHash).Select(x=>x.First()).ToArray();var attrs=rawVariants.Select(Attr).ToArray();
 var diff=attrs.SelectMany(x=>x.Keys).Distinct().Where(k=>attrs.Select(x=>x.GetValueOrDefault(k,"NA")).Distinct().Count()>1).ToArray();
 variants.Add(new{key=group.Key,records=group.Count(),raw_variants=rawVariants.Length,differing_fields=diff,review=diff.Length==0?"NO_DIFFERENCE_IN_TESTED_FIELDS":"DISTINCT_TESTED_FIELDS",cards=rawVariants.Select((g,i)=>new{hash=CardHash(g),attributes=attrs[i],title=g.CardTitle})});
}
var copy=s.Clone();var changes=new Dictionary<int,string>();var rows=new List<object>();int count=0;
Nature Preferred(PKM p)=>p.PersonalInfo.ATK>=p.PersonalInfo.SPA?(p.PersonalInfo.SPE>=90?Nature.Jolly:Nature.Adamant):(p.PersonalInfo.SPE>=90?Nature.Timid:Nature.Modest);
int EV(PKM p)=>p.EV_HP+p.EV_ATK+p.EV_DEF+p.EV_SPA+p.EV_SPD+p.EV_SPE;
ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
bool Same(PKM p,PKM q)=>p.Species==q.Species&&p.Form==q.Form&&p.ID32==q.ID32&&p.OriginalTrainerName==q.OriginalTrainerName&&p.OriginalTrainerGender==q.OriginalTrainerGender&&p.Language==q.Language&&p.Version==q.Version&&p.IsShiny==q.IsShiny&&p.IsEgg==q.IsEgg&&p.Ball==q.Ball&&p.Nature==q.Nature&&p.CurrentLevel==q.CurrentLevel&&p.IV_HP==q.IV_HP&&p.IV_ATK==q.IV_ATK&&p.IV_DEF==q.IV_DEF&&p.IV_SPA==q.IV_SPA&&p.IV_SPD==q.IV_SPD&&p.IV_SPE==q.IV_SPE&&p.EncryptionConstant==q.EncryptionConstant&&p.PID==q.PID&&p.HeldItem==q.HeldItem&&p.MetLevel==q.MetLevel;
for(int i=0;i<s.SlotCount;i++){
 var src=s.GetBoxSlotAtIndex(i);if(src.Species==0)continue;if(!Valid(src))throw new IOException("Invalid "+i);
 if(b.GetBoxSlotAtIndex(i).Species!=0||s.IsBoxSlotOverwriteProtected(i))continue;
 if(new LegalityAnalysis(src).EncounterOriginal is not MysteryGift g||!Eligible(g))continue;
 count++;var p=src.Clone();var desired=Preferred(p);var accepted=new List<string>();var rejected=new List<string>();
 bool Trial(string name,Action<PKM> edit){
  try{var q=p.Clone();edit(q);q.HealPP();q.ResetPartyStats();if(q is PB7 pb)pb.ResetCalculatedValues();q.RefreshChecksum();
   if(!Same(src,q)||!Valid(q)||new LegalityAnalysis(q).EncounterOriginal is not MysteryGift m||Key(m)!=Key(g)||Tracker(q)){rejected.Add(name);return false;}
   if(Digest(p)!=Digest(q)){p=q;accepted.Add(name);}return true;
  }catch{rejected.Add(name);return false;}
 }
 if(!p.IsEgg){
  if(p is not PB7&&p.StatAlignment!=desired)Trial("mint",q=>q.StatAlignment=desired);
  if(p.Context is EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen9 or EntityContext.Gen9a)Trial("ev",q=>{q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;if(desired is Nature.Adamant or Nature.Jolly)q.EV_ATK=252;else q.EV_SPA=252;if(q.PersonalInfo.SPE>=75){q.EV_SPE=252;q.EV_HP=6;}else{q.EV_HP=252;q.EV_DEF=6;}});
  if(p is IAwakened)Trial("AV",q=>((IAwakened)q).AwakeningMaximize());
  if(p is IGanbaru)Trial("effort",q=>{var a=(IGanbaru)q;a.GV_HP=(byte)(10-GanbaruExtensions.GetBias(q.IV_HP));a.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(q.IV_ATK));a.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(q.IV_DEF));a.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPA));a.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPD));a.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPE));});
  if(p is IDynamaxLevel d&&d.DynamaxLevel!=10)Trial("dynamax",q=>((IDynamaxLevel)q).DynamaxLevel=10);
  // Preserve card moves; only fill empty slots with verified legal moves.
  if(Moves(p).Count(m=>m!=0)<4){
   var possible=new LegalMoveInfo();possible.ReloadMoves(new LegalityAnalysis(p));
   foreach(var move in Enumerable.Range(1,p.MaxMoveID).Select(x=>(ushort)x).Where(possible.CanLearn)){
    var set=Moves(p).Where(m=>m!=0).ToList();if(set.Count==4)break;if(set.Contains(move))continue;
    set.Add(move);var a=set.Concat(Enumerable.Repeat((ushort)0,4)).Take(4).ToArray();
    Trial("move:"+move,q=>{q.SetMoves(a);if(q is ITechRecord t)t.SetRecordFlags(a);});
   }
  }
 }
 Span<int> fixedIV=stackalloc int[6];fixedIV.Fill(-1);g.GetIVs(fixedIV);
 var fixedBelow=fixedIV.ToArray().Count(v=>v>=0&&v<31);
 if(Digest(p)!=Digest(src)){var t=copy.Clone();t.SetBoxSlotAtIndex(p.Clone(),i,EntityImportSettings.Verbatim);var q=t.GetBoxSlotAtIndex(i);if(!Valid(q)||!Same(src,q)||Digest(q)!=Digest(p))throw new IOException("Write "+i);copy=t;changes[i]=Digest(q);}
 rows.Add(new{slot=i,key=Key(g),species=p.Species,form=p.Form,egg=p.IsEgg,iv=IV(p),fixed_iv_template=fixedIV.ToArray(),fixed_below_31=fixedBelow,old_nature=src.Nature.ToString(),old_effective=src.StatAlignment.ToString(),effective=p.StatAlignment.ToString(),preferred=desired.ToString(),old_ev=EV(src),ev=EV(p),old_moves=Moves(src),moves=Moves(p),accepted,rejected});
}
var data=changes.Count==0?raw:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||read.Version!=s.Version)throw new IOException("Identity");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p)||!Native(p))throw new IOException("Changed "+i);}else if(Digest(p)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input))||!baseRaw.SequenceEqual(File.ReadAllBytes(args[1])))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
File.WriteAllText(Path.Combine(output,"quality-audit.json"),JsonSerializer.Serialize(new{game=s.Version.ToString(),count,changed=changes.Count,sha256=Hash(data),variants,rows},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{game=s.Version.ToString(),count,changed=changes.Count,variants=variants.Count}));
