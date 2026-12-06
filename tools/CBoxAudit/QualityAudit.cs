using PKHeX.Core;
using System.Text.Json;

internal static class QualityAudit
{
    static Nature Preferred(PKM p)
    {
        var pi=p.PersonalInfo;
        return pi.ATK>=pi.SPA?(pi.SPE>=90?Nature.Jolly:Nature.Adamant):(pi.SPE>=90?Nature.Timid:Nature.Modest);
    }
    static int IV(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
    static int EV(PKM p)=>p.EV_HP+p.EV_ATK+p.EV_DEF+p.EV_SPA+p.EV_SPD+p.EV_SPE;
    static bool Classified(string file)=>file.Split(Path.DirectorySeparatorChar).Any(x=>x is "A-Normal" or "B-Shiny" or "B-PendingLock" or "E-Alpha" or "F-NonAlpha");
    static string Read(PKM p,string name)=>p.GetType().GetProperty(name)?.GetValue(p)?.ToString()??"NA";
    static bool Same(PKM p, PKM q)=>p.Species==q.Species&&p.Form==q.Form&&p.Gender==q.Gender&&p.IsShiny==q.IsShiny&&p.Version==q.Version&&p.ID32==q.ID32&&p.OriginalTrainerName==q.OriginalTrainerName&&p.PID==q.PID&&p.EncryptionConstant==q.EncryptionConstant&&IV(p)==IV(q)&&p.Nature==q.Nature;
    static bool Valid(PKM p,EntityContext ctx)
    {
        p.RefreshChecksum();
        if(!new LegalityAnalysis(p).Valid)return false;
        var b=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(b);
        var q=EntityFormat.GetFromBytes(b.ToArray(),ctx);
        if(q is null||!q.ChecksumValid||!new LegalityAnalysis(q).Valid)return false;
        var b2=new byte[q.SIZE_PARTY];q.WriteDecryptedDataParty(b2);
        return b.SequenceEqual(b2);
    }
    public static int Run(string game,string input,string output,string? template=null,bool? alpha=null)
    {
        var v=Enum.Parse<GameVersion>(game);
        var save=template is null?BlankSaveFile.Get(v,"CBOX",LanguageID.English):RealCarrier.Load(template);
        if(save.Version!=v)throw new IOException("Carrier version mismatch");
        EncounterEvent.RefreshMGDB();
        Directory.CreateDirectory(output);
        var targets=new HashSet<(ushort,byte)>();
        for(ushort s=1;s<=save.MaxSpeciesID;s++)
        {
            if(!save.Personal.IsSpeciesInGame(s))continue;
            for(byte f=0;f<save.Personal[s].FormCount;f++)
                if(save.Personal.IsPresentInGame(s,f)&&!FormInfo.IsLordForm(s,f,save.Context)&&!FormInfo.IsBattleOnlyForm(s,f,save.Generation)&&!FormInfo.IsFusedForm(s,f,save.Generation))targets.Add((s,f));
        }
        var pool=new Dictionary<(ushort,byte),List<PKM>>();
        int files=0,invalid=0,shiny=0,normal=0,missing=0,six=0,shiny6=0,selectedValid=0,modified=0,fixedSources=0;
        var selection=new List<PKM>(); int ownRejected=0,ownMatched=0,ownRegenerated=0,ownFixed=0,ownPidRule=0;int preferredNative=0,preferredEffective=0,moveSlots=0,otMemoryPresent=0,htMemoryPresent=0,heldItemPresent=0;
        var diagnostic=new Dictionary<string,int>(); int form_trials=0,form_added_shiny=0,form_added_normal=0,alcremie_variants=0;
        var attempted=new Dictionary<string,int>();var accepted=new Dictionary<string,int>();var rejected=new Dictionary<string,int>();
        void Count(Dictionary<string,int> d,string key)=>d[key]=d.GetValueOrDefault(key)+1;
        foreach(var file in Directory.EnumerateFiles(input,"*",SearchOption.AllDirectories).Order())
        {
            if(!Classified(file)||Path.GetExtension(file).ToLowerInvariant() is not (".pb7" or ".pb8" or ".pk8" or ".pk9" or ".pa8" or ".pa9"))continue;
            files++;
            try{
                var p=EntityFormat.GetFromBytes(File.ReadAllBytes(file),save.Context);
                if(p is null||p.GetType()!=save.PKMType||!p.ChecksumValid||p.IsEgg||!targets.Contains((p.Species,p.Form))||!Valid(p,save.Context)){invalid++;continue;}
                if(alpha.HasValue && (p is not IAlphaReadOnly ar || ar.IsAlpha!=alpha.Value))continue;
                if(new LegalityAnalysis(p).EncounterOriginal is MysteryGift)continue;
                if(!pool.TryGetValue((p.Species,p.Form),out var a))pool[(p.Species,p.Form)]=a=[];
                a.Add(p);
            }catch(Exception){invalid++;}
        }
        if(files==0)throw new IOException("No classified candidates");
        // Snapshot sources: no recursive use of speculative results.
        var seed=pool.Values.SelectMany(x=>x).GroupBy(x=>x.Species).ToDictionary(x=>x.Key,x=>x.OrderByDescending(p=>p.IsShiny).ThenByDescending(IV).ThenBy(p=>p.CurrentLevel).ToArray());
        using(var forms=new StreamWriter(Path.Combine(output,"form-change-audit.tsv")))
        {
            forms.WriteLine("Species\tForm\tSourceForm\tShiny\tResult");
            foreach(var k in targets.OrderBy(x=>x.Item1).ThenBy(x=>x.Item2))
            {
                if(pool.TryGetValue(k,out var current)&&current.Any(p=>p.IsShiny))continue;
                if(!seed.TryGetValue(k.Item1,out var candidates))continue;
                foreach(var src in candidates.GroupBy(p=>(p.Form,p.IsShiny,p.Version)).Select(x=>x.First()).Take(32))
                {
                    if(src.Form==k.Item2||!FormInfo.IsFormChangeable(src.Species,src.Form,k.Item2,src.Context,save.Context))continue;
                    if(!src.IsShiny&&pool.ContainsKey(k))continue;
                    form_trials++;
                    var p=src.Clone();var enc=new LegalityAnalysis(src).EncounterOriginal;
                    try{
                        p.Form=k.Item2;
                        p.RefreshAbility(p.AbilityNumber==4?2:p.AbilityNumber==2?1:0);
                        p.ResetPartyStats();
                        if(p is PB7 b7)b7.ResetCalculatedValues();
                        if(!Valid(p,save.Context)||!Equals(enc,new LegalityAnalysis(p).EncounterOriginal))continue;
                        if(!pool.TryGetValue(k,out var a))pool[k]=a=[];
                        a.Add(p);
                        if(p.IsShiny)form_added_shiny++;else form_added_normal++;
                        forms.WriteLine($"{k.Item1}\t{k.Item2}\t{src.Form}\t{src.IsShiny}\tLEGAL_SAME_SPECIES_FORM_CHANGE");
                        if(p.IsShiny)break;
                    }catch(Exception){}
                }
            }
        }
        using var log=new StreamWriter(Path.Combine(output,"selected-quality.tsv"));
        log.WriteLine("Species\tForm\tColorStatus\tIVTotal\tLevel\tOrigin\tNature\tMoves\tRelearn\tEVTotal\tAVTotal\tGVEffective\tDynamax\tGmax\tTera\tHeldItem\tOTMemory\tHTMemory\tAcceptedEdits\tRejectedEdits");
        foreach(var k in targets.OrderBy(x=>x.Item1).ThenBy(x=>x.Item2))
        {
            if(!pool.TryGetValue(k,out var a)){missing++;log.WriteLine($"{k.Item1}\t{k.Item2}\tMISSING");continue;}
            var p=a.OrderByDescending(x=>x.IsShiny).ThenByDescending(IV).ThenByDescending(x=>x.Nature==Preferred(x)).ThenBy(x=>x.CurrentLevel).ThenByDescending(x=>x.Version==v).First().Clone();
            if(template is not null)
            {
                PKM? prepared=null;string status="OWN_UNRESOLVED";
                var ordered=a.OrderByDescending(x=>x.IsShiny).ThenByDescending(IV).ThenBy(x=>x.CurrentLevel).ToArray();
                void Offer(PKM? candidate,string candidateStatus)
                {
                    if(candidate is null)return;
                    if(prepared is null || candidate.IsShiny&&!prepared.IsShiny || candidate.IsShiny==prepared.IsShiny&&IV(candidate)>IV(prepared))
                    {prepared=candidate;status=candidateStatus;}
                }
                if(alpha.HasValue)
                {
                    foreach(var src in ordered)
                    {
                        Offer(RealCarrier.ReplayIdentity(src,save,out var candidateStatus),candidateStatus);
                        if(prepared?.IsShiny==true&&IV(prepared)==186)break;
                    }
                }
                if(prepared?.IsShiny!=true || IV(prepared)!=186)
                foreach(var src in ordered.GroupBy(x=>(x.IsShiny,x.Version,new LegalityAnalysis(x).EncounterOriginal)).Select(x=>x.First()).Take(alpha.HasValue?2:12))
                {
                    Offer(RealCarrier.Prepare(src,save,Preferred(src),out var candidateStatus),candidateStatus);
                    if(prepared?.IsShiny==true&&IV(prepared)==186)break;
                }
                if(prepared is null){ownRejected++;missing++;log.WriteLine($"{k.Item1}\t{k.Item2}\tOWN_ID_UNRESOLVED");continue;}
                p=prepared;
                if(status=="OWN_ALREADY")ownMatched++;else if(status=="OWN_REGENERATED")ownRegenerated++;else if(status=="OWN_PID_RULE_LEGALITY")ownPidRule++;else ownFixed++;
            }

            if(p.IsShiny){shiny++;if(IV(p)==186)shiny6++;}else normal++;
            if(IV(p)==186)six++;
            var before=p.Clone();var enc=new LegalityAnalysis(p).EncounterOriginal;
            var ok=new List<string>();var bad=new List<string>();
            void Try(string name,Action<PKM> change)
            {
                Count(attempted,name);
                var q=p.Clone();
                try{
                    change(q);q.ResetPartyStats();if(q is PB7 b7)b7.ResetCalculatedValues();
                    if(Same(before,q)&&Valid(q,save.Context)&&Equals(enc,new LegalityAnalysis(q).EncounterOriginal)){
                        p=q;ok.Add(name);Count(accepted,name);return;
                    }
                var failure=new LegalityAnalysis(q);if(!failure.Valid)Count(diagnostic,name+":"+failure.Report().Replace('\r',' ').Replace('\n',' '));
                }catch(Exception ex){Count(diagnostic,name+":"+ex.GetType().Name);}
                bad.Add(name);Count(rejected,name);
            }
            if(enc is MysteryGift or IFixedTrainer {IsFixedTrainer:true})fixedSources++;
            else
            {
                if(p is IAwakened)Try("AV200",q=>((IAwakened)q).AwakeningMaximize());
                if(p is IGanbaru)Try("GV10",q=>{
                    var g=(IGanbaru)q;
                    g.GV_HP=(byte)(10-GanbaruExtensions.GetBias(q.IV_HP));g.GV_ATK=(byte)(10-GanbaruExtensions.GetBias(q.IV_ATK));
                    g.GV_DEF=(byte)(10-GanbaruExtensions.GetBias(q.IV_DEF));g.GV_SPA=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPA));
                    g.GV_SPD=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPD));g.GV_SPE=(byte)(10-GanbaruExtensions.GetBias(q.IV_SPE));
                });
                if(save.Context==EntityContext.Gen8 && p is IDynamaxLevel)Try("Dynamax10",q=>((IDynamaxLevel)q).DynamaxLevel=10);
                if(save.Context==EntityContext.Gen8 && p is IGigantamax)Try("Gmax",q=>((IGigantamax)q).CanGigantamax=true);
                if(p is ITeraType && TeraTypeUtil.CanChangeTeraType(p.Species))
                    Try("STABTera",q=>((ITeraType)q).SetTeraType(TeraTypeUtil.GetTeraTypeImport(q.PersonalInfo.Type1,q.PersonalInfo.Type2)));
                if(save.Context is EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen9 or EntityContext.Gen9a)
                    Try("EV510RoleHeuristic",q=>{
                        var pi=q.PersonalInfo;
                        q.EV_HP=q.EV_ATK=q.EV_DEF=q.EV_SPA=q.EV_SPD=q.EV_SPE=0;
                        if(pi.ATK>=pi.SPA)q.EV_ATK=252;else q.EV_SPA=252;
                        if(pi.SPE>=75){q.EV_SPE=252;q.EV_HP=6;}else{q.EV_HP=252;q.EV_DEF=6;}
                    });
            }
            if(enc is not MysteryGift && enc is not IFixedTrainer {IsFixedTrainer:true})
            {
                if(save.Context is EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen8a or EntityContext.Gen9 or EntityContext.Gen9a)
                    Try("PreferredStatNature",q=>q.StatAlignment=Preferred(q));
                Try("SuggestedRelearn",q=>{
                    Span<ushort> moves=stackalloc ushort[4];moves.Clear();
                    new LegalityAnalysis(q).GetSuggestedRelearnMovesFromEncounter(moves);
                    q.SetRelearnMoves(moves);
                });
                if(p.Move1==0||p.Move2==0||p.Move3==0||p.Move4==0)
                    Try("SuggestedCurrentMoves",q=>{
                        Span<ushort> moves=stackalloc ushort[4];moves.Clear();
                        new LegalityAnalysis(q).GetSuggestedCurrentMoves(moves);
                        int CountMoves(PKM x)=>(x.Move1!=0?1:0)+(x.Move2!=0?1:0)+(x.Move3!=0?1:0)+(x.Move4!=0?1:0);
                        int old=CountMoves(q);q.SetMoves(moves);q.HealPP();
                        if(CountMoves(q)<old)throw new InvalidOperationException("Move count regressed");
                    });
                if(save.Context==EntityContext.Gen8 && p is IMemoryHT ht && p.CurrentHandler==1 && ht.HandlingTrainerMemory==0)
                    Try("TradeMemoryHT8",q=>((IMemoryHT)q).SetTradeMemoryHT8());
            }
            if(p.Species==(ushort)Species.Alcremie && p is IFormArgument)
            {
                for(uint deco=0;deco<=FormArgumentUtil.GetFormArgumentMax(p.Species,p.Form,p.Context);deco++)
                {
                    var variant=p.Clone();((IFormArgument)variant).FormArgument=deco;
                    if(Valid(variant,save.Context)&&Equals(enc,new LegalityAnalysis(variant).EncounterOriginal))alcremie_variants++;
                }
            }
            if(!Valid(p,save.Context)||!Same(before,p))throw new InvalidOperationException("Selected readback failed");
            if(p.Nature==Preferred(p))preferredNative++;if(p.StatAlignment==Preferred(p))preferredEffective++;
            moveSlots+=(p.Move1!=0?1:0)+(p.Move2!=0?1:0)+(p.Move3!=0?1:0)+(p.Move4!=0?1:0);
            if(p is IMemoryOT ot && ot.OriginalTrainerMemory!=0)otMemoryPresent++;
            if(p is IMemoryHT hm && hm.HandlingTrainerMemory!=0)htMemoryPresent++;
            if(p.HeldItem!=0)heldItemPresent++;
            selectedValid++;selection.Add(p.Clone());if(ok.Count>0)modified++;
            string av=p is IAwakened aw?aw.AwakeningSum().ToString():"NA";
            string gv=p is IGanbaru g?string.Join(",",g.GV_HP+GanbaruExtensions.GetBias(p.IV_HP),g.GV_ATK+GanbaruExtensions.GetBias(p.IV_ATK),g.GV_DEF+GanbaruExtensions.GetBias(p.IV_DEF),g.GV_SPA+GanbaruExtensions.GetBias(p.IV_SPA),g.GV_SPD+GanbaruExtensions.GetBias(p.IV_SPD),g.GV_SPE+GanbaruExtensions.GetBias(p.IV_SPE)):"NA";
            log.WriteLine(string.Join("\t",new object[]{k.Item1,k.Item2,p.IsShiny?"SHINY":"NORMAL_LOCK_UNPROVEN",IV(p),p.CurrentLevel,p.Version,p.Nature,$"{p.Move1},{p.Move2},{p.Move3},{p.Move4}",$"{p.RelearnMove1},{p.RelearnMove2},{p.RelearnMove3},{p.RelearnMove4}",EV(p),av,gv,Read(p,"DynamaxLevel"),Read(p,"CanGigantamax"),Read(p,"TeraType"),p.HeldItem,Read(p,"OriginalTrainerMemory"),Read(p,"HandlingTrainerMemory"),string.Join(",",ok),string.Join(",",bad)}));
        }
        if(shiny+normal+missing!=targets.Count)throw new InvalidOperationException("Target count invariant");
        var packing=template is null?PackSmoke(save,selection,output):RealCarrier.Pack(template,save,selection,output);
        var json=JsonSerializer.Serialize(new {game,alpha,packing,targets=targets.Count,files,invalid,shiny,normal_only_unproven=normal,missing,selected_true6v=six,selected_shiny_true6v=shiny6,selected_valid_readback=selectedValid,selected_with_accepted_edits=modified,fixed_sources_preserved=fixedSources,ownRejected,ownMatched,ownRegenerated,ownFixed,ownPidRule,preferredNative,preferredEffective,moveSlots,otMemoryPresent,htMemoryPresent,heldItemPresent,form_trials,form_added_shiny,form_added_normal,alcremie_variants,attempted,accepted,rejected,diagnostic,final_ready=false,limitation="Merged real historical and neutral proof candidate files. Trial edits in memory only, no PKM export; accepted edits not necessarily changes or optimal competitive sets. No lock proof, no full gender/argument completeness; Alcremie decoration probes counted separately, no actual customer save writes. Source OT identity not changed."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }

    static object PackSmoke(SaveFile save,List<PKM> selected,string output)
    {
        var slots=Enumerable.Range(0,save.SlotCount).Where(i=>!save.IsBoxSlotOverwriteProtected(i)&&save.GetBoxSlotAtIndex(i).Species==0).ToArray();
        if(slots.Length==0) return new {capacity=0,planned=selected.Count,verified=0,failed=selected.Count,reason="No safe slots in synthetic carrier"};
        int volumes=(selected.Count+slots.Length-1)/slots.Length,verified=0,failed=0,dexSeen=0,dexCaught=0,dexFailures=0,dexOutOfScope=0,dexInScopeUnregistered=0,dexFormChecked=0,dexFormSeen=0;
        using var log=new StreamWriter(Path.Combine(output,"packing-plan.tsv"));
        log.WriteLine("Volume\tBox\tSlot\tSpecies\tForm\tColor\tIVTotal\tSlotReadback\tDexSeen\tDexCaught\tDetail");
        for(int volume=0;volume<volumes;volume++)
        {
            var carrier=save.Clone();
            var batch=selected.Skip(volume*slots.Length).Take(slots.Length).ToArray();
            for(int i=0;i<batch.Length;i++)
            {
                var p=batch[i];int slot=slots[i];string result="UNVERIFIED",seen="NA",caught="NA",detail="";
                try
                {
                    carrier.SetBoxSlotAtIndex(p.Clone(),slot,EntityImportSettings.Verbatim);
                    var back=carrier.GetBoxSlotAtIndex(slot);
                    var a=new byte[p.SIZE_STORED];var b=new byte[back.SIZE_STORED];
                    p.WriteDecryptedDataStored(a);back.WriteDecryptedDataStored(b);
                    if(!a.SequenceEqual(b)||!back.ChecksumValid||!new LegalityAnalysis(back).Valid)
                        throw new InvalidOperationException("Stored bytes or legality mismatch");
                    verified++;result="STORED_BYTES_MATCH";
                    // Independent dex trial on a scratch carrier, not on any real customer save.
                    try
                    {
                        carrier.SetBoxSlotAtIndex(back.Clone(),slot,EntityImportSettings.FromFlags(EntityImportFlags.Dex));
                        var after=carrier.GetBoxSlotAtIndex(slot);
                        var c=new byte[after.SIZE_STORED];after.WriteDecryptedDataStored(c);
                        if(!a.SequenceEqual(c)||!after.ChecksumValid)throw new InvalidOperationException("Dex write altered slot");
                        bool s=carrier.GetSeen(p.Species),t=carrier.GetCaught(p.Species);
                        if(carrier is SAV8SWSH sw){if(!sw.Zukan.GetEntry(p.Species,out _)){dexOutOfScope++;detail="OUTSIDE_DEX_INDEX";}else{if(!s||!t)dexInScopeUnregistered++;dexFormChecked++;int region=(p.Gender==1?1:0)+(p.IsShiny?2:0);if(sw.Zukan.GetSeenRegion(p.Species,p.Form,region))dexFormSeen++;}}
                        seen=s.ToString();caught=t.ToString();if(s)dexSeen++;if(t)dexCaught++;
                    }
                    catch(Exception ex){dexFailures++;detail="DEX:"+ex.GetType().Name;}
                }
                catch(Exception ex){failed++;detail=ex.GetType().Name+":"+ex.Message.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');}
                log.WriteLine($"{volume+1}\t{slot/carrier.BoxSlotCount+1}\t{slot%carrier.BoxSlotCount+1}\t{p.Species}\t{p.Form}\t{(p.IsShiny?"SHINY":"NORMAL_PENDING")}\t{IV(p)}\t{result}\t{seen}\t{caught}\t{detail}");
            }
        }
        return new {capacity=slots.Length,box_count=save.BoxCount,slots_per_box=save.BoxSlotCount,volumes,planned=selected.Count,verified,failed,dex_seen_readback=dexSeen,dex_caught_readback=dexCaught,dexFailures,dexOutOfScope,dexInScopeUnregistered,dexFormChecked,dexFormSeen,limitation="Synthetic carrier in-memory only. Species-level flags, not full form dex. No real save serialized, no customer entity bytes published. Ordinary dex candidates only, excludes separate event set."};
    }
}
