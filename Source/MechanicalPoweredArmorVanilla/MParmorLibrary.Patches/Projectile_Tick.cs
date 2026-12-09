using HarmonyLib;
using MParmorLibrary.SingleObject;
using Verse;

namespace MParmorLibrary.Patches;

[HarmonyPatch(typeof(Projectile), "Tick")]
public static class Projectile_Tick
{
    public static void Prefix()
    {
        AcquisitionManagement.instanceBoolForBodySize = true;
    }

    public static void Postfix()
    {
        AcquisitionManagement.instanceBoolForBodySize = false;
    }
}