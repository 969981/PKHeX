using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class FinalQualityAudit
{
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static string H(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static bool Legal(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    static string Read(PKM p,string name)=>p.GetType().GetProperty(name)?.GetValue(p)?.ToString()??"NA";
    public static int Run(string path,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        int occupied=0,legal=0,own=0,fixedTrainer=0,other=0,htTargets=0,htLegal=0,htAtCurrent=0;
        using var log=new StreamWriter(Path.Combine(output,"entities.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tFormArg\tGender\tShiny\tAlpha\tLegal\tOwn\tIdentityClass\tOriginType\tOriginSpecies\tOriginForm\tOT\tID32\tOTGender\tLanguage\tEC\tPID\tHash\tIVs\tIVTotal\tEVs\tEVTotal\tNature\tStatAlignment\tLevel\tMetLevel\tMoves\tRelearn\tAbility\tAbilityNumber\tScale\tHeightScalar\tWeightScalar\tHeldItem\tDynamax\tTera\tHTFlags\tTrackerPresent");
        using var htlog=new StreamWriter(Path.Combine(output,"hyper-training.tsv"));
        htlog.WriteLine("Slot\tSpecies\tForm\tIVTotal\tCurrentLevel\tCurrentLegal\tProbeLevel\tProbeLegal\tReason");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;occupied++;
            var a=new LegalityAnalysis(p);bool ok=p.ChecksumValid&&a.Valid;if(ok)legal++;
            bool self=RealCarrier.Own(p,save);var e=a.EncounterOriginal;
            string identity=self?"SELF":e is IFixedTrainer {IsFixedTrainer:true}?"FIXED_TRAINER":e is MysteryGift?"GIFT_REVIEW":"OTHER";
            if(self)own++;else if(identity=="FIXED_TRAINER")fixedTrainer++;else other++;
            log.WriteLine(string.Join("\t",new object[]{i,p.Species,p.Form,p is IFormArgument fa?fa.FormArgument.ToString():"NA",p.Gender,p.IsShiny,p is IAlphaReadOnly {IsAlpha:true},ok,self,identity,e.GetType().Name,e.Species,e.Form,Clean(p.OriginalTrainerName),p.ID32,p.OriginalTrainerGender,p.Language,p.EncryptionConstant.ToString("X8"),p.PID.ToString("X8"),H(Stored(p)),string.Join(",",p.IV_HP,p.IV_ATK,p.IV_DEF,p.IV_SPA,p.IV_SPD,p.IV_SPE),p.IVTotal,string.Join(",",p.EV_HP,p.EV_ATK,p.EV_DEF,p.EV_SPA,p.EV_SPD,p.EV_SPE),p.EVTotal,p.Nature,p.StatAlignment,p.CurrentLevel,p.MetLevel,string.Join(",",p.Move1,p.Move2,p.Move3,p.Move4),string.Join(",",p.RelearnMove1,p.RelearnMove2,p.RelearnMove3,p.RelearnMove4),p.Ability,p.AbilityNumber,p is IScaledSize3 sz?sz.Scale.ToString():"NA",Read(p,"HeightScalar"),Read(p,"WeightScalar"),p.HeldItem,Read(p,"DynamaxLevel"),Read(p,"TeraType"),Read(p,"HyperTrainFlags"),p is IHomeTrack {HasTracker:true}}));
            if(save.Version==GameVersion.ZA && p is IHyperTrain && p.IVTotal!=186 && ok){
                htTargets++;bool Probe(byte level,out string reason){
                    var q=p.Clone();var h=(IHyperTrain)q;
                    h.HT_HP=q.IV_HP!=31;h.HT_ATK=q.IV_ATK!=31;h.HT_DEF=q.IV_DEF!=31;h.HT_SPA=q.IV_SPA!=31;h.HT_SPD=q.IV_SPD!=31;h.HT_SPE=q.IV_SPE!=31;
                    q.CurrentLevel=level;q.ResetPartyStats();q.RefreshChecksum();
                    var la=new LegalityAnalysis(q);reason=Clean(la.Report());return q.ChecksumValid&&la.Valid&&Equals(e,la.EncounterOriginal)&&q.IVTotal==p.IVTotal;
                }
                bool cur=Probe(p.CurrentLevel,out string reason);if(cur)htAtCurrent++;
                byte lv=(byte)Math.Max(50,(int)p.CurrentLevel);bool high=Probe(lv,out string reason2);if(high)htLegal++;
                htlog.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.IVTotal}\t{p.CurrentLevel}\t{cur}\t{lv}\t{high}\t{reason} | {reason2}");
            }
        }
        if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source modified");
        var summary=JsonSerializer.Serialize(new{occupied,legal,own,fixedTrainer,other,htTargets,htAtCurrent,htLegal,sourceSHA256=H(source),limitation="Read-only entity audit; clone-only hyper-training probes; no game or HOME validation."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),summary);Console.WriteLine(summary);return occupied==legal?0:1;
    }
}