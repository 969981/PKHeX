using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class NativeSizeReplay
{
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static string H(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    static bool Valid(PKM p)=>p.ChecksumValid&&new LegalityAnalysis(p).Valid;
    static OverworldParam8a LA(EncounterSlot8a e){
        byte rolls=(byte)(7+(e.Type.ToString()=="MassOutbreakMassive"?12:e.Type.ToString()=="MassOutbreakRegular"?25:0));
        byte ratio=e.Gender switch{Gender.Male=>PersonalInfo.RatioMagicMale,Gender.Female=>PersonalInfo.RatioMagicFemale,_=>PersonalTable.LA[e.Species,e.Form].Gender};
        return new(false,ratio,e.FlawlessIVCount,rolls,e.Shiny);
    }
    static GenerateParam9a ZA(IEncounterable e,bool shiny){
        var pi=PersonalTable.ZA[e.Species,e.Form];
        return e switch{EncounterSlot9a x=>x.GetParams(pi,shiny,shiny),EncounterStatic9a x=>x.GetParams(pi,shiny,shiny),EncounterGift9a x=>x.GetParams(pi),_=>throw new IOException("Unsupported template")};
    }
    static bool Replay(PKM old,ulong seed,out PKM p,out string reason,out string correlation){
        p=old.Clone();reason="";correlation="";
        var e=new LegalityAnalysis(old).EncounterOriginal;
        var c=EncounterCriteria.Unrestricted with {Shiny=old.IsShiny?Shiny.Always:Shiny.Never,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
        var generated=old.Clone();
        bool success;
        if(generated is PA8 la&&p is PA8 a&&e is EncounterSlot8a wild){
            var param=LA(wild);correlation="Overworld8a";
            success=Overworld8aRNG.TryApplyFromSeed(la,c,param,seed)&&la.HeightScalar==255;
            if(success){a.PID=la.PID;a.EncryptionConstant=la.EncryptionConstant;a.Nature=la.Nature;a.HeightScalar=la.HeightScalar;a.WeightScalar=la.WeightScalar;a.Scale=la.HeightScalar;a.ResetHeight();a.ResetWeight();}
        }else if(generated is PA9 za&&p is PA9 z&&e is EncounterSlot9a or EncounterStatic9a or EncounterGift9a){
            var param=ZA(e,old.IsShiny);correlation=param.Correlation.ToString();
            success=LumioseRNG.GenerateData(za,param,c,seed)&&za.Scale==255;
            if(success&&za.AbilityNumber==z.AbilityNumber)za.Ability=z.Ability;
            if(success){z.PID=za.PID;z.EncryptionConstant=za.EncryptionConstant;z.Nature=za.Nature;z.Scale=za.Scale;}
        }else{reason="Unsupported";return false;}
        if(!success||generated.IVTotal!=186||generated.IsShiny!=old.IsShiny||generated.Gender!=old.Gender||generated.Ability!=old.Ability||generated.AbilityNumber!=old.AbilityNumber){reason="Native generation or preservation mismatch";return false;}
        p.StatAlignment=old.StatAlignment;p.ResetPartyStats();p.RefreshChecksum();
        if(p.IVTotal!=186||p.IsShiny!=old.IsShiny||p is not IScaledSize3 {Scale:255}||!Verify(p,e,seed)){reason="Seed verification";return false;}
        var check=new LegalityAnalysis(p);if(!p.ChecksumValid||!check.Valid||!Equals(e,check.EncounterOriginal)){reason=Clean(check.Report());return false;}
        return true;
    }
    static bool Verify(PKM p,IEncounterable e,ulong seed)=>p switch{PA8 when e is EncounterSlot8a w=>Overworld8aRNG.Verify(p,seed,LA(w)),PA9=>LumioseRNG.Verify(p,ZA(e,p.IsShiny),seed),_=>false};
    public static int Run(string path,string list,string output){
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var rows=File.ReadLines(list).Skip(1).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Split('\t')).ToDictionary(x=>int.Parse(x[0]));
        if(rows.Values.Select(x=>x[9]).Distinct().Count()!=rows.Count)throw new IOException("Duplicate seed");
        var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();var copy=save.Clone();
        var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
        var changes=new Dictionary<int,PKM>();var proofs=new Dictionary<int,ulong>();int rejected=0,natureChanged=0,independent=0;
        var fingerprint=prior.Where(p=>p.Species!=0).Select(p=>(p.EncryptionConstant,p.PID)).ToHashSet();
        using var log=new StreamWriter(Path.Combine(output,"replay.tsv"));log.WriteLine("Slot\tSpecies\tForm\tSeed\tOldEC\tNewEC\tOldPID\tNewPID\tOldNature\tNewNature\tOldScale\tNewScale\tCorrelation\tStatus\tReason");
        foreach(var (i,row) in rows.OrderBy(x=>x.Key)){
            if(i<0||i>=prior.Length)throw new IOException("Bad slot");var old=prior[i];
            if(old.Species!=ushort.Parse(row[1])||old.Form!=byte.Parse(row[2])||old.IsShiny!=bool.Parse(row[3])||old.IVTotal!=186||old is not IScaledSize3 size||size.Scale!=byte.Parse(row[5])||old is IAlphaReadOnly {IsAlpha:true}||!Valid(old)||save.IsBoxSlotOverwriteProtected(i))throw new IOException("Baseline mismatch");
            ulong seed=Convert.ToUInt64(row[9],16);
            bool ok=Replay(old,seed,out var p,out string why,out string correlation);
            if(ok&&!fingerprint.Add((p.EncryptionConstant,p.PID))){ok=false;why="EC/PID fingerprint collision";}
            if(ok){
                copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
                if(!Stored(copy.GetBoxSlotAtIndex(i)).SequenceEqual(Stored(p)))throw new IOException("Write mismatch");
                changes[i]=p;proofs[i]=seed;if(p.Nature!=old.Nature)natureChanged++;if(correlation=="ReApplyIVs")independent++;
            }else rejected++;
            log.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{seed:X16}\t{old.EncryptionConstant:X8}\t{p.EncryptionConstant:X8}\t{old.PID:X8}\t{p.PID:X8}\t{old.Nature}\t{p.Nature}\t{size.Scale}\t{((IScaledSize3)p).Scale}\t{correlation}\t{(ok?"PASS":"REJECT")}\t{Clean(why)}");
        }
        var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.OT!=save.OT||read.ID32!=save.ID32||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier mismatch");
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
        int occupied=0,maxSize=0,six=0;
        for(int i=0;i<prior.Length;i++){
            var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException($"Readback {i}");
            if(p.Species==0)continue;occupied++;if(!Valid(p))throw new IOException("Illegal");if(p.IVTotal==186)six++;if(p is IScaledSize3 {Scale:255})maxSize++;
            if(proofs.TryGetValue(i,out var seed)&&!Verify(p,new LegalityAnalysis(prior[i]).EncounterOriginal,seed))throw new IOException("Seed readback");
        }
        if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Original changed");
        File.WriteAllBytes(Path.Combine(output,"main"),data);
        var json=JsonSerializer.Serialize(new{requested=rows.Count,changed=changes.Count,rejected,natureChanged,independent,occupied,maxSize,six,sourceSHA256=H(source),outputSHA256=H(data),limitation="Only native PID, EC, nature, size and derived stats/checksum changed. Original IV, moves, effective nature, other fields retained by cloning original. Independent IV model not complete IV seed proof. No HOME/game verification."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}