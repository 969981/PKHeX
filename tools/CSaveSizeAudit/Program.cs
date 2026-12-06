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
var htRows=new List<object>();var copy=s.Clone();var changes=new Dictionary<int,string>();var rows=new List<object>();var zaRows=new List<object>();var cardRows=new List<object>();
int Size(PKM p)=>p is IScaledSize3 t?t.Scale:p is IScaledSize z?z.HeightScalar:-1;
bool Same(PKM p,PKM q)=>p.Species==q.Species&&p.Form==q.Form&&p.ID32==q.ID32&&p.OriginalTrainerName==q.OriginalTrainerName&&p.OriginalTrainerGender==q.OriginalTrainerGender&&p.Language==q.Language&&p.Version==q.Version&&p.IsShiny==q.IsShiny&&p.IsEgg==q.IsEgg&&p.Ball==q.Ball&&p.Nature==q.Nature&&p.StatAlignment==q.StatAlignment&&p.CurrentLevel==q.CurrentLevel&&p.IV_HP==q.IV_HP&&p.IV_ATK==q.IV_ATK&&p.IV_DEF==q.IV_DEF&&p.IV_SPA==q.IV_SPA&&p.IV_SPD==q.IV_SPD&&p.IV_SPE==q.IV_SPE&&p.EncryptionConstant==q.EncryptionConstant&&p.PID==q.PID&&p.HeldItem==q.HeldItem&&p.MetLevel==q.MetLevel&&p.Move1==q.Move1&&p.Move2==q.Move2&&p.Move3==q.Move3&&p.Move4==q.Move4&&p.EV_HP==q.EV_HP&&p.EV_ATK==q.EV_ATK&&p.EV_DEF==q.EV_DEF&&p.EV_SPA==q.EV_SPA&&p.EV_SPD==q.EV_SPD&&p.EV_SPE==q.EV_SPE;
for(int i=0;i<s.SlotCount;i++){
 var p=s.GetBoxSlotAtIndex(i);if(p.Species==0)continue;if(!Valid(p))throw new IOException("Invalid baseline "+i);
 var enc=new LegalityAnalysis(p).EncounterOriginal;int before=Size(p),after=before;string status="UNSUPPORTED",reason="";
 if(s.Context==EntityContext.Gen9a&&IV(p)<186){
 var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=s.Language};
 var probe=s.BlankPKM;probe.Species=p.Species;probe.Form=p.Form;
 var templates=EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),s.Version).OfType<IEncounterTemplate>().Where(e=>e.Species==p.Species&&e.Form==p.Form&&e.Context==s.Context&&e is not MysteryGift).Distinct().ToArray();
 var ivs=new int[6];if(enc is MysteryGift mg)mg.GetIVs(ivs);
 zaRows.Add(new{slot=i,species=p.Species,form=p.Form,iv=IV(p),encounter=enc.GetType().Name,card=enc is MysteryGift m?m.CardID:0,template=enc.ToString(),giftIV=enc is MysteryGift?ivs:null,nativeTemplates=templates.Select(e=>new{type=e.GetType().Name,description=e.ToString(),fixedIV=e is IFixedIVSet v&&v.IVs.IsSpecified,level=e.LevelMin})});
 }
 if(true)status="AUDIT_ONLY";
 else if(before<0)status="UNSUPPORTED";
 else if(before==255)status="ALREADY_MAX";
 else if(p.IsEgg||s.IsBoxSlotOverwriteProtected(i))status="PROTECTED";
 else if(enc is MysteryGift)status="PRESERVE_GIFT";
 else {
 var q=p.Clone();
 if(q is IScaledSize3 a)a.Scale=255;else if(q is IScaledSize z)z.HeightScalar=255;
 if(q is IScaledSizeValue v){v.ResetHeight();v.ResetWeight();}
 q.ResetPartyStats();if(q is PB7 pb)pb.ResetCalculatedValues();q.RefreshChecksum();
 var la=new LegalityAnalysis(q);
 if(!Same(p,q)||!Valid(q)||!Equals(enc,la.EncounterOriginal)){status="REJECTED";reason=la.Report();}
 else{
 var t=copy.Clone();t.SetBoxSlotAtIndex(q.Clone(),i,EntityImportSettings.Verbatim);var r=t.GetBoxSlotAtIndex(i);
 if(!Valid(r)||!Same(p,r)||Size(r)!=255||Digest(r)!=Digest(q)||!Equals(enc,new LegalityAnalysis(r).EncounterOriginal))throw new IOException("Size write "+i);
 copy=t;changes[i]=Digest(r);status="MAX_ACCEPTED";after=Size(r);
 }
 }
 rows.Add(new{slot=i,species=p.Species,form=p.Form,encounter=enc.GetType().Name,before,after,status,reason});
 if(IV(p)<186){
 string hs="UNSUPPORTED",hr="";int oldflags=p is IHyperTrain h0?h0.HyperTrainFlags:0,newflags=oldflags;
 int min=p.Context is EntityContext.Gen9 or EntityContext.Gen9a?50:100;
 if(p.IsEgg||s.IsBoxSlotOverwriteProtected(i))hs="PROTECTED";
 else if(p is not IHyperTrain||p.Context==EntityContext.Gen8a)hs="UNSUPPORTED";
 else if(p.CurrentLevel<min)hs="LEVEL_TOO_LOW";
 else{
 var q=p.Clone();var h=(IHyperTrain)q;
 h.HT_HP=q.IV_HP<31;h.HT_ATK=q.IV_ATK<31;h.HT_DEF=q.IV_DEF<31;h.HT_SPA=q.IV_SPA<31;h.HT_SPD=q.IV_SPD<31;h.HT_SPE=q.IV_SPE<31;
 if(h.HyperTrainFlags==oldflags)hs="ALREADY_EQUIVALENT";
 else{
 if(q is ICombatPower cp)cp.ResetCP();q.ResetPartyStats();if(q is PB7 pb)pb.ResetCalculatedValues();q.RefreshChecksum();
 var la=new LegalityAnalysis(q);
 if(!Same(p,q)||!Valid(q)||!Equals(enc,la.EncounterOriginal)){hs="REJECTED";hr=la.Report();}
 else{
 var trial=copy.Clone();trial.SetBoxSlotAtIndex(q.Clone(),i,EntityImportSettings.Verbatim);var r=trial.GetBoxSlotAtIndex(i);
 if(!Valid(r)||!Same(p,r)||r is not IHyperTrain rh||rh.HyperTrainFlags!=h.HyperTrainFlags||Digest(r)!=Digest(q)||!Equals(enc,new LegalityAnalysis(r).EncounterOriginal))throw new IOException("HT write "+i);
 copy=trial;changes[i]=Digest(r);newflags=h.HyperTrainFlags;hs="TRAINED";
 }
 }
 }
 htRows.Add(new{slot=i,species=p.Species,form=p.Form,iv=IV(p),level=p.CurrentLevel,minLevel=min,oldflags,newflags,status=hs,reason=hr,encounter=enc.GetType().Name});
 }
}
if(false && s.Context==EntityContext.Gen9){
 var cards=EncounterEvent.GetAllEvents().OfType<WC9>().Where(g=>g.IsEntity&&Eligible(g)&&g.CardID is 1 or 1501&&g.Scale==29).ToArray();
 foreach(var g in cards){
 var attempts=new List<object>();
 foreach(int lang in new[]{s.Language,(int)LanguageID.Japanese,(int)LanguageID.English}.Distinct()){
 var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=lang};
 var p=(PK9)g.ConvertToPKM(tr);
 var before=p.Scale;var date=p.MetDate;
 p.Scale=(byte)g.Scale;p.RefreshChecksum();
 var la=new LegalityAnalysis(p);
 attempts.Add(new{language=lang,date,before,after=p.Scale,valid=la.Valid,exact=g.IsMatchExact(p,new EvoCriteria{Species=p.Species,Form=p.Form,LevelMin=1,LevelMax=100}),rating=g.GetMatchRating(p).ToString(),matched=la.EncounterOriginal is MysteryGift m?CardHash(m):"",report=la.Report()});
 }
 cardRows.Add(new{key=Key(g),hash=CardHash(g),scale=g.Scale,attempts});
 }
}
var data=changes.Count==0?raw:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||read.Version!=s.Version)throw new IOException("Identity");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p))throw new IOException("Changed "+i);}else if(Digest(p)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
File.WriteAllText(Path.Combine(output,"hyper-audit.json"),JsonSerializer.Serialize(new{game=s.Version.ToString(),changed=changes.Count,sha256=Hash(data),rows,zaRows,cardRows,htRows},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{game=s.Version.ToString(),changed=changes.Count,entries=rows.Count,za=zaRows.Count,cards=cardRows.Count}));
