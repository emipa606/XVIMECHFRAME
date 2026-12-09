using HarmonyLib;
using MParmorLibrary.SingleObject;
using Verse;

namespace MParmorLibrary.Patches;

[HarmonyPatch(typeof(ShotReport), nameof(ShotReport.HitReportFor), typeof(Thing), typeof(Verb),
    typeof(LocalTargetInfo))]
public static class ShotReport_HitReportFor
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