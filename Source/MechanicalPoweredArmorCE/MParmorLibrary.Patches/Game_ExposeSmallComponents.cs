using HarmonyLib;
using MParmorLibrary.SingleObject;
using Verse;

namespace MParmorLibrary.Patches;

[HarmonyPatch(typeof(Game), "ExposeSmallComponents", [])]
public static class Game_ExposeSmallComponents
{
    public static void Postfix()
    {
        SingleObjectLibrary.NewExposeData();
    }
}