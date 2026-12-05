using PKHeX.Core;
using System.Security.Cryptography;

EncounterEvent.RefreshMGDB();
if(args.Length==4 && args[0]=="diagnose-import") DiagnoseImport(args[1],args[2],args[3]);
else if(args.Length==3 && args[0]=="audit-customer-save") AuditCustomerSave(args[1],args[2]);
else if(args.Length==3 && args[0]=="customer-item-apply") CustomerItemApply(args[1],args[2]);
else if(args.Length==3 && args[0]=="customer-native-iv-search") CustomerNativeIVSearch(args[1],args[2]);
else if(args.Length==4 && args[0]=="customer-transfer-preflight") CustomerTransferPreflight(args[1],args[2],args[3]);
else if(args.Length==3 && args[0]=="customer-iv-audit") CustomerIVAudit(args[1],args[2]);
else if(args.Length==3 && args[0]=="customer-item-audit") CustomerItemAudit(args[1],args[2]);
else if(args.Length==3 && args[0]=="audit-dynamax") AuditDynamax(args[1],args[2]);
else if(args.Length==3 && args[0]=="customer-bag-exact") CustomerBagOnly(args[1],args[2],true);
else if(args.Length==3 && args[0]=="customer-bag-only") CustomerBagOnly(args[1],args[2]);
else if(args.Length==2 && args[0]=="inspect-save") InspectSave(args[1]);
else if(args.Length==4 && args[0]=="pack-native") Pack(args[1],args[2],args[3],false,native:true);
else if(args.Length==4 && args[0]=="pack-cindy-clean") Pack(args[1],args[2],args[3],false,clean:true,categoryClean:true,customer:true,cindy:true);
else if(args.Length==4 && args[0]=="pack-customer-clean") Pack(args[1],args[2],args[3],false,clean:true,categoryClean:true,customer:true);
else if(args.Length==4 && args[0]=="pack-customer") Pack(args[1],args[2],args[3],false,customer:true);
else if(args.Length==4 && args[0]=="pack-paired-category-clean") Pack(args[1],args[2],args[3],false,clean:true,categoryClean:true,paired:true);
else if(args.Length==4 && args[0]=="pack-paired-clean") Pack(args[1],args[2],args[3],false,clean:true,paired:true);
else if(args.Length==4 && args[0]=="pack-paired") Pack(args[1],args[2],args[3],false,paired:true);
else if(args.Length==4 && args[0]=="pack-native-category-clean") Pack(args[1],args[2],args[3],false,clean:true,native:true,categoryClean:true);
else if(args.Length==4 && args[0]=="pack-native-clean") Pack(args[1],args[2],args[3],false,clean:true,native:true);
else if(args.Length==4 && args[0]=="derive-low") CindyCoverage.Lower(args[1],args[2],args[3]);
else if(args.Length==4 && args[0]=="audit-preferred") CindyFinalAudit.Audit(args[1],args[2],args[3]);
else if(args.Length==3 && args[0]=="repair-moves") CindyFinalAudit.RepairMoves(args[1],args[2]);
else if(args.Length>=5 && args[0]=="merge") CindyMerge.Run(args[1],args[2],args[3],args[4],args.Skip(5).ToArray());
else if(args.Length==4 && args[0]=="repair") Repair(args[1],args[2],args[3]);
else if(args.Length==4 && args[0]=="pack") Pack(args[1],args[2],args[3],false);
else if(args.Length==4 && args[0]=="pack-clean") Pack(args[1],args[2],args[3],false,clean:true);
else if(args.Length==4 && args[0]=="pack-bag") Pack(args[1],args[2],args[3],true);
else if(args.Length==4 && args[0] is ("smoke" or "smoke-clean"))
{
    Directory.CreateDirectory(args[3]);
    var save=BlankSaveFile.Get(Enum.Parse<GameVersion>(args[1]),"SmokeCarrier",LanguageID.ChineseS);
    save.Gender=1;save.DisplayTID=111111;
    string template=Path.Combine(args[3],"synthetic-template.bin");
    if(args[0]=="smoke") Pack(template,args[2],Path.Combine(args[3],"packed"),true,3,syntheticCarrier:save);
    else
    {
        var seeded=Pack(template,args[2],Path.Combine(args[3],"seed"),false,3,syntheticCarrier:save);
        Pack(template,args[2],Path.Combine(args[3],"packed"),false,clean:true,syntheticCarrier:seeded);
    }
}
else throw new ArgumentException("merge <baseline> <group> <max|low> <output> [batches...] | repair <artifact> <shiny|shiny-deep|shiny-chain|nature|low> <output> | pack[-bag|-clean] <save> <collection> <output> | smoke[-clean] <version> <collection> <output>");

static int Sum(PKM p)=>p.IV_HP+p.IV_ATK+p.IV_DEF+p.IV_SPA+p.IV_SPD+p.IV_SPE;
static bool Alpha(PKM p)=>p is IAlphaReadOnly a && a.IsAlpha;
static bool Valid(PKM p)=>p.ChecksumValid && new LegalityAnalysis(p).Valid;
static bool Identity(PKM p, PKM src)=>CindyMerge.Key(p)==CindyMerge.Key(src) && p.Version==src.Version && p.Context==src.Context &&
    p.ID32==src.ID32 && p.Language==src.Language && p.OriginalTrainerName==src.OriginalTrainerName && p.OriginalTrainerGender==src.OriginalTrainerGender && Alpha(p)==Alpha(src);
static byte[] Serialize(PKM p){var bytes=new byte[p.SIZE_PARTY];p.WriteDecryptedDataParty(bytes);return bytes;}
static string Digest(PKM p)=>Convert.ToHexString(SHA256.HashData(Serialize(p)));
static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
static bool NativeCandidate(PKM p,PKM src,bool shiny)=>!p.IsEgg && Identity(p,src) && p.IsShiny==shiny && Valid(p);
static PKM? Read(string file,EntityContext context)=>EntityFormat.GetFromBytes(File.ReadAllBytes(file),context);
static string Extension(PKM p)=>"."+p.GetType().Name.ToLowerInvariant();
static EntityContext Context(string f)=>Path.GetExtension(f).ToLowerInvariant() switch
{
    ".pb7"=>EntityContext.Gen7b,".pk8"=>EntityContext.Gen8,".pb8"=>EntityContext.Gen8b,
    ".pa8"=>EntityContext.Gen8a,".pk9"=>EntityContext.Gen9,".pa9"=>EntityContext.Gen9a,_=>EntityContext.None
};
static void NewDir(string path){if(Directory.Exists(path)&&Directory.EnumerateFileSystemEntries(path).Any())throw new IOException("Output must be empty");Directory.CreateDirectory(path);}
static void Repair(string input,string mode,string output)
{
    if(mode is not ("shiny" or "shiny-deep" or "shiny-chain" or "nature" or "low"))throw new ArgumentException("mode");
    bool chain=mode=="shiny-chain";bool deep=mode is "shiny-deep" or "shiny-chain";bool shinyMode=mode is "shiny" or "shiny-deep" or "shiny-chain";
    NewDir(output);
    var manifest=Directory.GetFiles(input,"manifest.tsv",SearchOption.AllDirectories).Single();
    var root=Path.GetDirectoryName(manifest)!;
    var lines=File.ReadAllLines(manifest);
    var header=lines[0].Split('\t');int Index(string key)=>Array.IndexOf(header,key);
    using var log=new StreamWriter(Path.Combine(output,"quality-delta.tsv"));
    log.WriteLine("Collection\tKey\tSpecies\tForm\tAlpha\tOldShiny\tNewShiny\tOldNature\tNewNature\tPreferredNature\tOldIV\tNewIV\tOldLevel\tNewLevel\tStatus\tEvidence");
    using var scopeAudit=new StreamWriter(Path.Combine(output,"encounter-scope.tsv"));
    scopeAudit.WriteLine("Collection\tKey\tTargetSpecies\tTargetForm\tOriginSpecies\tOriginForm\tOriginType\tShinyRule\tIsEgg\tFixedTrainer\tGift\tExact\tAlphaMatches\tEligible");
    int targeted=0,repaired=0,alternatives=0,invalid=0;
    foreach(var line in lines.Skip(1))
    {
        var row=line.Split('\t');string Get(string key)=>row[Index(key)];
        var group=Get("Collection");var key=Get("Key");
        bool regular=group is "A-Normal" or "B-Shiny" || group.EndsWith("/Normal") || group.EndsWith("/Shiny");
        bool pending=group.Contains("PendingLock",StringComparison.OrdinalIgnoreCase);
        if(shinyMode?!pending:!regular)continue;
        if(!Enum.TryParse<Nature>(Get("RecommendedNature"),out var desired))continue;
        if(mode=="nature" && Get("Nature")==Get("RecommendedNature"))continue;
        var path=Directory.GetFiles(Path.Combine(root,group),key+".*").Single();
        var ctx=Context(path);var src=Read(path,ctx)??throw new IOException("Unreadable "+path);
        if(!Valid(src)){invalid++;continue;}
        if(mode=="low" && src.CurrentLevel<=src.MetLevel)continue;
        targeted++;
        PKM? best=null;PKM? alt=null;string evidence="";
        try
        {
            if(mode=="low")
            {
                var orig=new LegalityAnalysis(src).EncounterOriginal;
                for(int level=src.MetLevel;level<src.CurrentLevel;level++)
                {
                    if(level==0)continue;
                    var p=src.Clone();p.CurrentLevel=(byte)level;p.ResetPartyStats();p.RefreshChecksum();
                    if(NativeCandidate(p,src,src.IsShiny)&&Equals(orig,new LegalityAnalysis(p).EncounterOriginal))
                    {best=p;evidence="LOWER_SAME_ENCOUNTER_SAME_BUILD";break;}
                    if(alt is not null)continue;
                    p.SetMoveset();p.HealPP();p.ResetPartyStats();p.RefreshChecksum();
                    if(NativeCandidate(p,src,src.IsShiny)&&Equals(orig,new LegalityAnalysis(p).EncounterOriginal))alt=p;
                }
                if(best is null && alt is not null){best=alt;alt=null;evidence="LOWER_WITH_LEVEL_COMPATIBLE_MOVES";}
            }
            else
            {
                var trainer=new SimpleTrainerInfo(src.Version){OT=src.OriginalTrainerName,ID32=src.ID32,Gender=src.OriginalTrainerGender,Language=src.Language};
                var probe=src.Clone();
                var orig=new LegalityAnalysis(src).EncounterOriginal;
                bool wantShiny=shinyMode||src.IsShiny;
                // The core generator already enumerates reverse evolution chains.
                // Record the complete returned scope before applying ownership/alpha/egg restrictions.
                var scope=EncounterMovesetGenerator.GenerateEncounters(probe,trainer,Array.Empty<ushort>(),src.Version)
                    .Where(e=>e.Context==src.Context).Distinct().ToList();
                bool Exact(IEncounterable e)=>e.Species==src.Species&&e.Form==src.Form;
                bool Fixed(IEncounterable e)=>e is IFixedTrainer {IsFixedTrainer:true};
                bool AlphaMatch(IEncounterable e)=>(e is IAlphaReadOnly a && a.IsAlpha)==Alpha(src);
                bool Eligible(IEncounterable e)=>(chain||Exact(e))&&e is not MysteryGift&&!Fixed(e)&&!e.IsEgg&&AlphaMatch(e)
                    &&(wantShiny?e.Shiny!=Shiny.Never:!e.Shiny.IsShiny());
                foreach(var enc in scope)
                    scopeAudit.WriteLine($"{group}\t{key}\t{src.Species}\t{src.Form}\t{enc.Species}\t{enc.Form}\t{enc.GetType().Name}\t{enc.Shiny}\t{enc.IsEgg}\t{Fixed(enc)}\t{enc is MysteryGift}\t{Exact(enc)}\t{AlphaMatch(enc)}\t{Eligible(enc)}");
                scopeAudit.Flush();
                var all=scope.Where(Eligible).ToList();
                var list=all.OrderByDescending(e=>chain&&!Exact(e)).ThenByDescending(e=>Equals(e,orig)).ThenByDescending(e=>e is IFlawlessIVCount f?f.FlawlessIVCount:0).Take(chain?24:deep?12:3).ToArray();
                int attempts=0, conversionErrors=0;
                evidence=$"NativeScope={scope.Count};Exact={scope.Count(Exact)};NonExact={scope.Count(e=>!Exact(e))};NonLocked={scope.Count(e=>e.Shiny!=Shiny.Never)};Eggs={scope.Count(e=>e.IsEgg)};Gifts={scope.Count(e=>e is MysteryGift)};Eligible={all.Count};TestedAtMost={list.Length};TrainerContext=SimpleTrainerInfo;BoundedSearchNotLockProof";
                foreach(var enc in list)
                {
                    if(enc is not IEncounterConvertible conv)continue;
                    var crit=EncounterCriteria.Unrestricted with {Shiny=wantShiny?Shiny.Always:Shiny.Never,Nature=desired};
                    // PLA shiny search first relaxes IV restrictions; simultaneous six-IV +
                    // shiny + nature at a 50k seed cap is a poor initial search strategy.
                    var strict=crit with {IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
                    var stages=shinyMode?new[]{crit,crit with {Nature=Nature.Random},strict}:new[]{strict,crit};
                    if(deep)stages=new[]{strict,crit,crit with {IV_HP=31,IV_DEF=31,IV_SPD=31},crit with {Nature=Nature.Random}};
                    foreach(var c in stages)
                    for(int trial=0;trial<(deep?3:1);trial++)
                    {
                        attempts++;
                        PKM p;
                        try{p=conv.ConvertToPKM(trainer,c);}
                        catch(Exception) when(deep){conversionErrors++;continue;}
                        if(p.MetLevel>src.CurrentLevel)continue;
                        if(p.Species!=src.Species||p.Form!=src.Form)
                        {
                            if(!chain||p.Species!=enc.Species||p.Form!=enc.Form)continue;
                            // Apply only the end state of an enumerated evolution chain.
                            // Leave PID, EC, IVs, gender, met data and correlated fields intact.
                            int abilitySlot=p.AbilityNumber switch {1=>0,2=>1,4=>2,_=>-1};
                            p.Species=src.Species;p.Form=src.Form;
                            if(p.Context is EntityContext.Gen8 or EntityContext.Gen9 && abilitySlot>=0)p.RefreshAbility(abilitySlot);
                            if(!p.IsNicknamed&&!src.IsNicknamed){p.Nickname=src.Nickname;p.IsNicknamed=false;}
                        }
                        if(src.Species==(ushort)Species.Alcremie && p is IFormArgument arg && src is IFormArgument srcArg)arg.FormArgument=srcArg.FormArgument;
                        p.CurrentLevel=src.CurrentLevel;
                        p.EV_HP=src.EV_HP;p.EV_ATK=src.EV_ATK;p.EV_DEF=src.EV_DEF;
                        p.EV_SPA=src.EV_SPA;p.EV_SPD=src.EV_SPD;p.EV_SPE=src.EV_SPE;
                        p.HeldItem=src.HeldItem;
                        // Preserve source build when it remains legal; otherwise retain native moves.
                        var native=p.Clone();native.ResetPartyStats();native.RefreshChecksum();
                        p.SetMoves(new ushort[]{src.Move1,src.Move2,src.Move3,src.Move4});p.HealPP();p.ResetPartyStats();p.RefreshChecksum();
                        if(!NativeCandidate(p,src,wantShiny))p=native;
                        if(!NativeCandidate(p,src,wantShiny))continue;
                        if(chain&&!Exact(enc))
                        {
                            var matched=new LegalityAnalysis(p).EncounterOriginal;
                            if(matched.Species!=enc.Species||matched.Form!=enc.Form||matched.Context!=enc.Context)continue;
                        }
                        if(mode=="nature" && p.Nature!=desired)continue;
                        p=BallChoice(p,src.Ball);
                        bool noDowngrade=Sum(p)>=Sum(src) && (src.Nature!=desired||p.Nature==desired)
                            && p.Move1==src.Move1&&p.Move2==src.Move2&&p.Move3==src.Move3&&p.Move4==src.Move4;
                        if(noDowngrade){if(best is null||Better(p,best,desired,src))best=p;}
                        else if(alt is null || Better(p,alt,desired,src))alt=p;
                        if(best is not null && Sum(best)==186&&best.Nature==desired)break;
                    }
                    if(best is not null&&Sum(best)==186&&best.Nature==desired)break;
                }
                evidence+=$";Attempts={attempts};ConversionErrors={conversionErrors};Deep={deep};NoLockProof";
            }
            var chosen=best??alt;
            if(chosen is null){Log(src,src,"UNRESOLVED",evidence);continue;}
            string status=best is not null?"REPAIRED_CANDIDATE":"ALTERNATIVE_REQUIRES_QUALITY_REVIEW";
            string target=Path.Combine(output,best is not null?"repairs":"alternatives",group.Replace("B-PendingLock","ShinyRecovered"));
            Directory.CreateDirectory(target);
            chosen.RefreshChecksum();var bytes=Serialize(chosen);var read=EntityFormat.GetFromBytes(bytes.ToArray(),ctx);
            if(read is null || !Valid(read) || !Identity(read,chosen) || !Serialize(read).SequenceEqual(bytes))
                throw new IOException("repair serialization readback");
            File.WriteAllBytes(Path.Combine(target,key+Extension(chosen)),bytes);
            if(best is not null)repaired++;else alternatives++;
            Log(src,chosen,status,evidence);
        }
        catch(Exception ex){Log(src,src,"ERROR",Clean(ex.Message));invalid++;}
        if(targeted%20==0)Console.WriteLine($"{mode}: targeted={targeted}, repaired={repaired}, alternatives={alternatives}");
        void Log(PKM a,PKM b,string status,string detail)
        {
            log.WriteLine($"{group}\t{key}\t{a.Species}\t{a.Form}\t{Alpha(a)}\t{a.IsShiny}\t{b.IsShiny}\t{a.Nature}\t{b.Nature}\t{desired}\t{Sum(a)}\t{Sum(b)}\t{a.CurrentLevel}\t{b.CurrentLevel}\t{status}\t{Clean(detail)}");log.Flush();
        }
    }
    var summary=$"Mode={mode} Targeted={targeted} Repaired={repaired} Alternatives={alternatives} Errors={invalid}";
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),summary+"\nBounded candidate repair, not complete coverage or proof of global minimum / shiny lock. Alternatives are not merged automatically.");
    Console.WriteLine(summary);if(invalid>0)Environment.ExitCode=1;
}
static bool Better(PKM p,PKM q,Nature desired,PKM baseline)
{
    int Match(PKM a)=>(a.Move1==baseline.Move1?1:0)+(a.Move2==baseline.Move2?1:0)+(a.Move3==baseline.Move3?1:0)+(a.Move4==baseline.Move4?1:0);
    var a=(p.Nature==desired,Sum(p),Match(p),p.Ball==baseline.Ball);
    var b=(q.Nature==desired,Sum(q),Match(q),q.Ball==baseline.Ball);
    return a.CompareTo(b)>0;
}
static PKM BallChoice(PKM p,byte original)
{
    var analysis=new LegalityAnalysis(p);var storage=new Ball[BallApplicator.MaxBallSpanAlloc];
    int count=BallApplicator.GetLegalBalls(storage,p,analysis);
    var legal=storage.Take(count).ToArray();
    var color=PersonalColorUtil.GetPreferredByColor(analysis.EncounterOriginal,PersonalColorUtil.GetColor(p)).ToArray();
    foreach(var b in color.Where(b=>b>=Ball.Fast&&b<=Ball.Moon).Concat(legal.Where(b=>b>=Ball.Fast&&b<=Ball.Moon)).Append((Ball)original).Concat(color).Distinct())
    {
        if(!legal.Contains(b))continue;
        var c=p.Clone();c.Ball=(byte)b;c.RefreshChecksum();
        var la=new LegalityAnalysis(c);if(la.Valid&&Equals(analysis.EncounterOriginal,la.EncounterOriginal))return c;
    }
    return p;
}
static bool ExactBuild(PKM p,PKM q)=>p.IV_HP==q.IV_HP&&p.IV_ATK==q.IV_ATK&&p.IV_DEF==q.IV_DEF&&p.IV_SPA==q.IV_SPA&&p.IV_SPD==q.IV_SPD&&p.IV_SPE==q.IV_SPE&&p.Move1==q.Move1&&p.Move2==q.Move2&&p.Move3==q.Move3&&p.Move4==q.Move4&&p.EV_HP==q.EV_HP&&p.EV_ATK==q.EV_ATK&&p.EV_DEF==q.EV_DEF&&p.EV_SPA==q.EV_SPA&&p.EV_SPD==q.EV_SPD&&p.EV_SPE==q.EV_SPE&&p.HeldItem==q.HeldItem&&p.PID==q.PID&&p.EncryptionConstant==q.EncryptionConstant;

static void AuditCustomerSave(string path,string output)
{
    var original=File.ReadAllBytes(path);var sav=SaveUtil.GetSaveFile(original.ToArray(),path)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid())throw new IOException("Invalid save");
    NewDir(output);
    File.WriteAllText(Path.Combine(output,"trainer.json"),System.Text.Json.JsonSerializer.Serialize(new {Version=sav.Version.ToString(),sav.OT,sav.Gender,sav.DisplayTID,sav.ID32,sav.Language,Matches=sav.OT=="Cindy"&&sav.Gender==1&&sav.DisplayTID is 55555 or 555555,Hash=Convert.ToHexString(SHA256.HashData(original))}));
    using var log=new StreamWriter(Path.Combine(output,"box-audit.tsv"));
    log.WriteLine("Slot\tSpecies\tForm\tOrigin\tOT\tOTGender\tID32\tLevel\tShiny\tNature\tIVTotal\tItem\tDynamax\tGigantamax\tValid\tReport");
    for(int i=0;i<sav.SlotCount;i++)
    {
        var p=sav.GetBoxSlotAtIndex(i);if(p.Species==0)continue;
        var la=new LegalityAnalysis(p);
        log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.Version}\t{Clean(p.OriginalTrainerName)}\t{p.OriginalTrainerGender}\t{p.ID32}\t{p.CurrentLevel}\t{p.IsShiny}\t{p.Nature}\t{Sum(p)}\t{p.HeldItem}\t{(p is IDynamaxLevel d?d.DynamaxLevel.ToString():"NA")}\t{(p is IGigantamax g?g.CanGigantamax.ToString():"NA")}\t{Valid(p)}\t{(la.Valid?"":Clean(la.Report()))}");
    }
}
static void DiagnoseImport(string template,string collection,string output)
{
    var sav=SaveUtil.GetSaveFile(File.ReadAllBytes(template),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid())throw new IOException("Invalid save");
    NewDir(output);
    using var log=new StreamWriter(Path.Combine(output,"import-audit.tsv"));
    log.WriteLine("File\tMode\tOriginalValid\tWrittenValid\tIdentity\tExactBuild\tNature\tLevel\tBall\tShiny\tOriginalReport\tWrittenReport");
    foreach(var file in Directory.GetFiles(collection,"*"+Extension(sav.BlankPKM)))
    {
        var p=Read(file,sav.Context)??throw new IOException("Unreadable "+file);
        var orig=new LegalityAnalysis(p);
        var copy=sav.Clone();
        int slot=Enumerable.Range(0,copy.SlotCount).First(i=>!copy.IsBoxSlotOverwriteProtected(i));
        var flags=EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum;
        copy.SetBoxSlotAtIndex(p.Clone(),slot,EntityImportSettings.FromFlags(flags));
        var written=copy.GetBoxSlotAtIndex(slot);var la=new LegalityAnalysis(written);
        log.WriteLine($"{Path.GetFileName(file)}\tSTANDARD\t{Valid(p)}\t{Valid(written)}\t{Identity(written,p)}\t{ExactBuild(written,p)}\t{written.Nature==p.Nature}\t{written.CurrentLevel==p.CurrentLevel}\t{written.Ball==p.Ball}\t{written.IsShiny==p.IsShiny}\t{Clean(orig.Report())}\t{Clean(la.Report())}");
    }
}
static void CustomerBagOnly(string template,string output,bool exact=false)
{
    NewDir(output);
    var original=File.ReadAllBytes(template);
    var sav=SaveUtil.GetSaveFile(original.ToArray(),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid())throw new IOException("Invalid save");
    var copy=sav.Clone();
    string[] Box(SaveFile s)=>Enumerable.Range(0,s.SlotCount).Select(i=>Digest(s.GetBoxSlotAtIndex(i))).ToArray();
    string[] Party(SaveFile s)=>Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).ToArray();
    var box=Box(sav);var party=Party(sav);
    var expected=exact?FillBagExact(copy,Path.Combine(output,"inventory.tsv")):FillBag(copy,Path.Combine(output,"inventory.tsv"));
    var bytes=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(bytes.ToArray())??throw new IOException("Readback failed");
    if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=sav.Version||read.OT!=sav.OT||read.ID32!=sav.ID32||read.Gender!=sav.Gender||read.Language!=sav.Language||!Box(read).SequenceEqual(box)||!Party(read).SequenceEqual(party))throw new IOException("Bag-only operation changed carrier/box/party");
    foreach(var pair in expected)
        if(read.Inventory.Pouches.SelectMany(p=>p.Items).Where(i=>i.Index==pair.Key).Sum(i=>i.Count)!=pair.Value)throw new IOException("Bag readback "+pair.Key);
    var before=sav.Inventory.Pouches.SelectMany(p=>p.Items.Where(i=>i.Index!=0&&i.Count>0&&!expected.ContainsKey((ushort)i.Index)).Select(i=>(p.Type,i.Index,i.Count))).OrderBy(x=>x.Type).ThenBy(x=>x.Index).ThenBy(x=>x.Count);
    var after=read.Inventory.Pouches.SelectMany(p=>p.Items.Where(i=>i.Index!=0&&i.Count>0&&!expected.ContainsKey((ushort)i.Index)).Select(i=>(p.Type,i.Index,i.Count))).OrderBy(x=>x.Type).ThenBy(x=>x.Index).ThenBy(x=>x.Count);
    if(!before.SequenceEqual(after))throw new IOException("Unrequested inventory changed");
    if(!File.ReadAllBytes(template).SequenceEqual(original))throw new IOException("Original modified");
    var name=read.Context switch{EntityContext.Gen7b=>"savedata.bin",EntityContext.Gen8b=>"SaveData.bin",_=>"main"};
    File.WriteAllBytes(Path.Combine(output,name),bytes);
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),$"BAG_READBACK_VALID; SupportedItems={expected.Count}; OriginalSHA256={Convert.ToHexString(SHA256.HashData(original))}; OutputSHA256={Convert.ToHexString(SHA256.HashData(bytes))}; BoxesAndPartyUnchanged=True");
}

static void InspectSave(string path)
{
    var bytes=File.ReadAllBytes(path);var sav=SaveUtil.GetSaveFile(bytes.ToArray(),path)??throw new IOException("Unknown save");
    var data=new { Version=sav.Version.ToString(), Context=sav.Context.ToString(), Format=sav.BlankPKM.GetType().Name, ChecksumsValid=sav.ChecksumsValid, VersionValid=sav.IsVersionValid(), Slots=sav.SlotCount, Occupied=Enumerable.Range(0,sav.SlotCount).Count(i=>sav.GetBoxSlotAtIndex(i).Species!=0), Protected=Enumerable.Range(0,sav.SlotCount).Count(i=>sav.IsBoxSlotOverwriteProtected(i)), SafeEmpty=Enumerable.Range(0,sav.SlotCount).Count(i=>sav.GetBoxSlotAtIndex(i).Species==0&&!sav.IsBoxSlotOverwriteProtected(i)), Party=sav.PartyCount, SHA256=Convert.ToHexString(SHA256.HashData(bytes)) };
    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(data));if(!data.ChecksumsValid||!data.VersionValid)throw new IOException("Save invalid");
}
static SaveFile Pack(string template,string collection,string output,bool bag,int limit=int.MaxValue,bool clean=false,SaveFile? syntheticCarrier=null,bool native=false,bool categoryClean=false,bool paired=false,bool customer=false,bool cindy=false)
{
    NewDir(output);var original=syntheticCarrier is null?File.ReadAllBytes(template):Array.Empty<byte>();var hash=SHA256.HashData(original);
    var sav=syntheticCarrier?.Clone()??SaveUtil.GetSaveFile(original.ToArray(),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid())throw new IOException("Invalid original save");
    var files=Directory.GetFiles(collection,"*"+Extension(sav.BlankPKM),SearchOption.AllDirectories)
        .Where(f=>!f.Contains("PendingLock",StringComparison.OrdinalIgnoreCase)&&!f.Contains("03-Exceptions")&&!f.Contains("alternatives")&&!f.Split(Path.DirectorySeparatorChar).Any(x=>x=="review"||x=="review-move-fallback"))
        .OrderBy(f=>f,StringComparer.Ordinal).Take(limit).ToArray();
    var entries=files.Select(f=>Read(f,sav.Context)??throw new IOException("Unreadable "+f)).ToArray();
    if(clean&&!categoryClean&&files.Zip(entries).Any(x=>Path.GetFileNameWithoutExtension(x.First)!=CindyMerge.Key(x.Second)))throw new IOException("File key does not match native dex identity");
    if(entries.Length==0||entries.Any(p=>p.GetType()!=sav.PKMType||!Valid(p)||!sav.Personal.IsPresentInGame(p.Species,p.Form)))throw new IOException("No compatible valid entries");
    bool Pair(GameVersion a,GameVersion b)=>a==b||(a,b) is (GameVersion.GP,GameVersion.GE) or (GameVersion.GE,GameVersion.GP) or (GameVersion.BD,GameVersion.SP) or (GameVersion.SP,GameVersion.BD) or (GameVersion.SL,GameVersion.VL) or (GameVersion.VL,GameVersion.SL) or (GameVersion.SW,GameVersion.SH) or (GameVersion.SH,GameVersion.SW);
    if(customer&&(Path.GetFileName(Path.TrimEndingDirectorySeparator(collection))!="01-Opening"||entries.Any(p=>p.IsEgg)||files.Select(Path.GetFileName).Distinct(StringComparer.Ordinal).Count()!=files.Length||entries.Any(p=>!Pair(p.Version,sav.Version))))throw new IOException("Customer pack requires explicit opening roster, non-egg candidates, unique keys, and same/paired source versions");
    if(paired&&(entries.Select(p=>p.Version).Distinct().Count()!=1||entries.Any(p=>!Pair(p.Version,sav.Version))))throw new IOException("Invalid paired game source: "+sav.Version);
    if(native&&entries.Any(p=>p.Version!=sav.Version))throw new IOException("Native version mismatch: "+sav.Version+" vs "+string.Join(",",entries.Select(p=>p.Version).Distinct()));
    var party=Enumerable.Range(0,sav.PartyCount).Select(i=>Digest(sav.GetPartySlotAtIndex(i))).ToArray();
    var inventoryBefore=sav.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).ToArray();
    if(cindy)
    {
        if(!customer||!clean||syntheticCarrier is not null)throw new IOException("Cindy identity only for explicit real customer clean copy");
        var before=sav;var copy=sav.Clone();copy.OT="Cindy";copy.Gender=1;copy.ID32=1234555555u;
        if(copy.OT!="Cindy"||copy.Gender!=1||copy.ID32!=1234555555u||copy.DisplayTID!=555555||copy.Language!=before.Language)throw new IOException("Cindy identity assignment failed");
        if(!Enumerable.Range(0,copy.PartyCount).Select(i=>Digest(copy.GetPartySlotAtIndex(i))).SequenceEqual(party))throw new IOException("Party changed by identity setter");
        if(!Enumerable.Range(0,before.SlotCount).Select(i=>Digest(before.GetBoxSlotAtIndex(i))).SequenceEqual(Enumerable.Range(0,copy.SlotCount).Select(i=>Digest(copy.GetBoxSlotAtIndex(i)))))throw new IOException("Box changed by identity setter");
        sav=copy;
        File.WriteAllText(Path.Combine(output,"identity-audit.txt"),$"Before={before.OT};Gender={before.Gender};ID32={before.ID32};DisplayTID={before.DisplayTID};Language={before.Language}\nAfter={sav.OT};Gender={sav.Gender};ID32={sav.ID32};DisplayTID={sav.DisplayTID};Language={sav.Language}\nIdentity fields only: appearance/story/party not changed. Original trainer identity of existing Pokémon is not rewritten.");
    }
    int cleared=0;
    if(clean)
    {
        if(!cindy&&sav.Context is not (EntityContext.Gen8 or EntityContext.Gen9))throw new IOException("Clean mode currently supports SWSH and SV only");
        if(categoryClean&&(Path.GetFileName(Path.TrimEndingDirectorySeparator(collection)) is not ("01-Opening" or "D-Events")||files.Select(Path.GetFileName).Distinct(StringComparer.Ordinal).Count()!=files.Length))throw new IOException("Category clean only accepts one explicit customer/event collection with unique filenames");
        if(!categoryClean&&(entries.Any(p=>p.IsEgg)||entries.Select(p=>p.IsShiny).Distinct().Count()!=1))throw new IOException("Select a single homogeneous non-egg collection");
        if(!categoryClean&&entries.Select(p=>CindyMerge.Key(p)).Distinct(StringComparer.Ordinal).Count()!=entries.Length)throw new IOException("Duplicate species/form/argument within clean collection");
        var protectedBefore=Enumerable.Range(0,sav.SlotCount).Where(i=>sav.IsBoxSlotOverwriteProtected(i)).Select(i=>(i,Digest(sav.GetBoxSlotAtIndex(i)))).ToArray();
        sav=sav.Clone();
        cleared=sav.ClearBoxes();
        if(protectedBefore.Any(p=>Digest(sav.GetBoxSlotAtIndex(p.i))!=p.Item2))throw new IOException("Protected slot changed");
        if(!Enumerable.Range(0,sav.PartyCount).Select(i=>Digest(sav.GetPartySlotAtIndex(i))).SequenceEqual(party))throw new IOException("Party changed by clear");
    }
    var empty=Enumerable.Range(0,sav.SlotCount).Where(i=>sav.GetBoxSlotAtIndex(i).Species==0&&!sav.IsBoxSlotOverwriteProtected(i)).ToArray();
    if(empty.Length==0)throw new IOException("No safe empty slots");
    if(cindy)
    {
        using var gate=new StreamWriter(Path.Combine(output,"customer-import-gate.tsv"));
        gate.WriteLine("File\tStatus\tOriginalValid\tWrittenValid\tIdentity\tExactBuild\tReport");
        var ok=new List<PKM>();
        for(int i=0;i<entries.Length;i++)
        {
            var p=entries[i];var scratch=sav.Clone();
            scratch.SetBoxSlotAtIndex(p.Clone(),empty[0],EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum));
            var w=scratch.GetBoxSlotAtIndex(empty[0]);var la=new LegalityAnalysis(w);
            bool accept=Identity(w,p)&&ExactBuild(w,p)&&w.Nature==p.Nature&&w.CurrentLevel==p.CurrentLevel&&w.IsShiny==p.IsShiny&&w.IsEgg==p.IsEgg&&w.Ball==p.Ball&&Valid(w);
            gate.WriteLine($"{Path.GetFileName(files[i])}\t{(accept?"ACCEPTED":"QUARANTINED")}\t{Valid(p)}\t{Valid(w)}\t{Identity(w,p)}\t{ExactBuild(w,p)}\t{(la.Valid?"":Clean(la.Report()))}");
            if(accept)ok.Add(p);
        }
        entries=ok.ToArray();
        if(entries.Length==0)throw new IOException("No accepted customer candidates");
    }
    if(clean&&entries.Length>empty.Length)throw new IOException($"Single-save collection does not fit: {entries.Length}/{empty.Length}");
    int part=0;using var log=new StreamWriter(Path.Combine(output,"packing.tsv"));
    log.WriteLine("Part\tImported\tOriginalOccupied\tStatus");
    var old=Enumerable.Range(0,sav.SlotCount).Select((int i)=>sav.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).Select(p=>Digest(p)).ToArray();
    SaveFile? last=null;
    foreach(var chunk in entries.Chunk(empty.Length))
    {
        var copy=sav.Clone();
        var added=new List<string>();
        for(int i=0;i<chunk.Length;i++)
        {
            var p=chunk[i].Clone();
            copy.SetBoxSlotAtIndex(p,empty[i],EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum));
            var written=copy.GetBoxSlotAtIndex(empty[i]);
            if(!Identity(written,chunk[i])||written.Nature!=chunk[i].Nature||written.IsShiny!=chunk[i].IsShiny||written.IsEgg!=chunk[i].IsEgg||written.Ball!=chunk[i].Ball||written.CurrentLevel!=chunk[i].CurrentLevel||!ExactBuild(written,chunk[i])||!Valid(written))
                throw new IOException("Import adaptation changed core attributes or legality "+empty[i]);
            added.Add(Digest(written));
        }
        if(copy is SAV7b gg)gg.FixStoragePreWrite();
        var dir=Path.Combine(output,$"Part{++part:D2}");Directory.CreateDirectory(dir);
        var expectedBag=bag?FillBag(copy,Path.Combine(dir,"inventory.tsv")):new Dictionary<ushort,int>();
        // BlankSaveFile objects have unknown SCBlock types and are not retail save fixtures.
        // Exercise identical packing code in memory; never export a synthetic main or count it as serialized readback.
        var data=syntheticCarrier is null?copy.Write().ToArray():Array.Empty<byte>();
        var read=syntheticCarrier is null?(SaveUtil.GetSaveFile(data.ToArray())??throw new IOException("Save readback failed")):copy.Clone();
        last=read;
        if(!read.ChecksumsValid||read.Version!=sav.Version||read.OT!=sav.OT||read.Gender!=sav.Gender||read.ID32!=sav.ID32||read.Language!=sav.Language)throw new IOException("Carrier identity changed");
        var actual=Enumerable.Range(0,read.SlotCount).Select((int i)=>read.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0).Select(p=>Digest(p)).Order().ToArray();
        if(!actual.SequenceEqual(old.Concat(added).Order()))throw new IOException("Existing or inserted box data changed on serialization");
        if(!Enumerable.Range(0,read.PartyCount).Select(i=>Digest(read.GetPartySlotAtIndex(i))).SequenceEqual(party))throw new IOException("Original party changed");
        if(!bag&&!read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count))).SequenceEqual(inventoryBefore))throw new IOException("Inventory changed during pack");
        foreach(var pair in expectedBag)
            if(read.Inventory.Pouches.SelectMany(p=>p.Items).Where(i=>i.Index==pair.Key).Sum(i=>i.Count)!=pair.Value)throw new IOException("Inventory readback "+pair.Key);
        string name=sav.Context switch{EntityContext.Gen7b=>"savedata.bin",EntityContext.Gen8b=>"SaveData.bin",_=>"main"};
        if(syntheticCarrier is null) File.WriteAllBytes(Path.Combine(dir,name),data);
        log.WriteLine($"{part}\t{chunk.Length}\t{old.Length}\t{(syntheticCarrier is not null?"IN_MEMORY_SMOKE_VALID":"READBACK_VALID")}");log.Flush();
    }
    if(syntheticCarrier is null&&!SHA256.HashData(File.ReadAllBytes(template)).SequenceEqual(hash))throw new IOException("Original file was modified");
    File.WriteAllText(Path.Combine(output,"clear-audit.txt"),$"Version={sav.Version}; Native={native}; Paired={paired}; Customer={customer}; CindyIdentity={cindy}; OriginVersions={string.Join(",",entries.Select(p=>p.Version).Distinct())}; CategoryClean={categoryClean}; Clean={clean}; Cleared={cleared}; ProtectedOrRemaining={old.Length}; SafeCapacity={empty.Length}; Entries={entries.Length}; Parts={part}; Synthetic={syntheticCarrier is not null}; OriginalSHA256={(syntheticCarrier is null?Convert.ToHexString(hash):"NOT_APPLICABLE")}");
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),syntheticCarrier is null?"Candidate saves only. Original input unchanged. Bag targets are verified only where supported. Collection completeness is a separate gate.":"IN_MEMORY_SMOKE_ONLY: no export or retail save readback. No deliverable save generated.");
    return last??throw new IOException("No packed part");
}




static void CustomerItemApply(string template,string output)
{
    NewDir(output);
    var original=File.ReadAllBytes(template);
    var sav=SaveUtil.GetSaveFile(original.ToArray(),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid()||sav.OT!="Cindy"||sav.Gender!=1||sav.DisplayTID is not (55555 or 555555))throw new IOException("Expected valid Cindy carrier");
    var copy=sav.Clone();
    string[] Box(SaveFile s)=>Enumerable.Range(0,s.SlotCount).Select(i=>Digest(s.GetBoxSlotAtIndex(i))).ToArray();
    string[] Party(SaveFile s)=>Enumerable.Range(0,s.PartyCount).Select(i=>Digest(s.GetPartySlotAtIndex(i))).ToArray();
    var box=Box(sav);var party=Party(sav);var changed=new Dictionary<int,PKM>();
    var flags=new HashSet<ushort>();
    using var log=new StreamWriter(Path.Combine(output,"item-apply.tsv"));
    log.WriteLine("Slot\tSpecies\tOldForm\tNewForm\tOldItem\tNewItem\tStatus\tReason");
    void Log(int slot,PKM p,PKM q,string state,string reason)=>log.WriteLine($"{slot}\t{p.Species}\t{p.Form}\t{q.Form}\t{p.HeldItem}\t{q.HeldItem}\t{state}\t{Clean(reason)}");
    for(int i=0;i<copy.SlotCount;i++)
    {
        var p=copy.GetBoxSlotAtIndex(i);if(p.Species==0)continue;
        var q=p.Clone();
        int item=copy.Context switch
        {
            EntityContext.Gen8 or EntityContext.Gen8b when p.Species==487&&p.Form==0=>112,
            EntityContext.Gen9a=>p.Species switch
            {
                150=>663, // Y: special attacker
                380=>684,381=>685,485=>2567,491=>2568,719=>764,718=>2584,807=>2586,801=>2646,
                _=>0,
            },
            _=>0,
        };
        if(item==0)continue;
        if(p.HeldItem!=0||copy.IsBoxSlotOverwriteProtected(i)||!Valid(p)){Log(i,p,q,"SKIPPED","Existing item, protected slot, or invalid baseline");continue;}
        q.HeldItem=item;
        if(p.Species==487&&copy.Context is EntityContext.Gen8 or EntityContext.Gen8b)
        {
            q.Form=1;
            // The origin forme uses Levitate; retain the original ability slot where legal.
            q.RefreshAbility(p.AbilityNumber switch {2=>1,4=>2,_=>0});
        }
        q.ResetPartyStats();q.RefreshChecksum();
        var la=new LegalityAnalysis(q);
        if(!Valid(q)||!Equals(new LegalityAnalysis(p).EncounterOriginal,la.EncounterOriginal))
        {Log(i,p,q,"REJECTED",la.Report());continue;}
        InventoryItem9a? unique=null;
        if(copy is SAV9ZA za)
        {
            // Only move an already acquired, unassigned single-copy stone. Do not grant quest items or modify unlock flags.
            unique=za.Items.GetItem((ushort)item);
            bool inUse=Enumerable.Range(0,copy.SlotCount).Any(j=>copy.GetBoxSlotAtIndex(j).HeldItem==item)
                ||Enumerable.Range(0,copy.PartyCount).Any(j=>copy.GetPartySlotAtIndex(j).HeldItem==item);
            if(unique.Count!=1||unique.IsHeld||inUse||!unique.IsValidPouch)
            {Log(i,p,q,"UNIQUE_ITEM_REVIEW",$"Count={unique.Count}; Held={unique.IsHeld}; InUse={inUse}; Pouch={unique.Pouch}");continue;}
        }
        // Validate on a clone before touching the working save.
        var scratch=copy.Clone();scratch.SetBoxSlotAtIndex(q.Clone(),i,EntityImportSettings.Verbatim);
        var w=scratch.GetBoxSlotAtIndex(i);
        if(!Valid(w)||!Identity(w,q)||!ExactBuild(w,q)||w.Nature!=q.Nature||w.Form!=q.Form||w.CurrentLevel!=p.CurrentLevel||w.Ball!=p.Ball||w.IsShiny!=p.IsShiny)
        {Log(i,p,q,"REJECTED","Slot write validation failed");continue;}
        copy.SetBoxSlotAtIndex(q.Clone(),i,EntityImportSettings.Verbatim);
        changed[i]=copy.GetBoxSlotAtIndex(i);
        if(unique is not null&&copy is SAV9ZA z)
        {
            unique.IsHeld=true;
            unique.Write(InventoryPouch9a.GetItemSpan(z.Items.Data,(ushort)item));
            flags.Add((ushort)item);
        }
        Log(i,p,q,"APPLIED","Legal same encounter; explicit form change only when required by Griseous Orb");
    }
    var bytes=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(bytes.ToArray())??throw new IOException("Readback failed");
    if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=sav.Version||read.OT!=sav.OT||read.ID32!=sav.ID32||read.Gender!=sav.Gender||read.Language!=sav.Language||!Party(read).SequenceEqual(party))throw new IOException("Identity or party changed");
    for(int i=0;i<read.SlotCount;i++)
    {
        var p=read.GetBoxSlotAtIndex(i);
        if(changed.TryGetValue(i,out var expected))
        {
            if(!Valid(p)||Digest(p)!=Digest(expected))throw new IOException("Changed slot readback "+i);
        }
        else if(Digest(p)!=box[i])throw new IOException("Unrelated box slot changed "+i);
    }
    if(sav is SAV9ZA oldZA&&read is SAV9ZA newZA)
    {
        for(ushort i=0;i<MyItem9a.ItemSaveSize;i++)
        {
            var a=oldZA.Items.GetItem(i);var b=newZA.Items.GetItem(i);
            if(flags.Contains(i)){if(!b.IsHeld||b.Count!=a.Count)throw new IOException("Unique item flag readback "+i);a.IsHeld=true;}
            if(a!=b)throw new IOException("Unexpected inventory change "+i);
        }
    }
    else
    {
        var a=sav.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)));
        var b=read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)));
        if(!a.SequenceEqual(b))throw new IOException("Unexpected inventory change");
    }
    if(!original.SequenceEqual(File.ReadAllBytes(template)))throw new IOException("Input changed");
    var name=read.Context switch{EntityContext.Gen7b=>"savedata.bin",EntityContext.Gen8b=>"SaveData.bin",_=>"main"};
    if(changed.Count!=0)File.WriteAllBytes(Path.Combine(output,name),bytes);
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),$"READBACK_VALID; Changed={changed.Count}; UniqueHeldFlags={flags.Count}; InputSHA256={Convert.ToHexString(SHA256.HashData(original))}; OutputSHA256={Convert.ToHexString(SHA256.HashData(changed.Count==0?original:bytes))}");
}



static void CustomerNativeIVSearch(string template,string output)
{
    NewDir(output);
    var original=File.ReadAllBytes(template);
    var sav=SaveUtil.GetSaveFile(original.ToArray(),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid()||sav.OT!="Cindy"||sav.Gender!=1||sav.DisplayTID is not (55555 or 555555))throw new IOException("Expected Cindy carrier");
    var copy=sav.Clone();var expected=new Dictionary<int,PKM>();
    string[] Boxes(SaveFile x)=>Enumerable.Range(0,x.SlotCount).Select(i=>Digest(x.GetBoxSlotAtIndex(i))).ToArray();
    string[] Party(SaveFile x)=>Enumerable.Range(0,x.PartyCount).Select(i=>Digest(x.GetPartySlotAtIndex(i))).ToArray();
    var box=Boxes(sav);var party=Party(sav);
    using var log=new StreamWriter(Path.Combine(output,"native-iv-search.tsv"));
    log.WriteLine("Slot\tSpecies\tOldIV\tNewIV\tOldLevel\tNewLevel\tNature\tEncounter\tAttempts\tFullIVGenerated\tStatus\tDetail");
    int targets=0;
    for(int i=0;i<copy.SlotCount;i++)
    {
        var p=copy.GetBoxSlotAtIndex(i);
        if(p.Species==0||Sum(p)==186||!Valid(p)||copy.IsBoxSlotOverwriteProtected(i))continue;
        var enc=new LegalityAnalysis(p).EncounterOriginal;
        if(enc is not (EncounterStatic8U or EncounterDist9)||enc is not IEncounterConvertible conv)continue;
        if(enc.Context!=sav.Context||p is IHomeTrack {HasTracker:true})continue;
        targets++;
        var trainer=new SimpleTrainerInfo(p.Version){OT=p.OriginalTrainerName,ID32=p.ID32,Gender=p.OriginalTrainerGender,Language=p.Language};
        var strict=EncounterCriteria.Unrestricted with {Shiny=p.IsShiny?Shiny.Always:Shiny.Never,Nature=p.Nature,IV_HP=31,IV_ATK=31,IV_DEF=31,IV_SPA=31,IV_SPD=31,IV_SPE=31};
        PKM? best=null;int tries=0,full=0;string reason="No exact candidate in bounded search";
        for(int j=0;j<64;j++)
        {
            tries++;
            try
            {
                var q=conv.ConvertToPKM(trainer,strict);
                if(Sum(q)!=186)continue;
                full++;
                if(q.Species!=p.Species||q.Version!=p.Version||q.IsShiny!=p.IsShiny||q.Nature!=p.Nature||q.OriginalTrainerName!=p.OriginalTrainerName||q.ID32!=p.ID32||q.OriginalTrainerGender!=p.OriginalTrainerGender||q.Language!=p.Language)continue;
                if(q.Form!=p.Form){q.Form=p.Form;q.RefreshAbility(p.AbilityNumber switch{2=>1,4=>2,_=>0});}
                q.Ball=p.Ball;q.HeldItem=p.HeldItem;
                q.SetMoves(new ushort[]{p.Move1,p.Move2,p.Move3,p.Move4});
                q.EV_HP=p.EV_HP;q.EV_ATK=p.EV_ATK;q.EV_DEF=p.EV_DEF;q.EV_SPA=p.EV_SPA;q.EV_SPD=p.EV_SPD;q.EV_SPE=p.EV_SPE;
                if(q is IDynamaxLevel d&&p is IDynamaxLevel pd)d.DynamaxLevel=pd.DynamaxLevel;
                if(q is IGigantamax g&&p is IGigantamax pg)g.CanGigantamax=pg.CanGigantamax;
                if(q.CurrentLevel>p.CurrentLevel)continue;
                q.HealPP();q.ResetPartyStats();q.RefreshChecksum();
                var la=new LegalityAnalysis(q);
                if(!Valid(q)||!Equals(enc,la.EncounterOriginal)){reason=la.Report();continue;}
                var scratch=copy.Clone();
                var settings=EntityImportSettings.FromFlags(EntityImportFlags.Adapt|EntityImportFlags.Condition|EntityImportFlags.Checksum);
                scratch.SetBoxSlotAtIndex(q.Clone(),i,settings);
                var w=scratch.GetBoxSlotAtIndex(i);
                if(!Valid(w)||!Identity(w,q)||!ExactBuild(w,q)||w.Form!=p.Form||w.Nature!=p.Nature||w.CurrentLevel>p.CurrentLevel||w.Ball!=p.Ball||w.IsShiny!=p.IsShiny||Sum(w)!=186||!Equals(enc,new LegalityAnalysis(w).EncounterOriginal)){reason="Target readback failed";continue;}
                best=w;break;
            }
            catch(Exception ex){reason=ex.GetType().Name+": "+ex.Message;}
        }
        if(best is not null){copy.SetBoxSlotAtIndex(best.Clone(),i,EntityImportSettings.Verbatim);expected[i]=copy.GetBoxSlotAtIndex(i);reason="New native encounter RNG candidate; same encounter, nature, shiny, item, trainer, and non-increasing level";}
        log.WriteLine($"{i}\t{p.Species}\t{Sum(p)}\t{(best is null?Sum(p):Sum(best))}\t{p.CurrentLevel}\t{best?.CurrentLevel??p.CurrentLevel}\t{p.Nature}\t{enc.GetType().Name}\t{tries}\t{full}\t{(best is null?"UNRESOLVED":"APPLIED")}\t{Clean(reason)}");
        log.Flush();
    }
    var bytes=copy.Write().ToArray();var read=SaveUtil.GetSaveFile(bytes.ToArray())??throw new IOException("Readback failed");
    if(!read.ChecksumsValid||!read.IsVersionValid()||read.Version!=sav.Version||read.OT!=sav.OT||read.ID32!=sav.ID32||read.Gender!=sav.Gender||read.Language!=sav.Language||!Party(read).SequenceEqual(party))throw new IOException("Carrier or party changed");
    for(int i=0;i<read.SlotCount;i++)
    {
        var p=read.GetBoxSlotAtIndex(i);
        if(expected.TryGetValue(i,out var q)){if(!Valid(p)||Sum(p)!=186||Digest(p)!=Digest(q))throw new IOException("Readback slot "+i);}
        else if(Digest(p)!=box[i])throw new IOException("Unrelated slot changed "+i);
    }
    var a=sav.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)));
    var b=read.Inventory.Pouches.SelectMany(p=>p.Items.Select(i=>(p.Type,i.Index,i.Count)));
    if(!a.SequenceEqual(b)||!original.SequenceEqual(File.ReadAllBytes(template)))throw new IOException("Input or inventory changed");
    if(expected.Count>0)File.WriteAllBytes(Path.Combine(output,"main"),bytes);
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),$"READBACK_VALID; Targets={targets}; Applied={expected.Count}; InputSHA256={Convert.ToHexString(SHA256.HashData(original))}; OutputSHA256={Convert.ToHexString(SHA256.HashData(expected.Count==0?original:bytes))}");
}
static void CustomerTransferPreflight(string template,string candidates,string output)
{
    NewDir(output);
    var original=File.ReadAllBytes(template);
    var sav=SaveUtil.GetSaveFile(original.ToArray(),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid())throw new IOException("Invalid save");
    var targets=Enumerable.Range(0,sav.SlotCount).Select(i=>sav.GetBoxSlotAtIndex(i)).Where(p=>p.Species!=0&&Valid(p)&&Sum(p)<186).Select(p=>(p.Species,p.Form)).ToHashSet();
    using var log=new StreamWriter(Path.Combine(output,"transfer-preflight.tsv"));
    log.WriteLine("File\tSpecies\tForm\tSourceContext\tDestinationContext\tOrigin\tSourceValid\tSourceIV\tTrackerPresent\tTrackerRequired\tConversionResult\tDestinationValid\tStatus\tReport");
    int relevant=0,blocked=0,pass=0;
    foreach(var file in Directory.GetFiles(candidates,"*",SearchOption.AllDirectories).Order())
    {
        var ctx=Context(file);if(ctx==EntityContext.None||ctx==sav.Context)continue;
        var p=Read(file,ctx);if(p is null||!targets.Contains((p.Species,p.Form))||Sum(p)!=186||p.IsShiny)continue;
        relevant++;
        var enc=new LegalityAnalysis(p).EncounterOriginal;bool valid=Valid(p),tracker=p is IHomeTrack {HasTracker:true},required=HomeTrackerUtil.IsRequired(enc,sav.Context);
        string result="NOT_ATTEMPTED",state="SOURCE_INVALID",report="";bool destValid=false;
        if(valid)
        {
            if(required&&!tracker){state="REAL_HOME_TRACKER_REQUIRED";blocked++;}
            else if(!sav.Personal.IsPresentInGame(p.Species,p.Form))state="NOT_PRESENT";
            else
            {
                try
                {
                    var q=EntityConverter.ConvertToType(p.Clone(),sav.PKMType,out var conv);
                    result=conv.ToString();
                    if(q is not null&&conv==EntityConverterResult.Success)
                    {
                        q.RefreshChecksum();var la=new LegalityAnalysis(q);
                        destValid=Valid(q)&&Sum(q)==186&&q.Species==p.Species&&q.Form==p.Form&&q.Version==p.Version&&q.OriginalTrainerName==p.OriginalTrainerName&&q.ID32==p.ID32&&q.IsShiny==p.IsShiny;
                        report=la.Report();
                    }
                    state=destValid?"OFFLINE_CONVERSION_VALID_ONLY":"CONVERSION_REJECTED";
                    if(destValid)pass++;
                }catch(Exception ex){state="ERROR";report=ex.Message;}
            }
        }
        log.WriteLine($"{Path.GetFileName(file)}\t{p.Species}\t{p.Form}\t{ctx}\t{sav.Context}\t{p.Version}\t{valid}\t{Sum(p)}\t{tracker}\t{required}\t{result}\t{destValid}\t{state}\t{Clean(report)}");
    }
    if(!original.SequenceEqual(File.ReadAllBytes(template)))throw new IOException("Input changed");
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),$"AUDIT_ONLY; Relevant={relevant}; RealHOMERequired={blocked}; OfflineConversionValid={pass}; OriginalSHA256={Convert.ToHexString(SHA256.HashData(original))}");
}

static void CustomerIVAudit(string template,string output)
{
    NewDir(output);
    var original=File.ReadAllBytes(template);
    var sav=SaveUtil.GetSaveFile(original.ToArray(),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid()||sav.OT!="Cindy"||sav.Gender!=1||sav.DisplayTID is not (55555 or 555555))throw new IOException("Expected valid Cindy carrier");
    using var log=new StreamWriter(Path.Combine(output,"iv-constraint-audit.tsv"));
    log.WriteLine("Slot\tSpecies\tForm\tOrigin\tLevel\tMetLevel\tIVTotal\tIVs\tEncounterType\tEncounterName\tFixedIVSet\tSixIVSameEncounter\tReport");
    int count=0,pass=0;
    for(int i=0;i<sav.SlotCount;i++)
    {
        var p=sav.GetBoxSlotAtIndex(i);
        if(p.Species==0||Sum(p)==186||!Valid(p))continue;
        var la=new LegalityAnalysis(p);var enc=la.EncounterOriginal;
        var q=p.Clone();
        q.IV_HP=q.IV_ATK=q.IV_DEF=q.IV_SPA=q.IV_SPD=q.IV_SPE=31;
        q.ResetPartyStats();q.RefreshChecksum();
        var trial=new LegalityAnalysis(q);
        bool ok=Valid(q)&&Equals(enc,trial.EncounterOriginal);
        count++;if(ok)pass++;
        string ivs=string.Join(",",new[]{p.IV_HP,p.IV_ATK,p.IV_DEF,p.IV_SPA,p.IV_SPD,p.IV_SPE});
        string fixedIV=enc is IFixedIVSet fix&&fix.IVs.IsSpecified?"SPECIFIED":"NOT_SPECIFIED_OR_NOT_EXPOSED";
        log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.Version}\t{p.CurrentLevel}\t{p.MetLevel}\t{Sum(p)}\t{ivs}\t{enc.GetType().Name}\t{Clean(enc.ToString()??"")}\t{fixedIV}\t{ok}\t{(ok?"":Clean(trial.Report()))}");
    }
    if(!original.SequenceEqual(File.ReadAllBytes(template)))throw new IOException("Input changed");
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),$"AUDIT_ONLY; ValidNon6V={count}; SameEncounterTrialPassed={pass}; OriginalSHA256={Convert.ToHexString(SHA256.HashData(original))}");
}

static void CustomerItemAudit(string template,string output)
{
    NewDir(output);
    var original=File.ReadAllBytes(template);
    var sav=SaveUtil.GetSaveFile(original.ToArray(),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid())throw new IOException("Invalid save");
    // Candidate items are intentionally explicit. No automatic form, unique-item, or tracker changes.
    static int[] Options(EntityContext ctx,ushort species)=> (ctx,species) switch
    {
        (EntityContext.Gen8 or EntityContext.Gen8b,487)=>[112],
        (EntityContext.Gen8 or EntityContext.Gen8b or EntityContext.Gen9,380 or 381)=>[225],
        (EntityContext.Gen8 or EntityContext.Gen8b,483)=>[135],
        (EntityContext.Gen8 or EntityContext.Gen8b,484)=>[136],
        (EntityContext.Gen9,483)=>[135,1777],
        (EntityContext.Gen9,484)=>[136,1778],
        (EntityContext.Gen9,487)=>[112,1779],
        (EntityContext.Gen8 or EntityContext.Gen9,888)=>[1103],
        (EntityContext.Gen8 or EntityContext.Gen9,889)=>[1104],
        (EntityContext.Gen8 or EntityContext.Gen9 or EntityContext.Gen9a,649)=>[116,117,118,119],
        (EntityContext.Gen8,773)=>[904,905,906,907,908,909,910,911,912,913,914,915,916,917,918,919,920],
        (EntityContext.Gen8b or EntityContext.Gen9,493)=>[298,311],
        (EntityContext.Gen9a,150)=>[662,663],
        (EntityContext.Gen9a,380)=>[684],
        (EntityContext.Gen9a,381)=>[685],
        (EntityContext.Gen9a,382)=>[535],
        (EntityContext.Gen9a,383)=>[534],
        (EntityContext.Gen9a,485)=>[2567],
        (EntityContext.Gen9a,491)=>[2568],
        (EntityContext.Gen9a,719)=>[764],
        (EntityContext.Gen9a,718)=>[2584],
        (EntityContext.Gen9a,807)=>[2586],
        (EntityContext.Gen9a,801)=>[2646],
        _=>[],
    };
    using var log=new StreamWriter(Path.Combine(output,"held-item-audit.tsv"));
    log.WriteLine("Slot\tSpecies\tForm\tOriginalItem\tCandidateItem\tOriginalValid\tCandidateValid\tSameEncounter\tSameForm\tProtected\tStatus\tReport");
    int tested=0,accepted=0;
    for(int i=0;i<sav.SlotCount;i++)
    {
        var p=sav.GetBoxSlotAtIndex(i);
        if(p.Species==0)continue;
        var options=Options(sav.Context,p.Species);
        if(options.Length==0)continue;
        var before=new LegalityAnalysis(p);
        foreach(int item in options)
        {
            tested++;
            var q=p.Clone();q.HeldItem=item;q.RefreshChecksum();
            var la=new LegalityAnalysis(q);
            bool same=Equals(before.EncounterOriginal,la.EncounterOriginal);
            bool sameForm=q.Form==p.Form;
            bool protect=sav.IsBoxSlotOverwriteProtected(i);
            bool ok=Valid(p)&&Valid(q)&&same&&sameForm&&!protect;
            if(ok)accepted++;
            string status=!ok?"REJECTED":p.HeldItem==item?"ALREADY_PRESENT":sav.Context==EntityContext.Gen9a&&ItemStorage9ZA.IsUniqueHeldItem((ushort)item)?"UNIQUE_ITEM_REVIEW":p.HeldItem!=0?"EXISTING_ITEM_REVIEW":"LEGAL_CANDIDATE";
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.HeldItem}\t{item}\t{Valid(p)}\t{Valid(q)}\t{same}\t{sameForm}\t{protect}\t{status}\t{(la.Valid?"":Clean(la.Report()))}");
        }
    }
    if(!original.SequenceEqual(File.ReadAllBytes(template)))throw new IOException("Input changed");
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),$"AUDIT_ONLY; Tested={tested}; LegalSameForm={accepted}; OriginalSHA256={Convert.ToHexString(SHA256.HashData(original))}");
}

static void AuditDynamax(string template,string output)
{
    NewDir(output);
    var original=File.ReadAllBytes(template);
    var sav=SaveUtil.GetSaveFile(original.ToArray(),template)??throw new IOException("Unknown save");
    if(!sav.ChecksumsValid||!sav.IsVersionValid()||sav.Context!=EntityContext.Gen8)throw new IOException("Expected valid SWSH save");
    using var log=new StreamWriter(Path.Combine(output,"dynamax-audit.tsv"));
    log.WriteLine("Slot\tSpecies\tForm\tOrigin\tCurrentLevel\tDynamax\tGmax\tBaselineValid\tMaxDynamaxLegal\tGmaxLegal\tDynamaxReport\tGmaxReport");
    int total=0,valid=0,max=0,maxEligible=0,gmax=0,gmaxEligible=0;
    for(int i=0;i<sav.SlotCount;i++)
    {
        if(sav.GetBoxSlotAtIndex(i) is not PK8 p||p.Species==0)continue;
        total++;
        bool baseline=Valid(p);
        if(baseline)valid++;
        var d=(PK8)p.Clone();d.DynamaxLevel=10;d.RefreshChecksum();
        var g=(PK8)p.Clone();g.CanGigantamax=true;g.RefreshChecksum();
        var dla=new LegalityAnalysis(d);var gla=new LegalityAnalysis(g);
        bool dOK=baseline&&dla.Valid,gOK=baseline&&gla.Valid;
        if(dOK){maxEligible++;if(p.DynamaxLevel==10)max++;}
        if(gOK){gmaxEligible++;if(p.CanGigantamax)gmax++;}
        log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.Version}\t{p.CurrentLevel}\t{p.DynamaxLevel}\t{p.CanGigantamax}\t{baseline}\t{dOK}\t{gOK}\t{(dOK?"":Clean(dla.Report()))}\t{(gOK?"":Clean(gla.Report()))}");
    }
    if(!original.SequenceEqual(File.ReadAllBytes(template)))throw new IOException("Input changed");
    File.WriteAllText(Path.Combine(output,"STATUS.txt"),$"Total={total}; Valid={valid}; MaxDynamax={max}/{maxEligible}; Gmax={gmax}/{gmaxEligible}; AUDIT_ONLY; OriginalSHA256={Convert.ToHexString(SHA256.HashData(original))}");
}

static Dictionary<ushort,int> FillBagExact(SaveFile save,string path)
{
    var bag=save.Inventory;
    var expected=new Dictionary<ushort,int>();
    using var log=new StreamWriter(path);
    log.WriteLine("ItemID\tRequested\tBefore\tFinal\tPouch\tStatus");
    var requests=new List<(ushort,int)>{(1,50),(50,100)};
    if(save.Context is EntityContext.Gen8 or EntityContext.Gen8a or EntityContext.Gen9a)requests.Add((1128,300));
    if(save.Context==EntityContext.Gen7b)requests.AddRange(Enumerable.Range(960,6).Select(i=>((ushort)i,100)));
    ushort[] valuables=save.Context==EntityContext.Gen7b?[92,91]:save.Context==EntityContext.Gen8a?[583,92,91]:[581,583,582,92,91];
    foreach(var item in valuables)
    {
        var pouch=bag.Pouches.FirstOrDefault(p=>p.CanContain(item)&&bag.IsLegal(p.Type,item,1));
        if(pouch is null)continue;
        requests.Add((item,save.Context==EntityContext.Gen7b?200:bag.GetMaxCount(pouch.Type,item)));break;
    }
    foreach(var (item,requested) in requests)
    {
        var all=bag.Pouches.SelectMany(p=>p.Items.Where(i=>i.Index==item&&i.Count>0).Select(i=>(Pouch:p,Item:i))).ToArray();
        int before=all.Sum(x=>x.Item.Count);
        var eligible=bag.Pouches.Where(p=>p.CanContain(item)&&bag.IsLegal(p.Type,item,1)&&bag.Clamp(p.Type,item,requested)==requested).ToArray();
        if(eligible.Length==0){log.WriteLine($"{item}\t{requested}\t{before}\t{before}\tNA\tUNSUPPORTED_OR_CAPACITY_LIMIT");continue;}
        // Prefer existing valid slots; if none, use a free slot, including PLA storage.
        var chosen=eligible.FirstOrDefault(p=>all.Any(x=>ReferenceEquals(x.Pouch,p)))??eligible.FirstOrDefault(p=>p.Items.Any(i=>i.Index==item))??eligible.FirstOrDefault(p=>p.FindIndexFirstEmptySlot()>=0);
        if(chosen is null){log.WriteLine($"{item}\t{requested}\t{before}\t{before}\tNA\tPOUCH_FULL");continue;}
        var existing=chosen.Items.FirstOrDefault(i=>i.Index==item&&i.Count>0)??chosen.Items.FirstOrDefault(i=>i.Index==item);
        // Indexed pouches such as ZA reserve every legal ID even when count is zero.
        // A reserved ID does not require a free Index==0 slot.
        if(existing is not null)
        {
            if(existing.Count==0)existing.SetNewDetails(requested);
            existing.Count=requested;
        }
        else if(chosen.GiveItem(bag,item,requested)<0)
            throw new IOException("Exact item insert failed "+item);
        foreach(var x in all)
            if(!ReferenceEquals(x.Item,existing))x.Item.Clear();
        // Aggregate only the requested item across every pouch, not only the selected one.
        int final=bag.Pouches.SelectMany(p=>p.Items).Where(i=>i.Index==item).Sum(i=>i.Count);
        if(final!=requested)throw new IOException($"Exact item total mismatch {item}: {final}/{requested}");
        expected[item]=final;
        log.WriteLine($"{item}\t{requested}\t{before}\t{final}\t{chosen.Type}\tEXACT_CANDIDATE");
    }
    bag.CopyTo(save);return expected;
}

static Dictionary<ushort,int> FillBag(SaveFile save,string path)
{
    var bag=save.Inventory;var verified=new Dictionary<ushort,int>();
    using var log=new StreamWriter(path);log.WriteLine("ItemID\tRequested\tFinal\tStatus");
    var requests=new List<(ushort,int)>{(1,50),(50,100)};
    if(save.Context is EntityContext.Gen8 or EntityContext.Gen8a or EntityContext.Gen9a)requests.Add((1128,300));
    if(save.Context==EntityContext.Gen7b)requests.AddRange(Enumerable.Range(960,6).Select(i=>((ushort)i,100)));
    ushort[] valuables=save.Context==EntityContext.Gen7b?[92,91]:save.Context==EntityContext.Gen8a?[92,1649,91]:[581,583,582,92,91];
    foreach(var item in valuables)
    {
        var pouch=bag.Pouches.FirstOrDefault(p=>p.CanContain(item)&&bag.IsLegal(p.Type,item,1));
        if(pouch is null)continue;
        requests.Add((item,save.Context==EntityContext.Gen7b?200:bag.GetMaxCount(pouch.Type,item)));break;
    }
    foreach(var (item,requested) in requests)
    {
        var pouch=bag.Pouches.FirstOrDefault(p=>p.CanContain(item)&&bag.IsLegal(p.Type,item,1));
        if(pouch is null){log.WriteLine($"{item}\t{requested}\t0\tUNSUPPORTED");continue;}
        int current=pouch.Items.Where(i=>i.Index==item).Sum(i=>i.Count);
        int target=Math.Max(current,bag.Clamp(pouch.Type,item,requested));
        if(target>current)
        {
            if(pouch.GiveItem(bag,item,target-current)<0){log.WriteLine($"{item}\t{requested}\t{current}\tPOUCH_FULL");continue;}
        }
        int final=pouch.Items.Where(i=>i.Index==item).Sum(i=>i.Count);
        if(final!=target)throw new IOException("Bag quantity mismatch "+item);
        verified[item]=final;log.WriteLine($"{item}\t{requested}\t{final}\tCANDIDATE");
    }
    bag.CopyTo(save);return verified;
}
