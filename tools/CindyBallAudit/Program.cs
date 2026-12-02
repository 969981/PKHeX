using PKHeX.Core;
using System.Security.Cryptography;

if(args.Length!=2) throw new ArgumentException("Usage: input artifact directory, output directory");
string input=Path.GetFullPath(args[0]), output=Path.GetFullPath(args[1]);
if(!Directory.Exists(input) || Directory.Exists(output)) throw new InvalidOperationException("Input must exist and output must be new.");
Directory.CreateDirectory(output);
EncounterEvent.RefreshMGDB();
using var log=new StreamWriter(Path.Combine(output,"ball-audit.tsv"));
log.WriteLine("File\tSpecies\tForm\tShiny\tOrigin\tOldBall\tNewBall\tStatus\tEncounter\tLegalApricornOptions\tColorBasis");
int total=0,changed=0,apricorns=0,failed=0;
foreach(var path in Directory.GetFiles(input,"*",SearchOption.AllDirectories).OrderBy(x=>x,StringComparer.Ordinal))
{
    string relative=Path.GetRelativePath(input,path).Replace('\\','/');
    string dest=Path.Combine(output,relative);
    Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
    var context=Path.GetExtension(path).ToLowerInvariant() switch {
        ".pb7"=>EntityContext.Gen7b, ".pk8"=>EntityContext.Gen8, ".pb8"=>EntityContext.Gen8b,
        ".pa8"=>EntityContext.Gen8a, ".pk9"=>EntityContext.Gen9, ".pa9"=>EntityContext.Gen9a,
        _=>EntityContext.None };
    if(context==EntityContext.None) { File.Copy(path,dest);continue; }
    total++;
    try
    {
        var bytes=File.ReadAllBytes(path);
        var p=EntityFormat.GetFromBytes(bytes.ToArray(),context) ?? throw new InvalidDataException("Cannot decode");
        var analysis=new LegalityAnalysis(p);
        if(!p.ChecksumValid || !analysis.Valid || p.Context!=context) throw new InvalidDataException("Input legality/checksum/context failure");
        var orig=analysis.EncounterOriginal;
        var old=(Ball)p.Ball;
        var selected=p;
        var color=PersonalColorUtil.GetColor(p);
        string status="UNCHANGED";
        var storage=new Ball[BallApplicator.MaxBallSpanAlloc];
        int count=BallApplicator.GetLegalBalls(storage,p,analysis);
        var legal=storage.Take(count).ToArray();
        var apr=legal.Where(x=>x>=Ball.Fast && x<=Ball.Moon).ToArray();
        var preferred=PersonalColorUtil.GetPreferredByColor(orig,color).ToArray();
        if(relative.Contains("D-Events/") || orig is MysteryGift || p.IsEgg)
            status="PROTECTED_EVENT_OR_EGG";
        else if(legal.Length<=1)
            status="FIXED_OR_SINGLE_LEGAL_BALL";
        else
        {
            // Color utility is based on the personal table, not shiny sprite colors.
            // Prefer color-matching Apricorn balls, then remaining Apricorn balls,
            // then color-matching non-Apricorn balls, finally retain the legal original.
            var options=preferred.Where(apr.Contains)
                .Concat(apr.OrderBy(b=>Rank(color,b)))
                .Concat(preferred.Where(legal.Contains))
                .Append(old).Distinct();
            foreach(var ball in options)
            {
                if(ball==old) break;
                var trial=p.Clone();trial.Ball=(byte)ball;trial.RefreshChecksum();
                var la=new LegalityAnalysis(trial);
                if(!la.Valid || !Equals(orig,la.EncounterOriginal)) continue;
                var read=EntityFormat.GetFromBytes(Serialize(trial),context);
                if(read is null || !read.ChecksumValid || read.Ball!=(byte)ball || !new LegalityAnalysis(read).Valid || !Equals(orig,new LegalityAnalysis(read).EncounterOriginal)) continue;
                // Full serialized comparison, with only ball/checksum normalized back.
                var restored=read.Clone();restored.Ball=(byte)old;restored.RefreshChecksum();
                var originalClone=p.Clone();originalClone.RefreshChecksum();
                if(!Serialize(restored).SequenceEqual(Serialize(originalClone))) continue;
                selected=read;status="CHANGED_LEGAL_SAME_ENCOUNTER";break;
            }
            if(selected.Ball==p.Ball) status=apr.Contains(old)?"KEPT_APRICORN":"KEPT_LEGAL_ORIGINAL";
        }
        if(selected.Ball!=p.Ball) { File.WriteAllBytes(dest,Serialize(selected));changed++; }
        else File.Copy(path,dest);
        if((Ball)selected.Ball is >=Ball.Fast and <=Ball.Moon) apricorns++;
        log.WriteLine($"{relative}\t{p.Species}\t{p.Form}\t{p.IsShiny}\t{p.Version}\t{old}\t{(Ball)selected.Ball}\t{status}\t{orig.GetType().Name}\t{string.Join(',',apr)}\t{color}{(p.IsShiny?":BASE_FORM_COLOR_ONLY":"")}");
    }
    catch(Exception ex)
    {
        failed++;
        log.WriteLine($"{relative}\t\t\t\t\t\t\tREJECTED_INPUT_OR_READBACK\t{ex.Message.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ')}\t\t");
    }
}
log.Flush();
File.WriteAllText(Path.Combine(output,"ball-summary.txt"),$"Total={total}\nChanged={changed}\nApricorn={apricorns}\nRejected={failed}\nCANDIDATES ONLY: inherited coverage gaps and PendingLock status remain unchanged. Color basis is original personal-table color, not verified shiny sprite palette.");
Console.WriteLine($"Total={total} Changed={changed} Apricorn={apricorns} Rejected={failed}");
if(total==0 || failed!=0) Environment.ExitCode=1;
static byte[] Serialize(PKM p)
{
    var bytes=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(bytes);return bytes;
}
static int Rank(PersonalColor color,Ball ball)
{
    // Additional color-matched fallback ordering for the seven traditional balls.
    Ball[] order=color switch {
        PersonalColor.Red=>[Ball.Fast,Ball.Level,Ball.Love],
        PersonalColor.Blue=>[Ball.Lure,Ball.Moon,Ball.Heavy],
        PersonalColor.Yellow=>[Ball.Level,Ball.Fast,Ball.Moon],
        PersonalColor.Green=>[Ball.Friend,Ball.Lure,Ball.Level],
        PersonalColor.Black=>[Ball.Moon,Ball.Heavy,Ball.Level],
        PersonalColor.Brown=>[Ball.Level,Ball.Heavy,Ball.Friend],
        PersonalColor.Purple=>[Ball.Love,Ball.Moon,Ball.Lure],
        PersonalColor.Gray=>[Ball.Heavy,Ball.Moon,Ball.Lure],
        PersonalColor.White=>[Ball.Heavy,Ball.Fast,Ball.Love],
        _=>[Ball.Love,Ball.Friend,Ball.Moon]};
    int i=Array.IndexOf(order,ball);return i>=0?i:10+(int)ball;
}
