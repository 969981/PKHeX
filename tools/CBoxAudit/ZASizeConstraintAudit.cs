using PKHeX.Core;
using System.Text.Json;
internal static class ZASizeConstraintAudit
{
    public static int Run(string path,string output)
    {
        var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);
        if(save.Version!=GameVersion.ZA)throw new IOException("ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        int targets=0,hardFixed=0,random=0,other=0;
        using var log=new StreamWriter(Path.Combine(output,"size-constraints.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tScale\tIVTotal\tOriginType\tOriginSpecies\tOriginForm\tSizeType\tTemplateScale\tCorrelation\tFixedIV\tFixedTrainer\tStatus");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;
            var la=new LegalityAnalysis(p);if(!la.Valid||!p.ChecksumValid)throw new IOException("Baseline invalid");
            if(p is not PA9 {IsAlpha:false} a||a.Scale==255)continue;
            targets++;var e=la.EncounterOriginal;var pi=PersonalTable.ZA[e.Species,e.Form];
            GenerateParam9a? param=e switch{EncounterSlot9a x=>x.GetParams(pi,p.IsShiny,p.IsShiny),EncounterStatic9a x=>x.GetParams(pi,p.IsShiny,p.IsShiny),EncounterGift9a x=>x.GetParams(pi),_=>null};
            bool fixedTrainer=e is IFixedTrainer {IsFixedTrainer:true};
            string status;
            if(param is not { } z){other++;status="UNSUPPORTED";}
            else if(z.SizeType==SizeType9.VALUE&&z.Scale!=255){hardFixed++;status="FIXED_SCALE_EXCEPTION";}
            else if(z.SizeType==SizeType9.RANDOM){random++;status="RANDOM_SCALE";}
            else{other++;status="REVIEW_SIZE_TYPE";}
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{a.Scale}\t{p.IVTotal}\t{e.GetType().Name}\t{e.Species}\t{e.Form}\t{param?.SizeType}\t{param?.Scale}\t{param?.Correlation}\t{param?.IVs.IsSpecified}\t{fixedTrainer}\t{status}");
        }
        if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source modified");
        var json=JsonSerializer.Serialize(new{targets,hardFixed,random,other,limitation="Original matched encounter parameters only; alternative encounters not excluded. No save writes."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}