using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using PKHeX.Core;
using PKHeX.Core.AutoMod;
using Xunit;

namespace AutoModTests;

[Collection(GlobalStateTestCollection.Name)]
public class ChtOrder21Generation
{
    private record Row(string Name, GameVersion Game, int Ball, int Gender, int Form, int Species, int TID, string Date, string OT, string Build);
    private static readonly Row[] Rows = [
        new("01_Tinkaton", GameVersion.SL, 21, 1, 0, 959, 0, "", "", "Tinkaton (F)\nAbility: Mold Breaker\nLevel: 100\nShiny: No\nCareful Nature\nEVs: 252 HP / 4 Atk / 252 SpD\nBall: Love Ball\nLanguage: ChineseT\n- Gigaton Hammer\n- Play Rough\n- Knock Off\n- Thunder Wave"),
        new("02_Araquanid", GameVersion.SL, 1, 0, 0, 752, 0, "", "", "Araquanid (M)\nAbility: Water Bubble\nLevel: 100\nShiny: No\nAdamant Nature\nEVs: 252 HP / 252 Atk / 4 SpD\nBall: Master Ball\nLanguage: ChineseT\n- Liquidation\n- Leech Life\n- Wide Guard\n- Lunge"),
        new("03_Banette", GameVersion.SL, 23, 0, 0, 354, 0, "", "", "Banette (M)\nAbility: Frisk\nLevel: 100\nShiny: No\nAdamant Nature\nEVs: 252 HP / 252 Atk / 4 SpD\nBall: Moon Ball\nLanguage: ChineseT\n- Shadow Sneak\n- Knock Off\n- Will-O-Wisp\n- Destiny Bond"),
        new("04_Kleavor", GameVersion.PLA, 28, 0, 0, 900, 0, "", "", "Kleavor (M)\nLevel: 100\nShiny: No\nAdamant Nature\nBall: Poké Ball\nLanguage: ChineseT\n- Stone Axe\n- X-Scissor\n- Aerial Ace\n- Swords Dance"),
        new("05_Snorlax", GameVersion.PLA, 28, 0, 0, 143, 0, "", "", "Snorlax (M)\nLevel: 100\nShiny: No\nCareful Nature\nBall: Poké Ball\nLanguage: ChineseT\n- Double-Edge\n- High Horsepower\n- Rest\n- Crunch"),
        new("06_Skeledirge", GameVersion.SL, 21, 0, 0, 911, 0, "20250310", "", "Skeledirge (M)\nAbility: Unaware\nLevel: 100\nShiny: No\nModest Nature\nEVs: 252 HP / 252 SpA / 4 SpD\nBall: Love Ball\nLanguage: ChineseT\n- Torch Song\n- Shadow Ball\n- Slack Off\n- Will-O-Wisp"),
        new("07_Tapu_Koko", GameVersion.SN, 16, 2, 0, 785, 170428, "20170515", "Melemele", "Tapu Koko\nAbility: Electric Surge\nLevel: 100\nShiny: Yes\nTimid Nature\nEVs: 4 Def / 252 SpA / 252 Spe\nBall: Cherish Ball\nLanguage: ChineseT\n- Thunderbolt\n- Volt Switch\n- Dazzling Gleam\n- Taunt"),
        new("08_Tapu_Lele", GameVersion.US, 16, 2, 0, 786, 181130, "20190110", "Akala", "Tapu Lele\nAbility: Psychic Surge\nLevel: 100\nShiny: Yes\nTimid Nature\nEVs: 4 Def / 252 SpA / 252 Spe\nBall: Cherish Ball\nLanguage: ChineseT\n- Psychic\n- Moonblast\n- Focus Blast\n- Thunderbolt"),
        new("09_Tapu_Bulu", GameVersion.US, 16, 2, 0, 787, 190222, "20190405", "Ula'ula", "Tapu Bulu\nAbility: Grassy Surge\nLevel: 100\nShiny: Yes\nAdamant Nature\nEVs: 252 HP / 252 Atk / 4 SpD\nBall: Cherish Ball\nLanguage: ChineseT\n- Horn Leech\n- Wood Hammer\n- Superpower\n- Stone Edge"),
        new("10_Tapu_Fini", GameVersion.US, 16, 2, 0, 788, 190524, "20190620", "Poni", "Tapu Fini\nAbility: Misty Surge\nLevel: 100\nShiny: Yes\nBold Nature\nEVs: 252 HP / 252 Def / 4 SpD\nBall: Cherish Ball\nLanguage: ChineseT\n- Moonblast\n- Muddy Water\n- Calm Mind\n- Protect"),
        new("11_Raichu", GameVersion.SW, 26, 0, 0, 26, 0, "", "", "Raichu (M)\nAbility: Lightning Rod\nLevel: 100\nShiny: No\nTimid Nature\nEVs: 4 HP / 252 SpA / 252 Spe\nBall: Beast Ball\nLanguage: ChineseT\n- Thunderbolt\n- Volt Switch\n- Nuzzle\n- Protect"),
        new("12_Rillaboom", GameVersion.SL, 5, 0, 0, 812, 0, "", "", "Rillaboom (M)\nAbility: Grassy Surge\nLevel: 100\nShiny: No\nAdamant Nature\nEVs: 252 HP / 252 Atk / 4 SpD\nBall: Safari Ball\nLanguage: ChineseT\n- Grassy Glide\n- Wood Hammer\n- Fake Out\n- U-turn"),
        new("13_Toxapex", GameVersion.SL, 21, 1, 0, 748, 0, "", "", "Toxapex (F)\nAbility: Regenerator\nLevel: 100\nShiny: No\nBold Nature\nEVs: 252 HP / 252 Def / 4 SpD\nBall: Love Ball\nLanguage: ChineseT\n- Recover\n- Toxic\n- Haze\n- Surf"),
        new("14_Arcanine", GameVersion.SW, 26, 0, 0, 59, 0, "", "", "Arcanine (M)\nAbility: Intimidate\nLevel: 100\nShiny: No\nAdamant Nature\nEVs: 252 HP / 252 Atk / 4 Spe\nBall: Beast Ball\nLanguage: ChineseT\n- Flare Blitz\n- Extreme Speed\n- Will-O-Wisp\n- Protect"),
        new("15_Samurott_Hisui", GameVersion.PLA, 28, 0, 1, 503, 0, "", "", "Samurott-Hisui (M)\nLevel: 100\nShiny: No\nAdamant Nature\nBall: Poké Ball\nLanguage: ChineseT\n- Ceaseless Edge\n- Aqua Tail\n- X-Scissor\n- Swords Dance"),
        new("16_Archaludon", GameVersion.SL, 26, 0, 0, 1018, 0, "", "", "Archaludon (M)\nAbility: Stamina\nLevel: 100\nShiny: No\nModest Nature\nEVs: 252 HP / 252 SpA / 4 SpD\nBall: Beast Ball\nLanguage: ChineseT\n- Electro Shot\n- Draco Meteor\n- Flash Cannon\n- Body Press"),
        new("17_Tatsugiri_Curly", GameVersion.SL, 26, 0, 0, 978, 0, "", "", "Tatsugiri (M)\nAbility: Commander\nLevel: 100\nShiny: No\nTimid Nature\nEVs: 4 HP / 252 SpA / 252 Spe\nBall: Beast Ball\nLanguage: ChineseT\n- Draco Meteor\n- Muddy Water\n- Icy Wind\n- Protect"),
        new("18_Tatsugiri_Droopy", GameVersion.SL, 26, 0, 1, 978, 0, "", "", "Tatsugiri-Droopy (M)\nAbility: Commander\nLevel: 100\nShiny: No\nModest Nature\nEVs: 4 HP / 252 SpA / 252 Spe\nBall: Beast Ball\nLanguage: ChineseT\n- Draco Meteor\n- Muddy Water\n- Icy Wind\n- Protect"),
        new("19_Tatsugiri_Stretchy", GameVersion.SL, 26, 0, 2, 978, 0, "", "", "Tatsugiri-Stretchy (M)\nAbility: Commander\nLevel: 100\nShiny: No\nTimid Nature\nEVs: 4 HP / 252 SpA / 252 Spe\nBall: Beast Ball\nLanguage: ChineseT\n- Draco Meteor\n- Muddy Water\n- Icy Wind\n- Protect"),
        new("20_Dondozo", GameVersion.SL, 26, 0, 0, 977, 0, "", "", "Dondozo (M)\nAbility: Unaware\nLevel: 100\nShiny: No\nAdamant Nature\nEVs: 252 HP / 252 Atk / 4 SpD\nBall: Beast Ball\nLanguage: ChineseT\n- Wave Crash\n- Order Up\n- Earthquake\n- Protect"),
        new("21_Heatran", GameVersion.SW, 1, 0, 0, 485, 0, "", "", "Heatran (M)\nAbility: Flash Fire\nLevel: 100\nShiny: No\nModest Nature\nEVs: 252 HP / 252 SpA / 4 SpD\nBall: Master Ball\nLanguage: ChineseT\n- Magma Storm\n- Earth Power\n- Flash Cannon\n- Protect"),
    ];

    [Fact]
    public void GenerateAndVerify()
    {
        TestUtil.ResetMutableSettings();
        APILegality.EnableDevMode = true;
        APILegality.UseTrainerData = false;
        APILegality.SetMatchingBalls = true;
        APILegality.ForceSpecifiedBall = false;
        APILegality.MatchRequestedBuild = true;
        APILegality.MatchRequestedEVs = true;
        APILegality.RequestedNatureMatchPolicy = RequestedNatureMatchPolicy.AllowMintAdjusted;
        APILegality.ConstrainedIVStrategy = CorrelationConstrainedIVStrategy.PreferHighestLegalIVsPreserveCompetitiveZeroes;
        APILegality.GameVersionPriority = GameVersionPriorityType.NativeOnly;
        APILegality.SetAllLegalRibbons = false;
        APILegality.AllowBatchCommands = true;
        APILegality.Timeout = 120;
        LegalEdits.ReplaceBallPrefixLA = true;
        EncounterMovesetGenerator.ResetFilters();
        var output = System.Environment.GetEnvironmentVariable("ORDER_OUTPUT") ?? Path.Combine(AppContext.BaseDirectory, "order-output");
        Directory.CreateDirectory(output);
        var report = new List<string> { "name\tstatus\ttype\tversion\tlanguage\tball\tgender\tform\tshiny\tOT\tTID\tmetDate\tnature\tstatNature\tIVs\tEVs\tmoves\tdetails" };
        int ok = 0;
        foreach (var row in Rows)
        {
            try
            {
                var sav = BlankSaveFile.Get(row.Game, "Ｃｉｎｄｙ");
                sav.Language = (int)LanguageID.ChineseT;
                TrainerSettings.Register(sav);
                RecentTrainerCache.SetRecentTrainer(sav);
                var set = new ShowdownSet(row.Build);
                APILegality.ForceSpecifiedBall = row.Name.StartsWith("02_");
                PKM pk;
                if (row.Name.StartsWith("06_"))
                {
                    var encType = typeof(PK9).Assembly.GetType("PKHeX.Core.Encounters9")!;
                    var encs = (Array)encType.GetField("Might", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
                    var encounter = encs.Cast<object>().First(e => (ushort)e.GetType().GetProperty("Species")!.GetValue(e)! == 911);
                    var trainer = new SimpleTrainerInfo(GameVersion.SL) { OT = "Ｃｉｎｄｙ", Gender = 0, Language = 10, TID16 = 12345, SID16 = 54321 };
                    var converter = encounter.GetType().GetMethod("ConvertToPKM", new[] { typeof(ITrainerInfo), typeof(EncounterCriteria) })!;
                    PK9 raid;
                    int attempt = 0;
                    do { raid = (PK9)converter.Invoke(encounter, new object[] { trainer, EncounterCriteria.Unrestricted })!; } while (raid.Gender != 0 && ++attempt < 100);
                    raid.Ball = 21;
                    raid.StatAlignment = Nature.Modest;
                    raid.EV_HP = 252; raid.EV_SPA = 252; raid.EV_SPD = 4;
                    raid.Move1 = set.Moves[0]; raid.Move2 = set.Moves[1]; raid.Move3 = set.Moves[2]; raid.Move4 = set.Moves[3];
                    raid.Move1_PP = 1; raid.Move2_PP = 1; raid.Move3_PP = 1; raid.Move4_PP = 1;
                    pk = raid;
                }
                else
                {
                    pk = sav.GetLegalFromSet(set).Created;
                    if (row.Name.StartsWith("02_") && pk.Ball != 1)
                        pk.Ball = 1;
                }
                if (row.Date.Length != 0)
                    pk.MetDate = DateOnly.ParseExact(row.Date, "yyyyMMdd", CultureInfo.InvariantCulture);
                pk.RefreshChecksum();
                var la = new LegalityAnalysis(pk);
                var tid = ((uint)pk.SID16 * 65536u + pk.TID16) % 1000000u;
                var errors = new List<string>();
                if (!la.Valid) errors.Add(la.Report());
                if (pk.Species != row.Species || pk.Form != row.Form || pk.Gender != row.Gender) errors.Add("species/form/gender mismatch");
                if (pk.Language != (int)LanguageID.ChineseT) errors.Add("language mismatch");
                if (pk.Ball != row.Ball) errors.Add("ball mismatch");
                if (pk.IsShiny != (row.TID != 0)) errors.Add("shiny mismatch");
                if (pk.Version != row.Game && !(row.Game == GameVersion.SL && pk.Version == GameVersion.VL) && !(row.Game == GameVersion.SW && pk.Version == GameVersion.SH) && !(row.Game == GameVersion.US && pk.Version == GameVersion.UM) && !(row.Game == GameVersion.SN && pk.Version == GameVersion.MN)) errors.Add("origin version mismatch");
                if (row.Date.Length != 0 && pk.MetDate != DateOnly.ParseExact(row.Date, "yyyyMMdd", CultureInfo.InvariantCulture)) errors.Add("date mismatch");
                if (row.TID != 0 && (!pk.FatefulEncounter || tid != row.TID || pk.OriginalTrainerName != row.OT)) errors.Add("event identity mismatch");
                if (row.Name.StartsWith("06_") && (pk is not PK9 checkedRaid || !checkedRaid.RibbonMarkMightiest || checkedRaid.Nature != Nature.Rash)) errors.Add("Mightiest raid identity mismatch");
                if (pk.StatAlignment != set.Nature) errors.Add("nature effect mismatch");
                if (!new[] { pk.Move1, pk.Move2, pk.Move3, pk.Move4 }.Select(x => (int)x).SequenceEqual(set.Moves.Select(x => (int)x))) errors.Add("moves mismatch");
                if (row.Game != GameVersion.PLA && !new[] {pk.EV_HP,pk.EV_ATK,pk.EV_DEF,pk.EV_SPE,pk.EV_SPA,pk.EV_SPD}.SequenceEqual(set.EVs)) errors.Add("EV mismatch");
                var extension = pk.GetType().Name.ToLowerInvariant();
                if (extension != (row.Game == GameVersion.PLA ? "pa8" : row.Game == GameVersion.SL ? "pk9" : row.Game == GameVersion.SW ? "pk8" : "pk7")) errors.Add("format mismatch");
                if (errors.Count == 0)
                {
                    var folder = Path.Combine(output, extension);
                    Directory.CreateDirectory(folder);
                    File.WriteAllBytes(Path.Combine(folder, row.Name + "." + extension), pk.Data);
                    ok++;
                }
                var detail = string.Join("; ", errors).Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
                Console.WriteLine(row.Name + ": " + (errors.Count == 0 ? "PASS" : detail));
                report.Add(string.Join("\t", row.Name, errors.Count == 0 ? "PASS" : "FAIL", extension, pk.Version, pk.Language, pk.Ball, pk.Gender, pk.Form, pk.IsShiny, pk.OriginalTrainerName, tid, pk.MetDate, pk.Nature, pk.StatAlignment, string.Join(",", new[]{pk.IV_HP,pk.IV_ATK,pk.IV_DEF,pk.IV_SPA,pk.IV_SPD,pk.IV_SPE}), string.Join(",",new[]{pk.EV_HP,pk.EV_ATK,pk.EV_DEF,pk.EV_SPA,pk.EV_SPD,pk.EV_SPE}), string.Join(",",new[]{pk.Move1,pk.Move2,pk.Move3,pk.Move4}), detail));
            }
            catch (Exception e)
            {
                report.Add(row.Name + "\tFAIL\t" + e.ToString().Replace('\t',' ').Replace('\n',' ').Replace('\r',' '));
            }
            File.WriteAllLines(Path.Combine(output,"legality.tsv"), report);
        }
        Assert.True(ok == Rows.Length, string.Join(System.Environment.NewLine, report.Where(l => l.Contains("\tFAIL\t"))));
    }
}
