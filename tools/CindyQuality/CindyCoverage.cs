using PKHeX.Core;
using System.Security.Cryptography;

internal static class CindyCoverage
{
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static byte[] Bytes(PKM p){var b=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(b);return b;}
    static string IVs(PKM p)=>$"{p.IV_HP},{p.IV_ATK},{p.IV_DEF},{p.IV_SPA},{p.IV_SPD},{p.IV_SPE}";
    static string Moves(PKM p)=>$"{p.Move1},{p.Move2},{p.Move3},{p.Move4}";
    static string EVs(PKM p)=>$"{p.EV_HP},{p.EV_ATK},{p.EV_DEF},{p.EV_SPA},{p.EV_SPD},{p.EV_SPE}";
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static bool Alpha(PKM p)=>p is IAlphaReadOnly a&&a.IsAlpha;
    static bool Same(PKM p,PKM q)=>p.Species==q.Species&&p.Form==q.Form&&CindyMerge.Key(p)==CindyMerge.Key(q)&&p.Version==q.Version&&p.Context==q.Context&&p.IsShiny==q.IsShiny&&p.IsEgg==q.IsEgg&&Alpha(p)==Alpha(q)&&p.Nature==q.Nature&&IVs(p)==IVs(q)&&EVs(p)==EVs(q)&&p.HeldItem==q.HeldItem&&p.Ball==q.Ball&&p.ID32==q.ID32&&p.OriginalTrainerName==q.OriginalTrainerName&&p.OriginalTrainerGender==q.OriginalTrainerGender&&p.Language==q.Language&&p.PID==q.PID&&p.EncryptionConstant==q.EncryptionConstant&&p.MetLevel==q.MetLevel;
    internal static void Lower(string input,string version,string output)
    {
        if(Directory.Exists(output)&&Directory.EnumerateFileSystemEntries(output).Any())throw new IOException("Output must be empty");
        Directory.CreateDirectory(output);
        var manifest=Directory.GetFiles(input,"manifest.tsv",SearchOption.AllDirectories).Single();
        var root=Path.GetDirectoryName(manifest)!;
        var game=Enum.Parse<GameVersion>(version);
        var carrier=BlankSaveFile.Get(game,"Audit",LanguageID.ChineseS);
        using var reader=new StreamReader(manifest);
        string header=reader.ReadLine()??throw new IOException("Empty manifest");
        var columns=header.Split('\t');
        using var writer=new StreamWriter(Path.Combine(output,"manifest.tsv"));
        writer.WriteLine(header);
        using var audit=new StreamWriter(Path.Combine(output,"level-audit.tsv"));
        audit.WriteLine("Collection\tKey\tOriginalLevel\tNewLevel\tMetLevel\tOriginalMoves\tNewMoves\tStatus\tSHA256");
        var seen=new HashSet<string>(StringComparer.Ordinal);
        var counts=new SortedDictionary<string,int>(StringComparer.Ordinal);
        int lowered=0,changedMoves=0,unchanged=0,eggs=0;
        while(reader.ReadLine() is {} line)
        {
            var row=line.Split('\t');
            if(row.Length!=columns.Length)throw new IOException("Manifest width mismatch");
            int Index(string name)=>Array.IndexOf(columns,name);
            string Get(string name)=>row[Index(name)];
            void Set(string name,string value){var idx=Index(name);if(idx>=0)row[idx]=value;}
            var group=Get("Collection");var key=Get("Key");
            if(!seen.Add(group+"/"+key))throw new IOException("Duplicate original key");
            var src=Directory.GetFiles(Path.Combine(root,group),key+".*").Single();
            var original=EntityFormat.GetFromBytes(File.ReadAllBytes(src),carrier.Context)??throw new IOException("Unreadable "+src);
            if(!Valid(original)||original.Version!=game||original.GetType()!=carrier.PKMType||!carrier.Personal.IsPresentInGame(original.Species,original.Form)||original.Species.ToString()!=Get("Species")||original.Form.ToString()!=Get("Form")||original.CurrentLevel.ToString()!=Get("Level")||original.IsShiny.ToString()!=Get("Shiny"))throw new IOException("Baseline mismatch "+key);
            var enc=new LegalityAnalysis(original).EncounterOriginal;
            PKM best=original;
            string status="LOWEST_FOUND_SAME_ENCOUNTER";
            if(original.IsEgg){eggs++;status="EVENT_EGG_UNCHANGED";}
            else
            {
                // Keep the original PID/EC, identity, exact IVs, nature, EVs, item and origin.
                // Prefer lower legal level, trying unchanged moves before legal level-compatible moves.
                for(int level=Math.Max(1,(int)original.MetLevel);level<original.CurrentLevel;level++)
                {
                    var p=original.Clone();p.CurrentLevel=(byte)level;p.ResetPartyStats();p.RefreshChecksum();
                    if(Same(p,original)&&Valid(p)&&Equals(enc,new LegalityAnalysis(p).EncounterOriginal)){best=p;break;}
                    // Custom builds and distribution moves are not silently replaced.
                    if(group.StartsWith("C-Customer")||group.StartsWith("D-Events"))continue;
                    p.SetMoveset();p.HealPP();p.ResetPartyStats();p.RefreshChecksum();
                    if(Same(p,original)&&Valid(p)&&Equals(enc,new LegalityAnalysis(p).EncounterOriginal)){best=p;status="LOWEST_FOUND_LEVEL_COMPATIBLE_MOVES";break;}
                }
                if(best.CurrentLevel<original.CurrentLevel)lowered++;else{unchanged++;status="NO_LOWER_LEVEL_FOUND";}
                if(Moves(best)!=Moves(original))changedMoves++;
            }
            var bytes=Bytes(best);var check=EntityFormat.GetFromBytes(bytes.ToArray(),carrier.Context);
            if(check is null||!Valid(check)||!Same(check,original)||check.CurrentLevel!=best.CurrentLevel||!Bytes(check).SequenceEqual(bytes)||!Equals(enc,new LegalityAnalysis(check).EncounterOriginal))throw new IOException("Candidate readback failed "+key);
            var dest=Path.Combine(output,group,Path.GetFileName(src));Directory.CreateDirectory(Path.GetDirectoryName(dest)!);File.WriteAllBytes(dest,bytes);
            Set("Level",best.CurrentLevel.ToString());Set("MetLevel",best.MetLevel.ToString());Set("Nature",best.Nature.ToString());Set("IVTotal",IV(best).ToString());Set("IVs",IVs(best));Set("Moves",Moves(best));Set("EVs",EVs(best));Set("Item",best.HeldItem.ToString());
            writer.WriteLine(string.Join('\t',row));
            audit.WriteLine($"{group}\t{key}\t{original.CurrentLevel}\t{best.CurrentLevel}\t{best.MetLevel}\t{Moves(original)}\t{Moves(best)}\t{status}\t{Hash(bytes)}");
            counts[group]=counts.GetValueOrDefault(group)+1;
        }
        if(seen.Count==0||seen.Count!=lowered+unchanged+eggs)throw new IOException("Coverage mismatch");
        foreach(var name in new[]{"exceptions.tsv","personal-form-coverage.tsv","event-coverage.tsv"})
        {
            string file=Path.Combine(root,name);
            if(File.Exists(file))File.Copy(file,Path.Combine(output,name));
        }
        string summary=$"Version={version} Entries={seen.Count} Lowered={lowered} MovesChanged={changedMoves} Unchanged={unchanged} EventEggs={eggs}";
        File.WriteAllText(Path.Combine(output,"STATUS.txt"),summary+"\n"+string.Join('\n',counts.Select(kv=>$"{kv.Key}={kv.Value}"))+"\nDerived candidate collection; original coverage and missing targets preserved; no global minimum-level proof or retail save readback.");
        Console.WriteLine(summary);foreach(var kv in counts)Console.WriteLine($"{kv.Key}={kv.Value}");
    }
}
