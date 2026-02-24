using HarmonyLib;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppPlayerPatches
{
    [HarmonyPatch(typeof(Il2Cpp.Player), "OnDestroy")]
    internal static class OnDestroyPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Il2Cpp.Player __instance)
        {
            if(!__instance)
            {
                return;
            }

            PluginLogger.LogInfo("=== Il2Cpp.Player.OnDestroy POSTFIX ===");

            if (CachedObjects.playerInstance == __instance)
            {
                CachedObjects.playerInstance = null;
            }

            MagicHelpers.ClearInventoryRecords();
        }
    }
}