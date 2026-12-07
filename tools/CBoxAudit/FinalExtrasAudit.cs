using PKHeX.Core;
using System.Text.Json;
using System.Reflection;
using System.Security.Cryptography;
internal static class FinalExtrasAudit
{
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    static byte[] Stored(PKM p){var b=new byte[p.SIZE_STORED];p.WriteDecryptedDataStored(b);return b;}
    static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static string PP(PKM p)=>$"{p.Move1_PP},{p.Move2_PP},{p.Move3_PP},{p.Move4_PP}";
    static string PPUps(PKM p)=>$"{p.Move1_PPUps},{p.Move2_PPUps},{p.Move3_PPUps},{p.Move4_PPUps}";
    static bool IsCard(LegalityAnalysis a,WC8 g)=>a.EncounterMatch is WC8 m&&m.CardID==g.CardID&&m.Species==g.Species&&m.Form==g.Form&&m.IsHOMEGift;
    public static int Home(string path,string output)
    {
        var save=RealCarrier.Load(path);if(save.Version is not (GameVersion.SW or GameVersion.SH))throw new IOException("SWSH only");
        Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var original=ParseSettings.Settings;var strict=new LegalitySettings();var relaxed=new LegalitySettings();
        strict.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
        relaxed.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Fishy;
        var cards=EncounterEvent.GetAllEvents().ToArray();
        var langs=new[]{LanguageID.ChineseS,LanguageID.Japanese,LanguageID.English,LanguageID.ChineseT,LanguageID.Korean,LanguageID.French,LanguageID.German,LanguageID.Italian,LanguageID.Spanish};
        int total=0,strictPass=0,relaxedPass=0,trackerOnly=0,other=0,attempts=0,handlerCorrected=0;
        using var log=new StreamWriter(Path.Combine(output,"home-dual-mode.tsv"));
        log.WriteLine("Index\tCardID\tSpecies\tForm\tLanguage\tTrackerPresent\tStrictValid\tStrictCard\tRelaxedValid\tRelaxedCard\tSHA256\tStrictReport\tRelaxedReport\tStatus\tHandlerCorrection");
        try{
            for(int i=0;i<cards.Length;i++){
                if(cards[i] is not WC8 {IsHOMEGift:true,IsEntity:true} g||g.Species==0||!save.Personal.IsPresentInGame(g.Species,g.Form))continue;
                total++;string? best=null;int rank=-1;bool bestCorrected=false;PK8? bestEntity=null;
                foreach(var lang in langs){
                    try{
                        ParseSettings.Settings=strict;
                        var tr=new SimpleTrainerInfo(save.Version){OT=save.OT,ID32=save.ID32,Gender=save.Gender,Language=(int)lang};
                        var p=(PK8)g.ConvertToPKM(tr);p.RefreshChecksum();
                        if(p.Species!=g.Species||p.Form!=g.Form||!p.ChecksumValid)continue;
                        // HOME is the acquisition origin, not direct acquisition in Sword/Shield.
                        // Probe a receiving game handler only for the specific OT-handler error.
                        var baseline=new LegalityAnalysis(p);bool corrected=false;
                        if(p.CurrentHandler==0&&baseline.Report().Contains("Current handler cannot be the OT.",StringComparison.Ordinal)){
                            var q=p.Clone();
                            q.CurrentHandler=1;q.HandlingTrainerName=save.OT;q.HandlingTrainerGender=save.Gender;
                            q.HandlingTrainerLanguage=(byte)save.Language;q.HandlingTrainerFriendship=p.OriginalTrainerFriendship;
                            q.RefreshChecksum();p=q;corrected=true;
                        }
                        var bytes=Stored(p);attempts++;
                        var a=new LegalityAnalysis(p);bool ac=IsCard(a,g);string ar=Clean(a.Report());
                        ParseSettings.Settings=relaxed;
                        var b=new LegalityAnalysis(p);bool bc=IsCard(b,g);string br=Clean(b.Report());
                        if(!bytes.SequenceEqual(Stored(p)))throw new IOException("Entity changed between settings");
                        bool sp=a.Valid&&ac,rp=b.Valid&&bc;int score=sp?3:rp?2:bc?1:0;
                        if(score>rank){rank=score;bestCorrected=corrected;bestEntity=p.Clone();best=$"{i}\t{g.CardID}\t{g.Species}\t{g.Form}\t{p.Language}\t{((IHomeTrack)p).HasTracker}\t{a.Valid}\t{ac}\t{b.Valid}\t{bc}\t{Hash(bytes)}\t{ar}\t{br}\t{(sp?"STRICT_PASS":rp?"RELAXED_PASS":"OTHER_FAILURE")}\t{corrected}";}
                        if(score>=2)break;
                    }catch(Exception ex){if(best is null)best=$"{i}\t{g.CardID}\t{g.Species}\t{g.Form}\tNA\tNA\tFalse\tFalse\tFalse\tFalse\tNA\t{Clean(ex.Message)}\tNA\tGENERATION_ERROR";}
                }
                if(rank==3){strictPass++;relaxedPass++;}else if(rank==2){relaxedPass++;trackerOnly++;}else other++;
                if(rank>=2&&bestCorrected)handlerCorrected++;
                if(rank>=2&&bestEntity is not null){var d=Path.Combine(output,"offline-candidates");Directory.CreateDirectory(d);File.WriteAllBytes(Path.Combine(d,$"{i:D4}-{g.CardID}-{g.Species}.pk8"),Stored(bestEntity));}
                log.WriteLine(best??$"{i}\t{g.CardID}\t{g.Species}\t{g.Form}\tNA\tNA\tFalse\tFalse\tFalse\tFalse\tNA\tNA\tNA\tNO_CANDIDATE");
            }
        }finally{ParseSettings.Settings=original;}
        var json=JsonSerializer.Serialize(new{game=save.Version.ToString(),total,strictPass,relaxedPass,trackerOnly,other,attempts,handlerCorrected,strictSeverity="Invalid",relaxedSeverity="Fishy",limitation="Same candidate bytes, only missing tracker severity changed. Separate offline card-conversion candidates, not genuine redeemed gifts. Receiving HT set only for the specific handler failure. No tracker generated or saved, no HOME server verification. Card match is card-key equivalence, not unique distribution identity."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
    public static int Run(string path,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        var defaultSeverity=ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent.ToString();
        ParseSettings.Settings.HOMETransfer.HOMETransferTrackerNotPresent=Severity.Invalid;
        int occupied=0,legal=0,fixedSources=0,withRibbons=0,ribbonFlags=0,withMarks=0,markFlags=0,ppNotFull=0,friendshipMax=0,friendshipProbe=0,ppProbe=0,otMemory=0,htMemory=0,trackerPresent=0;
        var props=save.BlankPKM.GetType().GetProperties(BindingFlags.Public|BindingFlags.Instance).Where(x=>x.CanRead&&x.PropertyType==typeof(bool)&&x.GetIndexParameters().Length==0&&(x.Name.StartsWith("Ribbon")||x.Name.StartsWith("Mark"))).OrderBy(x=>x.Name).ToArray();
        using var log=new StreamWriter(Path.Combine(output,"extras.tsv"));
        log.WriteLine("Slot\tSpecies\tForm\tOrigin\tFixedSource\tRibbonFlags\tMarkFlags\tPP\tPPUps\tFullPP\tOTFriendship\tHTFriendship\tCurrentFriendship\tOTMemory\tHTMemory\tTrackerPresent\tPPHealProbe\tFriendship255Probe");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;occupied++;
            var a=new LegalityAnalysis(p);if(!p.ChecksumValid||!a.Valid)throw new IOException($"Strict legality failed {i}: {a.Report()}");legal++;
            var enc=a.EncounterOriginal;bool fixedSource=a.EncounterMatch is MysteryGift||enc is MysteryGift or IFixedTrainer {IsFixedTrainer:true};
            if(fixedSource)fixedSources++;
            var flags=props.Where(x=>x.GetValue(p) is true).Select(x=>x.Name).ToArray();
            var marks=flags.Where(x=>x.StartsWith("RibbonMark")||x.StartsWith("Mark")).ToArray();var ribbons=flags.Except(marks).ToArray();
            if(ribbons.Length>0)withRibbons++;ribbonFlags+=ribbons.Length;if(marks.Length>0)withMarks++;markFlags+=marks.Length;
            var q=p.Clone();q.HealPP();string fullPP=PP(q);bool full=PP(p)==fullPP;if(!full)ppNotFull++;
            string ppResult="UNCHANGED",friendResult="UNCHANGED";
            if(!fixedSource&&!full){q.RefreshChecksum();var check=new LegalityAnalysis(q);if(check.Valid&&Equals(enc,check.EncounterOriginal)){ppProbe++;ppResult="PASS";}else ppResult="REJECT";}
            if(p.CurrentFriendship==255)friendshipMax++;
            else if(!fixedSource&&!p.IsEgg&&RealCarrier.Own(p,save)&&p is not IHomeTrack {HasTracker:true}){
                q=p.Clone();q.CurrentFriendship=255;q.RefreshChecksum();var check=new LegalityAnalysis(q);
                if(check.Valid&&Equals(enc,check.EncounterOriginal)){friendshipProbe++;friendResult="PASS";}else friendResult="REJECT";
            }
            string om="NA",hm="NA";
            if(p is IMemoryOT o){om=$"{o.OriginalTrainerMemory},{o.OriginalTrainerMemoryIntensity},{o.OriginalTrainerMemoryFeeling},{o.OriginalTrainerMemoryVariable}";if(o.OriginalTrainerMemory!=0)otMemory++;}
            if(p is IMemoryHT h){hm=$"{h.HandlingTrainerMemory},{h.HandlingTrainerMemoryIntensity},{h.HandlingTrainerMemoryFeeling},{h.HandlingTrainerMemoryVariable}";if(h.HandlingTrainerMemory!=0)htMemory++;}
            bool tracker=p is IHomeTrack {HasTracker:true};if(tracker)trackerPresent++;
            log.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{enc.GetType().Name}\t{fixedSource}\t{string.Join(",",ribbons)}\t{string.Join(",",marks)}\t{PP(p)}\t{PPUps(p)}\t{fullPP}\t{p.OriginalTrainerFriendship}\t{p.HandlingTrainerFriendship}\t{p.CurrentFriendship}\t{om}\t{hm}\t{tracker}\t{ppResult}\t{friendResult}");
        }
        if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source changed");
        var json=JsonSerializer.Serialize(new{occupied,legal,fixedSources,withRibbons,ribbonFlags,withMarks,markFlags,ppNotFull,friendshipMax,friendshipProbe,ppProbe,otMemory,htMemory,trackerPresent,defaultSeverity,strictSeverity="Invalid",sourceSHA256=Hash(source),limitation="Read-only inventory of current ribbons and marks, PP, friendship and memories. PP and friendship clone probes only, not maximum ribbon eligibility or memory-generation proof."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}