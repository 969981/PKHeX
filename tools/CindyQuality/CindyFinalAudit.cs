using PKHeX.Core;
using System.Security.Cryptography;

internal static class CindyFinalAudit
{
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static string IVs(PKM p)=>$"{p.IV_HP},{p.IV_ATK},{p.IV_DEF},{p.IV_SPA},{p.IV_SPD},{p.IV_SPE}";
    static ushort[] Moves(PKM p)=>[p.Move1,p.Move2,p.Move3,p.Move4];
    static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static byte[] Bytes(PKM p){var b=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(b);return b;}
    static EntityContext Context(string path)=>Path.GetExtension(path).ToLowerInvariant() switch
    {".pk8"=>EntityContext.Gen8,".pk9"=>EntityContext.Gen9,".pa8"=>EntityContext.Gen8a,_=>throw new IOException("Unsupported entity: "+path)};
    static PKM Read(string path)=>EntityFormat.GetFromBytes(File.ReadAllBytes(path),Context(path))??throw new IOException("Unreadable "+path);
    static bool Valid(PKM p)=>!p.IsEgg&&p.IsShiny&&p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static bool Alpha(PKM p)=>p is IAlphaReadOnly a&&a.IsAlpha;
    static string One(string root,string name)=>Directory.GetFiles(root,name,SearchOption.AllDirectories).Single();
    static IEnumerable<Dictionary<string,string>> Rows(string path)
    {
        using var r=new StreamReader(path);var header=(r.ReadLine()??throw new IOException("Empty TSV")).Split('\t');
        while(r.ReadLine() is {} line){var cells=line.Split('\t');if(cells.Length!=header.Length)throw new IOException("TSV width mismatch");yield return header.Zip(cells).ToDictionary(x=>x.First,x=>x.Second,StringComparer.Ordinal);}
    }
    static void Empty(string output){if(Directory.Exists(output)&&Directory.EnumerateFileSystemEntries(output).Any())throw new IOException("Output must be empty");Directory.CreateDirectory(output);}
    internal static void Audit(string source,string version,string output)
    {
        Empty(output);
        var manifest=One(source,"collection-manifest.tsv");
        var root=Path.GetDirectoryName(manifest)!;
        var game=Enum.Parse<GameVersion>(version);
        var carrier=BlankSaveFile.Get(game,"Audit",LanguageID.ChineseS);
        var seen=new HashSet<string>(StringComparer.Ordinal);
        var files=new HashSet<string>(StringComparer.Ordinal);
        int six=0,nature=0,strict=0,fallback=0;
        using var log=new StreamWriter(Path.Combine(output,"individual-readback.tsv"));
        log.WriteLine("Key\tGroup\tVersion\tPolicy\tNature\tIVTotal\tStatus");
        foreach(var r in Rows(manifest))
        {
            var key=r["Key"];var group=r["Group"];var policy=r["Policy"];
            if(group is not ("B-Shiny" or "E-Alpha/Shiny" or "F-NonAlpha/Shiny")||!seen.Add(group+"/"+key))throw new IOException("Duplicate or invalid group");
            var path=Path.GetFullPath(Path.Combine(root,r["File"]));
            if(!path.StartsWith(Path.GetFullPath(root)+Path.DirectorySeparatorChar,StringComparison.Ordinal)||!files.Add(path))throw new IOException("Invalid candidate path");
            var bytes=File.ReadAllBytes(path);var p=Read(path);
            if(!Valid(p)||p.Version!=game||p.GetType()!=carrier.PKMType||!carrier.Personal.IsPresentInGame(p.Species,p.Form)||CindyMerge.Key(p)!=key
                ||Hash(bytes)!=r["SHA256"].ToUpperInvariant()||!Bytes(p).SequenceEqual(bytes)||p.Nature.ToString()!=r["Nature"]||IVs(p)!=r["IVs"]||IV(p).ToString()!=r["IVTotal"]
                ||p.CurrentLevel.ToString()!=r["Level"]||string.Join(",",Moves(p))!=r["Moves"]||p.Ball.ToString()!=r["Ball"]
                ||(group.StartsWith("E-Alpha/")&&!Alpha(p))||(group.StartsWith("F-NonAlpha/")&&Alpha(p)))throw new IOException("Independent readback failed: "+key);
            if(policy=="IV_FALLBACK"){if(p.Nature.ToString()!=r["PreferredNature"])throw new IOException("Fallback nature mismatch");fallback++;}
            else if(policy=="STRICT")strict++;else throw new IOException("Unknown policy");
            if(IV(p)==186)six++;if(p.Nature.ToString()==r["PreferredNature"])nature++;
            log.WriteLine($"{key}\t{group}\t{p.Version}\t{policy}\t{p.Nature}\t{IV(p)}\tVALID");
        }
        var actual=Directory.GetFiles(Path.Combine(root,"collection"),"*",SearchOption.AllDirectories).Select(Path.GetFullPath).ToHashSet(StringComparer.Ordinal);
        if(!actual.SetEquals(files)||seen.Count==0)throw new IOException("Manifest/file coverage mismatch");
        var summary=$"Version={version} Valid={seen.Count} Strict={strict} IVFallback={fallback} True6V={six} PreferredNature={nature}";
        File.WriteAllText(Path.Combine(output,"STATUS.txt"),summary+"\nIndependent PKHeX entity readback only; no retail save or HOME service verification.");
        Console.WriteLine(summary);
    }
    internal static void RepairMoves(string source,string output)
    {
        Empty(output);
        var report=One(source,"selection.tsv");var root=Path.GetDirectoryName(report)!;
        int targeted=0,full=0,partial=0;
        using var log=new StreamWriter(Path.Combine(output,"move-recovery.tsv"));
        log.WriteLine("Key\tGroup\tOriginalMoves\tCandidateMoves\tRecoveredMoves\tOriginalSlotsMatched\tOriginalMovesPresent\tStatus\tSHA256");
        foreach(var r in Rows(report))
        {
            if(r["Status"]!="REVIEW_REQUIRED"||r["NewIV"]!="186"||r["NewNature"]!=r["PreferredNature"]||r["BuildPreserved"]!="True"||r["MovesPreserved"]=="4")continue;
            if(r["Group"]!="B-Shiny")throw new IOException("Unexpected collection");
            string key=r["Key"];
            var path=One(Path.Combine(root,"review",r["Group"]),key+".*");
            var original=Read(path);
            if(!Valid(original)||IV(original)!=186||CindyMerge.Key(original)!=key||Hash(Bytes(original))!=r["SHA256"].ToUpperInvariant())throw new IOException("Invalid original review candidate");
            var prior=Moves(original);
            var wanted=r["OldMoves"].Split(',').Select(ushort.Parse).ToArray();
            if(wanted.Length!=4)throw new IOException("Expected four original move slots");
            var encounter=new LegalityAnalysis(original).EncounterOriginal;
            PKM best=original;
            int Slots(PKM p)=>Moves(p).Zip(wanted).Count(t=>t.First==t.Second);
            int Present(PKM p)=>wanted.Where(m=>m!=0).Distinct().Count(m=>Moves(p).Contains(m));
            var available=wanted.Concat(prior).Where(m=>m!=0).Distinct().ToArray();
            // Search legal ordered subsets of the original and native move pools; never invent a move.
            foreach(var a in available.DefaultIfEmpty((ushort)0))
            foreach(var b in available.Append((ushort)0))
            foreach(var c in available.Append((ushort)0))
            foreach(var d in available.Append((ushort)0))
            {
                ushort[] moves=[a,b,c,d];
                if(moves.Where(m=>m!=0).Distinct().Count()!=moves.Count(m=>m!=0))continue;
                if(moves.Zip(moves.Skip(1)).Any(x=>x.First==0&&x.Second!=0))continue;
                var p=original.Clone();p.SetMoves(moves);p.HealPP();p.ResetPartyStats();p.RefreshChecksum();
                if((Slots(p),Present(p)).CompareTo((Slots(best),Present(best)))<=0)continue;
                if(!Valid(p)||!Equals(encounter,new LegalityAnalysis(p).EncounterOriginal))continue;
                best=p;
            }
            targeted++;
            bool exact=Slots(best)==4;
            if(exact)full++;else partial++;
            var dest=Path.Combine(output,exact?"strict-recovered":"review-move-fallback",r["Group"]);
            Directory.CreateDirectory(dest);
            var bytes=Bytes(best);
            var target=Path.Combine(dest,Path.GetFileName(path));
            File.WriteAllBytes(target,bytes);
            var check=Read(target);
            if(!Valid(check)||!Bytes(check).SequenceEqual(bytes)||CindyMerge.Key(check)!=key||IV(check)!=186||check.Nature!=original.Nature||check.ID32!=original.ID32||check.Version!=original.Version||!Equals(encounter,new LegalityAnalysis(check).EncounterOriginal))throw new IOException("Recovered move readback failed");
            log.WriteLine($"{key}\t{r["Group"]}\t{string.Join(",",wanted)}\t{string.Join(",",prior)}\t{string.Join(",",Moves(best))}\t{Slots(best)}\t{Present(best)}\t{(exact?"STRICT_RECOVERED":"MOVE_FALLBACK_REVIEW")}\t{Hash(bytes)}");
        }
        var summary=$"Targeted={targeted} StrictRecovered={full} MoveFallbackReview={partial}";
        File.WriteAllText(Path.Combine(output,"STATUS.txt"),summary+"\nOnly exact original moves enter strict recovery; alternate legal moves remain separate.");
        Console.WriteLine(summary);
    }
}
