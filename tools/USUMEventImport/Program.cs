using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;

if (args.Length != 3) throw new ArgumentException("Usage: USUMEventImport <main|--smoke> <card directory> <new output directory>");
var smoke = args[0] == "--smoke";
var output = Path.GetFullPath(args[2]);
if (Directory.Exists(output) || File.Exists(output)) throw new IOException("Output already exists");
var cardDir = Path.GetFullPath(args[1]);
var sav = smoke ? new SAV7USUM { Version=GameVersion.US, OT="Test", Language=2, TID16=12345, SID16=54321, Country=49, Region=7, ConsoleRegion=1 } : new SAV7USUM(File.ReadAllBytes(args[0]));
if (!smoke && (!sav.ChecksumsValid || sav.BoxCount != 32 || sav.BoxSlotCount != 30)) throw new InvalidDataException("Input save format/checksum invalid");
var specs = new (string File,ushort Species,bool Shiny,GameVersion Version,int Language,string Received,string Met,string Hash)[] {
("Gardevoir.wc6full",282,true,GameVersion.X,1,"2016-06-17","2016-06-17","40f15b15c5899b504813089ec8e665f64a10be18849d1ccdc050d95a660d8e29"),
("Magikarp.wc7full",129,true,GameVersion.SN,2,"2017-01-28","2017-01-28","e42a9cc2260bc5147637712b25f2542d17d2d8c22aaff4501fa2ba705cd6518f"),
("Raikou.wc4",243,true,GameVersion.HG,2,"2011-02-07","2011-03-06","49be75daaab915d0b0f8786e807f0e087a55af0b319e19decd52cf8852c86512"),
("Entei.wc4",244,true,GameVersion.HG,2,"2011-02-14","2011-03-06","ce5cf3665f95b0b3ea2817e54be38d604f4f2b580aae8bcf00d3dd301ab28c3d"),
("Suicune.wc4",245,true,GameVersion.HG,2,"2011-02-21","2011-03-06","1cc6091fed0e55f8df1f6ce511fad8aa9f911a26615d06a2f415f0bcb8d46fb1"),
("Ho-Oh.wc6full",250,true,GameVersion.OR,1,"2016-03-15","2016-03-15","f390151d5f9ce08d630913a4ee317dfdf8388c0bc33db3f00063054d0bad3d42"),
("Volcarona.pgf",637,true,GameVersion.B,8,"2012-06-09","2012-06-09","34b98961ee463414e93fc222bb2591f3d3377cab3025e9a8af73516d6546c0ee"),
("Genesect.pgf",649,true,GameVersion.B2,1,"2013-07-13","2013-07-13","eb24147a299085046a5d99fe04cfbcc38217d967c2862572865e590ba2a6a4e8"),
("Deoxys.pgf",386,false,GameVersion.B2,2,"2013-05-08","2013-05-08","304d5319aeb3227975c69a467c19cd17874901075bd262ad0625129e5dbc450e")
};
Directory.CreateDirectory(output);
var originals = new Dictionary<int,byte[]>();
var empty = new Queue<int>();
for(int i=0;i<960;i++) {
    var p=sav.GetBoxSlotAtIndex(i);
    if (p.Species==0) empty.Enqueue(i); else originals[i]=p.Data[..232].ToArray();
}
if(empty.Count<specs.Length) throw new InvalidOperationException("Not enough free slots; no overwrite permitted");
var report=new List<object>(); var accepted=new Dictionary<int,byte[]>();
var failed=new List<string>();
foreach(var spec in specs) {
    var data=File.ReadAllBytes(Path.Combine(cardDir,spec.File));
    if(!Convert.ToHexString(SHA256.HashData(data)).Equals(spec.Hash,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Card hash mismatch: "+spec.File);
    var gift=MysteryGift.GetMysteryGift(data,Path.GetExtension(spec.File)) ?? throw new InvalidDataException("Unrecognized card");
    var date=DateOnly.ParseExact(spec.Received,"yyyy-MM-dd");
    var met=DateOnly.ParseExact(spec.Met,"yyyy-MM-dd");
    var source=new SimpleTrainerInfo(spec.Version) {
        Language=spec.Language, OT=spec.Language==1?"サトシ":spec.Language==8?"트레이너":"Trainer",
        Country=(byte)(spec.Language==1?1:49), Region=(byte)(spec.Language==1?0:7), ConsoleRegion=(byte)(spec.Language==1?0:1)
    };
    bool done=false; string last="";
    for(int attempt=0;attempt<256;attempt++) {
        RecentTrainerCache.SetRecentTrainer(source);
        var native=gift.ConvertToPKM(source);
        native.MetDate=date; native.RefreshChecksum();
        var nativeAnalysis=new LegalityAnalysis(native);
        if(native.Species!=spec.Species || native.IsShiny!=spec.Shiny || !nativeAnalysis.Valid || !nativeAnalysis.Parsed || !native.ChecksumValid) {
            last="Native: "+nativeAnalysis.Report(true); continue;
        }
        RecentTrainerCache.SetRecentTrainer(sav);
        var result=EntityConverter.ConvertToType(native.Clone(),typeof(PK7),out var conversion);
        if(result is not PK7 pk) { last="Transfer: "+conversion; continue; }
        pk.MetDate=met;
        pk.UpdateHandler(sav); pk.RefreshChecksum();
        var la=new LegalityAnalysis(pk,sav.Personal);
        if(pk.Species!=spec.Species || pk.IsShiny!=spec.Shiny || !la.Valid || !la.Parsed || !pk.ChecksumValid) { last="PK7: "+la.Report(true); continue; }
        int slot=empty.Dequeue();
        sav.SetBoxSlotAtIndex(pk,slot,EntityImportSettings.Verbatim);
        accepted[slot]=pk.Data[..232].ToArray();
        File.WriteAllBytes(Path.Combine(output,Path.GetFileNameWithoutExtension(spec.File)+".pk"+native.Format),native.Data.ToArray());
        File.WriteAllBytes(Path.Combine(output,Path.GetFileNameWithoutExtension(spec.File)+".pk7"),pk.Data.ToArray());
        report.Add(new {file=spec.File,species=pk.Species,shiny=pk.IsShiny,received=spec.Received,met=pk.MetDate,box=slot/30+1,slot=slot%30+1,ot=pk.OriginalTrainerName,tid=pk.TID16,sid=pk.SID16,nativeValid=nativeAnalysis.Valid,valid=la.Valid,checksum=pk.ChecksumValid,encounter=la.EncounterOriginal.LongName,details=la.Report(true)});
        done=true; Console.WriteLine("PASS "+spec.File); break;
    }
    if(!done) { failed.Add(spec.File+": "+last); Console.WriteLine("FAIL "+spec.File+" "+last); }
}
File.WriteAllText(Path.Combine(output,"audit.json"),JsonSerializer.Serialize(new {existing=originals.Count,imported=accepted.Count,report,failed},new JsonSerializerOptions{WriteIndented=true}));
if(failed.Count!=0) return 2;
var bytes=sav.Write().ToArray();
var reread=new SAV7USUM(bytes);
if(!reread.ChecksumsValid) throw new InvalidDataException("Output save checksum invalid");
foreach(var (slot,before) in originals) if(!reread.GetBoxSlotAtIndex(slot).Data[..232].SequenceEqual(before)) throw new InvalidDataException("Existing slot changed "+slot);
foreach(var (slot,expected) in accepted) {
    var pk=reread.GetBoxSlotAtIndex(slot);
    var la=new LegalityAnalysis(pk,reread.Personal);
    if(!pk.Data[..232].SequenceEqual(expected)||!la.Valid||!pk.ChecksumValid) throw new InvalidDataException("Output verification failed "+slot);
}
File.WriteAllBytes(Path.Combine(output,"main"),bytes);
Console.WriteLine($"Verified {accepted.Count} imports; preserved {originals.Count} original slots");
return 0;
