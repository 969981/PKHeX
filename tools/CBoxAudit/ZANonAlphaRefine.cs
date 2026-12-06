using PKHeX.Core;
using System.Text.Json;
internal static class ZANonAlphaRefine
{
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static bool Identity(PKM a,PKM b)=>a.ID32==b.ID32&&a.OriginalTrainerName==b.OriginalTrainerName&&a.OriginalTrainerGender==b.OriginalTrainerGender&&a.Language==b.Language;
    static GenerateParam9a Param(IEncounterable enc,bool shiny)
    {
        var pi=PersonalTable.ZA[enc.Species,enc.Form];
        return enc switch{EncounterSlot9a e=>e.GetParams(pi,shiny,shiny),EncounterStatic9a e=>e.GetParams(pi,shiny,shiny),EncounterGift9a e=>e.GetParams(pi),_=>throw new IOException("Unsupported")};
    }
    public static int Run(string path,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);if(save.Version!=GameVersion.ZA)throw new IOException("ZA only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).ToDictionary(i=>i,i=>save.GetBoxSlotAtIndex(i));
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
        var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        var changed=new Dictionary<int,PKM>();var proofs=new Dictionary<int,(ulong Seed,GenerateParam9a Param)>();var used=new HashSet<ulong>();
        long trials=0,hits=0;int targets=0,fixedIV=0,unsupported=0,failed=0,model=0,direct=0;
        int cap=int.TryParse(Environment.GetEnvironmentVariable("CBOX_ZA_NONALPHA_SEEDS"),out int n)?Math.Clamp(n,1000,1000000):150000;
        using var log=new StreamWriter(Path.Combine(output,"seed-proof.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tShiny\tBeforeIV\tAfterIV\tOriginSpecies\tOriginForm\tEncounter\tCorrelation\tRolls\tSeed\tStatus\tReason");
        foreach(var (slot,old) in prior)
        {
            if(old.Species==0)continue;
            if(old is not PA9 orig||orig.IsAlpha||!Valid(old))throw new IOException("Baseline");
            if(IV(old)==186)continue;
            targets++;
            var enc=new LegalityAnalysis(old).EncounterOriginal;
            void Log(string status,string reason,int after=0,GenerateParam9a? pr=null,ulong seed=0)=>log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{old.IsShiny}\t{IV(old)}\t{(after==0?IV(old):after)}\t{enc.Species}\t{enc.Form}\t{enc.GetType().Name}\t{pr?.Correlation}\t{pr?.RollCount}\t{(seed==0?"":seed.ToString("X16"))}\t{status}\t{reason.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ')}");
            if(save.IsBoxSlotOverwriteProtected(slot)||enc is not (EncounterSlot9a or EncounterStatic9a or EncounterGift9a)){unsupported++;Log("UNSUPPORTED","Protected or unsupported template");continue;}
            var param=Param(enc,old.IsShiny);
            var probe=old.Clone();probe.IV_HP=probe.IV_ATK=probe.IV_DEF=probe.IV_SPA=probe.IV_SPD=probe.IV_SPE=31;
            if(param.IVs.IsSpecified&&!Legal.GetIsFixedIVSequenceValidSkipRand(param.IVs,probe)){fixedIV++;Log("FIXED_IV_CONSTRAINT","Original template specifies non-31 IV(s)",pr:param);continue;}
            var criteria=EncounterCriteria.Unrestricted with {Shiny=old.IsShiny?Shiny.Always:Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
            var rng=new Xoroshiro128Plus(Util.Rand.Rand64());PA9? best=null;ulong chosen=0;string reason="No match in budget";
            for(int j=0;j<cap;j++){
                ulong seed=rng.Next();
                if(param.Correlation==LumioseCorrelation.Normal&&!param.IVs.IsSpecified&&param.FlawlessIVs<6){
                    int first=param.Correlation==LumioseCorrelation.SkipTrainer?2:3;
                    if(param.Shiny==Shiny.Random)first+=old.IsShiny?j%param.RollCount:param.RollCount-1;
                    int extra=param.FlawlessIVs==0?0:param.FlawlessIVs+(j/Math.Max(1,(int)param.RollCount))%12;
                    if(!LAReverse6V.TrySample(first+extra,seed,out seed,6-param.FlawlessIVs))continue;
                }
                trials++;if(used.Contains(seed))continue;
                var p=(PA9)orig.Clone();
                if(!LumioseRNG.GenerateData(p,param,criteria,seed)||p.IsShiny!=old.IsShiny||IV(p)!=186)continue;
                hits++;
                // Preserve the encounter ability for the native ZA Spewpa gift evolution.
                // This is limited to the proven template and still requires seed and legality checks below.
                if (orig.Species == 666 && orig.Form == 8 && enc is EncounterGift9a { Species: 665, Form: 8, Location: 30029 })
                {
                    p.Ability = orig.Ability;
                    p.AbilityNumber = orig.AbilityNumber;
                }
                p.StatAlignment=orig.StatAlignment;p.ResetPartyStats();p.RefreshChecksum();
                if(!LumioseRNG.Verify(p,param,seed)){reason="Native seed mismatch";continue;}
                var la=new LegalityAnalysis(p);if(!la.Valid||!Equals(enc,la.EncounterOriginal)){reason=la.Report();continue;}
                if(!Identity(p,old))continue;
                best=p;chosen=seed;break;
            }
            if(best is null){failed++;Log("UNRESOLVED",reason,pr:param);continue;}
            var scratch=copy.Clone();scratch.SetBoxSlotAtIndex(best,slot,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
            var back=scratch.GetBoxSlotAtIndex(slot);
            if(!Valid(back)||!Stored(back).SequenceEqual(Stored(best))||!Identity(back,old)||!LumioseRNG.Verify(back,param,chosen)){failed++;Log("WRITE_REJECTED","Slot or seed mismatch",pr:param);continue;}
            copy=scratch;changed[slot]=back;proofs[slot]=(chosen,param);used.Add(chosen);
            if(param.Correlation==LumioseCorrelation.ReApplyIVs){model++;Log("INDEPENDENT_IV_MODEL","Native PID/EC etc verified; IVs independent in PKHeX model",186,param,chosen);}
            else{direct++;Log("ENTITY_RNG_VERIFIED","",186,param,chosen);}
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier changed");
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
        var final=new List<PKM>();foreach(var (slot,old) in prior){var p=read.GetBoxSlotAtIndex(slot);if(!Stored(p).SequenceEqual(Stored(changed.GetValueOrDefault(slot)??old)))throw new IOException("Slot");if(p.Species==0)continue;if(!Valid(p)||!Identity(p,old))throw new IOException("Legal");if(proofs.TryGetValue(slot,out var pr)&&!LumioseRNG.Verify(p,pr.Param,pr.Seed))throw new IOException("Seed");final.Add(p);}
        if(!File.ReadAllBytes(path).SequenceEqual(source))throw new IOException("Original changed");
        File.WriteAllBytes(Path.Combine(output,"main"),data);
        var json=JsonSerializer.Serialize(new{targets,cap,trials,hits,fixedIV,unsupported,failed,changed=changed.Count,direct,model,occupied=final.Count,shiny=final.Count(p=>p.IsShiny),true6v=final.Count(p=>IV(p)==186),shiny6v=final.Count(p=>p.IsShiny&&IV(p)==186),readback=final.Count,limitation="Preserved original encounter and color. ReApplyIVs model does not prove individual IV seed. Fixed-IV limitations apply to original encounter; alternative source not excluded. Offline only."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}