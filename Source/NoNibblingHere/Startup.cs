using HarmonyLib;
using UnityEngine;
using Verse;

namespace NoNibblingHere
{
    /// <summary>RimWorld's own pictures. They're loaded from the game, not copied into this mod.</summary>
    [StaticConstructorOnStartup]
    public static class NNH_Textures
    {
        public static readonly Texture2D ButtonIcon = ContentFinder<Texture2D>.Get("Things/Pawn/Animal/Goat/GoatFemale_east");
    }

    /// <summary>Applies the Harmony patches: every class with a [HarmonyPatch] attribute.</summary>
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup()
        {
            new Harmony("Werekracken.NoNibblingHere").PatchAll(typeof(Startup).Assembly);
        }
    }
}
