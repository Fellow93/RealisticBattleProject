using HarmonyLib;
using System.Runtime.CompilerServices;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RBMAI
{
    // Vanilla never recalls a task force (up to 5 men sent after a lone attacker) while the formation's order counts as
    // Hold (Move / Advance / Follow all do) unless the target dies or rejoins his own lines: a hit-and-run rider strands them.
    public static class TaskForceRecall
    {
        private const float MaxLifetime = 25f;
        private const float OutOfReachTime = 3f;
        private const float ReachSq = 15f * 15f;

        private sealed class Times
        {
            public float FirstCheck;
            public float LastInReach;
        }

        // keyed weakly by the detachment, so nothing to clear at mission start
        private static readonly ConditionalWeakTable<TaskForceDetachment, Times> times = new ConditionalWeakTable<TaskForceDetachment, Times>();

        [HarmonyPatch(typeof(TaskForceDetachment), nameof(TaskForceDetachment.CalculateShouldBeDisbanded))]
        internal static class CalculateShouldBeDisbandedPatch
        {
            private static void Postfix(TaskForceDetachment __instance, MBList<Agent> ____agents, ref bool __result)
            {
                if (__result || Mission.Current == null)
                {
                    return;
                }
                float now = Mission.Current.CurrentTime;
                if (!times.TryGetValue(__instance, out Times t))
                {
                    t = new Times { FirstCheck = now, LastInReach = now };
                    times.Add(__instance, t);
                }
                Agent target = __instance.TargetAgent;
                // men on foot get the whole lifetime to walk up to a target on foot; a rider who left is not coming back
                bool inReach = !target.HasMount;
                for (int i = 0; !inReach && i < ____agents.Count; i++)
                {
                    Agent hunter = ____agents[i];
                    inReach = hunter != null && hunter.IsActive() && hunter.Position.DistanceSquared(target.Position) <= ReachSq;
                }
                if (inReach)
                {
                    t.LastInReach = now;
                }
                __result = now - t.FirstCheck > MaxLifetime || now - t.LastInReach > OutOfReachTime;
            }
        }

        // Vanilla hands the men back to the formation with target selection still switched off (only RemoveAgent restores it).
        [HarmonyPatch(typeof(TaskForceDetachment), "TaleWorlds.MountAndBlade.IDetachment.OnFormationLeave")]
        internal static class OnFormationLeavePatch
        {
            private static void Prefix(MBList<Agent> ____agents, Formation formation)
            {
                foreach (Agent agent in ____agents)
                {
                    if (agent != null && agent.Formation == formation && agent.IsActive() && !agent.IsPlayerControlled)
                    {
                        agent.SetAutomaticTargetSelection(true);
                    }
                }
            }
        }
    }
}
