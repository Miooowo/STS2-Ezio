using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Managers;

namespace STS2Ezio.Scripts;

[HarmonyPatch(typeof(ProgressSaveManager), "IncrementEncounterLoss")]
internal static class ProgressSaveManagerIncrementEncounterLossNullGuardPatch
{
    private static bool Prefix(ModelId characterId, ModelId encounterId)
    {
        if (characterId == null || encounterId == null)
        {
            Entry.Logger.Warn(
                "[ProgressGuard] Skip IncrementEncounterLoss because characterId or encounterId is null.");
            return false;
        }

        return true;
    }
}

[HarmonyPatch(typeof(ProgressSaveManager), "IncrementEnemyFightLoss")]
internal static class ProgressSaveManagerIncrementEnemyFightLossNullGuardPatch
{
    private static bool Prefix(ModelId characterId, ModelId monster)
    {
        if (characterId == null || monster == null)
        {
            Entry.Logger.Warn(
                "[ProgressGuard] Skip IncrementEnemyFightLoss because characterId or monster is null.");
            return false;
        }

        return true;
    }
}
