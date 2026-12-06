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
string CardHash(MysteryGift g)=>g is DataMysteryGift d?Hash(d.Write().ToArray()):"";
bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
var copy=s.Clone();var changes=new Dictionary<int,string>();var rows=new List<object>();var dexRows=new List<object>();
var old=Enumerable.Range(0,s.SlotCount).Where(i=>s.GetBoxSlotAtIndex(i).Species!=0).ToArray();
if(old.Any(i=>!Valid(s.GetBoxSlotAtIndex(i))))throw new IOException("Invalid baseline");
bool dexChanged=false;
if(s is SAV8SWSH){
 var targets=new HashSet<string>{"0DA85FB36A67081586686C080835A90E706B0DC4C97C6F9AF2161E591E748152","74F0686DC0B4CB989247BB6B9A0C7267FD1E4564DACD7CB4B6ADE4C3DBB972A0"};
 var cards=EncounterEvent.GetAllEvents().OfType<WC8>().Where(g=>g.CardID==122&&g.Species==868&&targets.Contains(CardHash(g))&&!g.IsHOMEGift&&g.CanBeReceivedByVersion(s.Version)).GroupBy(CardHash).Select(x=>x.First()).OrderBy(g=>g.HeldItem).ToArray();
 if(cards.Length!=2)throw new IOException("Expected 2 named cards");
 var ids=old.Select(i=>s.GetBoxSlotAtIndex(i)).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
 var slots=Enumerable.Range(0,s.BoxCount).Where(b=>Enumerable.Range(b*s.BoxSlotCount,s.BoxSlotCount).All(i=>s.GetBoxSlotAtIndex(i).Species==0&&!s.IsBoxSlotOverwriteProtected(i))).SelectMany(b=>Enumerable.Range(b*s.BoxSlotCount,s.BoxSlotCount)).ToArray();
 int cursor=0;
 var strict=EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
 bool Exact(PKM q,WC8 g)=>q.Species==g.Species&&q.Form==g.Form&&q.HeldItem==g.HeldItem&&q.IsNicknamed&&g.GetIsNicknamed(q.Language)&&q.Nickname==g.GetNickname(q.Language)&&g.IsMatchExact(q,new EvoCriteria{Species=q.Species,Form=q.Form,LevelMin=1,LevelMax=100})&&g.GetMatchRating(q)==EncounterMatchRating.Match&&q is not IHomeTrack{HasTracker:true};
 foreach(var g in cards){
 var existing=Enumerable.Range(0,copy.SlotCount).FirstOrDefault(i=>Exact(copy.GetBoxSlotAtIndex(i),g),-1);
 if(existing>=0){rows.Add(new{hash=CardHash(g),item=g.HeldItem,status="EXISTING",slot=existing});continue;}
 PKM? best=null;int attempts=0;var failures=new List<object>();
 foreach(int lang in new[]{1,2,3,4,5,7,8,9,10}){
 if(best is not null)break;
 if(!g.CanBeAnyLanguage()&&!g.CanHaveLanguage(lang))continue;
 var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=lang};
 for(int a=0;a<128;a++){
 attempts++;var q=g.ConvertToPKM(tr,strict);if(g.GetIsNicknamed(q.Language)){q.Nickname=g.GetNickname(q.Language);q.IsNicknamed=true;}q.RefreshChecksum();
 if(q.IVTotal!=186||!Exact(q,g)||!Valid(q)||ids.Contains((q.EncryptionConstant,q.PID))){if(failures.Count<3)failures.Add(new{lang=q.Language,nickname=q.Nickname,isNicknamed=q.IsNicknamed,expected=g.GetNickname(q.Language),iv=q.IVTotal,exact=Exact(q,g),report=new LegalityAnalysis(q).Report()});continue;}
 if(new LegalityAnalysis(q).EncounterOriginal is not WC8 mg||mg.CardID!=g.CardID||mg.Species!=g.Species)continue;
 best=q;break;
 }
 }
 if(best is null){rows.Add(new{hash=CardHash(g),item=g.HeldItem,status="UNRESOLVED",attempts,failures});continue;}
 if(cursor>=slots.Length)throw new IOException("Capacity");
 int slot=slots[cursor++];var trial=copy.Clone();trial.SetBoxSlotAtIndex(best.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
 var back=trial.GetBoxSlotAtIndex(slot);
 if(!Valid(back)||!Exact(back,g)||back.IVTotal!=186||back.EncryptionConstant!=best.EncryptionConstant||back.PID!=best.PID)throw new IOException("Named gift write");
 copy=trial;changes[slot]=Digest(back);ids.Add((back.EncryptionConstant,back.PID));
 rows.Add(new{hash=CardHash(g),matchedHash=CardHash((MysteryGift)new LegalityAnalysis(back).EncounterOriginal),item=g.HeldItem,status="ADDED",slot,nickname=back.Nickname,language=back.Language,iv=back.IVTotal,level=back.CurrentLevel,attempts,pid=back.PID,ec=back.EncryptionConstant});
 }
}
if(s is SAV7b lg){
 foreach(int i in old){
 var p=s.GetBoxSlotAtIndex(i);
 if(p.Species!=130||!p.IsShiny)continue;
 var trial=(SAV7b)copy.Clone();
 var prior=((SAV7b)copy).Zukan;
 var before=prior.GetSizeData(DexSizeType.MaxHeight,p.Species,p.Form,out byte h0,out byte w0,out bool f0);
 var beforeW=prior.GetSizeData(DexSizeType.MaxWeight,p.Species,p.Form,out byte wh0,out byte ww0,out bool wf0);
 trial.SetBoxSlotAtIndex(p.Clone(),i,EntityImportSettings.FromFlags(EntityImportFlags.Dex));
 if(Digest(trial.GetBoxSlotAtIndex(i))!=Digest(p))throw new IOException("Dex altered entity");
 var after=trial.Zukan.GetSizeData(DexSizeType.MaxHeight,p.Species,p.Form,out byte h1,out byte w1,out bool f1);
 var afterW=trial.Zukan.GetSizeData(DexSizeType.MaxWeight,p.Species,p.Form,out byte wh1,out byte ww1,out bool wf1);
 bool changed=!copy.Clone().Write().ToArray().SequenceEqual(trial.Clone().Write().ToArray());
 if(changed){copy=trial;dexChanged=true;}
 dexRows.Add(new{slot=i,species=p.Species,form=p.Form,changed,before,after,beforeW,afterW,h0,w0,h1,w1,wh0,ww0,wh1,ww1,f0,f1,wf0,wf1});
 }
}
var data=changes.Count==0&&!dexChanged?raw:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||read.Version!=s.Version)throw new IOException("Identity");
for(int i=0;i<s.SlotCount;i++){var q=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(q)!=d||!Valid(q))throw new IOException("Changed "+i);}else if(Digest(q)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
File.WriteAllText(Path.Combine(output,"final-correction-audit.json"),JsonSerializer.Serialize(new{game=s.Version.ToString(),entries=old.Length,added=changes.Count,dexChanged,sha256=Hash(data),rows,dexRows},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{game=s.Version.ToString(),added=changes.Count,dexChanged}));
