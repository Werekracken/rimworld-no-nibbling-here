using HarmonyLib;
using Verse;

namespace NoNibblingHere
{
    // A pen marker shows how much food its pen grows, and how much lies in it. Without these, food
    // the animals have to leave alone would still count, and a pen could look fine while they starve.

    /// <summary>
    /// Leaves disallowed zones out of a pen's nutrition growth. They still count towards its size.
    /// </summary>
    [HarmonyPatch(typeof(PenFoodCalculator), "ProcessTerrain")]
    public static class Patch_PenNutritionGrowth
    {
        public static void Prefix(
            PenFoodCalculator __instance,
            float ___sumNutritionPerDayToday,
            out (float Today, MapPastureNutritionCalculator.NutritionPerDayPerQuadrum PerQuadrum) __state)
        {
            __state = (___sumNutritionPerDayToday, __instance.nutritionPerDayPerQuadrum);
        }

        public static void Postfix(
            PenFoodCalculator __instance,
            IntVec3 c,
            Map map,
            ref float ___sumNutritionPerDayToday,
            (float Today, MapPastureNutritionCalculator.NutritionPerDayPerQuadrum PerQuadrum) __state)
        {
            if (NibblingRules.IsDisallowedAt(map, c))
            {
                (___sumNutritionPerDayToday, __instance.nutritionPerDayPerQuadrum) = __state;
            }
        }
    }

    /// <summary>Leaves food lying in disallowed zones out of a pen's stockpiled food.</summary>
    [HarmonyPatch(typeof(PenFoodCalculator), "ProcessStockpiledFood")]
    public static class Patch_PenStockpiledFood
    {
        public static bool Prefix(Thing thing) => !NibblingRules.IsDisallowedAt(thing.Map, thing.Position);
    }
}
