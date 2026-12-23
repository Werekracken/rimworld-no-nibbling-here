using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace NoNibblingHere
{
    /// <summary>Handles animals who are already eating when the player disallows it.</summary>
    public static class Nibblers
    {
        /// <summary>
        /// Ends the meal of every animal that is eating, or on its way to eat, something it now has
        /// to leave alone. It looks for other food straight away.
        /// </summary>
        public static void StopWhereDisallowed(Map map)
        {
            // A copy, because ending a job starts another, which could change the list.
            foreach (Pawn animal in map.mapPawns.SpawnedColonyAnimals.ToList())
            {
                if (animal.CurJobDef == JobDefOf.Ingest && NibblingRules.IsOffLimits(animal.CurJob.targetA.Thing, animal))
                {
                    animal.jobs.EndCurrentJob(JobCondition.InterruptForced);
                }
            }
        }
    }
}
