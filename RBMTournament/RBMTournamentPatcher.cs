using HarmonyLib;

namespace RBMTournament
{
    public static class RBMTournamentPatcher
    {
        public static void DoPatching(ref Harmony rbmtournamentHarmony)
        {
            // Pass the assembly, as RBMCombatPatcher does: a bare PatchAll() can patch the inlining caller's assembly instead.
            rbmtournamentHarmony.PatchAll(typeof(RBMTournamentPatcher).Assembly);
        }
    }
}
