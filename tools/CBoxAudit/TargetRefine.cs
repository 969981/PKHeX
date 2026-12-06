using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class TargetRefine
{
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static bool Alpha(PKM p)=>p is IAlphaReadOnly {IsAlpha:true};
    static int Compare(PKM a,PKM b)=>(a.IsShiny,IV(a)).CompareTo((b.IsShiny,IV(b)));
    static bool Identity(PKM p,SaveFile save,bool special)
    {
        if(RealCarrier.Own(p,save))return true;
        return special&&(p.Species is 670 or 801)&&p.CurrentHandler==1&&p.HandlingTrainerName==save.OT&&p.HandlingTrainerGender==save.Gender&&new LegalityAnalysis(p).EncounterOriginal is EncounterGift9a {IsFixedTrainer:true};
    }
    static void RepairZA(PA9 p)
    {
        if(p.Species==(ushort)Species.Genesect)p.HeldItem=FormItem.GetItemGenesect(p.Form);
        if(p.Species==(ushort)Species.Keldeo&&p.Form==1&&!p.HasMove((int)Move.SecretSword))p.Move1=(ushort)Move.SecretSword;
        p.SetPlusFlags(p.PersonalInfo,PlusRecordApplicatorOption.LegalCurrentTM);
        p.HealPP();p.ResetPartyStats();p.RefreshChecksum();
    }
    public static int Run(string path,string output,bool alpha,bool gaps=false,bool special=false)
    {
        var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);
        if(save.Version is not (GameVersion.PLA or GameVersion.ZA))throw new IOException("LA/ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).ToDictionary(i=>i,i=>save.GetBoxSlotAtIndex(i));
        var present=prior.Where(x=>x.Value.Species!=0).ToDictionary(x=>(x.Value.Species,x.Value.Form),x=>x.Key);
        if(present.Values.Any(i=>Alpha(prior[i])!=alpha||!Identity(prior[i],save,special)||!Valid(prior[i])))throw new IOException("Baseline invalid");
        var empty=new Queue<int>(prior.Where(x=>x.Value.Species==0&&!save.IsBoxSlotOverwriteProtected(x.Key)).Select(x=>x.Key));
        var changed=new Dictionary<int,PKM>();var inventory=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Convert.ToHexString(SHA256.HashData(Stored(save.GetPartySlotAtIndex(i))))).ToArray();
        var targets=new List<(ushort,byte)>();
        if(special&&save.Version==GameVersion.ZA&&!alpha){
            foreach(var k in new (ushort,byte)[]{(647,1),(649,1),(649,2),(649,3),(649,4),(666,8),(670,5),(718,3),(720,1),(801,0)})if(!present.ContainsKey(k))targets.Add(k);
        }else if(save.Version==GameVersion.PLA&&!alpha){
            foreach(ushort s in new ushort[]{94,267,269,282,400,432,434})targets.Add((s,0));
            for(ushort s=1;s<=save.MaxSpeciesID;s++)if(save.Personal.IsSpeciesInGame(s))
                for(byte f=0;f<save.Personal[s].FormCount;f++)if(save.Personal.IsPresentInGame(s,f)&&!FormInfo.IsLordForm(s,f,save.Context)&&!FormInfo.IsBattleOnlyForm(s,f,save.Generation)&&!FormInfo.IsFusedForm(s,f,save.Generation)&&!present.ContainsKey((s,f)))targets.Add((s,f));
        }else if(save.Version==GameVersion.ZA&&gaps){
            for(ushort s=1;s<=save.MaxSpeciesID;s++)if(save.Personal.IsSpeciesInGame(s))
                for(byte f=0;f<save.Personal[s].FormCount;f++)if(save.Personal.IsPresentInGame(s,f)&&!FormInfo.IsLordForm(s,f,save.Context)&&!FormInfo.IsBattleOnlyForm(s,f,save.Generation)&&!FormInfo.IsFusedForm(s,f,save.Generation)&&!present.ContainsKey((s,f)))targets.Add((s,f));
            if(!alpha)targets.AddRange(present.Where(x=>!prior[x.Value].IsShiny).Select(x=>x.Key));
        }else if(save.Version==GameVersion.ZA&&alpha)targets.AddRange(present.Where(x=>IV(prior[x.Value])!=186).Select(x=>x.Key));
        else throw new IOException("Unsupported refinement mode");
        int trials=0,added=0,shinyGain=0,sixGain=0,fail=0;
        using var log=new StreamWriter(Path.Combine(output,"targets.tsv"));
        log.WriteLine("Species\tForm\tPriorShiny\tPriorIV\tTemplates\tAttempts\tResult\tNewShiny\tNewIV\tLevel\tOriginType\tReason");
        var tr=new SimpleTrainerInfo(save.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
        int budget=int.TryParse(Environment.GetEnvironmentVariable("CBOX_ZA_GAP_BUDGET"),out var lim)?Math.Clamp(lim,1,490):490;
        int processed=0;
        foreach(var (s,f) in targets.Distinct().Take(budget))
        {
            processed++;
            bool exists=present.TryGetValue((s,f),out int slot);PKM? old=exists?prior[slot]:null;
            if(exists&&save.IsBoxSlotOverwriteProtected(slot))continue;
            var encs=new[]{(byte)0,(byte)1,(byte)2}.SelectMany(g=>{
                var q=save.BlankPKM;q.Species=s;q.Form=f;q.Gender=g;q.CurrentLevel=100;
                return EncounterMovesetGenerator.GenerateEncounters(q,tr,Array.Empty<ushort>(),save.Version).ToArray();
            }).Where(e=>e.Context==save.Context&&e is not MysteryGift && (e is not IFixedTrainer {IsFixedTrainer:true}||special&&s is 670 or 801) && (e is IAlphaReadOnly a?a.IsAlpha==alpha:!alpha)).Distinct()
              .OrderByDescending(e=>e.Species==s&&e.Form==f).ThenByDescending(e=>e is IFlawlessIVCount v?v.FlawlessIVCount:0)
              .GroupBy(e=>(e.GetType(),e.Species,e.Form,e.Shiny,e.LevelMin)).Select(x=>x.First()).Take(gaps?8:20).ToArray();
            PKM? best=null;int attempts=0;var reasons=new HashSet<string>();
            using var trace=new StreamWriter(Path.Combine(output,$"trace-{s}-{f}.tsv"));
            trace.WriteLine("Stage\tEncounter\tOriginSpecies\tOriginForm\tEntitySpecies\tEntityForm\tLevel\tMetLevel\tShiny\tResult");
            void Trace(string stage,IEncounterTemplate e,PKM p,string result)=>trace.WriteLine($"{stage}\t{e.GetType().Name}\t{e.Species}\t{e.Form}\t{p.Species}\t{p.Form}\t{p.CurrentLevel}\t{p.MetLevel}\t{p.IsShiny}\t{result.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ')}");
            foreach(bool want in old is not null?new[]{true}:new[]{true,false})
            {
                if(best?.IsShiny==true)break;
                foreach(var e in encs.Where(e=>want?e.Shiny!=Shiny.Never:!e.Shiny.IsShiny()))
                {
                    if(e is not IEncounterConvertible conv)continue;
                    var crit=EncounterCriteria.Unrestricted with {Shiny=want?Shiny.Always:Shiny.Never};
                    var strict=crit with {IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
                    foreach(var c in save.Version==GameVersion.ZA&&!gaps?new[]{strict}:new[]{crit})
                    {
                        attempts++;trials++;
                        try{
                            var p=conv.ConvertToPKM(tr,c);
                            if(special)Trace("ORIGIN",e,p,new LegalityAnalysis(p).Report());
                            if(p.IsEgg||p.GetType()!=save.PKMType||p.IsShiny!=want||Alpha(p)!=alpha||!(RealCarrier.Own(p,save)||special&&s is 670 or 801&&e is EncounterGift9a {IsFixedTrainer:true})){reasons.Add("GENERATION_MISMATCH");continue;}
                            if(p.Species!=s||p.Form!=f){
                                p.Species=s;p.Form=f;p.CurrentLevel=100;
                                p.Nickname=SpeciesName.GetSpeciesNameGeneration(s,p.Language,p.Generation);p.IsNicknamed=false;
                                // ZA native gift Spewpa Form 8 retains its encounter ability through evolution.
                                // Scope to the proven native template; all other paths remain unchanged.
                                if (!(p is PA9 && s == 666 && f == 8 && e is EncounterGift9a { Species: 665, Form: 8, Location: 30029 }))
                                    p.RefreshAbility(p.AbilityNumber==4?2:p.AbilityNumber==2?1:0);
                                if(old is IFormArgument oa&&p is IFormArgument pa)pa.FormArgument=oa.FormArgument;
                                p.SetMoveset();p.HealPP();
                            }
                            if(p is PA8 la){la.ResetHeight();la.ResetWeight();}
                            if(special&&p is PA9 za){if(e is EncounterGift9a {IsFixedTrainer:true})za.UpdateHandler(tr);RepairZA(za);}
                            p.ResetPartyStats();p.RefreshChecksum();
                            if(special)Trace("EVOLVED",e,p,new LegalityAnalysis(p).Report());
                            if(!Valid(p)||!Equals(e,new LegalityAnalysis(p).EncounterOriginal)){reasons.Add(new LegalityAnalysis(p).Report().Replace('\t',' ').Replace('\n',' ').Replace('\r',' '));continue;}
                            // Keep original level when lawful; otherwise use smallest tested lawful level.
                            int start=Math.Max(p.MetLevel,old?.CurrentLevel??p.MetLevel);
                            if(start<p.CurrentLevel)for(int lv=start;lv<p.CurrentLevel;lv++){
                                var q=p.Clone();q.CurrentLevel=(byte)lv;if(special&&q is PA9 z)RepairZA(z);q.ResetPartyStats();q.RefreshChecksum();
                                if(Valid(q)&&Equals(e,new LegalityAnalysis(q).EncounterOriginal)){p=q;break;}
                            }
                            if(p is IGanbaru g){
                                var q=p.Clone();var gg=(IGanbaru)q;
                                gg.GV_HP=(byte)(10-GanbaruExtensions.GetBias(q.IV_HP));gg.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(q.IV_ATK));gg.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(q.IV_DEF));gg.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPA));gg.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPD));gg.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPE));q.ResetPartyStats();q.RefreshChecksum();if(Valid(q))p=q;
                            }
                            if(old is not null&&Compare(p,old)<=0)continue;
                            if(save.Version==GameVersion.ZA&&!gaps&&IV(p)!=186)continue;
                            if(best is null||Compare(p,best)>0)best=p;
                            if(best.IsShiny&&(gaps||save.Version==GameVersion.PLA||IV(best)==186))break;
                        }catch(Exception ex){reasons.Add(ex.GetType().Name);}
                    }
                    if(best?.IsShiny==true&&(gaps||save.Version==GameVersion.PLA||IV(best)==186))break;
                }
            }
            if(best is null||(!exists&&empty.Count==0)){fail++;log.WriteLine($"{s}\t{f}\t{old?.IsShiny}\t{(old is null?0:IV(old))}\t{encs.Length}\t{attempts}\tUNRESOLVED\t\t\t\t\t{string.Join(" | ",reasons.Take(5))}");continue;}
            int dest=exists?slot:empty.Peek();
            var scratch=copy.Clone();
            scratch.SetBoxSlotAtIndex(best.Clone(),dest,EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex));
            var back=scratch.GetBoxSlotAtIndex(dest);
            if(!Valid(back)||!Identity(back,save,special)||back.Species!=s||back.Form!=f||Alpha(back)!=alpha||back.IsShiny!=best.IsShiny||IV(back)!=IV(best)){fail++;continue;}
            copy=scratch;changed[dest]=back;if(!exists){empty.Dequeue();added++;}
            if(back.IsShiny&&(old is null||!old.IsShiny))shinyGain++;if(IV(back)==186&&(old is null||IV(old)!=186))sixGain++;
            log.WriteLine($"{s}\t{f}\t{old?.IsShiny}\t{(old is null?0:IV(old))}\t{encs.Length}\t{attempts}\t{(exists?"IMPROVED":"ADDED")}\t{back.IsShiny}\t{IV(back)}\t{back.CurrentLevel}\t{new LegalityAnalysis(back).EncounterOriginal.GetType().Name}\t");
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(inventory)||!Enumerable.Range(0,read.PartyCount).Select(i=>Convert.ToHexString(SHA256.HashData(Stored(read.GetPartySlotAtIndex(i))))).SequenceEqual(party))throw new IOException("Carrier changed");
        var final=new List<PKM>();foreach(var (slot,old) in prior){var pk=read.GetBoxSlotAtIndex(slot);var wanted=changed.GetValueOrDefault(slot)??old;if(!Stored(pk).SequenceEqual(Stored(wanted)))throw new IOException("Slot mismatch");if(pk.Species!=0){if(!Valid(pk)||!Identity(pk,save,special)||Alpha(pk)!=alpha)throw new IOException("Readback invalid");final.Add(pk);}}
        if(!File.ReadAllBytes(path).SequenceEqual(bytes))throw new IOException("Original modified");
        File.WriteAllBytes(Path.Combine(output,"main"),data);
        if(special)File.WriteAllLines(Path.Combine(output,"identity-exceptions.tsv"),new[]{"Species\tForm\tIdentityRule"}.Concat(final.Where(x=>!RealCarrier.Own(x,save)).Select(x=>$"{x.Species}\t{x.Form}\tOFFICIAL_FIXED_TRAINER_PRESERVED")));
        var json=JsonSerializer.Serialize(new{game=save.Version.ToString(),alpha,gaps,special,fixedOfficial=final.Count(x=>!RealCarrier.Own(x,save)),targets=targets.Count,processed,trials,added,shinyGain,sixGain,changed=changed.Count,fail,occupied=final.Count,shiny=final.Count(x=>x.IsShiny),true6v=final.Count(x=>IV(x)==186),shiny6v=final.Count(x=>x.IsShiny&&IV(x)==186),readback=final.Count,limitation="Bounded native generation and offline legality only. No new independent seed proof; not HOME server validation."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}