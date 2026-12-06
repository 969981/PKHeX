using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

internal static class ZASeedRefine
{
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    public static int Run(string path,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);
        if(save.Version!=GameVersion.ZA)throw new IOException("ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var copy=save.Clone();
        var prior=Enumerable.Range(0,save.SlotCount).ToDictionary(i=>i,i=>save.GetBoxSlotAtIndex(i));
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Hash(Stored(save.GetPartySlotAtIndex(i)))).ToArray();
        var inventory=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        var changed=new Dictionary<int,PKM>();var proofs=new Dictionary<int,(ulong Seed,GenerateParam9a Param)>();
        var used=new HashSet<ulong>();long trials=0;int targets=0,fullHits=0,legalHits=0,failed=0;
        int cap=int.TryParse(Environment.GetEnvironmentVariable("CBOX_ZA_SEEDS"),out int n)?Math.Clamp(n,1000,100000000):5000000;
        var criteria=EncounterCriteria.Unrestricted with {Shiny=Shiny.Always,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
        using var log=new StreamWriter(Path.Combine(output,"seed-proof.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tBeforeIV\tAfterIV\tOriginSpecies\tOriginForm\tEncounter\tRollCount\tFlawlessIVs\tSeed\tStatus\tReason");
        foreach(var (slot,old) in prior)
        {
            if(old.Species==0)continue;
            if(old is not PA9 original||!original.IsAlpha||!RealCarrier.Own(old,save)||!Valid(old))throw new IOException("Invalid baseline");
            if(IV(old)==186)continue;
            targets++;
            var enc=new LegalityAnalysis(old).EncounterOriginal;
            if(enc is not (EncounterSlot9a or EncounterStatic9a or EncounterGift9a {IsFixedTrainer:false})){failed++;log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{IV(old)}\t{IV(old)}\t\t\t{enc.GetType().Name}\t\t\t\tUNSUPPORTED\tNo supported native slot/static/self-ID gift");continue;}
            var pi=PersonalTable.ZA[enc.Species,enc.Form];
            var param=enc switch {EncounterSlot9a e=>e.GetParams(pi,true,true),EncounterStatic9a e=>e.GetParams(pi,true,true),EncounterGift9a e=>e.GetParams(pi),_=>throw new IOException("Unsupported")};
            var stream=new Xoroshiro128Plus(Util.Rand.Rand64());PA9? best=null;ulong chosen=0;
            string reason="No matching candidate in budget";
            // Preserve original verified evolution, plus-move records, met data and trainer.
            // The game RNG alone produces the new IV, PID, EC, gender, nature and scale.
            var p=(PA9)original.Clone();
            for(int j=0;j<cap;j++)
            {
                ulong seed=stream.Next();trials++;
                if(!LumioseRNG.GenerateData(p,param,criteria,seed))continue;
                fullHits++;
                if(!p.IsShiny||IV(p)!=186||!p.IsAlpha||used.Contains(seed))continue;
                p.StatAlignment=original.StatAlignment;p.ResetPartyStats();p.RefreshChecksum();
                if(!LumioseRNG.Verify(p,param,seed)){reason="Native seed verification mismatch";continue;}
                if(!Valid(p)||!Equals(enc,new LegalityAnalysis(p).EncounterOriginal)){reason=new LegalityAnalysis(p).Report().Replace('\t',' ').Replace('\n',' ').Replace('\r',' ');continue;}
                if(!RealCarrier.Own(p,save))continue;
                legalHits++;best=(PA9)p.Clone();chosen=seed;break;
            }
            if(best is null){failed++;log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{IV(old)}\t{IV(old)}\t{enc.Species}\t{enc.Form}\t{enc.GetType().Name}\t{param.RollCount}\t{param.FlawlessIVs}\t\tUNRESOLVED\t{reason}");continue;}
            var scratch=copy.Clone();scratch.SetBoxSlotAtIndex(best,slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
            var back=scratch.GetBoxSlotAtIndex(slot);
            if(back is not PA9 a||!a.IsAlpha||!back.IsShiny||IV(back)!=186||!Valid(back)||!RealCarrier.Own(back,save)||!LumioseRNG.Verify(back,param,chosen)){failed++;continue;}
            copy=scratch;changed[slot]=back;proofs[slot]=(chosen,param);used.Add(chosen);
            log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{IV(old)}\t{IV(back)}\t{enc.Species}\t{enc.Form}\t{enc.GetType().Name}\t{param.RollCount}\t{param.FlawlessIVs}\t{chosen:X16}\tVERIFIED\t");
        }
        var bytes=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(bytes.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(inventory)||!Enumerable.Range(0,read.PartyCount).Select(i=>Hash(Stored(read.GetPartySlotAtIndex(i)))).SequenceEqual(party))throw new IOException("Carrier changed");
        var final=new List<PKM>();foreach(var (slot,old) in prior){
            var p=read.GetBoxSlotAtIndex(slot);var want=changed.GetValueOrDefault(slot)??old;
            if(!Stored(p).SequenceEqual(Stored(want)))throw new IOException("Slot mismatch");
            if(proofs.TryGetValue(slot,out var proof)&&!LumioseRNG.Verify(p,proof.Param,proof.Seed))throw new IOException("Seed readback mismatch");
            if(p.Species!=0){if(!Valid(p)||!RealCarrier.Own(p,save)||p is not PA9 a||!a.IsAlpha)throw new IOException("Readback invalid");final.Add(p);}
        }
        if(!File.ReadAllBytes(path).SequenceEqual(source))throw new IOException("Original changed");
        File.WriteAllBytes(Path.Combine(output,"main"),bytes);
        var json=JsonSerializer.Serialize(new {targets,cap,trials,fullHits,legalHits,failed,changed=changed.Count,seedProven=proofs.Count,occupied=final.Count,shiny=final.Count(p=>p.IsShiny),true6v=final.Count(p=>IV(p)==186),readback=final.Count,limitation="Native entity seed verification on preserved legal existing encounter and plus flags. Not full gameplay or HOME proof."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}