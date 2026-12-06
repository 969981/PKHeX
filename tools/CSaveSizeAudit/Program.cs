using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=3)throw new ArgumentException("save output seeds");
var seeds=File.ReadLines(args[2]).Where(l=>!string.IsNullOrWhiteSpace(l)).Select(l=>ulong.Parse(l.Split('\t').Last())).Distinct().ToArray();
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
var strictRows=new List<object>();var copy=s.Clone();var changes=new Dictionary<int,string>();var rows=new List<object>();var zaRows=new List<object>();var cardRows=new List<object>();
int Size(PKM p)=>p is IScaledSize3 t?t.Scale:p is IScaledSize z?z.HeightScalar:-1;
bool Same(PKM p,PKM q)=>p.Species==q.Species&&p.Form==q.Form&&p.ID32==q.ID32&&p.OriginalTrainerName==q.OriginalTrainerName&&p.OriginalTrainerGender==q.OriginalTrainerGender&&p.Language==q.Language&&p.Version==q.Version&&p.IsShiny==q.IsShiny&&p.IsEgg==q.IsEgg&&p.Ball==q.Ball&&p.Nature==q.Nature&&p.StatAlignment==q.StatAlignment&&p.CurrentLevel==q.CurrentLevel&&p.IV_HP==q.IV_HP&&p.IV_ATK==q.IV_ATK&&p.IV_DEF==q.IV_DEF&&p.IV_SPA==q.IV_SPA&&p.IV_SPD==q.IV_SPD&&p.IV_SPE==q.IV_SPE&&p.Gender==q.Gender&&p.AbilityNumber==q.AbilityNumber&&p.Ability==q.Ability&&p.HeldItem==q.HeldItem&&p.MetLevel==q.MetLevel&&p.Move1==q.Move1&&p.Move2==q.Move2&&p.Move3==q.Move3&&p.Move4==q.Move4&&p.EV_HP==q.EV_HP&&p.EV_ATK==q.EV_ATK&&p.EV_DEF==q.EV_DEF&&p.EV_SPA==q.EV_SPA&&p.EV_SPD==q.EV_SPD&&p.EV_SPE==q.EV_SPE;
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

 string constraint=enc switch{
 EncounterStatic9 t when t.Size!=0=>$"FIXED_SCALE:{t.Size}",
 EncounterStatic9a t when t.Size!=0=>$"FIXED_SCALE:{t.Size}",
 EncounterGift9a t when t.Size!=0=>$"FIXED_SCALE:{t.Size}",
 EncounterDist9 t when t.ScaleType==SizeType9.VALUE=>$"FIXED_SCALE:{t.Scale}",
 EncounterMight9 t when t.ScaleType==SizeType9.VALUE=>$"FIXED_SCALE:{t.Scale}",
 _=>""};
 if(before<0)status="UNSUPPORTED";
 else if(before==255)status="ALREADY_MAX";
 else if(p.IsEgg||s.IsBoxSlotOverwriteProtected(i))status="PROTECTED";
 else if(enc is MysteryGift)status="PRESERVE_GIFT";
 else if(constraint!=""){status="FIXED_TEMPLATE";reason=constraint;}
 else{
 var direct=p.Clone();
 if(direct is IScaledSize3 a)a.Scale=255;else if(direct is IScaledSize z)z.HeightScalar=255;
 if(direct is IScaledSizeValue v){v.ResetHeight();v.ResetWeight();}
 direct.ResetPartyStats();if(direct is PB7 pb)pb.ResetCalculatedValues();direct.RefreshChecksum();
 var dl=new LegalityAnalysis(direct);
 status=Valid(direct)&&Equals(enc,dl.EncounterOriginal)?"DIRECT_CANDIDATE_NOT_APPLIED":"RNG_OR_OTHER_CONSTRAINT";reason=dl.Report();
 if(reason.Contains("Scale should be 127")){status="FIXED_TEMPLATE";reason="FIXED_SCALE:127";}
 if(p is PA9 original && p.Species==658 && !original.IsAlpha && IV(p)==186 && enc is EncounterSlot9a wild){
 var param=wild.GetParams(PersonalTable.ZA[p.Species,p.Form],false,false);
 var oldSeedResult=wild.TryGetSeed(original,out ulong oldSeed);
 bool baseline=oldSeedResult==SeedCorrelationResult.Success&&LumioseRNG.Verify(original,param,oldSeed);
 bool directVerified=baseline&&LumioseRNG.Verify((PA9)direct,param,oldSeed);
 var strict=EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
 int tries=0,maxHits=0,matching=0;ulong chosen=0;
 foreach(ulong seed in seeds){
 tries++;
 var q=(PA9)original.Clone();
 if(!LumioseRNG.GenerateData(q,param,strict,seed)||IV(q)!=186||q.Scale!=255)continue;
 maxHits++;
 q.StatAlignment=original.StatAlignment;q.HealPP();q.ResetPartyStats();q.RefreshChecksum();
 if(!Same(original,q)||!LumioseRNG.Verify(q,param,seed)||!Valid(q)||!Equals(enc,new LegalityAnalysis(q).EncounterOriginal))continue;
 matching++;
 if(Enumerable.Range(0,s.SlotCount).Any(j=>j!=i&&s.GetBoxSlotAtIndex(j).Species!=0&&s.GetBoxSlotAtIndex(j).EncryptionConstant==q.EncryptionConstant&&s.GetBoxSlotAtIndex(j).PID==q.PID))continue;
 var trial=copy.Clone();trial.SetBoxSlotAtIndex(q.Clone(),i,EntityImportSettings.Verbatim);var back=(PA9)trial.GetBoxSlotAtIndex(i);
 if(!Same(original,back)||!Valid(back)||back.Scale!=255||Digest(back)!=Digest(q)||!LumioseRNG.Verify(back,param,seed)||!Equals(enc,new LegalityAnalysis(back).EncounterOriginal))continue;
 copy=trial;changes[i]=Digest(back);status="STRICT_MAX_ACCEPTED";after=255;chosen=seed;break;
 }
 strictRows.Add(new{slot=i,species=p.Species,oldSeed=oldSeed.ToString(),oldSeedResult=oldSeedResult.ToString(),baselineVerified=baseline,directOldSeedVerified=directVerified,tries,maxHits,matching,chosen=chosen.ToString(),status});
 }
 }
 rows.Add(new{slot=i,species=p.Species,form=p.Form,encounter=enc.GetType().Name,before,after,status,reason});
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
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(p)!=d||!Valid(p)||Size(p)!=255)throw new IOException("Changed "+i);}else if(Digest(p)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
File.WriteAllText(Path.Combine(output,"strict-size-audit.json"),JsonSerializer.Serialize(new{game=s.Version.ToString(),changed=changes.Count,sha256=Hash(data),rows,zaRows,cardRows,strictRows},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{game=s.Version.ToString(),changed=changes.Count,entries=rows.Count,za=zaRows.Count,cards=cardRows.Count}));
