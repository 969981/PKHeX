using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class LAStaticSizeRefine
{
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    record Proof(ulong Seed,OverworldParam8a Param,bool FixedHeight,bool FixedWeight,bool IndependentEC,uint GeneratedEC,EncounterStatic8a Encounter);
    static bool Check(PKM p,Proof x)
    {
        if(!Valid(p)||!Equals(x.Encounter,new LegalityAnalysis(p).EncounterOriginal))return false;
        var q=p.Clone();if(x.IndependentEC)q.EncryptionConstant=x.GeneratedEC;
        return Overworld8aRNG.Verify(q,x.Seed,x.Param,x.FixedHeight,x.FixedWeight);
    }
    public static int Run(string path,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);
        if(save.Version!=GameVersion.PLA)throw new IOException("PLA only");
        EncounterEvent.RefreshMGDB();Directory.CreateDirectory(output);var copy=save.Clone();
        var prior=Enumerable.Range(0,save.SlotCount).ToDictionary(i=>i,i=>save.GetBoxSlotAtIndex(i));
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
        var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        var changed=new Dictionary<int,PKM>();var proofs=new Dictionary<int,Proof>();var used=new HashSet<ulong>();
        var exclusion=Environment.GetEnvironmentVariable("CBOX_SIZE_EXCLUDED_SEEDS");
        if(!string.IsNullOrEmpty(exclusion))foreach(var line in File.ReadLines(exclusion))if(!string.IsNullOrWhiteSpace(line))used.Add(Convert.ToUInt64(line.Trim(),16));
        int tested=0,skipped=0,fail=0,model=0,correlated=0;long tries=0,generated=0;
        var criteria=EncounterCriteria.Unrestricted with{Shiny=Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
        int budget=int.TryParse(Environment.GetEnvironmentVariable("CBOX_LA_STATIC_SEEDS"),out int n)?Math.Clamp(n,1000,2000000):100000;
        using var log=new StreamWriter(Path.Combine(output,"static-proof.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tOriginSpecies\tOriginForm\tMethod\tFlawless\tBeforeIV\tAfterIV\tSeed\tOriginalEC\tModelEC\tStatus\tReason");
        foreach(var (slot,old) in prior)
        {
            if(old.Species==0)continue;
            if(old is not PA8 a||a.IsAlpha||!RealCarrier.Own(old,save)||!Valid(old))throw new IOException("Baseline scope");
            if(old.IsShiny||IV(old)!=186||a.Scale==255)continue;
            tested++;
            if(save.IsBoxSlotOverwriteProtected(slot)||new LegalityAnalysis(old).EncounterOriginal is not EncounterStatic8a e||e.IsAlpha||e.Shiny.IsShiny()||e.HasFixedHeight&&e.HeightScalar!=255){skipped++;log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t\t\t\t\t{IV(old)}\t{IV(old)}\t\t\t\tUNSUPPORTED\tNot a supported original static encounter");continue;}
            byte ratio=e.Gender switch{0=>PersonalInfo.RatioMagicMale,1=>PersonalInfo.RatioMagicFemale,_=>PersonalTable.LA[e.Species,e.Form].Gender};
            var param=new OverworldParam8a(false,ratio,e.FlawlessIVCount,1,e.Shiny);
            bool independent=e.Method==EncounterStatic8aCorrelation.Fixed;
            var stream=new Xoroshiro128Plus(0xAD219485UL+(ulong)slot);PA8? best=null;Proof? proof=null;string reason="No accepted candidate within budget";
            for(int j=0;j<budget;j++){
                ulong seed=stream.Next();
                int count=6-param.FlawlessIVs;
                int first=3+param.FlawlessIVs+(param.FlawlessIVs==0?0:j%12);
                int genderDraw=ratio is PersonalInfo.RatioMagicGenderless or PersonalInfo.RatioMagicFemale or PersonalInfo.RatioMagicMale?0:1;
                if(count>0&&!e.HasFixedHeight){int shift=(int)((seed>>8)&3);int carry=(int)(seed&7);if(!MaxSizeConstraint.TrySample(first,count,first+count+2+genderDraw+shift,carry,seed,out seed))continue;}
                else if(count>0&&!LAReverse6V.TrySample(first,seed,out seed,count))continue;
                tries++;if(used.Contains(seed))continue;
                var p=(PA8)old.Clone();
                if(!Overworld8aRNG.TryApplyFromSeed(p,criteria,param,seed))continue;
                generated++;
                uint generatedEC=p.EncryptionConstant;
                if(p.Gender!=old.Gender||p.Ability!=old.Ability||p.AbilityNumber!=old.AbilityNumber)continue;
                if(!e.HasFixedHeight&&p.HeightScalar!=255)continue;
                if(e.HasFixedHeight)p.HeightScalar=e.HeightScalar;if(e.HasFixedWeight)p.WeightScalar=e.WeightScalar;
                p.Scale=p.HeightScalar;p.ResetHeight();p.ResetWeight();
                if(independent)p.EncryptionConstant=old.EncryptionConstant; // Native fixed-method model decouples EC.
                var fresh=p;p=(PA8)old.Clone();p.PID=fresh.PID;p.EncryptionConstant=fresh.EncryptionConstant;p.Nature=fresh.Nature;p.HeightScalar=fresh.HeightScalar;p.WeightScalar=fresh.WeightScalar;p.Scale=fresh.Scale;p.ResetHeight();p.ResetWeight();p.StatAlignment=old.StatAlignment; if(p.Scale!=255)continue;
                p.ResetPartyStats();p.RefreshChecksum();
                var pr=new Proof(seed,param,e.HasFixedHeight,e.HasFixedWeight,independent,generatedEC,e);
                if(p.IsShiny||IV(p)!=186||!RealCarrier.Own(p,save)||!Check(p,pr)){reason=new LegalityAnalysis(p).Report().Replace('\t',' ').Replace('\n',' ').Replace('\r',' ');continue;}
                best=p;proof=pr;break;
            }
            if(best is null||proof is null){fail++;log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{e.Species}\t{e.Form}\t{e.Method}\t{e.FlawlessIVCount}\t{IV(old)}\t{IV(old)}\t\t\t\tUNRESOLVED\t{reason}");continue;}
            var scratch=copy.Clone();scratch.SetBoxSlotAtIndex(best,slot,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
            var back=scratch.GetBoxSlotAtIndex(slot);
            if(back is not PA8 {Scale:255}||!Stored(back).SequenceEqual(Stored(best))||back.Species!=old.Species||back.Form!=old.Form||back.IsShiny||IV(back)!=186||!RealCarrier.Own(back,save)||!Check(back,proof)){fail++;continue;}
            copy=scratch;changed[slot]=back;proofs[slot]=proof;used.Add(proof.Seed);
            if(independent)model++;else correlated++;
            log.WriteLine($"{slot}\t{old.Species}\t{old.Form}\t{e.Species}\t{e.Form}\t{e.Method}\t{e.FlawlessIVCount}\t{IV(old)}\t{IV(back)}\t{proof.Seed:X16}\t{old.EncryptionConstant:X8}\t{proof.GeneratedEC:X8}\t{(independent?"FIXED_MODEL_EC_INDEPENDENT":"ENTITY_RNG_VERIFIED")}\t");
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag)||read.PartyCount!=party.Length)throw new IOException("Carrier changed");
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party changed");
        var final=new List<PKM>();foreach(var (slot,old) in prior){
            var p=read.GetBoxSlotAtIndex(slot);if(!Stored(p).SequenceEqual(Stored(changed.GetValueOrDefault(slot)??old)))throw new IOException("Slot mismatch");
            if(p.Species==0)continue;if(!Valid(p)||!RealCarrier.Own(p,save))throw new IOException("Final legality");
            if(proofs.TryGetValue(slot,out var proof)&&!Check(p,proof))throw new IOException("Seed readback");
            final.Add(p);
        }
        if(!File.ReadAllBytes(path).SequenceEqual(source))throw new IOException("Original changed");
        File.WriteAllBytes(Path.Combine(output,"main"),data);
        var json=JsonSerializer.Serialize(new{tested,skipped,fail,tries,generated,changed=changed.Count,correlated,model,occupied=final.Count,shiny=final.Count(p=>p.IsShiny),true6v=final.Count(p=>IV(p)==186),shiny6v=final.Count(p=>p.IsShiny&&IV(p)==186),readback=final.Count,maxSize=final.Count(p=>p is PA8 {Scale:255}),limitation="Fixed static encounters preserve independent original EC and verify a projected native generator entity with model EC; not a recovered full game RNG state. Correlated statics verify native entity seed, with documented fixed scalars. No HOME or gameplay proof."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}