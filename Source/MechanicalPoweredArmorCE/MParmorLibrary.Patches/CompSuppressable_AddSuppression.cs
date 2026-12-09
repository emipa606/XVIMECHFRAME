using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using HarmonyLib;
using RimWorld;
using Verse;

namespace MParmorLibrary.Patches;

[StaticConstructorOnStartup]
[HarmonyPatch(typeof(CompSuppressable), nameof(CompSuppressable.AddSuppression))]
public static class CompSuppressable_AddSuppression
{
    public static bool Prefix(CompSuppressable __instance)
    {
        IEnumerable<Apparel> enumerable = (__instance.parent as Pawn)?.apparel?.WornApparel;
        return enumerable != null &&
               enumerable.Any(item => item is IAntiSuppressable { CanAntiSuppressable: not false });
    }
}