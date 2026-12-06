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
var copy=s.Clone();
var changes=new Dictionary<int,string>();var dexRows=new List<object>();var moveRows=new List<object>();
var bagRows=new List<object>();var scopeRows=new List<object>();
var entries=Enumerable.Range(0,s.SlotCount).Where(i=>s.GetBoxSlotAtIndex(i).Species!=0).ToArray();
foreach(int i in entries){
 var p=s.GetBoxSlotAtIndex(i);if(!Valid(p))throw new IOException("Baseline "+i);
 var encounter=new LegalityAnalysis(p).EncounterOriginal;
 if(s is SAV8SWSH && !s.GetCaught(p.Species)){
 var pi=PersonalTable.SWSH[p.Species,p.Form];
 bool eligible=pi.IsInDex;
 string status=eligible?"ELIGIBLE_MISSING":"OUTSIDE_REGIONAL_DEX";
 if(eligible&&!copy.GetCaught(p.Species)){
 var trial=copy.Clone();trial.SetBoxSlotAtIndex(p.Clone(),i,EntityImportSettings.FromFlags(EntityImportFlags.Dex));
 if(Digest(trial.GetBoxSlotAtIndex(i))==Digest(p)&&trial.GetCaught(p.Species)){copy=trial;status="REGISTERED";}
 else status="REJECTED";
 }
 dexRows.Add(new{slot=i,species=p.Species,form=p.Form,baseDex=pi.PokeDexIndex,armorDex=pi.ArmorDexIndex,crownDex=pi.CrownDexIndex,status});
 }
 if(p.Moves.Any(m=>m==0)){
 var existing=p.Moves.Where(m=>m!=0).ToList();var q=p.Clone();var legal=new List<ushort>();int tested=0;
 for(ushort m=1;m<=s.MaxMoveID;m++){
 if(existing.Contains(m))continue;
 var candidate=p.Clone();var trialMoves=existing.Append(m).ToArray();candidate.SetMoves(trialMoves);candidate.HealPP();candidate.RefreshChecksum();tested++;
 var la=new LegalityAnalysis(candidate);
 if(la.Valid&&Equals(encounter,la.EncounterOriginal))legal.Add(m);
 }
 string status=legal.Count==0?"NO_ADDITIONAL_LEGAL_MOVE":encounter is MysteryGift?"PRESERVE_GIFT":"CANDIDATES_REVIEW";
 if(encounter is not MysteryGift && legal.Count>0){
 foreach(var m in legal){
 if(existing.Count>=4)break;
 var trial=q.Clone();trial.SetMoves(existing.Append(m).ToArray());trial.HealPP();trial.RefreshChecksum();
 if(!Valid(trial)||!Equals(encounter,new LegalityAnalysis(trial).EncounterOriginal))continue;
 existing.Add(m);q=trial;
 }
 if(!q.Moves.SequenceEqual(p.Moves)){
 var trial=copy.Clone();trial.SetBoxSlotAtIndex(q.Clone(),i,EntityImportSettings.Verbatim);var back=trial.GetBoxSlotAtIndex(i);
 if(!Valid(back)||Digest(back)!=Digest(q)||!Equals(encounter,new LegalityAnalysis(back).EncounterOriginal))throw new IOException("Move write "+i);
 copy=trial;changes[i]=Digest(back);status="ADDED_MOVES";
 }
 }
 moveRows.Add(new{slot=i,species=p.Species,level=p.CurrentLevel,encounter=encounter.GetType().Name,before=p.Moves,after=q.Moves,tested,legal,status});
 }
}
if(copy is SAV8LA laSave){
 const ushort id=1750;const int desired=50;
 var bag=laSave.Inventory;var pouch=bag.Pouches.Single(x=>x.Type==InventoryType.Items);
 int count=pouch.Items.Where(x=>x.Index==id).Sum(x=>x.Count);
 if(!pouch.CanContain(id)||!bag.Info.IsLegal(pouch.Type,id,desired)||pouch.MaxCount<desired)throw new IOException("Bag scope");
 if(count<desired){
 if(pouch.GiveItem(bag,id,desired-count)!=desired)throw new IOException("Bag quantity");
 pouch.SetPouch(laSave.Accessor.GetBlock(SaveBlockAccessor8LA.KItemRegular).Data);
 }
 bagRows.Add(new{id,before=count,after=Math.Max(count,desired),pouch=pouch.Type.ToString()});
}
if(s.Context==EntityContext.Gen9a){
 ushort[] targets=[1,4,7,152,155,158,252,255,258,387,390,393,495,498,501,650,653,656,722,725,728,810,813,816,906,909,912,147,246,371,374,443,633,704,782,885,996];
 var tr=new SimpleTrainerInfo(s.Version){OT=s.OT,ID32=s.ID32,Gender=s.Gender,Language=s.Language};
 foreach(ushort species in targets){
 bool present=s.Personal.IsSpeciesInGame(species);
 var existing=entries.Select(i=>s.GetBoxSlotAtIndex(i)).Where(p=>p.Species==species).ToArray();
 var templates=Array.Empty<IEncounterTemplate>();
 if(present){
 var probe=s.BlankPKM;probe.Species=species;probe.Form=0;
 templates=EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),s.Version).OfType<IEncounterTemplate>().Where(e=>e.Species==species&&e.Context==s.Context&&e is not MysteryGift).Distinct().ToArray();
 }
 scopeRows.Add(new{species,present,existing=existing.Length,alpha=existing.Count(p=>p is IAlphaReadOnly {IsAlpha:true}),nonAlpha=existing.Count(p=>p is IAlphaReadOnly {IsAlpha:false}),nativeTemplates=templates.Select(e=>new{type=e.GetType().Name,level=e.LevelMin,form=e.Form,alpha=e switch{EncounterSlot9a w=>(bool?)w.IsAlpha,EncounterStatic9a t=>t.IsAlpha,EncounterGift9a g=>g.IsAlpha,_=>null}})});
 }
}
var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=s.OT||read.ID32!=s.ID32||read.Gender!=s.Gender||read.Language!=s.Language||read.Version!=s.Version)throw new IOException("Identity");
for(int i=0;i<s.SlotCount;i++){var q=read.GetBoxSlotAtIndex(i);if(changes.TryGetValue(i,out var d)){if(Digest(q)!=d||!Valid(q))throw new IOException("Changed "+i);}else if(Digest(q)!=Digest(s.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated "+i);}
if(!Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
var oldBag=s.Inventory.Pouches.SelectMany(p=>p.Items.Where(i=>i.Count>0).Select(i=>(p.Type,i.Index,i.Count))).ToArray();
var newBag=read.Inventory.Pouches.SelectMany(p=>p.Items.Where(i=>i.Count>0).Select(i=>(p.Type,i.Index,i.Count))).ToArray();
if(!oldBag.Where(x=>s.Context!=EntityContext.Gen8a||x.Index!=1750).SequenceEqual(newBag.Where(x=>s.Context!=EntityContext.Gen8a||x.Index!=1750)))throw new IOException("Unrelated bag");
if(s.Context==EntityContext.Gen8a&&newBag.Where(x=>x.Type==InventoryType.Items&&x.Index==1750).Sum(x=>x.Count)<50)throw new IOException("Bag readback");
if(!raw.SequenceEqual(File.ReadAllBytes(input)))throw new IOException("Input changed");
if(changes.Count==0&&s.CaughtCount==read.CaughtCount&&oldBag.SequenceEqual(newBag))data=raw;
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
File.WriteAllText(Path.Combine(output,"delivery-audit.json"),JsonSerializer.Serialize(new{game=s.Version.ToString(),entries=entries.Length,moveChanges=changes.Count,oldCaught=s.CaughtCount,newCaught=read.CaughtCount,sha256=Hash(data),dexRows,moveRows,bagRows,scopeRows},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{game=s.Version.ToString(),entries=entries.Length,moveChanges=changes.Count,dexRows=dexRows.Count,moveRows=moveRows.Count,bagRows=bagRows.Count,scopeRows=scopeRows.Count,sha256=Hash(data)}));
