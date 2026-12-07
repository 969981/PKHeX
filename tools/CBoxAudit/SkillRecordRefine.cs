using PKHeX.Core;
using System.Security.Cryptography;
using System.Text.Json;

internal static class SkillRecordRefine
{
    readonly record struct Flag(string Kind,int Index,ushort Move);
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static bool Get(PKM p,Flag f)=>f.Kind switch{
        "TR_TM"=>((ITechRecord)p).GetMoveRecordFlag(f.Index),
        "LA_PURCHASE"=>((IMoveShop8Mastery)p).GetPurchasedRecordFlag(f.Index),
        "LA_MASTERY"=>((IMoveShop8Mastery)p).GetMasteredRecordFlag(f.Index),
        "ZA_PLUS"=>((IPlusRecord)p).GetMovePlusFlag(f.Index),
        _=>throw new IOException("Unknown flag")};
    static void Set(PKM p,Flag f,bool value){
        switch(f.Kind){
            case "TR_TM":((ITechRecord)p).SetMoveRecordFlag(f.Index,value);break;
            case "LA_PURCHASE":((IMoveShop8Mastery)p).SetPurchasedRecordFlag(f.Index,value);break;
            case "LA_MASTERY":((IMoveShop8Mastery)p).SetMasteredRecordFlag(f.Index,value);break;
            case "ZA_PLUS":((IPlusRecord)p).SetMovePlusFlag(f.Index,value);break;
            default:throw new IOException("Unknown flag");
        }
    }
    static List<Flag[]> Candidates(PKM p){
        var list=new List<Flag[]>();
        void Add(params Flag[] flags){var missing=flags.Where(f=>!Get(p,f)).ToArray();if(missing.Length>0)list.Add(missing);}
        if(p is PA8&&p is IMoveShop8Mastery la){
            var (learn,master)=LearnSource8LA.GetLearnsetAndMastery(p.Species,p.Form);
            var permit=la.Permit;var moves=permit.RecordPermitIndexes;
            for(int i=0;i<Math.Min(permit.RecordCountUsed,moves.Length);i++){
                if(!permit.IsRecordPermitted(i))continue;
                ushort m=moves[i];
                // A move already learnable by level need not be purchased.
                if(learn.TryGetLevelLearnMove(m,out var lv)&&lv<=p.CurrentLevel)
                    Add(new Flag("LA_MASTERY",i,m));
                else Add(new Flag("LA_PURCHASE",i,m),new Flag("LA_MASTERY",i,m));
            }
        }else if(p is PA9&&p is IPlusRecord&&p.PersonalInfo is PersonalInfo9ZA pi){
            var (learn,plus)=LearnSource9ZA.GetLearnsetAndPlus(p.Species,p.Form);
            var moves=pi.PlusMoveIndexes;var tm=pi.RecordPermitIndexes;
            for(int i=0;i<Math.Min(pi.PlusCountUsed,moves.Length);i++){
                ushort m=moves[i];int j=tm.IndexOf(m);
                if(learn.TryGetLevelLearnMove(m,out var lv)&&lv<=p.CurrentLevel||j>=0&&pi.GetIsLearnTM(j))
                    Add(new Flag("ZA_PLUS",i,m));
            }
        }else if(p is ITechRecord r&&p.Context is EntityContext.Gen8 or EntityContext.Gen9){
            var permit=r.Permit;var moves=permit.RecordPermitIndexes;
            for(int i=0;i<Math.Min(permit.RecordCountUsed,moves.Length);i++)
                if(permit.IsRecordPermitted(i))Add(new Flag("TR_TM",i,moves[i]));
        }
        return list;
    }
    static bool Valid(PKM p,IEncounterable enc){p.RefreshChecksum();var a=new LegalityAnalysis(p);return p.ChecksumValid&&a.Valid&&Equals(enc,a.EncounterOriginal)&&(p is not IPlusRecord z||!z.GetMovePlusFlagAnyImpossible());}
    public static int Run(string path,string output){
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
        var copy=save.Clone();var bag=save.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).ToArray();
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
        var changes=new Dictionary<int,PKM>();int occupied=0,fixedSkipped=0,targets=0,tests=0,groups=0,rejected=0;
        var added=new Dictionary<string,int>();
        using var flags=new StreamWriter(Path.Combine(output,"flags.tsv"));flags.WriteLine("Slot\tSpecies\tForm\tLevel\tKind\tIndex\tMove\tStatus");
        foreach(var (old,i) in prior.Select((p,i)=>(p,i))){
            if(old.Species==0)continue;occupied++;
            var a=new LegalityAnalysis(old);if(!a.Valid||!old.ChecksumValid)throw new IOException("Illegal baseline");
            if(a.EncounterMatch is MysteryGift||a.EncounterOriginal is MysteryGift or IFixedTrainer {IsFixedTrainer:true}||!RealCarrier.Own(old,save)||old is IHomeTrack {HasTracker:true}||save.IsBoxSlotOverwriteProtected(i)){fixedSkipped++;continue;}
            var enc=a.EncounterOriginal;var candidates=Candidates(old);if(candidates.Count==0)continue;targets++;groups+=candidates.Count;
            var p=old.Clone();var all=candidates.SelectMany(x=>x).Distinct().ToArray();var accepted=new List<Flag>();
            foreach(var f in all)Set(p,f,true);tests++;
            if(Valid(p,enc))accepted.AddRange(all);
            else{
                p=old.Clone();
                foreach(var group in candidates){
                    var missing=group.Where(f=>!Get(p,f)).ToArray();if(missing.Length==0)continue;
                    var q=p.Clone();foreach(var f in missing)Set(q,f,true);tests++;
                    if(Valid(q,enc)){p=q;accepted.AddRange(missing);continue;}
                    // If purchase + mastery is incompatible, try each individually.
                    foreach(var f in missing){
                        q=p.Clone();Set(q,f,true);tests++;
                        if(Valid(q,enc)){p=q;accepted.Add(f);}
                        else {rejected++;flags.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{f.Kind}\t{f.Index}\t{f.Move}\tREJECTED");}
                    }
                }
            }
            if(accepted.Count==0)continue;
            if(!Valid(p,enc))throw new IOException("Final illegal");
            var undo=p.Clone();foreach(var f in accepted.Distinct())Set(undo,f,false);undo.RefreshChecksum();
            if(!Stored(undo).SequenceEqual(Stored(old)))throw new IOException("Nonrecord stored bytes changed");
            copy.SetBoxSlotAtIndex(p,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
            var back=copy.GetBoxSlotAtIndex(i);if(!Stored(back).SequenceEqual(Stored(p)))throw new IOException("Write mismatch");
            changes[i]=back;
            foreach(var f in accepted.Distinct()){added[f.Kind]=added.GetValueOrDefault(f.Kind)+1;flags.WriteLine($"{i}\t{old.Species}\t{old.Form}\t{old.CurrentLevel}\t{f.Kind}\t{f.Index}\t{f.Move}\tPASS");}
        }
        var data=changes.Count==0?source:copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
        if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=save.Version||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(x=>x.Items.Select(i=>(x.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier");
        for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party");
        for(int i=0;i<prior.Length;i++){
            var p=read.GetBoxSlotAtIndex(i);if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i])))throw new IOException("Readback slot");
            if(p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException("Readback legality");
        }
        if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Original changed");
        File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
        var json=JsonSerializer.Serialize(new{occupied,fixedSkipped,targets,groups,tests,rejected,changed=changes.Count,added,sourceSHA256=Hash(source),outputSHA256=Hash(data),limitation="Adds current-species compatible records only, verified by existing PKHeX rules; not proof of actual gameplay history. ZA TM use flags deliberately excluded. Existing flags, levels and moves retained; no HOME or simulation."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}