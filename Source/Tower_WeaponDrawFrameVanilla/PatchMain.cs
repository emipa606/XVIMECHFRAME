using System.Reflection;
using HarmonyLib;
using Verse;

namespace Tower_WeaponDrawFrame;

[StaticConstructorOnStartup]
public static class PatchMain
{
    static PatchMain()
    {
        new Harmony("XF.Weapon_HarmonyPatch").PatchAll(Assembly.GetExecutingAssembly());
    }
}