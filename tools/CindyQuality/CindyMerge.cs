using PKHeX.Core;
using System.Security.Cryptography;

internal static class CindyMerge
{
    internal static uint Argument(PKM p) => p.Species==(ushort)Species.Alcremie && p is IFormArgument a ? a.FormArgument : 0;
    internal static string Key(PKM p) => $"{p.Species:D4}-{p.Form:D2}-{Argument(p):D2}";
    static bool Alpha(PKM p)=>p is IAlphaReadOnly a && a.IsAlpha;
    static string IVs(PKM p)=>$"{p.IV_HP},{p.IV_ATK},{p.IV_DEF},{p.IV_SPA},{p.IV_SPD},{p.IV_SPE}";
    static string MoveSet(PKM p)=>$"{p.Move1},{p.Move2},{p.Move3},{p.Move4}";
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static bool Valid(PKM p)=>p.ChecksumValid && !p.IsEgg && new LegalityAnalysis(p).Valid;
    static bool Same(PKM p,PKM q)=>Key(p)==Key(q)&&p.Context==q.Context&&p.Version==q.Version&&p.ID32==q.ID32&&p.OriginalTrainerName==q.OriginalTrainerName&&p.OriginalTrainerGender==q.OriginalTrainerGender&&p.Language==q.Language&&Alpha(p)==Alpha(q);
    static int Moves(PKM p,PKM q)=>(p.Move1==q.Move1?1:0)+(p.Move2==q.Move2?1:0)+(p.Move3==q.Move3?1:0)+(p.Move4==q.Move4?1:0);
    static bool Build(PKM p,PKM q)=>p.EV_HP==q.EV_HP&&p.EV_ATK==q.EV_ATK&&p.EV_DEF==q.EV_DEF&&p.EV_SPA==q.EV_SPA&&p.EV_SPD==q.EV_SPD&&p.EV_SPE==q.EV_SPE&&p.HeldItem==q.HeldItem;
    static byte[] Bytes(PKM p){var b=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(b);return b;}
    static string Hash(PKM p)=>Convert.ToHexString(SHA256.HashData(Bytes(p)));
    static EntityContext Context(string path)=>Path.GetExtension(path).ToLowerInvariant() switch {".pk8"=>EntityContext.Gen8,".pk9"=>EntityContext.Gen9,".pa8"=>EntityContext.Gen8a,".pa9"=>EntityContext.Gen9a,".pb7"=>EntityContext.Gen7b,".pb8"=>EntityContext.Gen8b,_=>throw new IOException("Unsupported entity")};
    static PKM Read(string path)=>EntityFormat.GetFromBytes(File.ReadAllBytes(path),Context(path))??throw new IOException("Unreadable "+path);
    static string Locate(string root,string group,string key)=>Directory.GetFiles(Path.Combine(root,group),key+".*").Single();
    static IEnumerable<Dictionary<string,string>> Rows(string path)
    {
        using var r=new StreamReader(path);var header=(r.ReadLine()??throw new IOException("Empty TSV")).Split('\t');
        while(r.ReadLine() is {} line){var cells=line.Split('\t');if(cells.Length!=header.Length)throw new IOException("TSV width mismatch");yield return header.Zip(cells).ToDictionary(x=>x.First,x=>x.Second,StringComparer.Ordinal);}
    }
    sealed record Candidate(PKM P,string Source,string Digest);
    sealed record Target(PKM Baseline,Nature Nature,bool Pending,List<Candidate> Candidates);
    internal static void Run(string baseline,string group,string mode,string output,string[] batches)
    {
        if(mode is not ("max" or "low"))throw new ArgumentException("mode must be max or low");
        if(group is not ("A-Normal" or "B-Shiny" or "E-Alpha/Normal" or "E-Alpha/Shiny" or "F-NonAlpha/Normal" or "F-NonAlpha/Shiny"))throw new ArgumentException("Only native dex groups; event and customer keys are separate");
        if(Directory.Exists(output)&&Directory.EnumerateFileSystemEntries(output).Any())throw new IOException("Output must be empty");
        Directory.CreateDirectory(output);
        bool shiny=group=="B-Shiny"||group.EndsWith("/Shiny");
        string pending=group=="B-Shiny"?"B-PendingLock":group.Replace("/Shiny","/B-PendingLock");
        var manifest=Directory.GetFiles(baseline,"manifest.tsv",SearchOption.AllDirectories).Single();
        var root=Path.GetDirectoryName(manifest)!;
        var targets=new SortedDictionary<string,Target>(StringComparer.Ordinal);
        foreach(var row in Rows(manifest))
        {
            var g=row["Collection"];var key=row["Key"];bool isPending=shiny&&g==pending;
            if(g!=group&&!isPending)continue;
            var p=Read(Locate(root,g,key));
            if(!Valid(p)||Key(p)!=key||p.IsShiny!=(shiny&&!isPending)|| (mode=="max"&&p.CurrentLevel!=100)||row["Origin"]!=p.Version.ToString()||row["ID32"]!=p.ID32.ToString()||row["OT"]!=p.OriginalTrainerName||row["OTGender"]!=p.OriginalTrainerGender.ToString()||row["Language"]!=p.Language.ToString())throw new IOException("Baseline mismatch "+g+"/"+key);
            if(group.StartsWith("E-Alpha/")&&!Alpha(p)||group.StartsWith("F-NonAlpha/")&&Alpha(p))throw new IOException("Alpha mismatch "+key);
            if(!Enum.TryParse<Nature>(row["RecommendedNature"],out var nature))throw new IOException("Invalid recommended nature "+key);
            var candidates=new List<Candidate>();
            if(!isPending)candidates.Add(new(p,"baseline",Hash(p)));
            if(!targets.TryAdd(key,new(p,nature,isPending,candidates)))throw new IOException("Duplicate original manifest key "+key);
        }
        if(targets.Count==0)throw new IOException("No targets");
        using var audit=new StreamWriter(Path.Combine(output,"input-audit.tsv"));
        audit.WriteLine("Batch\tGroup\tKey\tStatus");
        int accepted=0,rejected=0,duplicate=0;
        for(int i=0;i<batches.Length;i++)
        {
            var delta=Directory.GetFiles(batches[i],"quality-delta.tsv",SearchOption.AllDirectories).Single();
            var dir=Path.GetDirectoryName(delta)!;
            foreach(var row in Rows(delta))
            {
                var g=row["Collection"];var key=row["Key"];var status=row["Status"];
                if(g!=group&&(!shiny||g!=pending))continue;
                if(!targets.TryGetValue(key,out var t)){audit.WriteLine($"{i}\t{g}\t{key}\tUNKNOWN_TARGET");rejected++;continue;}
                if(status is not ("REPAIRED_CANDIDATE" or "ALTERNATIVE_REQUIRES_QUALITY_REVIEW"))continue;
                var category=status=="REPAIRED_CANDIDATE"?"repairs":"alternatives";
                var p=Read(Locate(Path.Combine(dir,category),g.Replace("B-PendingLock","ShinyRecovered"),key));
                if(!Valid(p)||!Same(p,t.Baseline)||p.IsShiny!=shiny||(mode=="max"?p.CurrentLevel!=100:p.CurrentLevel>t.Baseline.CurrentLevel))
                {audit.WriteLine($"{i}\t{g}\t{key}\tIDENTITY_OR_LEVEL_REJECTED");rejected++;continue;}
                var digest=Hash(p);
                if(t.Candidates.Any(c=>c.Digest==digest)){duplicate++;audit.WriteLine($"{i}\t{g}\t{key}\tDUPLICATE_BYTES");continue;}
                t.Candidates.Add(new(p,$"batch-{i+1}/{category}",digest));accepted++;audit.WriteLine($"{i}\t{g}\t{key}\tVALID_CANDIDATE");
            }
        }
        using var report=new StreamWriter(Path.Combine(output,"selection.tsv"));
        report.WriteLine("Key\tGroup\tStatus\tSource\tPool\tOldNature\tNewNature\tPreferredNature\tOldIV\tNewIV\tOldLevel\tNewLevel\tMovesPreserved\tBuildPreserved\tSHA256\tOldIVs\tNewIVs\tOldMoves\tNewMoves\tOldBall\tNewBall");
        int selected=0,review=0,unresolved=0,improved=0,retained=0;
        var selectedDir=Path.Combine(output,"selected",group);var reviewDir=Path.Combine(output,"review",group);
        Directory.CreateDirectory(selectedDir);Directory.CreateDirectory(reviewDir);
        foreach(var (key,t) in targets)
        {
            var b=t.Baseline;
            bool NoDowngrade(PKM p)=>IV(p)>=IV(b)&&(b.Nature!=t.Nature||p.Nature==t.Nature)&&Moves(p,b)==4&&Build(p,b)&&p.CurrentLevel<=b.CurrentLevel;
            Candidate? Rank(IEnumerable<Candidate> pool)=>pool.OrderBy(c=>mode=="low"?c.P.CurrentLevel:0).ThenByDescending(c=>c.P.Nature==t.Nature).ThenByDescending(c=>IV(c.P)).ThenByDescending(c=>Moves(c.P,b)).ThenByDescending(c=>Build(c.P,b)).ThenByDescending(c=>c.P.Ball==b.Ball).ThenByDescending(c=>c.Source=="baseline").ThenBy(c=>c.Digest,StringComparer.Ordinal).ThenBy(c=>c.Source,StringComparer.Ordinal).FirstOrDefault();
            var best=Rank(t.Candidates.Where(c=>NoDowngrade(c.P)));
            var alternative=Rank(t.Candidates.Where(c=>!NoDowngrade(c.P)));
            if(best is not null){Write(best,selectedDir);selected++;if(best.Source=="baseline")retained++;else improved++;Log(best,"SELECTED");}
            else if(alternative is not null){review++;Write(alternative,reviewDir);Log(alternative,"REVIEW_REQUIRED");}
            else{unresolved++;report.WriteLine($"{key}\t{group}\tUNRESOLVED\t-\t0\t{b.Nature}\t-\t{t.Nature}\t{IV(b)}\t-\t{b.CurrentLevel}\t-\t-\t-\t-\t{IVs(b)}\t-\t{MoveSet(b)}\t-\t{b.Ball}\t-");}
            if(best is not null&&alternative is not null){Write(alternative,reviewDir);Log(alternative,"ALTERNATIVE_NOT_PROMOTED");}
            void Write(Candidate c,string dest)
            {
                var bytes=Bytes(c.P);var read=EntityFormat.GetFromBytes(bytes.ToArray(),c.P.Context);
                if(read is null||!Valid(read)||!Same(read,c.P)||read.IsShiny!=shiny||!Bytes(read).SequenceEqual(bytes))throw new IOException("Readback failed "+key);
                File.WriteAllBytes(Path.Combine(dest,key+"."+c.P.GetType().Name.ToLowerInvariant()),bytes);
            }
            void Log(Candidate c,string status)=>report.WriteLine($"{key}\t{group}\t{status}\t{c.Source}\t{t.Candidates.Count}\t{b.Nature}\t{c.P.Nature}\t{t.Nature}\t{IV(b)}\t{IV(c.P)}\t{b.CurrentLevel}\t{c.P.CurrentLevel}\t{Moves(c.P,b)}\t{Build(c.P,b)}\t{c.Digest}\t{IVs(b)}\t{IVs(c.P)}\t{MoveSet(b)}\t{MoveSet(c.P)}\t{b.Ball}\t{c.P.Ball}");
        }
        var summary=$"Group={group} Mode={mode} Targets={targets.Count} Selected={selected} Improved={improved} Retained={retained} ReviewOnly={review} Unresolved={unresolved} AcceptedBatch={accepted} DuplicateBytes={duplicate} Rejected={rejected}";
        if(selected+review+unresolved!=targets.Count)throw new IOException("Coverage mismatch");
        File.WriteAllText(Path.Combine(output,"STATUS.txt"),summary+"\nCandidate collection only; review files must not be packed automatically; no shiny-lock or completeness proof.");
        Console.WriteLine(summary);
        if(rejected>0)Environment.ExitCode=1;
    }
}
