using HarmonyLib;
using MParmorLibrary.SingleObject;
using Verse;

namespace MParmorLibrary.Patches;

[HarmonyPatch(typeof(PawnUIOverlay), nameof(PawnUIOverlay.DrawPawnGUIOverlay))]
public static class PawnUIOverlay_DrawPawnGUIOverlay
{
    public static void Prefix()
    {
        AcquisitionManagement.instanceBoolForDrawPawnGUIOverlay = true;
    }

    public static void Postfix()
    {
        AcquisitionManagement.instanceBoolForDrawPawnGUIOverlay = false;
    }
}