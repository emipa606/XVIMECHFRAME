using HarmonyLib;
using Verse;

namespace MParmorLibrary.Patches;

[HarmonyPatch(typeof(BackCompatibility), nameof(BackCompatibility.FactionManagerPostLoadInit))]
public static class BackCompatibility_FactionManagerPostLoadInit
{
    public static void Prefix()
    {
        FixNewFaction.FixNewFaction_AntiMParmor();
    }
}