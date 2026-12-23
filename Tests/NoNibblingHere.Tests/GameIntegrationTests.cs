using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using HarmonyLib;
using Xunit;

namespace NoNibblingHere.Tests
{
    /// <summary>
    /// Integration tests: they check what the mod assumes about RimWorld that the C# compiler can't
    /// check: the methods it patches, the ways an animal can eat, how gravships move zones, and the
    /// pictures it loads. Run these after every game update.
    ///
    /// They use the installed game's files without starting it. Where RimWorld isn't installed
    /// (such as GitHub CI) they're skipped. Set RIMWORLD_DIR if it's installed somewhere other
    /// than the default Steam folder.
    /// </summary>
    [Trait("Category", "Integration")]
    public class GameIntegrationTests
    {
        private static readonly string Data = Path.Combine(GameInstall.Dir, "Data");

        /// <summary>
        /// Applies the patches to the game's real code. Harmony fails if a method is gone, or if its
        /// parameters or private fields no longer match what a patch asks for.
        /// </summary>
        [RimWorldFact]
        public void Every_patch_applies_to_the_installed_game()
        {
            var harmony = new Harmony("NoNibblingHere.Tests");
            harmony.PatchAll(LoadedMod.Assembly);
            try
            {
                var expected = new[]
                {
                    "Designator_ZoneAdd_Growing.MakeNewZone",
                    "FoodUtility.WillEat",
                    "JobGiver_EatRandom.TryGiveJob",
                    "PenFoodCalculator.ProcessStockpiledFood",
                    "PenFoodCalculator.ProcessTerrain",
                    "Zone_Growing.GetGizmos",
                };
                var actual = harmony.GetPatchedMethods()
                    .Select(method => $"{method.DeclaringType.Name}.{method.Name}")
                    .Order(StringComparer.Ordinal);
                Assert.Equal(expected, actual);
            }
            finally
            {
                harmony.UnpatchAll(harmony.Id);
            }
        }

        /// <summary>
        /// Everything in the game that starts a meal. If this changes, there may be a new way for an
        /// animal to eat, which the mod may need to cover. Animals use two of these: JobGiver_GetFood,
        /// which finds food with FoodUtility, and JobGiver_EatRandom.
        /// </summary>
        [RimWorldFact]
        public void The_game_has_no_new_ways_to_start_a_meal()
        {
            var expected = new[]
            {
                "DrugAIUtility",
                "FloatMenuOptionProvider_Ingest",
                "FoodUtility",
                "JobDriver_PredatorHunt",
                "JobGiver_Binge",
                "JobGiver_EatInGatheringArea",
                "JobGiver_EatRandom",
                "JobGiver_GetFood",
                "JobGiver_GetHemogen",
                "JobGiver_TakeCombatEnhancingDrug",
                "JoyGiver_Ingest",
            };
            Assert.Equal(expected, GameCode.Instance.TypesUsingField("JobDefOf::Ingest").Order(StringComparer.Ordinal));
        }

        [RimWorldFact]
        public void The_food_search_still_asks_WillEat()
        {
            Assert.Contains("FoodUtility::TryFindBestFoodSourceFor", GameCode.Instance.CallsInTypeAndNested("RimWorld.JobGiver_GetFood"));
            // The search's own check of each food is in a lambda, in a type nested in FoodUtility.
            Assert.Contains("FoodUtility::WillEat", GameCode.Instance.CallsInNested("RimWorld.FoodUtility"));
        }

        /// <summary>
        /// The mod remembers zones by ID. When a gravship lands, the game makes new zones, which get
        /// their old settings back only because they also get their old IDs.
        /// </summary>
        [RimWorldFact]
        public void Growing_zones_on_a_gravship_keep_their_IDs()
        {
            const string gravshipZone = "RimWorld.Planet.MoveableGrowZone";
            Assert.Contains("Zone::ID", GameCode.Instance.FieldsInTypeAndNested(gravshipZone));
            Assert.Contains("MoveableArea::id", GameCode.Instance.FieldsInTypeAndNested(gravshipZone));
        }

        [RimWorldFact]
        public void The_pictures_the_mod_borrows_from_the_game_still_exist()
        {
            var names = Directory.EnumerateFiles(Data, "Assets.zip", SearchOption.AllDirectories)
                .Append(Path.Combine(GameInstall.Dir, "Assets.zip"))
                .Where(File.Exists)
                .SelectMany(pack =>
                {
                    using var zip = ZipFile.OpenRead(pack);
                    return zip.Entries.Select(e => e.FullName).ToList();
                })
                .ToList();

            var textures = ModText.TexturesUsedInCode();
            Assert.NotEmpty(textures);
            // The base game's own pictures are under Resources/, and the expansions' aren't.
            Assert.All(textures, texture => Assert.Contains(names, name =>
                name.StartsWith($"Textures/{texture}.", StringComparison.Ordinal)
                || name.StartsWith($"Resources/Textures/{texture}.", StringComparison.Ordinal)));
        }

        /// <summary>RimWorld ignores a translation folder whose name it doesn't recognize.</summary>
        [RimWorldFact]
        public void Translation_folders_are_named_like_the_games_languages()
        {
            var known = new HashSet<string>(StringComparer.Ordinal);
            foreach (string entry in Directory.EnumerateFileSystemEntries(Path.Combine(Data, "Core", "Languages")))
            {
                string name = Path.GetFileName(entry);
                if (name.EndsWith(".tar", StringComparison.OrdinalIgnoreCase))
                {
                    name = name[..^4];
                }
                known.Add(name);
                // The game also accepts the short form: "French" for "French (Français)".
                int paren = name.IndexOf(" (", StringComparison.Ordinal);
                if (paren > 0)
                {
                    known.Add(name[..paren]);
                }
            }

            var unknown = ModText.Translations().Where(lang => !known.Contains(lang)).ToList();
            Assert.True(unknown.Count == 0, "RimWorld won't recognize: " + string.Join(", ", unknown));
        }
    }
}
