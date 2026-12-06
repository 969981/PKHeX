using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;
if(args.Length!=3)throw new ArgumentException("ZA main seeds.json output");
var input=args[0];var raw=File.ReadAllBytes(input);var sav=SaveUtil.GetSaveFile(raw.ToArray(),input)??throw new IOException("Unknown save");
if(sav.Version!=GameVersion.ZA||!sav.ChecksumsValid||sav.OT!="Cindy"||sav.Gender!=1)throw new IOException("Invalid carrier");
EncounterEvent.RefreshMGDB();
var output=args[2];Directory.CreateDirectory(output);
string Digest(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return Convert.ToHexString(SHA256.HashData(b));}
int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
bool Own(PKM p)=>p.OriginalTrainerName==sav.OT&&p.ID32==sav.ID32&&p.OriginalTrainerGender==sav.Gender&&p.Language==sav.Language;
var slot=Enumerable.Range(0,sav.SlotCount).FirstOrDefault(i=>sav.GetBoxSlotAtIndex(i) is PA9{Species:656,IsAlpha:false,IsShiny:false} p&&IV(p)<186&&!sav.IsBoxSlotOverwriteProtected(i),-1);
if(slot<0)throw new IOException("No Froakie repair target");
var old=sav.GetBoxSlotAtIndex(slot);
var probe=sav.BlankPKM;probe.Species=656;probe.Form=0;
var tr=new SimpleTrainerInfo(sav.Version){OT=sav.OT,ID32=sav.ID32,Gender=sav.Gender,Language=sav.Language};
var templates=EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),sav.Version).OfType<EncounterSlot9a>().Where(e=>e.Species==656&&e.Form==0&&!e.IsAlpha&&e.FlawlessIVCount==0).Distinct().OrderBy(e=>e.LevelMin).ToArray();
using var doc=JsonDocument.Parse(File.ReadAllText(args[1]));var seeds=doc.RootElement.GetProperty("seeds").EnumerateArray().Select(x=>Convert.ToUInt64(x.GetString(),16)).ToArray();
var criteria=EncounterCriteria.Unrestricted with {Shiny=Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
var log=new List<object>();PA9? chosen=null;ulong chosenSeed=0;
foreach(var e in templates){
 foreach(var seed in seeds){
 try{
 var p=e.ConvertToPKM(tr,EncounterCriteria.Unrestricted with{Shiny=Shiny.Never});
 var param=e.GetParams(PersonalTable.ZA[656,0],false,false);
 bool generated=LumioseRNG.GenerateData(p,param,criteria,seed);
 if(!generated){log.Add(new{level=e.LevelMin,seed=seed.ToString("X16"),status="RNG_REJECTED"});continue;}
 p.StatAlignment=Nature.Timid;p.HealPP();p.ResetPartyStats();p.RefreshChecksum();
 var la=new LegalityAnalysis(p);
 bool rng=LumioseRNG.Verify(p,param,seed);
 var status=generated&&rng&&IV(p)==186&&Own(p)&&!p.IsShiny&&!p.IsAlpha&&la.Valid?"PASS":"REJECTED";
 log.Add(new{level=e.LevelMin,seed=seed.ToString("X16"),status,iv=IV(p),rng,report=la.Report()});
 if(status!="PASS")continue;
 chosen=p;chosenSeed=seed;break;
 }catch(Exception ex){log.Add(new{level=e.LevelMin,seed=seed.ToString("X16"),status="ERROR",detail=ex.Message});}
 }
 if(chosen is not null)break;
}
File.WriteAllText(Path.Combine(output,"seed-validation.json"),JsonSerializer.Serialize(log,new JsonSerializerOptions{WriteIndented=true}));
if(chosen is null){Console.WriteLine("NO_VALID_SEED");return 0;}
var copy=sav.Clone();copy.SetBoxSlotAtIndex(chosen.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
var added=copy.GetBoxSlotAtIndex(slot);
if(!Valid(added)||IV(added)!=186||!Own(added)||added.Species!=656||added.IsShiny||added is not PA9{IsAlpha:false})throw new IOException("Import gate");
var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),input)??throw new IOException("Readback");
if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=sav.Version||read.ID32!=sav.ID32||read.OT!=sav.OT||read.Gender!=sav.Gender||read.Language!=sav.Language)throw new IOException("Identity");
for(int i=0;i<read.SlotCount;i++){var p=read.GetBoxSlotAtIndex(i);if(i==slot){if(Digest(p)!=Digest(added)||!Valid(p)||IV(p)!=186||!Own(p))throw new IOException("Changed slot");}else if(Digest(p)!=Digest(sav.GetBoxSlotAtIndex(i)))throw new IOException("Unrelated slot");}
if(!Enumerable.Range(0,sav.PartyCount).Select(i=>Digest(sav.GetPartySlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i)))))throw new IOException("Party");
if(!sav.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)))))throw new IOException("Bag");
if(!File.ReadAllBytes(input).SequenceEqual(raw))throw new IOException("Input modified");
File.WriteAllBytes(Path.Combine(output,Path.GetFileName(input)),data);
var summary=new{status="READBACK_VALID",slot,old_iv=IV(old),new_iv=IV(added),old_level=old.CurrentLevel,new_level=added.CurrentLevel,seed=chosenSeed.ToString("X16"),nature=added.Nature.ToString(),stat_nature=added.StatAlignment.ToString(),own=Own(added),sha256=Convert.ToHexString(SHA256.HashData(data))};
File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(summary));return 0;
