using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using PKHeX.Core;
using Xunit;

namespace AutoModTests;
[Collection(GlobalStateTestCollection.Name)]
public class SimonOrderTests
{
    [Fact]
    public void RenameAndVerify()
    {
        TestUtil.InitializePKHeXEnvironment();
        var input = System.Environment.GetEnvironmentVariable("ORDER_INPUT")!;
        var output = System.Environment.GetEnvironmentVariable("ORDER_OUTPUT")!;
        Directory.CreateDirectory(output);
        var report = new List<string> { "File\tStatus\tOriginalOT\tNewOT\tLanguage\tVersion\tDetails" };
        var files = Directory.GetFiles(input, "*.*", SearchOption.AllDirectories).Where(f => new[] {".pk7",".pk8",".pa8",".pk9"}.Contains(Path.GetExtension(f))).OrderBy(f=>f).ToArray();
        Assert.Equal(21, files.Length);
        int renamed = 0, events = 0;
        var errors = new List<string>();
        foreach(var path in files)
        {
            var ext = Path.GetExtension(path);
            var raw = File.ReadAllBytes(path);
            PKM pk = ext switch { ".pk7" => new PK7(raw), ".pk8" => new PK8(raw), ".pa8" => new PA8(raw), ".pk9" => new PK9(raw), _ => throw new InvalidOperationException() };
            var original = pk.OriginalTrainerName;
            var eventFile = ext == ".pk7";
            if(eventFile) events++;
            else { pk.OriginalTrainerName = "Simon"; pk.RefreshChecksum(); renamed++; }
            var la = new LegalityAnalysis(pk);
            var valid = la.Valid && pk.Language == 10 && (eventFile ? pk.OriginalTrainerName == original && pk.FatefulEncounter : pk.OriginalTrainerName == "Simon");
            if(!valid) errors.Add(Path.GetFileName(path) + ": " + la.Report());
            else {
                var dir = Path.Combine(output,ext.TrimStart('.'));
                Directory.CreateDirectory(dir);
                File.WriteAllBytes(Path.Combine(dir,Path.GetFileName(path)),eventFile ? raw : pk.Data);
            }
            report.Add(string.Join("\t", Path.GetFileName(path), valid ? "PASS":"FAIL",original,pk.OriginalTrainerName,pk.Language,pk.Version,la.Report().Replace('\r',' ').Replace('\n',' ').Replace('\t',' ')));
        }
        File.WriteAllLines(Path.Combine(output,"Simon-legality.tsv"), report);
        Assert.Equal(17, renamed);
        Assert.Equal(4, events);
        Assert.True(errors.Count == 0,string.Join(System.Environment.NewLine, errors));
    }
}
