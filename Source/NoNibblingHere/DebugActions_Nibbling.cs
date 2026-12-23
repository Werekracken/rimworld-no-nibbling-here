using LudeonTK;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace NoNibblingHere
{
    /// <summary>
    /// A development mode action for testing what animals eat. Its text isn't translated, the same
    /// as RimWorld's own debug actions.
    /// </summary>
    public static class DebugActions_Nibbling
    {
        // Low enough to want food badly, but not starving.
        private const float FoodBeforeMeal = 0.1f;

        /// <summary>
        /// Makes an animal hungry and sends it to eat whatever it would choose itself, and says what
        /// that is. It works on wild animals too, which can eat anywhere.
        /// </summary>
        [DebugAction("No Nibbling Here", "Nibble now", actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void NibbleNow(Pawn pawn)
        {
            if (!pawn.IsAnimal || pawn.needs?.food == null || pawn.Downed)
            {
                Messages.Message($"{pawn.LabelShort} can't nibble: it isn't an animal, is downed, or doesn't eat.", MessageTypeDefOf.RejectInput, historical: false);
                return;
            }
            pawn.needs.food.CurLevelPercentage = FoodBeforeMeal;

            // The same step of an animal's thinking that normally finds it food.
            Job job = new JobGiver_GetFood().TryIssueJobPackage(pawn, default).Job;
            if (job == null)
            {
                Messages.Message($"{pawn.LabelShort} found nothing it can eat.", pawn, MessageTypeDefOf.RejectInput, historical: false);
                return;
            }
            Messages.Message($"{pawn.LabelShort} chose: {job.targetA.Thing?.LabelShort ?? job.def.label}.", new LookTargets(pawn, job.targetA.ToTargetInfo(pawn.Map)), MessageTypeDefOf.SilentInput, historical: false);
            pawn.jobs.StartJob(job, JobCondition.InterruptForced);
            SoundDefOf.ColonistOrdered.PlayOneShotOnCamera();
        }
    }
}
