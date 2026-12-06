using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class TrainingSizeAudit
{
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    static int MoveCount(PKM p)=>p.MoveCount;
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static bool SameOrigin(PKM a,PKM b)=>a.Species==b.Species&&a.Form==b.Form&&a.Gender==b.Gender&&a.ID32==b.ID32&&a.OriginalTrainerName==b.OriginalTrainerName&&a.OriginalTrainerGender==b.OriginalTrainerGender&&a.Language==b.Language&&a.Version==b.Version&&a.PID==b.PID&&a.EncryptionConstant==b.EncryptionConstant&&a.Nature==b.Nature&&a.CurrentLevel==b.CurrentLevel&&a.MetLevel==b.MetLevel&&a.IsShiny==b.IsShiny&&a.Ability==b.Ability&&a.AbilityNumber==b.AbilityNumber&&a.HeldItem==b.HeldItem&&a.IV_HP==b.IV_HP&&a.IV_ATK==b.IV_ATK&&a.IV_DEF==b.IV_DEF&&a.IV_SPA==b.IV_SPA&&a.IV_SPD==b.IV_SPD&&a.IV_SPE==b.IV_SPE&&a.EV_HP==b.EV_HP&&a.EV_ATK==b.EV_ATK&&a.EV_DEF==b.EV_DEF&&a.EV_SPA==b.EV_SPA&&a.EV_SPD==b.EV_SPD&&a.EV_SPE==b.EV_SPE;
    static Nature Preferred(PKM p){var pi=p.PersonalInfo;return pi.ATK>=pi.SPA?(pi.SPE>=90?Nature.Jolly:Nature.Adamant):(pi.SPE>=90?Nature.Timid:Nature.Modest);}
    static string Seed(PKM p,IEncounterable e)=>e switch{
        EncounterSlot9a x=>x.TryGetSeed(p,out ulong s)==SeedCorrelationResult.Success?s.ToString("X16"):"NONE",
        EncounterStatic9a x=>x.TryGetSeed(p,out ulong s)==SeedCorrelationResult.Success?s.ToString("X16"):"NONE",
        EncounterGift9a x=>x.TryGetSeed(p,out ulong s)==SeedCorrelationResult.Success?s.ToString("X16"):"NONE",
        _=>"UNAVAILABLE"};
    public static int Run(string path,string output,bool apply=false)
    {
        var bytes=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var copy=save.Clone();var prior=Enumerable.Range(0,save.SlotCount).Select(i=>save.GetBoxSlotAtIndex(i)).ToArray();
        var changes=new Dictionary<int,PKM>();
        var approved=apply?File.ReadLines(Environment.GetEnvironmentVariable("CBOX_APPROVED_SLOTS")??throw new IOException("Missing approved slots")).Skip(1).Select(x=>x.Split('\t')).ToDictionary(x=>int.Parse(x[0]),x=>(Nature:x[1]=="PASS",Move:x[2]=="PASS_APPEND",Count:int.Parse(x[3]))):null;
        var bag=save.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).ToArray();
        var party=Enumerable.Range(0,save.PartyCount).Select(i=>Stored(save.GetPartySlotAtIndex(i))).ToArray();
        int occupied=0,legal=0,fixedSource=0,natureTargets=0,naturePass=0,moveTargets=0,moveGain=0,moveFull=0,sizeTargets=0,sizeLegal=0,sizeSameSeed=0;
        using var log=new StreamWriter(Path.Combine(output,"training.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tLevel\tSource\tScope\tNature\tAlignment\tPreferred\tNatureProbe\tMovesBefore\tMovesAfter\tMoveProbe\tReason");
        using var sl=new StreamWriter(Path.Combine(output,"size.tsv"));
        sl.WriteLine("Slot\tSpecies\tForm\tAlpha\tSource\tScaleBefore\tHeightBefore\tWeightBefore\tMaxProbeLegal\tSeedBefore\tSeedAfter\tSameSeed\tReason");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;occupied++;
            var a=new LegalityAnalysis(p);if(!p.ChecksumValid||!a.Valid)throw new IOException($"Baseline invalid {i}");legal++;
            var e=a.EncounterOriginal;var want=Preferred(p);
            bool fixedGift=e is MysteryGift or IFixedTrainer {IsFixedTrainer:true};
            if(fixedGift)fixedSource++;
            bool Test(PKM q,out string reason){
                q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();q.RefreshChecksum();
                var la=new LegalityAnalysis(q);reason=Clean(la.Report());
                return la.Valid&&q.ChecksumValid&&Equals(e,la.EncounterOriginal)&&q.PID==p.PID&&q.EncryptionConstant==p.EncryptionConstant&&q.IVTotal==p.IVTotal&&q.ID32==p.ID32&&q.CurrentLevel==p.CurrentLevel&&q.IsShiny==p.IsShiny;
            }
            var candidate=p.Clone();string np="UNCHANGED",mp="UNCHANGED",reason="";var before=MoveCount(p);int after=before;
            if(!fixedGift&&(!apply||approved!.ContainsKey(i))){
                if((!apply||approved![i].Nature)&&p.StatAlignment!=want&&save.Context is EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen8a or EntityContext.Gen9 or EntityContext.Gen9a){
                    natureTargets++;var q=p.Clone();q.StatAlignment=want;
                    if(Test(q,out string why)&&q.Nature==p.Nature){naturePass++;np="PASS";candidate=q;}else{np="REJECT";reason+=why;}
                }
                if(before<4&&(!apply||approved![i].Move)){
                    moveTargets++;
                    Span<ushort> suggested=stackalloc ushort[4];
                    for(int attempt=0;attempt<(apply?128:1);attempt++){
                        var q=candidate.Clone();suggested.Clear();
                        a.GetSuggestedCurrentMoves(suggested);
                        var moves=new List<ushort>(new[]{p.Move1,p.Move2,p.Move3,p.Move4}.Where(x=>x!=0));
                        foreach(var m in suggested)if(m!=0&&!moves.Contains(m)&&moves.Count<4)moves.Add(m);
                        while(moves.Count<4)moves.Add(0);
                        q.SetMoves(moves.ToArray());q.HealPP();
                        if(MoveCount(q)>before&&(!apply||MoveCount(q)==approved![i].Count)&&Test(q,out string why)){after=MoveCount(q);moveGain++;if(after==4)moveFull++;mp="PASS_APPEND";candidate=q;break;}
                    }
                    if(mp!="PASS_APPEND"){mp="NO_PROVEN_GAIN";reason+=" No accepted append from suggested moves.";}

                }
            }
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.CurrentLevel}\t{e.GetType().Name}\t{(fixedGift?"FIXED_PRESERVED":"COLLECTION")}\t{p.Nature}\t{p.StatAlignment}\t{want}\t{np}\t{before}\t{after}\t{mp}\t{Clean(reason)}");
            if(apply&&approved!.TryGetValue(i,out var required)&&(required.Nature!=(np=="PASS")||required.Move!=(mp=="PASS_APPEND")))throw new IOException($"Approved candidate not reproduced {i}");
            if(apply&&(np=="PASS"||mp=="PASS_APPEND")){
                if(save.IsBoxSlotOverwriteProtected(i)||!SameOrigin(p,candidate)||!Test(candidate,out _)||!new[]{p.Move1,p.Move2,p.Move3,p.Move4}.Where(m=>m!=0).All(candidate.HasMove))throw new IOException($"Unsafe candidate {i}");
                copy.SetBoxSlotAtIndex(candidate,i,EntityImportSettings.FromFlags(EntityImportFlags.Checksum));
                if(!Stored(copy.GetBoxSlotAtIndex(i)).SequenceEqual(Stored(candidate)))throw new IOException($"Write mismatch {i}");
                changes[i]=candidate;
            }
            if(!apply&&!fixedGift&&p is IScaledSize3 {Scale:not 255}&&p is PA8 or PA9){
                sizeTargets++;var q=p.Clone();byte h,w,scale;
                if(p is PA8 la){h=la.HeightScalar;w=la.WeightScalar;scale=la.Scale;var t=(PA8)q;t.HeightScalar=255;t.WeightScalar=255;t.Scale=255;t.ResetHeight();t.ResetWeight();}
                else{var za=(PA9)p;h=za.HeightScalar;w=za.WeightScalar;scale=za.Scale;var t=(PA9)q;t.HeightScalar=255;t.WeightScalar=255;t.Scale=255;}
                var bs=Seed(p,e);bool valid=Test(q,out string why);var ns=valid?Seed(q,e):"NOT_TESTED";bool same=bs!="NONE"&&bs!="UNAVAILABLE"&&bs==ns;
                if(valid)sizeLegal++;if(valid&&same)sizeSameSeed++;
                sl.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p is IAlphaReadOnly {IsAlpha:true}}\t{e.GetType().Name}\t{scale}\t{h}\t{w}\t{valid}\t{bs}\t{ns}\t{same}\t{why}");
            }
        }
        if(apply){
            if(changes.Count!=approved!.Count)throw new IOException("Approved count mismatch");
            var data=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(data.ToArray(),path)??throw new IOException("Readback");
            if(!read.ChecksumsValid||!read.IsVersionValid()||read.ID32!=save.ID32||read.OT!=save.OT||read.Gender!=save.Gender||read.Language!=save.Language||read.PartyCount!=party.Length||!read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(bag))throw new IOException("Carrier changed");
            for(int i=0;i<party.Length;i++)if(!Stored(read.GetPartySlotAtIndex(i)).SequenceEqual(party[i]))throw new IOException("Party changed");
            for(int i=0;i<prior.Length;i++){
                var p=read.GetBoxSlotAtIndex(i);
                if(!Stored(p).SequenceEqual(Stored(changes.GetValueOrDefault(i)??prior[i]))||p.Species!=0&&(!p.ChecksumValid||!new LegalityAnalysis(p).Valid))throw new IOException($"Readback mismatch {i}");
            }
            File.WriteAllBytes(Path.Combine(output,Path.GetFileName(path)),data);
        }
        if(!bytes.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
        var summary=JsonSerializer.Serialize(new{occupied,legal,fixedSource,natureTargets,naturePass,moveTargets,moveGain,moveFull,sizeTargets,sizeLegal,sizeSameSeed,apply,changed=changes.Count,limitation="Nature is a base-stat heuristic, moves append only at current level. Max size probe is not native generation proof; LA seed recovery not attempted. Apply mode writes only verified nature and move changes. No HOME or emulator test."},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"summary.json"),summary);Console.WriteLine(summary);return 0;
    }
}