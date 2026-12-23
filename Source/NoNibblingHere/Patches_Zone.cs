using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace NoNibblingHere
{
    /// <summary>
    /// Adds the Allow nibbling button to growing zones, after RimWorld's own Allow sowing and Allow
    /// cutting. With several zones selected, the game merges the buttons, the same as for those two.
    /// </summary>
    [HarmonyPatch(typeof(Zone_Growing), nameof(Zone_Growing.GetGizmos))]
    public static class Patch_ZoneButtons
    {
        public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result, Zone_Growing __instance)
        {
            foreach (Gizmo gizmo in __result)
            {
                yield return gizmo;
            }
            yield return new Command_Toggle
            {
                defaultLabel = "NNH_AllowNibbling".Translate(),
                defaultDesc = "NNH_AllowNibblingDesc".Translate(),
                icon = NNH_Textures.ButtonIcon,
                isActive = () => !NibblingRules.Current.IsDisallowed(__instance),
                toggleAction = () => Toggle(__instance),
            };
        }

        private static void Toggle(Zone_Growing zone)
        {
            bool disallow = !NibblingRules.Current.IsDisallowed(zone);
            NibblingRules.Current.SetDisallowed(zone, disallow);
            if (disallow)
            {
                Nibblers.StopWhereDisallowed(zone.Map);
            }
        }
    }

    /// <summary>
    /// Gives new zones the default from Mod settings. This is where the player's zone tool makes
    /// one. A gravship that lands makes its zones elsewhere, so they keep the setting they had.
    /// </summary>
    [HarmonyPatch(typeof(Designator_ZoneAdd_Growing), "MakeNewZone")]
    public static class Patch_NewZone
    {
        public static void Postfix(Zone __result)
        {
            if (__result is Zone_Growing zone)
            {
                NibblingRules.Current.SetDisallowed(zone, !NoNibblingHereMod.Settings.allowInNewZones);
            }
        }
    }
}
