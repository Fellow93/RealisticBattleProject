using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;

namespace RBM
{
    /// <summary>
    /// Crash guard for the spectator camera. When the followed agent has left the mission and nobody else can be
    /// followed (a tournament match ending under Ctrl+V fast-forward), vanilla's "nothing to follow" check is off
    /// by one and it indexes an empty list (modulo zero). Forgetting the gone agent makes that check hold.
    /// </summary>
    [HarmonyPatch(typeof(MissionScreen), "FindNextCameraAttachableAgent")]
    internal static class SpectatorCameraGuard
    {
        private static void Prefix(MissionScreen __instance, ref Agent currentAgent)
        {
            if (currentAgent != null && __instance.Mission?.AllAgents != null && !__instance.Mission.AllAgents.Contains(currentAgent))
            {
                currentAgent = null;
            }
        }
    }
}
