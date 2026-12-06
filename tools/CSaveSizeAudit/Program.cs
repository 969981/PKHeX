using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=4)throw new ArgumentException("save output seeds excluded-ec-pid");
var input=args[0];var output=args[1];Directory.CreateDirectory(output);
var seeds=File.ReadLines(args[2]).Where(l=>!string.IsNullOrWhiteSpace(l)).Select(l=>ulong.Parse(l.Split('\t').Last())).Distinct().ToArray();
var raw=File.ReadAllBytes(input);var s=SaveUtil.GetSaveFile(raw.ToArray(),input) as SAV8SWSH??throw new IOException("Expected SWSH");
if(!s.ChecksumsValid||!s.IsVersionValid()||s.OT!="Cindy"||s.Gender!=1||s.DisplayTID is not(55555 or 555555))throw new IOException("Carrier identity");
EncounterEvent.RefreshMGDB();
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
string Digest(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return Hash(b);}
bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
bool Own(PKM p)=>p.OriginalTrainerName==s.OT&&p.ID32==s.ID32&&p.OriginalTrainerGender==s.Gender&&p.Version==s.Version&&p is not IHomeTrack{HasTracker:true};
var copy=s.Clone();var changes=new Dictionary<int,string>();var rows=new List<object>();
var old=Enumerable.Range(0,s.SlotCount).Where(i=>s.GetBoxSlotAtIndex(i).Species!=0).ToArray();
if(old.Any(i=>!Valid(s.GetBoxSlotAtIndex(i))))throw new IOException("Invalid baseline");
var ids=old.Select(i=>s.GetBoxSlotAtIndex(i)).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
foreach(var l in File.ReadLines(args[3]).Where(l=>!string.IsNullOrWhiteSpace(l))){var t=l.Split('\t');ids.Add((uint.Parse(t[0]),uint.Parse(t[1])));}
var slots=Enumerable.Range(0,s.BoxCount).Where(b=>Enumerable.Range(b*s.BoxSlotCount,s.BoxSlotCount).All(i=>s.GetBoxSlotAtIndex(i).Species==0&&!s.IsBoxSlotOverwriteProtected(i))).SelectMany(b=>Enumerable.Range(b*s.BoxSlotCount,s.BoxSlotCount)).ToArray();
int cursor=0;
var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=s.Language};
var criteria=EncounterCriteria.Unrestricted with{IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31,Shiny=Shiny.Never};
ushort[] targets=[793,794,795,796,797,798,799,803,804,805,806];
foreach(ushort sp in targets){
 if(old.Any(i=>s.GetBoxSlotAtIndex(i).Species==sp)){rows.Add(new{species=sp,status="EXISTING"});continue;}
 var probe=s.BlankPKM;probe.Species=sp;probe.Form=0;
 var templates=EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),s.Version).OfType<IEncounterTemplate>().Where(e=>e.Context==s.Context&&(e is EncounterStatic8U&&e.Species==sp||e is EncounterStatic8&&e.Species==803)).Distinct().OrderBy(e=>e.LevelMin).ToArray();
 PK8? best=null;ulong selected=0;int bestWeight=-1,tries=0,strictHits=0;IEncounterTemplate? chosen=null;
 Nature nature=sp switch{793 or 795 or 796 or 804 or 806=>Nature.Timid,794 or 798=>Nature.Jolly,797 or 799=>Nature.Adamant,805=>Nature.Brave,_=>Nature.Modest};
 bool phys=sp is 794 or 797 or 798 or 799 or 805;
 void Finalize(PK8 q){
 q.StatAlignment=nature;q.DynamaxLevel=10;q.EV_HP=sp is 797 or 799 or 805?252:4;q.EV_ATK=phys?252:0;q.EV_SPA=phys?0:252;q.EV_DEF=0;q.EV_SPD=sp is 797 or 799 or 805?4:0;q.EV_SPE=sp is 797 or 799 or 805?0:252;
 q.HealPP();q.ResetPartyStats();q.RefreshChecksum();
 }
 foreach(var e in templates){
 if(e is EncounterStatic8U raid){
 var pi=PersonalTable.SWSH[sp,0];var ratio=raid.Gender switch{0=>PersonalInfo.RatioMagicMale,1=>PersonalInfo.RatioMagicFemale,2=>PersonalInfo.RatioMagicGenderless,_=>pi.Gender};
 var param=new GenerateParam8(sp,ratio,raid.FlawlessIVCount,raid.Ability,Shiny.Never,Nature.Random,raid.IVs);
 var initial=raid.ConvertToPKM(tr,criteria);
 var ivs=new int[6];
 foreach(ulong seed in seeds){
 tries++;var q=(PK8)initial.Clone();
 if(!RaidRNG.TryApply(q,seed,ivs,param,criteria)||q.IVTotal!=186||q.HeightScalar!=255||q.IsShiny||ids.Contains((q.EncryptionConstant,q.PID)))continue;
 if(!RaidRNG.Verify(q,seed,ivs,param,true)||!raid.Verify(q,seed,true))continue;
 strictHits++;if(q.WeightScalar<=bestWeight)continue;
 Finalize(q);
 if(!Own(q)||!Valid(q)||!Equals(e,new LegalityAnalysis(q).EncounterOriginal))continue;
 best=q;selected=seed;chosen=e;bestWeight=q.WeightScalar;
 }
 }else if(e is EncounterStatic8 gift){
 for(int j=0;j<128;j++){
 tries++;var q=gift.ConvertToPKM(tr,criteria);if(q.IVTotal!=186||q.IsShiny||ids.Contains((q.EncryptionConstant,q.PID)))continue;
 if(sp==804){
 q.Species=sp;q.Form=0;q.CurrentLevel=21;q.Nickname=SpeciesName.GetSpeciesNameGeneration(sp,q.Language,8);q.IsNicknamed=false;q.RefreshAbility(0);
 var m=q.Moves.Where(m=>m!=0&&m!=406).Take(3).Append((ushort)406).ToArray();q.SetMoves(m);
 }
 q.HeightScalar=255;q.WeightScalar=255;Finalize(q);
 if(!Own(q)||!Valid(q)||!Equals(e,new LegalityAnalysis(q).EncounterOriginal)||gift.IsOverworldCorrelationCorrect(q))continue;
 best=q;chosen=e;bestWeight=q.WeightScalar;strictHits++;break;
 }
 }
 }
 if(best is null||chosen is null){rows.Add(new{species=sp,status="UNRESOLVED",templates=templates.Length,tries,strictHits});continue;}
 if(cursor>=slots.Length)throw new IOException("No capacity");
 int slot=slots[cursor];var trial=copy.Clone();trial.SetBoxSlotAtIndex(best.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
 var back=(PK8)trial.GetBoxSlotAtIndex(slot);
 if(!Own(back)||!Valid(back)||back.IVTotal!=186||back.HeightScalar!=255||back.PID!=best.PID||back.EncryptionConstant!=best.EncryptionConstant||!Equals(chosen,new LegalityAnalysis(back).EncounterOriginal))throw new IOException("Write "+sp);
 if(chosen is EncounterStatic8U r&&!r.Verify(back,selected,true))throw new IOException("Seed "+sp);
 copy=trial;changes[slot]=Digest(back);ids.Add((back.EncryptionConstant,back.PID));cursor++;
 rows.Add(new{species=sp,status="ADDED",slot,source=chosen.GetType().Name,sourceSpecies=chosen.Species,level=back.CurrentLevel,metLevel=back.MetLevel,nature=back.Nature.ToString(),alignment=back.StatAlignment.ToString(),iv=back.IVTotal,height=back.HeightScalar,weight=back.WeightScalar,seed=selected.ToString(),tries,strictHits,ec=back.EncryptionConstant,pid=back.PID,moves=back.Moves,ev=back.EVTotal,dynamax=back.DynamaxLevel,ball=back.Ball});
}
var data=changes.Count==0?raw:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||read.Version!=s.Version)throw new IOException("Identity");
for(int i=0;i<s.SlotCount;i++){var q=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(q)!=d||!Valid(q)||!Own(q)||q.IVTotal!=186||q is not PK8 {HeightScalar:255})throw new IOException("Changed "+i);}else if(Digest(q)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!s.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
File.WriteAllText(Path.Combine(output,"ultra-beast-audit.json"),JsonSerializer.Serialize(new{game=s.Version.ToString(),oldEntries=old.Length,added=changes.Count,sha256=Hash(data),rows},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{game=s.Version.ToString(),added=changes.Count,rows=rows.Count}));
