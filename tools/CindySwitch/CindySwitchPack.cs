using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using PKHeX.Core;
using PKHeX.Core.AutoMod;

public static class CindySwitchPack
{
    public static void Run(string template,string collection,string output)
    {
        if(Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any()) throw new InvalidOperationException("Output must be empty.");
        var original=File.ReadAllBytes(template);
        var hash=SHA256.HashData(original);
        var sav=SaveUtil.GetSaveFile(original.ToArray(),template) ?? throw new InvalidOperationException("Unknown original save");
        if(!sav.ChecksumsValid || !sav.IsVersionValid()) throw new InvalidOperationException("Original save is invalid");
        var ext="."+sav.PKMType.Name.ToLowerInvariant();
        var entries=new List<PKM>();
        foreach(var f in Directory.EnumerateFiles(collection,"*"+ext,SearchOption.AllDirectories).OrderBy(x=>x,StringComparer.Ordinal))
        {
            if(f.Contains("PendingLock",StringComparison.OrdinalIgnoreCase) || f.Contains("03-Exceptions",StringComparison.OrdinalIgnoreCase)) continue;
            var p=EntityFormat.GetFromBytes(File.ReadAllBytes(f),sav.Context);
            if(p==null || p.GetType()!=sav.PKMType || !p.ChecksumValid || !sav.Personal.IsPresentInGame(p.Species,p.Form) || !new LegalityAnalysis(p).Valid)
                throw new InvalidOperationException("Invalid input "+f);
            entries.Add(p);
        }
        if(entries.Count==0) throw new InvalidOperationException("No compatible candidates.");
        var empty=Enumerable.Range(0,sav.SlotCount).Where(i=>sav.GetBoxSlotAtIndex(i).Species==0 && !sav.IsBoxSlotOverwriteProtected(i)).ToArray();
        if(empty.Length==0) throw new InvalidOperationException("No safe empty slots in template.");
        Directory.CreateDirectory(output);
        int part=0;
        using var log=new StreamWriter(Path.Combine(output,"packing.tsv"));
        log.WriteLine("Part\tImported\tStatus");
        foreach(var chunk in entries.Chunk(empty.Length))
        {
            var copy=sav.Clone();
            for(int i=0;i<chunk.Length;i++) copy.SetBoxSlotAtIndex(chunk[i].Clone(),empty[i]);
            var bytes=copy.Write().ToArray();
            var read=SaveUtil.GetSaveFile(bytes.ToArray()) ?? throw new InvalidOperationException("Save readback failed");
            if(!read.ChecksumsValid || read.OT!=sav.OT || read.Gender!=sav.Gender || read.ID32!=sav.ID32 || read.Version!=sav.Version || read.Language!=sav.Language) throw new InvalidOperationException("Original trainer/format changed");
            for(int i=0;i<chunk.Length;i++)
            {
                var p=read.GetBoxSlotAtIndex(empty[i]);
                if(!p.ChecksumValid || !CindySwitchFingerprint.Same(p,chunk[i]) || !new LegalityAnalysis(p).Valid) throw new InvalidOperationException("Imported slot readback failed "+empty[i]);
            }
            for(int i=0;i<sav.SlotCount;i++)
            {
                var p=sav.GetBoxSlotAtIndex(i);
                if(p.Species!=0 && !CindySwitchFingerprint.Same(p,read.GetBoxSlotAtIndex(i))) throw new InvalidOperationException("Original occupied slot changed "+i);
            }
            var dir=Path.Combine(output,$"Part{++part:D2}");
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir,sav.Context==EntityContext.Gen7b?"savedata.bin":"main"),bytes);
            log.WriteLine($"{part}\t{chunk.Length}\tCANDIDATE_SAVE_READBACK_VALID");
            log.Flush();
        }
        if(!SHA256.HashData(File.ReadAllBytes(template)).SequenceEqual(hash)) throw new InvalidOperationException("Original modified");
        File.WriteAllText(Path.Combine(output,"STATUS.txt"),"Candidate saves only. Coverage, locked forms and build quality must be checked against the manifest before final delivery.");
    }
}
