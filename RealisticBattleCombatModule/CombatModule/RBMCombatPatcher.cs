using HarmonyLib;

namespace RBMCombat
{
    public static class RBMCombatPatcher
    {
        public static void DoPatching(ref Harmony rbmcombatHarmony)
        {
            // Pass the assembly: a bare PatchAll() patches the assembly of the method that called it, read from the stack.
            // The JIT inlines this short method into RBM.dll's SubModule.ApplyHarmonyPatches, so the caller seen is RBM.dll
            // and none of RBMCombat's patches were applied (DamageRework, MagnitudeChanges, ...).
            rbmcombatHarmony.PatchAll(typeof(RBMCombatPatcher).Assembly);
            // Held back until a game is live; see ApplyDeferred.
            TroopPerkDisplay.ApplyDeferred(rbmcombatHarmony);
        }
    }
}
