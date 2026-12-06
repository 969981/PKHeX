using PKHeX.Core;
using System.Text.Json;
internal static class ZAVivillonAudit
{
    public static int Run(string path,string output)
    {
        var synthetic=path=="--blank";var bytes=synthetic?Array.Empty<byte>():File.ReadAllBytes(path);var save=synthetic?BlankSaveFile.Get(GameVersion.ZA,"CBOX",LanguageID.English):RealCarrier.Load(path);if(save.Version!=GameVersion.ZA)throw new IOException("ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var tr=new SimpleTrainerInfo(save.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
        var tree=EvolutionTree.Evolves9a;
        using(var log=new StreamWriter(Path.Combine(output,"lineage.tsv"))){
            log.WriteLine("Species\tForm\tPresent\tPreEvolutions\tForwardEvolutions");
            foreach(ushort s in new ushort[]{664,665,666})for(byte f=0;f<save.Personal[s].FormCount;f++)
                log.WriteLine($"{s}\t{f}\t{save.Personal.IsPresentInGame(s,f)}\t{string.Join(",",tree.Reverse.GetPreEvolutions(s,f).Select(x=>$"{x.Species}/{x.Form}"))}\t{string.Join(",",tree.Forward.GetEvolutions(s,f).Select(x=>$"{x.Species}/{x.Form}"))}");
        }
        var q=save.BlankPKM;q.Species=665;q.Form=8;q.CurrentLevel=100;q.Gender=0;
        var gifts=EncounterMovesetGenerator.GenerateEncounters(q,tr,Array.Empty<ushort>(),save.Version).OfType<EncounterGift9a>().Where(e=>e.Species==665&&e.Form==8).Distinct().ToArray();
        int originValid=0,evolvedValid=0,probes=0,targetFormValid=0,retainedProbes=0,retainedValid=0;
        using var retained=new StreamWriter(Path.Combine(output,"retained-ability.tsv"));
        retained.WriteLine("Form\tLevel\tOriginAbility\tCurrentAbility\tSlot\tOriginMatch\tSeedResult\tValid\tEncounterType\tReport");
        using var abilities=new StreamWriter(Path.Combine(output,"ability-stages.tsv"));
        abilities.WriteLine("OriginLocation\tTargetForm\tLevel\tOriginAbility\tOriginSlot\tEvolvedAbility\tEvolvedSlot\tOriginSeedResult\tEvolvedSeedResult\tSameSeed\tEvolvedValid");
        using var chainlog=new StreamWriter(Path.Combine(output,"match-stages.tsv"));
        chainlog.WriteLine("Form\tLevel\tDiscard\tChain\tGiftInPossible\tExactMatch\tRating\tGiftInMatched");
        using(var log=new StreamWriter(Path.Combine(output,"evolution-probe.tsv"))){
            log.WriteLine("OriginLocation\tOriginForm\tTargetForm\tLevel\tOriginalValid\tEvolvedValid\tMatchedSpecies\tMatchedForm\tMatchType\tReport");
            foreach(var e in gifts){
                var p=e.ConvertToPKM(tr,EncounterCriteria.Unrestricted);p.RefreshChecksum();bool valid=new LegalityAnalysis(p).Valid;if(valid)originValid++;
                for(byte f=0;f<save.Personal[666].FormCount;f++)foreach(byte lv in new byte[]{12,13,100}){
                    if(!save.Personal.IsPresentInGame(666,f))continue;
                    var r=(PA9)p.Clone();r.Species=666;r.Form=f;r.CurrentLevel=lv;r.Nickname=SpeciesName.GetSpeciesNameGeneration(666,r.Language,r.Generation);r.IsNicknamed=false;r.RefreshAbility(p.AbilityNumber switch { 1=>0, 2=>1, 4=>2, _=>throw new InvalidOperationException($"Unexpected ability slot {p.AbilityNumber}") });r.SetMoveset();r.SetPlusFlags(r.PersonalInfo,PlusRecordApplicatorOption.LegalCurrentTM);r.HealPP();r.ResetPartyStats();r.RefreshChecksum();
                    var a=new LegalityAnalysis(r);probes++;if(a.Valid){evolvedValid++;if(f==8)targetFormValid++;}
                    var originSeedResult=e.TryGetSeed(p,out ulong originSeed);var evolvedSeedResult=e.TryGetSeed(r,out ulong evolvedSeed);
                    abilities.WriteLine($"{e.Location}\t{f}\t{lv}\t{p.Ability}\t{p.AbilityNumber}\t{r.Ability}\t{r.AbilityNumber}\t{originSeedResult}\t{evolvedSeedResult}\t{originSeedResult==SeedCorrelationResult.Success&&evolvedSeedResult==SeedCorrelationResult.Success&&originSeed==evolvedSeed}\t{a.Valid}");
                    if(f==8){
                        // Diagnostic only: compare native raw-field retention against refreshed current-species ability.
                        var raw=(PA9)r.Clone();raw.Ability=p.Ability;raw.AbilityNumber=p.AbilityNumber;raw.RefreshChecksum();
                        var ra=new LegalityAnalysis(raw);retainedProbes++;if(ra.Valid)retainedValid++;
                        var rawOrigin=new EvolutionOrigin(raw.Species,raw.Context,raw.Generation,raw.MetLevel,raw.CurrentLevel);
                        var rawChain=EvolutionChain.GetOriginChain(raw,rawOrigin,discard:true);
                        bool rawMatch=false;foreach(var m in new EncounterEnumerator9a(raw,rawChain))if(Equals(m.Encounter,e))rawMatch=true;
                        retained.WriteLine($"{f}\t{lv}\t{p.Ability}\t{raw.Ability}\t{raw.AbilityNumber}\t{rawMatch}\t{e.TryGetSeed(raw,out _)}\t{ra.Valid}\t{ra.EncounterOriginal.GetType().Name}\t{ra.Report().Replace('\t',' ').Replace('\n',' ').Replace('\r',' ')}");
                        var origin=new EvolutionOrigin(r.Species,r.Context,r.Generation,r.MetLevel,r.CurrentLevel);
                        foreach(bool discard in new[]{false,true}){
                            var chain=EvolutionChain.GetOriginChain(r,origin,discard:discard);
                            var evo=chain.FirstOrDefault(x=>x.Species==665);
                            var possible=EncounterMovesetGenerator.GenerateEncounters(r,tr,Array.Empty<ushort>(),save.Version).Any(x=>Equals(x,e));
                            bool exact=evo.Species==665&&e.IsMatchExact(r,evo);
                            var rating=exact?e.GetMatchRating(r).ToString():"NOT_EXACT";
                            bool matched=false;foreach(var x in new EncounterEnumerator9a(r,chain))if(Equals(x.Encounter,e))matched=true;
                            chainlog.WriteLine($"{f}\t{lv}\t{discard}\t{string.Join(",",chain.Select(x=>$"{x.Species}/{x.Form}/{x.LevelMin}-{x.LevelMax}"))}\t{possible}\t{exact}\t{rating}\t{matched}");
                        }
                    }
                    log.WriteLine($"{e.Location}\t{e.Form}\t{f}\t{lv}\t{valid}\t{a.Valid}\t{a.EncounterOriginal.Species}\t{a.EncounterOriginal.Form}\t{a.EncounterOriginal.GetType().Name}\t{a.Report().Replace('\t',' ').Replace('\n',' ').Replace('\r',' ')}");
                }
            }
        }
        if(!synthetic&&!File.ReadAllBytes(path).SequenceEqual(bytes))throw new IOException("Original modified");
        var json=JsonSerializer.Serialize(new{giftTemplates=gifts.Length,originValid,probes,evolvedValid,targetFormValid,retainedProbes,retainedValid,synthetic,limitation="Read-only native resource lineage and evolution probes; no modified legality, no save writes."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}