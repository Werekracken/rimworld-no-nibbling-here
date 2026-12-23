using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace NoNibblingHere
{
    /// <summary>
    /// Keeps food in disallowed zones out of the food search. The search asks WillEat about each
    /// plant and item it comes across, so an animal moves on to the next one, and never sets off
    /// for food it can't have. Pets, pen animals, and roped animals all use this search.
    /// </summary>
    [HarmonyPatch(typeof(FoodUtility), nameof(FoodUtility.WillEat), typeof(Pawn), typeof(Thing), typeof(Pawn), typeof(bool), typeof(bool))]
    public static class Patch_WillEat
    {
        public static void Postfix(Pawn p, Thing food, Pawn getter, ref bool __result)
        {
            // When a colonist is the one fetching the food, such as to tame or feed an animal, it's fine.
            if (__result && (getter == null || getter == p) && NibblingRules.IsOffLimits(food, p))
            {
                __result = false;
            }
        }
    }

    /// <summary>
    /// Every so often, an animal eats a random item near it "out of curiosity". That doesn't go
    /// through the food search.
    /// </summary>
    [HarmonyPatch(typeof(JobGiver_EatRandom), "TryGiveJob")]
    public static class Patch_EatRandom
    {
        public static void Postfix(Pawn pawn, ref Job __result)
        {
            if (__result != null && NibblingRules.IsOffLimits(__result.targetA.Thing, pawn))
            {
                __result = null;
            }
        }
    }
}
