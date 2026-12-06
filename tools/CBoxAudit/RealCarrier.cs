using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;

internal static class RealCarrier
{
    static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    internal static bool Own(PKM p,SaveFile s)=>p.ID32==s.ID32&&p.OriginalTrainerName==s.OT&&p.OriginalTrainerGender==s.Gender&&p.Language==s.Language;
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    public static SaveFile Load(string path)
    {
        var s=SaveUtil.GetSaveFile(File.ReadAllBytes(path),path)??throw new IOException("Unknown save");
        if(!s.ChecksumsValid||!s.IsVersionValid())throw new IOException("Invalid carrier");
        return s;
    }
    public static int Inspect(string path)
    {
        var s=Load(path);
        var slots=Enumerable.Range(0,s.SlotCount).ToArray();
        Console.WriteLine(JsonSerializer.Serialize(new {version=s.Version.ToString(),context=s.Context.ToString(),ot=s.OT,display_tid=s.DisplayTID,id32=s.ID32,gender=s.Gender,language=s.Language,checksums=s.ChecksumsValid,slots=s.SlotCount,occupied=slots.Count(i=>s.GetBoxSlotAtIndex(i).Species!=0),safe_empty=slots.Count(i=>s.GetBoxSlotAtIndex(i).Species==0&&!s.IsBoxSlotOverwriteProtected(i)),party=s.PartyCount,sha256=Hash(File.ReadAllBytes(path))}));
        return 0;
    }

    internal static PKM? ReplayIdentity(PKM source,SaveFile save,out string status)
    {
        status="OWN_UNRESOLVED";
        if(Own(source,save)){status="OWN_ALREADY";return source.Clone();}
        if(source.Context is not (EntityContext.Gen8a or EntityContext.Gen9a)||source.Context!=save.Context||source is IHomeTrack {HasTracker:true})return null;
        var enc=new LegalityAnalysis(source).EncounterOriginal;
        if(enc is MysteryGift or IFixedTrainer {IsFixedTrainer:true})return null;
        // Restrict fast replay to native wild encounter templates with a documented fake trainer PID rule.
        if(enc is not (EncounterSlot8a or EncounterSlot9a))return null;
        if(source.OriginalTrainerName!=save.OT||source.OriginalTrainerGender!=save.Gender||source.Language!=save.Language)return null;
        uint old=source.PID;
        var p=source.Clone();p.ID32=save.ID32;
        var candidates=new HashSet<uint>{old,old^0x10000000u};
        if(source.IsShiny)
        {
            foreach(uint xor in new[]{ShinyUtil.GetShinyXor(old,source.ID32),0u,1u})
                candidates.Add(ShinyUtil.GetShinyPID(p.TID16,p.SID16,old,xor));
        }
        foreach(uint pid in candidates)
        {
            p.PID=pid;p.RefreshChecksum();
            if(p.IsShiny!=source.IsShiny||!Own(p,save)||!Valid(p)||!Equals(enc,new LegalityAnalysis(p).EncounterOriginal))continue;
            // Offline legality match is not proof of recovered RNG seed.
            status="OWN_PID_RULE_LEGALITY";return p.Clone();
        }
        return null;
    }
    public static PKM? Prepare(PKM source,SaveFile save,Nature desired,out string status)
    {
        status="OWN_UNRESOLVED";
        var enc=new LegalityAnalysis(source).EncounterOriginal;
        if(enc is MysteryGift or IFixedTrainer {IsFixedTrainer:true}){status="FIXED_SOURCE";return source.Clone();}
        if(Own(source,save)){status="OWN_ALREADY";return source.Clone();}
        if(enc is not IEncounterConvertible conv||source.Version.Context!=save.Context)return null;
        var tr=new SimpleTrainerInfo(source.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=save.Language};
        var crit=EncounterCriteria.Unrestricted with {Shiny=source.IsShiny?Shiny.Always:Shiny.Never,Nature=desired};
        var strict=crit with {IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
        PKM? best=null;
        foreach(var c in new[]{strict,strict with {Nature=Nature.Random},crit,crit with {Nature=Nature.Random}})
        for(int attempt=0;attempt<(source.Context is EntityContext.Gen8a or EntityContext.Gen9a?1:8);attempt++)
        {
            try
            {
                var p=conv.ConvertToPKM(tr,c);
                if(p.IsEgg||p.GetType()!=save.PKMType||p.IsShiny!=source.IsShiny||!Own(p,save))continue;
                if(p.Species!=source.Species||p.Form!=source.Form)
                {
                    p.Species=source.Species;p.Form=source.Form;p.CurrentLevel=source.CurrentLevel;
                    p.Nickname=SpeciesName.GetSpeciesNameGeneration(p.Species,p.Language,p.Generation);p.IsNicknamed=false;
                    p.RefreshAbility(p.AbilityNumber==4?2:p.AbilityNumber==2?1:0);
                    if(p is IFormArgument fa && source is IFormArgument sa)fa.FormArgument=sa.FormArgument;
                    p.SetMoveset();p.HealPP();
                }
                p.ResetPartyStats();if(p is PB7 b7)b7.ResetCalculatedValues();p.RefreshChecksum();
                if(source is IAlphaReadOnly srcAlpha && (p is not IAlphaReadOnly dstAlpha || srcAlpha.IsAlpha!=dstAlpha.IsAlpha))continue;
                if(p.Species!=source.Species||p.Form!=source.Form||!Own(p,save)||!Valid(p)||!Equals(enc,new LegalityAnalysis(p).EncounterOriginal))continue;
                if(best is null||IV(p)>IV(best))best=p;
                if(IV(p)==186){status="OWN_REGENERATED";return p;}
            }catch(Exception){}
        }
        if(best is not null)status="OWN_REGENERATED";
        return best;
    }
    public static object Pack(string template,SaveFile original,List<PKM> selected,string output)
    {
        var origBytes=File.ReadAllBytes(template);var origHash=Hash(origBytes);
        string[] Party(SaveFile s)=>Enumerable.Range(0,s.PartyCount).Select(i=>Hash(Stored(s.GetPartySlotAtIndex(i)))).ToArray();
        var party=Party(original);
        var originalBoxes=Enumerable.Range(0,original.SlotCount).ToDictionary(i=>i,i=>Hash(Stored(original.GetBoxSlotAtIndex(i))));
        var free=Enumerable.Range(0,original.SlotCount).Where(i=>!original.IsBoxSlotOverwriteProtected(i)&&original.GetBoxSlotAtIndex(i).Species==0).ToArray();
        if(free.Length==0)throw new IOException("No safe slots");
        int verified=0,rejected=0,volumes=(selected.Count+free.Length-1)/free.Length,written=0;
        using var log=new StreamWriter(Path.Combine(output,"real-packing.tsv"));
        log.WriteLine("Volume\tSlot\tSpecies\tForm\tShiny\tIVTotal\tOwnID\tStatus");
        for(int volume=0;volume<volumes;volume++)
        {
            var copy=original.Clone();var expected=new Dictionary<int,string>();
            var batch=selected.Skip(volume*free.Length).Take(free.Length).ToArray();
            for(int i=0;i<batch.Length;i++)
            {
                var p=batch[i];var slot=free[i];
                try{
                    var scratch=copy.Clone();var flags=EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum|EntityImportFlags.Dex;
                    scratch.SetBoxSlotAtIndex(p.Clone(),slot,EntityImportSettings.FromFlags(flags));
                    var back=scratch.GetBoxSlotAtIndex(slot);
                    if(!Valid(back)||back.Species!=p.Species||back.Form!=p.Form||back.IsShiny!=p.IsShiny||back.ID32!=p.ID32||back.OriginalTrainerName!=p.OriginalTrainerName||IV(back)!=IV(p)||(p is IAlphaReadOnly ap && (back is not IAlphaReadOnly ab || ap.IsAlpha!=ab.IsAlpha)))throw new IOException("Adapted slot mismatch");
                    copy=scratch;expected[slot]=Hash(Stored(back));
                    log.WriteLine($"{volume+1}\t{slot}\t{p.Species}\t{p.Form}\t{p.IsShiny}\t{IV(p)}\t{Own(back,original)}\tSLOT_ACCEPTED");
                }catch(Exception ex){rejected++;log.WriteLine($"{volume+1}\t{slot}\t{p.Species}\t{p.Form}\t{p.IsShiny}\t{IV(p)}\t{Own(p,original)}\tREJECTED:{ex.GetType().Name}");}
            }
            if(expected.Count==0)continue;
            if(copy is SAV7b gg)gg.FixStoragePreWrite();
            var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),template)??throw new IOException("Readback failed");
            if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=original.Version||read.OT!=original.OT||read.ID32!=original.ID32||read.Gender!=original.Gender||read.Language!=original.Language||!Party(read).SequenceEqual(party))throw new IOException("Carrier identity, checksum or party changed");
            if(original is SAV7b && original.PartyCount==0 && Enumerable.Range(0,original.SlotCount).All(i=>original.GetBoxSlotAtIndex(i).Species==0&&!original.IsBoxSlotOverwriteProtected(i)))
            {
                var occupied=Enumerable.Range(0,read.SlotCount).Select(i=>(slot:i,pk:read.GetBoxSlotAtIndex(i))).Where(x=>x.pk.Species!=0).ToArray();
                if(occupied.Length!=expected.Count||occupied.Any(x=>!Valid(x.pk))||!occupied.Select(x=>Hash(Stored(x.pk))).Order().SequenceEqual(expected.Values.Order()))
                    throw new IOException("LGPE compacted storage multiset mismatch");
                using var actual=new StreamWriter(Path.Combine(output,$"actual-slots-{volume+1:D2}.tsv"));
                actual.WriteLine("Slot\tSpecies\tForm\tShiny\tIVTotal\tOwnID\tStoredSHA256");
                foreach(var x in occupied)actual.WriteLine($"{x.slot}\t{x.pk.Species}\t{x.pk.Form}\t{x.pk.IsShiny}\t{IV(x.pk)}\t{Own(x.pk,original)}\t{Hash(Stored(x.pk))}");
            }
            else foreach(var (slot,hash) in originalBoxes)
            {
                var back=read.GetBoxSlotAtIndex(slot);
                if(expected.TryGetValue(slot,out var wanted)){if(Hash(Stored(back))!=wanted||!Valid(back))throw new IOException("Inserted slot mismatch "+slot);}
                else if(Hash(Stored(back))!=hash)throw new IOException("Original slot changed "+slot);
            }
            var dir=Path.Combine(output,$"volume-{volume+1:D2}");Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir,Path.GetFileName(template)),data);written++;verified+=expected.Count;
        }
        if(Hash(File.ReadAllBytes(template))!=origHash)throw new IOException("Original changed");
        return new {capacity=free.Length,planned=selected.Count,verified,rejected,volumes,written,original_unchanged=true,limitation="Real local carrier assembly, partial collection; native IDs regenerated and checked, fixed-source identity preserved. Original occupied slots and party preserved. No HOME transfer proof; no final all-form or bag verification."};
    }
}
