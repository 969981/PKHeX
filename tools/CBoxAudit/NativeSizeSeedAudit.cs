using PKHeX.Core;
using System.Text.Json;
internal static class NativeSizeSeedAudit
{
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    static bool Same(PKM p,PKM old)=>p.Species==old.Species&&p.Form==old.Form&&p.Gender==old.Gender&&p.IsShiny==old.IsShiny&&p.IVTotal==old.IVTotal&&p.CurrentLevel==old.CurrentLevel&&p.ID32==old.ID32&&p.OriginalTrainerName==old.OriginalTrainerName&&p.OriginalTrainerGender==old.OriginalTrainerGender&&p.Language==old.Language&&p.Version==old.Version&&p.Ability==old.Ability&&p.AbilityNumber==old.AbilityNumber&&p.Move1==old.Move1&&p.Move2==old.Move2&&p.Move3==old.Move3&&p.Move4==old.Move4&&p.EVTotal==old.EVTotal&&p.StatAlignment==old.StatAlignment;
    public static int Run(string path,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);
        if(save.Version is not (GameVersion.PLA or GameVersion.ZA))throw new IOException("LA/ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        bool joint=Environment.GetEnvironmentVariable("CBOX_SIZE_JOINT")=="1";int cap=int.TryParse(Environment.GetEnvironmentVariable("CBOX_SIZE_SEEDS"),out var n)?Math.Clamp(n,1000,2000000):20000;
        int limit=int.TryParse(Environment.GetEnvironmentVariable("CBOX_SIZE_TARGETS"),out var lim)?Math.Clamp(lim,1,745):745;
        var selected=Environment.GetEnvironmentVariable("CBOX_SIZE_SLOTS")?.Split(',',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToHashSet();
        var histogram=new long[256];var rejects=new Dictionary<string,int>();
        using var detail=new StreamWriter(Path.Combine(output,"max-hits.tsv"));detail.WriteLine("Slot\tSpecies\tSeed\tCorrelation\tOldGender\tNewGender\tOldAbility\tNewAbility\tOldSlot\tNewSlot\tPreserved\tSeedVerified\tLegal\tSameEncounter\tReport");
        int occupied=0,targets=0,unsupported=0,fixedIV=0,fixedSource=0,fullHits=0,maxHits=0,verified=0,model=0,failed=0;
        long trials=0;var used=new HashSet<ulong>();
        var excluded=Environment.GetEnvironmentVariable("CBOX_SIZE_EXCLUDED_SEEDS");
        if(!string.IsNullOrEmpty(excluded))foreach(var line in File.ReadLines(excluded)){if(!string.IsNullOrWhiteSpace(line))used.Add(Convert.ToUInt64(line.Trim(),16));}
        int excludedCount=used.Count;
        ulong salt=ulong.TryParse(Environment.GetEnvironmentVariable("CBOX_SIZE_SALT"),out var saltValue)?saltValue:0;
        using var log=new StreamWriter(Path.Combine(output,"native-size.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tShiny\tIV\tScaleBefore\tSource\tCorrelation\tAttempts\tSeed\tScaleAfter\tStatus\tReason");
        for(int i=0;i<save.SlotCount;i++){
            var old=save.GetBoxSlotAtIndex(i);if(old.Species==0)continue;occupied++;
            var la=new LegalityAnalysis(old);if(!old.ChecksumValid||!la.Valid||old is not IScaledSize3 size||old is IAlphaReadOnly {IsAlpha:true})throw new IOException("Unexpected baseline");
            var e=la.EncounterOriginal;
            void Log(string status,string why,string correlation="",int attempts=0,ulong seed=0,int after=0)=>log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.IsShiny}\t{old.IVTotal}\t{size.Scale}\t{e.GetType().Name}\t{correlation}\t{attempts}\t{(seed==0?"":seed.ToString("X16"))}\t{after}\t{status}\t{Clean(why)}");
            if(size.Scale==255||selected is not null&&!selected.Contains(i))continue;
            if(e is MysteryGift or IFixedTrainer {IsFixedTrainer:true}||old is IHomeTrack {HasTracker:true}){fixedSource++;Log("PRESERVED","Fixed gift or existing HOME identity");continue;}
            if(old.IVTotal!=186){fixedIV++;Log("PRESERVED","Non-6V baseline; retain fixed IV and hyper-training");continue;}
            if(targets>=limit)continue;
            if(e is not (EncounterSlot8a or EncounterSlot9a or EncounterStatic9a or EncounterGift9a)){unsupported++;Log("UNSUPPORTED","Native generator not implemented for this encounter");continue;}
            targets++;
            var crit=EncounterCriteria.Unrestricted with {Shiny=old.IsShiny?Shiny.Always:Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
            var stream=new Xoroshiro128Plus((0xA3155EEDUL+(ulong)i)^salt);
            int attempts=0;bool success=false;string why="No matching candidate in budget";
            if(old is PA8 origin&&e is EncounterSlot8a wild){
                byte rolls=(byte)(7+(wild.Type.ToString()=="MassOutbreakMassive"?12:wild.Type.ToString()=="MassOutbreakRegular"?25:0));
                byte ratio=wild.Gender switch{Gender.Male=>PersonalInfo.RatioMagicMale,Gender.Female=>PersonalInfo.RatioMagicFemale,_=>PersonalTable.LA[wild.Species,wild.Form].Gender};
                var param=new OverworldParam8a(false,ratio,wild.FlawlessIVCount,rolls,wild.Shiny);
                var p=(PA8)origin.Clone();
                for(int j=0;j<cap;j++){
                    ulong seed=stream.Next();int first=(old.IsShiny?3+j%Math.Max(1,rolls-1):rolls+2);
                    if(param.FlawlessIVs<6&&param.Shiny==Shiny.Random){
                        int extra=param.FlawlessIVs==0?0:param.FlawlessIVs+(j/Math.Max(1,rolls-1))%12;
                        if(joint){
                            int ivStart=first+extra,count=6-param.FlawlessIVs;
                            // Ability draw, optional gender draw and nature draw; rejection shifts are sampled.
                            int genderDraw=ratio is PersonalInfo.RatioMagicGenderless or PersonalInfo.RatioMagicFemale or PersonalInfo.RatioMagicMale?0:1;
                            int shift=(int)((seed>>8)&3);int carry=(int)(seed&7);
                            if(!MaxSizeConstraint.TrySample(ivStart,count,ivStart+count+2+genderDraw+shift,carry,seed,out seed))continue;
                        }else if(!LAReverse6V.TrySample(first+extra,seed,out seed,6-param.FlawlessIVs))continue;
                    }
                    trials++;attempts++;
                    if(!Overworld8aRNG.TryApplyFromSeed(p,crit,param,seed)||p.IVTotal!=186||p.IsShiny!=old.IsShiny)continue;fullHits++;
                    histogram[p.HeightScalar]++;if(p.HeightScalar!=255)continue;maxHits++;
                    p.Scale=p.HeightScalar;p.ResetHeight();p.ResetWeight();p.StatAlignment=origin.StatAlignment;p.ResetPartyStats();p.RefreshChecksum();
                    var check=new LegalityAnalysis(p);bool preserved=Same(p,old)&&!p.IsAlpha,seedOK=Overworld8aRNG.Verify(p,seed,param),sameEncounter=Equals(e,check.EncounterOriginal);
                    detail.WriteLine($"{i}\t{p.Species}\t{seed:X16}\t{"Overworld8a"}\t{old.Gender}\t{p.Gender}\t{old.Ability}\t{p.Ability}\t{old.AbilityNumber}\t{p.AbilityNumber}\t{preserved}\t{seedOK}\t{check.Valid}\t{sameEncounter}\t{Clean(check.Report())}");
                    if(!preserved||!seedOK||!check.Valid||!sameEncounter||!used.Add(seed)){why=$"Preserved={preserved}; Seed={seedOK}; Legal={check.Valid}; Encounter={sameEncounter}";rejects[why]=rejects.GetValueOrDefault(why)+1;continue;}
                    verified++;success=true;Log("ENTITY_SEED_VERIFIED","Native height scalar maximum; weight not constrained","Overworld8a",attempts,seed,p.Scale);break;
                }
            }else if(old is PA9 za&&e is EncounterSlot9a or EncounterStatic9a or EncounterGift9a){
                var pi=PersonalTable.ZA[e.Species,e.Form];
                var param=e switch{EncounterSlot9a x=>x.GetParams(pi,old.IsShiny,old.IsShiny),EncounterStatic9a x=>x.GetParams(pi,old.IsShiny,old.IsShiny),EncounterGift9a x=>x.GetParams(pi),_=>throw new IOException("Unsupported")};
                var p=(PA9)za.Clone();
                for(int j=0;j<cap;j++){
                    ulong seed=stream.Next();
                    if(param.Correlation==LumioseCorrelation.Normal&&!param.IVs.IsSpecified&&param.FlawlessIVs<6){
                        int first=3;if(param.Shiny==Shiny.Random)first+=old.IsShiny?j%param.RollCount:param.RollCount-1;
                        int extra=param.FlawlessIVs==0?0:param.FlawlessIVs+(j/Math.Max(1,(int)param.RollCount))%12;
                        if(joint&&param.SizeType==SizeType9.RANDOM){
                            int count=6-param.FlawlessIVs,ivStart=first+extra;
                            int abilityDraw=param.Ability is AbilityPermission.Any12 or AbilityPermission.Any12H?1:0;
                            int genderDraw=param.GenderRatio is PersonalInfo.RatioMagicGenderless or PersonalInfo.RatioMagicFemale or PersonalInfo.RatioMagicMale?0:1;
                            int natureDraw=param.Nature.IsFixed?0:1;
                            int shift=(int)((seed>>8)&3),carry=(int)(seed&7);
                            if(!MaxSizeConstraint.TrySample(ivStart,count,ivStart+count+abilityDraw+genderDraw+natureDraw+shift,carry,seed,out seed))continue;
                        }else if(!LAReverse6V.TrySample(first+extra,seed,out seed,6-param.FlawlessIVs))continue;
                    }
                    trials++;attempts++;
                    if(!LumioseRNG.GenerateData(p,param,crit,seed)||p.IVTotal!=186||p.IsShiny!=old.IsShiny)continue;fullHits++;
                    histogram[p.Scale]++;if(p.Scale!=255)continue;maxHits++;
                    // Retain the already legal evolved ability only when the native slot agrees.
// Verify() and exact encounter matching remain mandatory.
if(p.AbilityNumber==za.AbilityNumber)p.Ability=za.Ability;
p.StatAlignment=za.StatAlignment;p.ResetPartyStats();p.RefreshChecksum();
                    var check=new LegalityAnalysis(p);bool preserved=Same(p,old)&&!p.IsAlpha,seedOK=LumioseRNG.Verify(p,param,seed),sameEncounter=Equals(e,check.EncounterOriginal);
                    detail.WriteLine($"{i}\t{p.Species}\t{seed:X16}\t{param.Correlation}\t{old.Gender}\t{p.Gender}\t{old.Ability}\t{p.Ability}\t{old.AbilityNumber}\t{p.AbilityNumber}\t{preserved}\t{seedOK}\t{check.Valid}\t{sameEncounter}\t{Clean(check.Report())}");
                    if(!preserved||!seedOK||!check.Valid||!sameEncounter||!used.Add(seed)){why=$"Preserved={preserved}; Seed={seedOK}; Legal={check.Valid}; Encounter={sameEncounter}";rejects[why]=rejects.GetValueOrDefault(why)+1;continue;}
                    bool independent=param.Correlation==LumioseCorrelation.ReApplyIVs;if(independent)model++;else verified++;
                    success=true;Log(independent?"INDEPENDENT_IV_MODEL":"ENTITY_SEED_VERIFIED","Native scale maximum; original encounter preserved",param.Correlation.ToString(),attempts,seed,p.Scale);break;
                }
            }
            if(!success){failed++;Log("UNRESOLVED",why,"",attempts);}
        }
        if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Original modified");
        var summary=JsonSerializer.Serialize(new{occupied,cap,limit,joint,excludedCount,salt,targets,unsupported,fixedIV,fixedSource,trials,fullHits,maxHits,verified,model,failed,histogram,rejects,limitation="Read-only bounded native entity seed search. LA scale mirrors generated height; ZA scale is generated. Gender, ability, moves, IV total, alignment and encounter preserved. Native nature, PID, EC and size may differ in candidates. Independent IV model not a full IV seed proof. No writes, no HOME or gameplay proof."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),summary);Console.WriteLine(summary);return 0;
    }
}