using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

internal static class LASeedRefine
{
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static bool Better(PKM a,PKM b)=>a.IsShiny&&!b.IsShiny||a.IsShiny==b.IsShiny&&IV(a)>IV(b);
    // Fast prefilter mirrors the native generator's random-shiny and IV draws.
    // Final acceptance still uses the unmodified PKHeX generator and Verify.
    static bool SeedPass(ulong seed,in OverworldParam8a param,bool wantShiny,bool wantSix)
    {
        if(param.Shiny!=Shiny.Random)return true;
        var rng=new Xoroshiro128Plus(seed);
        _=rng.NextInt();uint tid=(uint)rng.NextInt(),pid=(uint)rng.NextInt();
        bool shiny=false;
        for(int i=1;i<param.RollCount;i++){
            shiny=ShinyUtil.GetShinyXor(pid,tid)<16;
            if(shiny)break;
            pid=(uint)rng.NextInt();
        }
        if(shiny!=wantShiny)return false;
        if(!wantSix)return true;
        int mask=0;
        for(int i=0;i<param.FlawlessIVs;i++){
            int k;do{k=(int)rng.NextInt(6);}while((mask&(1<<k))!=0);
            mask|=1<<k;
        }
        for(int i=0;i<6;i++)if((mask&(1<<i))==0&&rng.NextInt(32)!=31)return false;
        return true;
    }
    public static int Run(string path,string output,bool alpha,bool sixOnly=false)
    {
        var bytes=File.ReadAllBytes(path);
        var save=RealCarrier.Load(path);if(save.Version!=GameVersion.PLA)throw new IOException("LA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var copy=save.Clone();var slots=Enumerable.Range(0,save.SlotCount).ToArray();
        var prior=slots.ToDictionary(i=>i,i=>save.GetBoxSlotAtIndex(i));
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Hash(Stored(save.GetPartySlotAtIndex(i)))).ToArray();
        var changed=new Dictionary<int,PKM>();
        var proofs=new Dictionary<int,(OverworldParam8a Param,ulong Seed)>();var usedSeeds=new HashSet<ulong>();
        var inventory=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        int maxSeeds=int.TryParse(Environment.GetEnvironmentVariable("CBOX_LA_SEEDS"),out var ms)?Math.Clamp(ms,1000,20000000):(alpha?1500000:100000);
        using var seedlog=new StreamWriter(Path.Combine(output,"seed-proof.tsv"));seedlog.WriteLine("Slot\tSpecies\tForm\tAlpha\tShiny\tIVTotal\tEntitySeed\tRollCount\tFlawlessIVs\tGenderRatio\tEncounterLocation\tResult");
        long tries=0,fullGeneratorCalls=0;int evolutionGain=0,prefilterTests=0;int shinyGain=0,sixGain=0,attempted=0,failed=0,scopeSkipped=0,seedProven=0;
        var rejectionCounts=new Dictionary<string,int>();
        using var rejects=new StreamWriter(Path.Combine(output,"rejections.tsv"));
        rejects.WriteLine("Slot\tSpecies\tForm\tEncounterSpecies\tEncounterForm\tLocation\tSeed\tStage\tReason");
        int reverseTests=0;long reverseSamples=0;bool normalSix=sixOnly&&!alpha&&Environment.GetEnvironmentVariable("CBOX_LA_NORMAL6")=="1";bool reverseEnabled=(alpha||sixOnly)&&Environment.GetEnvironmentVariable("CBOX_LA_REVERSE")=="1";if(reverseEnabled)reverseTests=LAReverse6V.SelfTest();
        int budget=int.TryParse(Environment.GetEnvironmentVariable("CBOX_LA_BUDGET"),out int limit)?limit:312;
        using var log=new StreamWriter(Path.Combine(output,"refine.tsv"));log.WriteLine("Slot\tSpecies\tForm\tBeforeShiny\tBeforeIV\tAfterShiny\tAfterIV\tStatus");
        foreach(var (slot,old) in prior)
        {
            if(old.Species==0)continue;
            if(old is not PA8 pa||pa.IsAlpha!=alpha||!RealCarrier.Own(old,save)||!Valid(old))throw new IOException("Unexpected baseline entity");
            if(alpha||sixOnly?IV(old)==186:old.IsShiny)continue;
            if(sixOnly&&(normalSix?old.IsShiny:!old.IsShiny))continue;
            if(attempted>=budget)break;
            if(save.IsBoxSlotOverwriteProtected(slot))continue;
            attempted++;
            var enc=new LegalityAnalysis(old).EncounterOriginal;
            var tr=new SimpleTrainerInfo(GameVersion.PLA){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
            var criteria=EncounterCriteria.Unrestricted with {Shiny=(alpha||normalSix)&&!old.IsShiny?Shiny.Never:Shiny.Always};
            if(alpha||sixOnly)criteria=criteria with {IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
            var templates=new List<EncounterSlot8a>();
            if(enc is EncounterSlot8a current&&current.IsAlpha==alpha)templates.Add(current);
            // Alternate exact native sources are needed when the original encounter is locked or static.
            {
                foreach(byte gender in new byte[]{0,1,2})
                {
                    var probe=save.BlankPKM;probe.Species=old.Species;probe.Form=old.Form;probe.CurrentLevel=old.CurrentLevel;probe.Gender=gender;
                    templates.AddRange(EncounterMovesetGenerator.GenerateEncounters(probe,tr,Array.Empty<ushort>(),GameVersion.PLA)
                        .OfType<EncounterSlot8a>().Where(e=>e.IsAlpha==alpha&&e.LevelMin<=old.CurrentLevel));
                }
            }
            bool expanded=Environment.GetEnvironmentVariable("CBOX_LA_EXPANDED")=="1";
            var ordered=templates.Distinct().OrderByDescending(e=>expanded&&Equals(e,enc))
                .ThenByDescending(e=>expanded&&e.Species==old.Species&&e.Form==old.Form&&e.Type.ToString()=="Standard")
                .ThenByDescending(e=>e.FlawlessIVCount)
                .ThenByDescending(e=>e.Type.ToString()=="MassOutbreakRegular"?32:e.Type.ToString()=="MassOutbreakMassive"?19:7)
                .ThenByDescending(e=>e.Species==old.Species&&e.Form==old.Form)
                .GroupBy(e=>expanded?(e.Species,e.Form,e.Type,e.Gender,e.FlawlessIVCount,e.Location,e.LevelMin,e.LevelMax):(e.Species,e.Form,e.Type,e.Gender,e.FlawlessIVCount,(ushort)0,(byte)0,(byte)0)).Select(g=>g.First()).Take(expanded?12:4).ToArray();
            if(ordered.Length==0){scopeSkipped++;log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{old.IsShiny}\t{IV(old)}\t{old.IsShiny}\t{IV(old)}\tNO_WILD_TEMPLATE");continue;}
            void Reject(string stage,string reason,EncounterSlot8a e,ulong seed=0){rejectionCounts[stage]=rejectionCounts.GetValueOrDefault(stage)+1;if(rejectionCounts[stage]<=100)rejects.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{e.Species}\t{e.Form}\t{e.Location}\t{seed:X16}\t{stage}\t{reason.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ')}");}
            PKM best=old;OverworldParam8a proofParam=default;ulong proofSeed=0;ushort proofLoc=0;
            foreach(var e in ordered)
            {
                try
                {
                    PA8 p=Equals(e,enc)?(PA8)old.Clone():e.ConvertToPKM(tr,EncounterCriteria.Unrestricted);
                    if(p.IsAlpha!=alpha||p.CurrentLevel>old.CurrentLevel){Reject("TEMPLATE_BASE","Alpha or level mismatch",e);continue;}
                    bool evolve=p.Species!=old.Species||p.Form!=old.Form;
                    var origin=p.Clone();
                    var type=e.Type.ToString();byte rolls=(byte)(7+(type=="MassOutbreakMassive"?12:type=="MassOutbreakRegular"?25:0));
                    byte ratio=e.Gender switch {Gender.Male=>PersonalInfo.RatioMagicMale,Gender.Female=>PersonalInfo.RatioMagicFemale,_=>PersonalTable.LA[e.Species,e.Form].Gender};
                    var param=new OverworldParam8a(alpha,ratio,e.FlawlessIVCount,rolls,e.Shiny);
                    // Generate actual entity seeds from a deterministic stream; no direct IV/PID assignment.
                    var stream=new Xoroshiro128Plus(Util.Rand.Rand64());
                    // Deterministic equivalence sample for the prefilter before using it.
                    var tester=new Xoroshiro128Plus(0x18273645UL);
                    for(int ti=0;ti<64;ti++){ulong ss=tester.Next();var tmp=(PA8)origin.Clone();bool expected=Overworld8aRNG.TryApplyFromSeed(tmp,criteria,param,ss);bool actual=SeedPass(ss,param,criteria.Shiny!=Shiny.Never,alpha||sixOnly);if(param.Shiny==Shiny.Random&&expected!=actual)throw new InvalidOperationException("Prefilter mismatch");prefilterTests++;}
                    int cap=maxSeeds/ordered.Length;
                    for(int j=0;j<cap;j++)
                    {
                        ulong entitySeed=stream.Next();
                        if(reverseEnabled&&param.FlawlessIVs<6&&param.Shiny==Shiny.Random&&param.RollCount>1){
                            int count=6-param.FlawlessIVs;
                            int extra=param.FlawlessIVs==0?0:param.FlawlessIVs+(j/Math.Max(1,param.RollCount-1))%12;
                            int first=(criteria.Shiny==Shiny.Never?param.RollCount+2:3+j%(param.RollCount-1))+extra;
                            if(!LAReverse6V.TrySample(first,entitySeed,out entitySeed,count))continue;reverseSamples++;
                        }
                        tries++;
                        if(!SeedPass(entitySeed,param,criteria.Shiny!=Shiny.Never,alpha||sixOnly))continue;
                        fullGeneratorCalls++;
                        p=(PA8)origin.Clone();
                        if(!Overworld8aRNG.TryApplyFromSeed(p,criteria,param,entitySeed)){Reject("GENERATE","Native generator rejected prefilter hit",e,entitySeed);continue;}
                        if(!Overworld8aRNG.Verify(p,entitySeed,param)){Reject("VERIFY_BEFORE","Native verification failed before evolution",e,entitySeed);continue;}
                        if(evolve){
                            p.Species=old.Species;p.Form=old.Form;p.CurrentLevel=old.CurrentLevel;
                            p.Nickname=SpeciesName.GetSpeciesNameGeneration(p.Species,p.Language,p.Generation);p.IsNicknamed=false;
                            p.RefreshAbility(p.AbilityNumber==4?2:p.AbilityNumber==2?1:0);
                            if(p is IFormArgument fa&&old is IFormArgument sa)fa.FormArgument=sa.FormArgument;
                            p.ResetHeight();p.ResetWeight();p.SetMoveset();p.HealPP();
                        }
                        if(!Better(p,old)||usedSeeds.Contains(entitySeed)||(alpha||sixOnly)&&(p.IsShiny!=old.IsShiny||IV(p)!=186)||!alpha&&!normalSix&&!p.IsShiny){Reject("QUALITY",$"Shiny={p.IsShiny}, IV={IV(p)}",e,entitySeed);continue;}
                        p.Scale=p.HeightScalar;p.StatAlignment=old.StatAlignment;
                        if(p is IGanbaru g)
                        {
                            g.GV_HP=(byte)(10-GanbaruExtensions.GetBias(p.IV_HP));g.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(p.IV_ATK));g.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(p.IV_DEF));g.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPA));g.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPD));g.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(p.IV_SPE));
                        }
                        p.CurrentLevel=old.CurrentLevel;p.ResetPartyStats();p.RefreshChecksum();
                        if(!RealCarrier.Own(p,save)){Reject("OWN_ID","Trainer mismatch",e,entitySeed);continue;} var la=new LegalityAnalysis(p);
                        if(expanded&&!la.Valid){
                            var q=(PA8)p.Clone();q.Move1=old.Move1;q.Move2=old.Move2;q.Move3=old.Move3;q.Move4=old.Move4;q.HealPP();q.ResetPartyStats();q.RefreshChecksum();
                            var qa=new LegalityAnalysis(q);
                            if(qa.Valid){p=q;la=qa;}
                            else {
                                q=(PA8)p.Clone();q.SetMoveset();q.HealPP();q.ResetPartyStats();q.RefreshChecksum();qa=new LegalityAnalysis(q);
                                if(qa.Valid){p=q;la=qa;}
                            }
                        }
                        if(!p.ChecksumValid||!la.Valid){Reject("LEGALITY",la.Report(),e,entitySeed);continue;} if(la.EncounterOriginal is not EncounterSlot8a matched||matched.IsAlpha!=alpha){Reject("ENCOUNTER","Not a matching native wild alpha scope",e,entitySeed);continue;}
                        var matchedType=matched.Type.ToString();
                        byte matchedRolls=(byte)(7+(matchedType=="MassOutbreakMassive"?12:matchedType=="MassOutbreakRegular"?25:0));
                        byte matchedRatio=matched.Gender switch {Gender.Male=>PersonalInfo.RatioMagicMale,Gender.Female=>PersonalInfo.RatioMagicFemale,_=>PersonalTable.LA[matched.Species,matched.Form].Gender};
                        var matchedParam=new OverworldParam8a(alpha,matchedRatio,matched.FlawlessIVCount,matchedRolls,matched.Shiny);
                        if(!Overworld8aRNG.Verify(p,entitySeed,param)||!Overworld8aRNG.Verify(p,entitySeed,matchedParam)){Reject("MATCHED_SEED_VERIFY",$"Original {e.Species}/{e.Form}/{e.Type}; matched {matched.Species}/{matched.Form}/{matched.Type}; flawless {param.FlawlessIVs}/{matchedParam.FlawlessIVs}; rolls {param.RollCount}/{matchedParam.RollCount}; levels {e.LevelMin}-{e.LevelMax}/{matched.LevelMin}-{matched.LevelMax}",e,entitySeed);continue;}
                        best=p.Clone();proofParam=matchedParam;proofSeed=entitySeed;proofLoc=matched.Location;if(evolve)evolutionGain++;break;
                    }
                    if(!ReferenceEquals(best,old))break;
                }
                catch(Exception ex){if(ex is InvalidOperationException && ex.Message=="Prefilter mismatch")throw;Reject("EXCEPTION",ex.GetType().Name+": "+ex.Message,e);}
            }
            if(ReferenceEquals(best,old)){failed++;log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{old.IsShiny}\t{IV(old)}\t{old.IsShiny}\t{IV(old)}\tNO_IMPROVEMENT");continue;}
            var scratch=copy.Clone();
            scratch.SetBoxSlotAtIndex(best.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
            var back=scratch.GetBoxSlotAtIndex(slot);
            if(!Valid(back)||!RealCarrier.Own(back,save)||back.Species!=old.Species||back.Form!=old.Form||back is not PA8 ba||ba.IsAlpha!=alpha||!Better(back,old)){failed++;continue;}
            copy=scratch;changed[slot]=back;
            if(back.IsShiny&&!old.IsShiny)shinyGain++;
            if(IV(back)==186&&IV(old)!=186)sixGain++;
            if(!Overworld8aRNG.Verify(back,proofSeed,proofParam))throw new IOException("Seed mismatch after import");
            proofs[slot]=(proofParam,proofSeed);usedSeeds.Add(proofSeed);seedProven++;
            seedlog.WriteLine($"{slot}\t{back.Species}\t{back.Form}\t{alpha}\t{back.IsShiny}\t{IV(back)}\t{proofSeed:X16}\t{proofParam.RollCount}\t{proofParam.FlawlessIVs}\t{proofParam.GenderRatio}\t{proofLoc}\tENTITY_RNG_VERIFIED");
            log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{old.IsShiny}\t{IV(old)}\t{back.IsShiny}\t{IV(back)}\tIMPROVED");
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||!Enumerable.Range(0,read.PartyCount).Select(i=>Hash(Stored(read.GetPartySlotAtIndex(i)))).SequenceEqual(party))throw new IOException("Identity/party");
        var final=new List<PKM>();
        foreach(var (slot,old) in prior)
        {
            var pk=read.GetBoxSlotAtIndex(slot);var want=changed.GetValueOrDefault(slot)??old;
            if(!Stored(pk).SequenceEqual(Stored(want)))throw new IOException("Slot mismatch "+slot);
            if(proofs.TryGetValue(slot,out var proof)&&!Overworld8aRNG.Verify(pk,proof.Seed,proof.Param))throw new IOException("Seed readback mismatch "+slot);
            if(pk.Species!=0){if(!Valid(pk)||!RealCarrier.Own(pk,save)||pk is not PA8 a||a.IsAlpha!=alpha)throw new IOException("Final slot invalid");final.Add(pk);}
        }
        if(!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(inventory))throw new IOException("Inventory changed");
        if(!File.ReadAllBytes(path).SequenceEqual(bytes))throw new IOException("Original modified");
        File.WriteAllBytes(Path.Combine(output,"main"),data);
        var summary=new {alpha,sixOnly,maxSeeds,attempted,tries,fullGeneratorCalls,prefilterTests,evolutionGain,changed=changed.Count,shinyGain,sixGain,failed,scopeSkipped,seedProven,normalSix,reverseEnabled,reverseTests,reverseSamples,rejectionCounts,occupied=final.Count,shiny=final.Count(p=>p.IsShiny),true6v=final.Count(p=>IV(p)==186),shiny6v=final.Count(p=>p.IsShiny&&IV(p)==186),readback=final.Count,original_unchanged=true,limitation="Bounded wild entity-seed generation verified by Overworld8aRNG.Verify before and after serialized save readback. Assumes achievable max dex/charm rolls. Does not prove group/slot/alpha-move seed or current playthrough progress. Shiny priority may reduce IV on newly shiny non-alpha. No complete lock/dex claim."};
        var json=JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}
