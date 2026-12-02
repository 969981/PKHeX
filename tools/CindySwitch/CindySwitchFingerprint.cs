using System.Linq;
using PKHeX.Core;

namespace PKHeX.Core.AutoMod;

public static class CindySwitchFingerprint
{
    public static bool Same(PKM a,PKM b) =>
        a.Species==b.Species && a.Form==b.Form && a.PID==b.PID &&
        (a is not IAlphaReadOnly aa || b is IAlphaReadOnly ab && aa.IsAlpha==ab.IsAlpha) &&
        (a is not IFormArgument fa || b is IFormArgument fb && fa.FormArgument==fb.FormArgument) &&
        (a is not IDynamaxLevel da || b is IDynamaxLevel db && da.DynamaxLevel==db.DynamaxLevel) &&
        (a is not IGigantamax ga || b is IGigantamax gb && ga.CanGigantamax==gb.CanGigantamax) &&
        (a is not ITeraType ta || b is ITeraType tb && ta.TeraTypeOriginal==tb.TeraTypeOriginal && ta.TeraTypeOverride==tb.TeraTypeOverride) &&
        a.EncryptionConstant==b.EncryptionConstant && a.ID32==b.ID32 &&
        a.OriginalTrainerName==b.OriginalTrainerName && a.OriginalTrainerGender==b.OriginalTrainerGender &&
        a.Language==b.Language && a.Version==b.Version && a.IsShiny==b.IsShiny &&
        a.Nature==b.Nature && a.StatAlignment==b.StatAlignment && a.CurrentLevel==b.CurrentLevel &&
        a.MetLevel==b.MetLevel && a.HeldItem==b.HeldItem && a.Ball==b.Ball &&
        a.IV_HP==b.IV_HP && a.IV_ATK==b.IV_ATK && a.IV_DEF==b.IV_DEF &&
        a.IV_SPA==b.IV_SPA && a.IV_SPD==b.IV_SPD && a.IV_SPE==b.IV_SPE &&
        a.EV_HP==b.EV_HP && a.EV_ATK==b.EV_ATK && a.EV_DEF==b.EV_DEF &&
        a.EV_SPA==b.EV_SPA && a.EV_SPD==b.EV_SPD && a.EV_SPE==b.EV_SPE &&
        a.Move1==b.Move1 && a.Move2==b.Move2 && a.Move3==b.Move3 && a.Move4==b.Move4 &&
        a.RelearnMoves.SequenceEqual(b.RelearnMoves);
}
