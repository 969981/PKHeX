using PKHeX.Core;
using System.Text.Json;
internal static class RealDexAudit
{
    public static int Run(string path,string output)
    {
        var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        int occupied=0,legal=0,seen=0,caught=0,formChecked=0,formPass=0,shinyChecked=0,shinyPass=0,alphaChecked=0,alphaPass=0,outside=0;
        using var log=new StreamWriter(Path.Combine(output,"dex.tsv"));log.WriteLine("Slot\tSpecies\tForm\tGender\tShiny\tAlpha\tLegal\tSeen\tCaught\tFormStatus");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;occupied++;
            bool valid=p.ChecksumValid&&new LegalityAnalysis(p).Valid;if(valid)legal++;
            bool s=save.GetSeen(p.Species),c=save.GetCaught(p.Species);if(s)seen++;if(c)caught++;
            bool a=p is IAlphaReadOnly {IsAlpha:true};string status="SPECIES_ONLY";
            if(save is SAV8LA la){
                var flag=1<<((p.IsShiny?4:0)+(a?2:0)+(p.Gender==1?1:0));
                var f=la.PokedexSave.GetPokeObtainFlags(p.Species,p.Form);
                formChecked++;bool ok=(f&flag)!=0;if(ok)formPass++;
                if(p.IsShiny){shinyChecked++;if(ok)shinyPass++;}
                if(a){alphaChecked++;if(ok)alphaPass++;}
                status=ok?"FORM_COLOR_ALPHA_OBTAINED":"FORM_FLAG_MISSING_OR_SHARED";
            }else if(save is SAV9ZA za){
                var e=za.Zukan.GetEntry(p.Species);formChecked++;bool ok=e.GetIsFormCaught(p.Form)&&e.GetIsFormSeen(p.Form)&&e.GetIsGenderSeen(p.Gender);
                if(ok)formPass++;if(p.IsShiny){shinyChecked++;if(e.GetIsShinySeen(p.Form))shinyPass++;}
                if(a){alphaChecked++;if(e.GetIsSeenAlpha())alphaPass++;}
                status=ok?"FORM_AND_GENDER_REGISTERED":"FORM_FLAG_MISSING";
            }else if(save is SAV8SWSH sw){
                if(!sw.Zukan.GetEntry(p.Species,out _)){outside++;status="OUTSIDE_DEX_INDEX";}
                else{formChecked++;bool ok=sw.Zukan.GetSeenRegion(p.Species,p.Form,(p.Gender==1?1:0)+(p.IsShiny?2:0));if(ok)formPass++;if(p.IsShiny){shinyChecked++;if(ok)shinyPass++;}status=ok?"FORM_REGION_SEEN":"FORM_REGION_MISSING";}
            }
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.Gender}\t{p.IsShiny}\t{a}\t{valid}\t{s}\t{c}\t{status}");
        }
        var json=JsonSerializer.Serialize(new {version=save.Version.ToString(),occupied,legal,seen,caught,formChecked,formPass,shinyChecked,shinyPass,alphaChecked,alphaPass,outside,limitation="Read-only audit of occupied slots; no assertion of complete dex or research tasks. LA shared form mappings may require review. ZA alpha flag is species-level."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}