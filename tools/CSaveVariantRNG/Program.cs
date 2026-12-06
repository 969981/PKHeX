using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=3)throw new ArgumentException("save seeds.tsv output");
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
var cards=EncounterEvent.GetAllEvents().Where(g=>g.IsEntity&&g.Species!=0&&Eligible(g)).ToArray();
var copy=s.Clone();var changes=new Dictionary<int,string>();var added=new List<object>();var rngRows=new List<object>();var sizeRows=new List<object>();var variantRows=new List<object>();
var all=Enumerable.Range(0,s.SlotCount).Where(i=>s.GetBoxSlotAtIndex(i).Species!=0).ToArray();
foreach(int i in all)if(!Valid(s.GetBoxSlotAtIndex(i)))throw new IOException("Invalid baseline "+i);
bool CardOK(PKM p,MysteryGift g){
 try{return Valid(p)&&Native(p)&&!Tracker(p)&&p.Species==g.Species&&p.Form==g.Form&&p.IsEgg==g.IsEgg&&g.IsMatchExact(p,new EvoCriteria{Species=p.Species,Form=p.Form,LevelMin=1,LevelMax=100})&&g.GetMatchRating(p)==EncounterMatchRating.Match;}catch{return false;}
}
bool SameIdentity(PKM p,PKM q)=>p.Species==q.Species&&p.Form==q.Form&&p.ID32==q.ID32&&p.OriginalTrainerName==q.OriginalTrainerName&&p.OriginalTrainerGender==q.OriginalTrainerGender&&p.Language==q.Language&&p.Version==q.Version&&p.IsShiny==q.IsShiny&&p.IsEgg==q.IsEgg&&p.Ball==q.Ball&&p.HeldItem==q.HeldItem&&p.CurrentLevel==q.CurrentLevel&&p.MetLevel==q.MetLevel&&p.Move1==q.Move1&&p.Move2==q.Move2&&p.Move3==q.Move3&&p.Move4==q.Move4;
bool Write(int slot,PKM q,MysteryGift g,bool dex=false){
 try{
 var trial=copy.Clone();trial.SetBoxSlotAtIndex(q.Clone(),slot,dex?EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex):EntityImportSettings.Verbatim);
 var p=trial.GetBoxSlotAtIndex(slot);
 if(!CardOK(p,g)||!SameIdentity(q,p)||IV(q)!=IV(p)||p.PID!=q.PID||p.EncryptionConstant!=q.EncryptionConstant||p.Nature!=q.Nature||p.StatAlignment!=q.StatAlignment)return false;
 copy=trial;changes[slot]=Digest(p);return true;
 }catch{return false;}
}
string Prop(MysteryGift g,string n){try{return g.GetType().GetProperty(n)?.GetValue(g)?.ToString()??"";}catch{return "";}}
string Moves(MysteryGift g)=>string.Join(",",new[]{g.Moves.Move1,g.Moves.Move2,g.Moves.Move3,g.Moves.Move4});
string Sig(MysteryGift g)=>string.Join("|",Prop(g,"PIDType"),Prop(g,"PID"),g.HeldItem,g.Gender,Prop(g,"Scale"),Prop(g,"TeraType"),Moves(g));
int Specific(MysteryGift g)=> (Prop(g,"PIDType")=="FixedValue"?8:0)+(Prop(g,"Scale") is "256" or ""?0:4)+(g.Gender==3?0:2);
bool Distinguishes(PKM p,MysteryGift g,string[] fields){
 if(!CardOK(p,g))return false;
 if(g is WC9 wc && wc.Scale==29 && (new LegalityAnalysis(p).EncounterOriginal is not MysteryGift matched || CardHash(matched)!=CardHash(g)))return false;
 if(fields.Contains("Gender")&&g.Gender<=2&&p.Gender!=g.Gender)return false;
 if(fields.Contains("HeldItem")&&p.HeldItem!=g.HeldItem)return false;
 if(fields.Contains("PID")&&Prop(g,"PIDType")=="FixedValue"&&uint.TryParse(Prop(g,"PID"),out uint pid)&&p.PID!=pid)return false;
 if(fields.Contains("Scale")&&ushort.TryParse(Prop(g,"Scale"),out ushort scale)&&scale<=255&&p is IScaledSize3 z&&z.Scale!=scale)return false;
 if(fields.Contains("TeraType")&&p is PK9 pk&&Prop(g,"TeraType")!=pk.TeraTypeOriginal.ToString())return false;
 if(fields.Contains("Moves")&&!new[]{g.Moves.Move1,g.Moves.Move2,g.Moves.Move3,g.Moves.Move4}.Where(m=>m!=0).All(m=>new[]{p.Move1,p.Move2,p.Move3,p.Move4}.Contains(m)))return false;
 return true;
}
var emptyBoxes=Enumerable.Range(0,s.BoxCount).Where(b=>Enumerable.Range(b*s.BoxSlotCount,s.BoxSlotCount).All(i=>s.GetBoxSlotAtIndex(i).Species==0&&!s.IsBoxSlotOverwriteProtected(i))).ToArray();
var positions=emptyBoxes.SelectMany(b=>Enumerable.Range(b*s.BoxSlotCount,s.BoxSlotCount)).ToArray();int cursor=0;
var langs=new[]{s.Language,(int)LanguageID.Japanese,(int)LanguageID.English,(int)LanguageID.ChineseS,(int)LanguageID.ChineseT,(int)LanguageID.Korean,(int)LanguageID.French,(int)LanguageID.German,(int)LanguageID.Italian,(int)LanguageID.Spanish}.Distinct().ToArray();
var strict=EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
foreach(var group in cards.OfType<WC9>().Where(g=>g.CardID is 1 or 1501).Cast<MysteryGift>().GroupBy(Key).Where(x=>x.Count()>1)){
 var unique=group.GroupBy(Sig).Select(x=>x.First()).OrderByDescending(Specific).ToArray();
 if(unique.Length<=1)continue;
 string[] fields=new[]{"PIDType","PID","HeldItem","Gender","Scale","TeraType","Moves"}.Where(n=>unique.Select(g=>n=="Moves"?Moves(g):Prop(g,n)).Distinct().Count()>1).ToArray();
 var old=all.Where(i=>new LegalityAnalysis(s.GetBoxSlotAtIndex(i)).EncounterOriginal is MysteryGift mg&&Key(mg)==group.Key).ToArray();
 var used=new HashSet<int>();
 foreach(var g in unique){
  if(g is not WC9 wc || wc.Scale!=29)continue;
  var hash=CardHash(g);int oldSlot=old.FirstOrDefault(i=>!used.Contains(i)&&Distinguishes(s.GetBoxSlotAtIndex(i),g,fields),-1);
  if(oldSlot>=0){used.Add(oldSlot);variantRows.Add(new{key=group.Key,hash,fields,signature=Sig(g),status="EXISTING",slot=oldSlot});continue;}
  PKM? best=null;int tries=0;
  foreach(int lang in langs){
   var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=lang};
   foreach(var criteria in new[]{strict,EncounterCriteria.Unrestricted})
   for(int j=0;j<4;j++){tries++;try{var p=g.ConvertToPKM(tr,criteria);if(g is WC9 w && w.Scale==29 && p is PK9 pk)pk.Scale=(byte)w.Scale;p.RefreshChecksum();if(p.GetType()!=s.PKMType||!Distinguishes(p,g,fields))continue;
   if(best is null||IV(p)>IV(best))best=p;if(IV(p)==186)break;}catch{}}
   if(best is not null&&IV(best)==186)break;
  }
  if(best is null||cursor>=positions.Length){variantRows.Add(new{key=group.Key,hash,fields,signature=Sig(g),status=best is null?"UNRESOLVED":"CAPACITY",tries});continue;}
  int slot=positions[cursor];if(!Write(slot,best,g,true)){variantRows.Add(new{key=group.Key,hash,fields,signature=Sig(g),status="WRITE_REJECTED",tries});continue;}
  var q=copy.GetBoxSlotAtIndex(slot);if(!Distinguishes(q,g,fields))throw new IOException("Variant readback "+slot);
  cursor++;added.Add(new{slot,key=group.Key,hash,iv=IV(q),species=q.Species,form=q.Form,shiny=q.IsShiny,egg=q.IsEgg,level=q.CurrentLevel,signature=Sig(g)});variantRows.Add(new{key=group.Key,hash,fields,signature=Sig(g),status="ADDED",slot,tries});
 }
}
if(false && s.Context==EntityContext.Gen9a){
 var seeds=File.ReadLines(args[1]).Where(l=>!string.IsNullOrWhiteSpace(l)).Select(l=>ulong.Parse(l.Split('\t').Last())).Distinct().ToArray();var used=new HashSet<ulong>();
 var ids=all.Select(i=>s.GetBoxSlotAtIndex(i)).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
 foreach(int i in all){
  if(s.IsBoxSlotOverwriteProtected(i))continue;
  if(s.GetBoxSlotAtIndex(i) is not PA9 src||src.IsEgg||IV(src)==186||new LegalityAnalysis(src).EncounterOriginal is not WA9 g||!Eligible(g))continue;
  var template=new int[6];g.GetIVs(template);if(template.Any(v=>v!=255))continue;
  var param=g.GetParams(PersonalTable.ZA[g.Species,g.Form]);int tries=0;ulong selected=0;string result="NO_VALID_SEED";int bestIV=IV(src);
  foreach(ulong seed in seeds){
   if(used.Contains(seed))continue;
   tries++;var q=(PA9)src.Clone();
   if(!LumioseRNG.GenerateData(q,param,strict,seed)||IV(q)!=186||!LumioseRNG.Verify(q,param,seed)||q.IsShiny!=src.IsShiny||ids.Contains((q.EncryptionConstant,q.PID)))continue;
   q.StatAlignment=src.StatAlignment;q.HealPP();q.ResetPartyStats();q.RefreshChecksum();
   if(!SameIdentity(src,q)||!CardOK(q,g)||!Write(i,q,g))continue;
   var back=copy.GetBoxSlotAtIndex(i);if(!LumioseRNG.Verify(back,param,seed)||IV(back)!=186)throw new IOException("RNG write verification");
   used.Add(seed);ids.Add((back.EncryptionConstant,back.PID));selected=seed;result="UPGRADED";bestIV=IV(back);break;
  }
  rngRows.Add(new{slot=i,key=Key(g),species=src.Species,form=src.Form,oldIV=IV(src),newIV=bestIV,tries,seed=selected.ToString(),status=result});
 }
}

var nativeRows=new List<object>();
if(s.Context==EntityContext.Gen9a){
 var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=s.Language};
 var seeds=File.ReadLines(args[1]).Where(l=>!string.IsNullOrWhiteSpace(l)).Select(l=>ulong.Parse(l.Split('\t').Last())).Distinct().ToArray();
 var ids=all.Select(i=>s.GetBoxSlotAtIndex(i)).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
 foreach(var target in new[]{(Species:(ushort)658,Alpha:false),(Species:(ushort)658,Alpha:true),(Species:(ushort)716,Alpha:false)}){
 var probe=s.BlankPKM;probe.Species=target.Species;probe.Form=0;
 var templates=EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),s.Version).OfType<IEncounterTemplate>().Where(e=>e.Species==target.Species&&e.Form==0&&e.Context==s.Context&&(e is EncounterSlot9a w&&w.IsAlpha==target.Alpha||e is EncounterStatic9a t&&t.IsAlpha==target.Alpha&&!t.IVs.IsSpecified)).OrderBy(e=>e.LevelMin).ToArray();
 bool accepted=false;int tries=0;int written=-1;ulong selected=0;string chosen="";
 foreach(var e in templates){
 if(accepted)break;
 var existing=all.FirstOrDefault(i=>s.GetBoxSlotAtIndex(i) is PA9 q&&q.Species==target.Species&&q.Form==0&&q.IsAlpha==target.Alpha&&!q.IsShiny&&IV(q)==186&&q.OriginalTrainerName==s.OT&&q.ID32==s.ID32&&new LegalityAnalysis(q).EncounterOriginal is not MysteryGift,-1);
 if(existing>=0){accepted=true;written=existing;chosen="EXISTING";break;}
 if(e is not IEncounterConvertible cv)continue;
 var param=e switch {EncounterSlot9a w=>w.GetParams(PersonalTable.ZA[e.Species,e.Form],false,false),EncounterStatic9a t=>t.GetParams(PersonalTable.ZA[e.Species,e.Form]),_=>throw new IOException("Encounter")};
 var candidate=(PA9)cv.ConvertToPKM(tr,strict);
 var candidates=new List<(PA9 P,ulong Seed)>();
 if(IV(candidate)==186)candidates.Add((candidate,0));
 foreach(ulong seed in seeds){
 tries++;
 var q=(PA9)candidate.Clone();
 if(!LumioseRNG.GenerateData(q,param,strict,seed)||IV(q)!=186||!LumioseRNG.Verify(q,param,seed))continue;
 candidates.Add((q,seed));
 }
 for(int k=0;k<64&&candidates.Count==0;k++){
 tries++;var q=(PA9)cv.ConvertToPKM(tr,strict);
 if(IV(q)==186)candidates.Add((q,0));
 }
 foreach(var item in candidates){
 var q=item.P;
 q.HealPP();q.ResetPartyStats();q.RefreshChecksum();
 var la=new LegalityAnalysis(q);
 if(q.Species!=target.Species||q.Form!=0||q.IsAlpha!=target.Alpha||q.IsShiny||IV(q)!=186||q.OriginalTrainerName!=s.OT||q.ID32!=s.ID32||q.OriginalTrainerGender!=s.Gender||Tracker(q)||!Valid(q)||!Equals(e,la.EncounterOriginal)||ids.Contains((q.EncryptionConstant,q.PID)))continue;
 if(cursor>=positions.Length)break;
 int slot=positions[cursor];var trial=copy.Clone();
 trial.SetBoxSlotAtIndex(q.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
 var back=trial.GetBoxSlotAtIndex(slot);
 if(!Valid(back)||!SameIdentity(q,back)||IV(back)!=186||q.PID!=back.PID||q.EncryptionConstant!=back.EncryptionConstant||!Equals(e,new LegalityAnalysis(back).EncounterOriginal))continue;
 copy=trial;changes[slot]=Digest(back);ids.Add((back.EncryptionConstant,back.PID));cursor++;accepted=true;written=slot;selected=item.Seed;chosen=e.ToString()??"";break;
 }
 }
 nativeRows.Add(new{species=target.Species,alpha=target.Alpha,templates=templates.Length,tries,slot=written,seed=selected.ToString(),source=chosen,status=accepted?(chosen=="EXISTING"?"EXISTING":"ADDED"):"UNRESOLVED"});
 }
}
var names=new List<object>();if(copy is IBoxDetailName n&&s is not SAV7b){int seq=0;foreach(int b in positions.Take(cursor).Select(i=>i/s.BoxSlotCount).Distinct()){n.SetBoxName(b,$"Variant {++seq:D2}");names.Add(new{box=b+1,name=n.GetBoxName(b)});}}
var data=changes.Count==0?raw:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||read.Version!=s.Version)throw new IOException("Identity");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p)||(s.Context!=EntityContext.Gen9a&&!Native(p))||Tracker(p))throw new IOException("Changed "+i);}else if(Digest(p)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
File.WriteAllText(Path.Combine(output,"variant-rng-audit.json"),JsonSerializer.Serialize(new{game=s.Version.ToString(),added=added.Count,changed=changes.Count,sha256=Hash(data),variants=variantRows,newGifts=added,rng=rngRows,native=nativeRows,names},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{game=s.Version.ToString(),added=added.Count,changed=changes.Count,variants=variantRows.Count,rng=rngRows.Count}));
