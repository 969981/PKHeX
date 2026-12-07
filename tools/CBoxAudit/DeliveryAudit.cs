using PKHeX.Core;
using System.Text.Json;
using System.Security.Cryptography;
internal static class DeliveryAudit
{
    static string H(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
    static string Clean(string s)=>s.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
    public static int Run(string path,string output)
    {
        var source=File.ReadAllBytes(path);var save=RealCarrier.Load(path);Directory.CreateDirectory(output);EncounterEvent.RefreshMGDB();
        int occupied=0,legal=0,levelCandidates=0,lowerable=0,levelTests=0,gifts=0,giftsScoped=0,records=0,plus=0,mastery=0;
        using var levelLog=new StreamWriter(Path.Combine(output,"levels.tsv"));
        levelLog.WriteLine("Slot\tSpecies\tForm\tOrigin\tCurrentLevel\tMetLevel\tLowestTestedLegal\tStatus");
        using var events=new StreamWriter(Path.Combine(output,"events.tsv"));
        events.WriteLine("Slot\tCardType\tCardID\tSpecies\tForm\tOriginSpecies\tOriginForm\tLevel\tMetLevel\tShiny\tOT\tID32\tLanguage\tScopeMatch");
        using var skills=new StreamWriter(Path.Combine(output,"skill-records.tsv"));
        skills.WriteLine("Slot\tSpecies\tForm\tMoves\tRelearn\tRecordFlags\tPurchasedFlags\tMasteredFlags\tPlusFlags\tImpossiblePlus");
        for(int i=0;i<save.SlotCount;i++){
            var p=save.GetBoxSlotAtIndex(i);if(p.Species==0)continue;occupied++;
            var a=new LegalityAnalysis(p);if(!p.ChecksumValid||!a.Valid)throw new IOException($"Invalid baseline {i}");legal++;
            var e=a.EncounterOriginal;
            bool gift=a.EncounterMatch is MysteryGift||e is MysteryGift||e is IFixedTrainer {IsFixedTrainer:true};
            if(a.EncounterMatch is MysteryGift g){
                gifts++;bool scope=CandidateAudit.InScope(g,save.Version);
                if(scope)giftsScoped++;
                events.WriteLine($"{i}\t{g.GetType().Name}\t{g.CardID}\t{p.Species}\t{p.Form}\t{g.Species}\t{g.Form}\t{p.CurrentLevel}\t{p.MetLevel}\t{p.IsShiny}\t{Clean(p.OriginalTrainerName)}\t{p.ID32}\t{p.Language}\t{scope}");
            }
            int best=p.CurrentLevel;string status=gift?"PRESERVE_GIFT":"CURRENT_AT_MET_FLOOR";
            if(!gift&&p.CurrentLevel>Math.Max(1,(int)p.MetLevel)){
                levelCandidates++;status="NO_LOWER_MATCH";
                for(int lv=Math.Max(1,(int)p.MetLevel);lv<p.CurrentLevel;lv++){
                    levelTests++;var q=p.Clone();
                    q.CurrentLevel=(byte)lv;q.ResetPartyStats();if(q is PB7 b)b.ResetCalculatedValues();q.RefreshChecksum();
                    var check=new LegalityAnalysis(q);
                    if(q.ChecksumValid&&check.Valid&&Equals(e,check.EncounterOriginal)&&q.CurrentLevel==lv){best=lv;lowerable++;status="LOWER_LEVEL_CANDIDATE";break;}
                }
            }
            levelLog.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{e.GetType().Name}\t{p.CurrentLevel}\t{p.MetLevel}\t{best}\t{status}");
            var tr="NA";var bought="NA";var mastered="NA";var pl="NA";var impossible="NA";
            if(p is ITechRecord r){records++;tr=string.Join(",",Enumerable.Range(0,r.Permit.RecordCountUsed).Where(r.GetMoveRecordFlag));}
            if(p is IMoveShop8Mastery m){mastery++;bought=string.Join(",",Enumerable.Range(0,m.Permit.RecordCountUsed).Where(m.GetPurchasedRecordFlag));mastered=string.Join(",",Enumerable.Range(0,m.Permit.RecordCountUsed).Where(m.GetMasteredRecordFlag));}
            if(p is IPlusRecord x&&p.PersonalInfo is IPermitPlus permit){plus++;pl=string.Join(",",Enumerable.Range(0,permit.PlusCountUsed).Where(x.GetMovePlusFlag));impossible=x.GetMovePlusFlagAnyImpossible().ToString();}
            skills.WriteLine($"{i}\t{p.Species}\t{p.Form}\t{p.Move1},{p.Move2},{p.Move3},{p.Move4}\t{p.RelearnMove1},{p.RelearnMove2},{p.RelearnMove3},{p.RelearnMove4}\t{tr}\t{bought}\t{mastered}\t{pl}\t{impossible}");
        }
        int inventoryRows=0;using(var bag=new StreamWriter(Path.Combine(output,"inventory.tsv"))){
            bag.WriteLine("Pouch\tItemID\tCount");
            foreach(var pouch in save.Inventory.Pouches)foreach(var item in pouch.Items){if(item.Index==0||item.Count<=0)continue;inventoryRows++;bag.WriteLine($"{pouch.Type}\t{item.Index}\t{item.Count}");}
        }
        if(!source.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Source modified");
        var json=JsonSerializer.Serialize(new{occupied,legal,levelCandidates,lowerable,levelTests,gifts,giftsScoped,records,plus,mastery,inventoryRows,sourceSHA256=H(source),limitation="Read-only level probes with existing moves/records and encounter unchanged; not independent evolution or gameplay proof. Gift card scope match not proof of original redemption. Inventory lists actual positive quantities."},new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(output,"summary.json"),json);Console.WriteLine(json);return 0;
    }
}