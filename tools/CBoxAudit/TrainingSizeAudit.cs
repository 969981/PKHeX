using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class TrainingSizeAudit
{
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    static int MoveCount(PKM p)=>p.MoveCount;
    static Nature Preferred(PKM p){var pi=p.PersonalInfo;return pi.ATK>=pi.SPA?(pi.SPE>=90?Nature.Jolly:Nature.Adamant):(pi.SPE>=90?Nature.Timid:Nature.Modest);}
    static string Seed(PKM p,IEncounterable e)=>e switch{
        EncounterSlot9a x=>x.TryGetSeed(p,out ulong s)==SeedCorrelationResult.Success?s.ToString("X16"):"NONE",
        EncounterStatic9a x=>x.TryGetSeed(p,out ulong s)==SeedCorrelationResult.Success?s.ToString("X16"):"NONE",
        EncounterGift9a x=>x.TryGetSeed(p,out ulong s)==SeedCorrelationResult.Success?s.ToString("X16"):"NONE",
        _=>"UNAVAILABLE"};
    public static int Run(string path,string output)
    {
        var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        int occupied=0,legal=0,fixedSource=0,natureTargets=0,naturePass=0,moveTargets=0,moveGain=0,moveFull=0,sizeTargets=0,sizeLegal=0,sizeSameSeed=0;
        using var log=new StreamWriter(Path.Combine(output,"training.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tLevel\tSource\tScope\tNature\tAlignment\tPreferred\tNatureProbe\tMovesBefore\tMovesAfter\tMoveProbe\tReason");
        using var sl=new StreamWriter(Path.Combine(output,"size.tsv"));
        sl.WriteLine("Slot\tSpecies\tForm\tAlpha\tSource\tScaleBefore\tHeightBefore\tWeightBefore\tMaxProbeLegal\tSeedBefore\tSeedAfter\tSameSeed\tReason");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;occupied++;
            var a=new LegalityAnalysis(p);if(!p.ChecksumValid||!a.Valid)throw new IOException($"Baseline invalid {i}");legal++;
            var e=a.EncounterOriginal;var want=Preferred(p);
            bool fixedGift=e is MysteryGift or IFixedTrainer {IsFixedTrainer:true};
            if(fixedGift)fixedSource++;
            bool Test(PKM q,out string reason){
                q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();q.RefreshChecksum();
                var la=new LegalityAnalysis(q);reason=Clean(la.Report());
                return la.Valid&&q.ChecksumValid&&Equals(e,la.EncounterOriginal)&&q.PID==p.PID&&q.EncryptionConstant==p.EncryptionConstant&&q.IVTotal==p.IVTotal&&q.ID32==p.ID32&&q.CurrentLevel==p.CurrentLevel&&q.IsShiny==p.IsShiny;
            }
            string np="UNCHANGED",mp="UNCHANGED",reason="";var before=MoveCount(p);int after=before;
            if(!fixedGift){
                if(p.StatAlignment!=want&&save.Context is EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen8a or EntityContext.Gen9 or EntityContext.Gen9a){
                    natureTargets++;var q=p.Clone();q.StatAlignment=want;
                    if(Test(q,out string why)&&q.Nature==p.Nature){naturePass++;np="PASS";}else{np="REJECT";reason+=why;}
                }
                if(before<4){
                    moveTargets++;var q=p.Clone();Span<ushort> suggested=stackalloc ushort[4];suggested.Clear();
                    a.GetSuggestedCurrentMoves(suggested);
                    var moves=new List<ushort>(new[]{p.Move1,p.Move2,p.Move3,p.Move4}.Where(x=>x!=0));
                    foreach(var m in suggested)if(m!=0&&!moves.Contains(m)&&moves.Count<4)moves.Add(m);
                    while(moves.Count<4)moves.Add(0);
                    q.SetMoves(moves.ToArray());q.HealPP();
                    if(MoveCount(q)>before&&Test(q,out string why)){after=MoveCount(q);moveGain++;if(after==4)moveFull++;mp="PASS_APPEND";}
                    else {mp="NO_PROVEN_GAIN";reason+=" No accepted append from suggested moves.";}
                }
            }
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.CurrentLevel}\t{e.GetType().Name}\t{(fixedGift?"FIXED_PRESERVED":"COLLECTION")}\t{p.Nature}\t{p.StatAlignment}\t{want}\t{np}\t{before}\t{after}\t{mp}\t{Clean(reason)}");
            if(!fixedGift&&p is IScaledSize3 {Scale:not 255}&&p is PA8 or PA9){
                sizeTargets++;var q=p.Clone();byte h,w,scale;
                if(p is PA8 la){h=la.HeightScalar;w=la.WeightScalar;scale=la.Scale;var t=(PA8)q;t.HeightScalar=255;t.WeightScalar=255;t.Scale=255;t.ResetHeight();t.ResetWeight();}
                else{var za=(PA9)p;h=za.HeightScalar;w=za.WeightScalar;scale=za.Scale;var t=(PA9)q;t.HeightScalar=255;t.WeightScalar=255;t.Scale=255;}
                var bs=Seed(p,e);bool valid=Test(q,out string why);var ns=valid?Seed(q,e):"NOT_TESTED";bool same=bs!="NONE"&&bs!="UNAVAILABLE"&&bs==ns;
                if(valid)sizeLegal++;if(valid&&same)sizeSameSeed++;
                sl.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p is IAlphaReadOnly {IsAlpha:true}}\t{e.GetType().Name}\t{scale}\t{h}\t{w}\t{valid}\t{bs}\t{ns}\t{same}\t{why}");
            }
        }
        if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
        var summary=JsonSerializer.Serialize(new{occupied,legal,fixedSource,natureTargets,naturePass,moveTargets,moveGain,moveFull,sizeTargets,sizeLegal,sizeSameSeed,limitation="Read-only clone probes. Nature is a base-stat heuristic, moves append only at current level. Max size probe is not native generation proof; LA seed recovery not attempted. No save writes, no HOME or emulator test."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),summary);Console.WriteLine(summary);return 0;
    }
}