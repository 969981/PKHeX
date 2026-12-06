using PKHeX.Core;
using System.Text.Json;
internal static class RealDexAudit
{
    public static int Run(string path,string output)
    {
        var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        int occupied=0,legal=0,seen=0,caught=0,formChecked=0,formPass=0,shinyChecked=0,shinyPass=0,alphaChecked=0,alphaPass=0,outside=0,shared=0,unsupportedFormStorage=0;
        using var log=new StreamWriter(Path.Combine(output,"dex.tsv"));log.WriteLine("Slot\tSpecies\tForm\tGender\tShiny\tAlpha\tLegal\tSeen\tCaught\tFormStatus");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;occupied++;
            bool valid=p.ChecksumValid&&new LegalityAnalysis(p).Valid;if(valid)legal++;
            bool s=save.GetSeen(p.Species),c=save.GetCaught(p.Species);if(s)seen++;if(c)caught++;
            bool a=p is IAlphaReadOnly {IsAlpha:true};string status="SPECIES_ONLY";
            if(save is SAV8LA la){
                var flag=1<<((p.IsShiny?4:0)+(a?2:0)+(p.Gender==1?1:0));
                var f=la.PokedexSave.GetPokeObtainFlags(p.Species,p.Form);
                bool hasStorage=la.PokedexSave.HasFormStorage(p.Species,p.Form);
                formChecked++;bool ok=(f&flag)!=0;if(ok)formPass++;
                if(!hasStorage){formChecked--;unsupportedFormStorage++;status="NO_INDEPENDENT_FORM_STORAGE";}
                if(p.IsShiny){shinyChecked++;if(ok)shinyPass++;}
                if(a){alphaChecked++;if(ok)alphaPass++;}
                status=!hasStorage?"NO_INDEPENDENT_FORM_STORAGE":ok?"FORM_COLOR_ALPHA_OBTAINED":"FORM_FLAG_MISSING_OR_SHARED";
            }else if(save is SAV9ZA za){
                var e=za.Zukan.GetEntry(p.Species);formChecked++;bool ok=e.GetIsFormCaught(p.Form)&&e.GetIsFormSeen(p.Form)&&e.GetIsGenderSeen(p.Gender);
                if(ok)formPass++;if(p.IsShiny){shinyChecked++;if(e.GetIsShinySeen(p.Form))shinyPass++;}
                if(a){alphaChecked++;if(e.GetIsSeenAlpha())alphaPass++;}
                status=ok?"FORM_AND_GENDER_REGISTERED":"FORM_FLAG_MISSING";
            }else if(save is SAV7b gg){
                bool partner=(p.Species==25&&p.Form==8)||(p.Species==133&&p.Form==1);
                int index=gg.Zukan.GetEntryIndex(p.Species,partner?(byte)0:p.Form);
                bool ok=gg.Zukan.GetSeen((ushort)(index+1),(p.Gender==1?1:0)+(p.IsShiny?2:0));
                formChecked++;if(ok)formPass++;if(p.IsShiny){shinyChecked++;if(ok)shinyPass++;}
                if(partner&&ok)shared++;
                status=ok?(partner?"SHARED_PARTNER_BASE_FORM_SEEN":"FORM_REGION_SEEN"):"FORM_REGION_MISSING_OR_SHARED";
            }else if(save is SAV8BS bs){
                bs.Zukan.GetGenderFlags(p.Species,out bool m,out bool f,out bool ms,out bool fs);
                bool gender=p.IsShiny?(p.Gender==0?ms:p.Gender==1?fs:ms&&fs):(p.Gender==0?m:p.Gender==1?f:m&&f);
                bool ok=gender;
                int fc=Zukan8b.GetFormCount(p.Species);
                if(fc>0&&p.Form<fc)ok&=bs.Zukan.GetHasFormFlag(p.Species,p.Form,p.IsShiny);
                formChecked++;if(ok)formPass++;if(p.IsShiny){shinyChecked++;if(ok)shinyPass++;}
                status=ok?(fc>0?"FORM_AND_COLOR_SEEN":"GENDER_COLOR_SPECIES_SEEN"):"FORM_OR_GENDER_FLAG_MISSING";
            }else if(save is SAV9SV sv){
                if(sv.Zukan.GetDexIndex(p.Species).Index==0){outside++;status="OUTSIDE_DEX_INDEX";}
                else {
                    bool ok,sh;
                    if(sv.Zukan.GetRevision()==(int)DexBlockMode9.Kitakami){
                        var e=sv.Zukan.DexKitakami.Get(p.Species);
                        ok=e.GetObtainedForm(p.Form)&&e.GetSeenForm(p.Form)&&e.GetIsGenderSeen(p.Gender);sh=e.GetIsModelSeen(true);
                    }else{
                        var e=sv.Zukan.DexPaldea.Get(p.Species);
                        ok=e.IsCaught&&e.GetIsFormSeen(p.Form)&&e.GetIsGenderSeen(p.Gender);sh=e.GetSeenIsShiny();
                    }
                    formChecked++;if(ok)formPass++;if(p.IsShiny){shinyChecked++;if(sh)shinyPass++;}
                    status=ok?"FORM_GENDER_SEEN":"FORM_OR_GENDER_FLAG_MISSING";
                }
            }else if(save is SAV8SWSH sw){
                if(!sw.Zukan.GetEntry(p.Species,out _)){outside++;status="OUTSIDE_DEX_INDEX";}
                else{formChecked++;byte dexForm=p.Form;
                    if(p.Species==(ushort)Species.Alcremie&&p is IFormArgument arg)dexForm=checked((byte)(7*p.Form+arg.FormArgument));
                    bool ok=sw.Zukan.GetSeenRegion(p.Species,dexForm,(p.Gender==1?1:0)+(p.IsShiny?2:0));if(ok)formPass++;if(p.IsShiny){shinyChecked++;if(ok)shinyPass++;}status=ok?"FORM_REGION_SEEN":"FORM_REGION_MISSING";}
            }
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.Gender}\t{p.IsShiny}\t{a}\t{valid}\t{s}\t{c}\t{status}");
        }
        var json=JsonSerializer.Serialize(new {version=save.Version.ToString(),occupied,legal,seen,caught,formChecked,formPass,shinyChecked,shinyPass,alphaChecked,alphaPass,outside,shared,unsupportedFormStorage,limitation="Read-only audit of occupied slots; no assertion of complete dex or research tasks. LA and LGPE shared form mappings may require review. ZA alpha and SV shiny flags are species-level. BDSP species without separate form flags are checked by gender/color."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}