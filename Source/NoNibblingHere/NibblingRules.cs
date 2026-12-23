using System.Collections.Generic;
using RimWorld;
using Verse;

namespace NoNibblingHere
{
    /// <summary>
    /// Remembers the growing zones where nibbling is disallowed, and saves them. RimWorld adds one
    /// to every game by itself, including existing saves, where every zone starts out allowed.
    ///
    /// It remembers zone IDs. A zone keeps its ID when its cells change, and when a gravship
    /// carries it to another map (the game makes a new zone there with the old ID). IDs are never
    /// reused, so the ID of a deleted zone does no harm.
    /// </summary>
    public class NibblingRules : GameComponent
    {
        private HashSet<int> disallowedZones = new();

        // RimWorld makes components with this constructor, and one game replaces another.
        public NibblingRules(Game game)
        {
            _ = game;
            Current = this;
        }

        /// <summary>The rules of the game being played. Null before the first game starts.</summary>
        public static NibblingRules Current { get; private set; }

        public bool IsDisallowed(Zone_Growing zone) => disallowedZones.Contains(zone.ID);

        public void SetDisallowed(Zone_Growing zone, bool disallowed)
        {
            if (disallowed)
            {
                disallowedZones.Add(zone.ID);
            }
            else
            {
                disallowedZones.Remove(zone.ID);
            }
        }

        /// <summary>Whether a cell is in a growing zone where nibbling is disallowed.</summary>
        public static bool IsDisallowedAt(Map map, IntVec3 c)
        {
            return Current != null && map.zoneManager.ZoneAt(c) is Zone_Growing zone && Current.IsDisallowed(zone);
        }

        /// <summary>
        /// Whether an animal has to leave this food alone: it's one of the player's, and the food is
        /// growing or lying in a zone where nibbling is disallowed.
        /// </summary>
        public static bool IsOffLimits(Thing food, Pawn animal)
        {
            // The food search asks this about every plant nearby, so the cheap checks come first.
            return animal.Faction is { IsPlayer: true }
                && animal.IsAnimal
                && food is { Spawned: true }
                && IsDisallowedAt(food.Map, food.Position);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref disallowedZones, "NNH_noNibblingZones", LookMode.Value);
            disallowedZones ??= new HashSet<int>();
        }
    }
}
