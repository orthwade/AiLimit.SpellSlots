using HarmonyLib;
using Il2Cpp;
using Il2CppArchiveDef;
using Il2CppGameDef;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppPlayerPatches
{
    [HarmonyPatch(typeof(Il2Cpp.Player), "Awake")]
    internal static class AwakePatch
    {
        [HarmonyPostfix]
        private static void Postfix(Il2Cpp.Player __instance)
        {
            if(!__instance)
            {
                return;
            }

            PluginLogger.LogInfo("=== Il2Cpp.Player.Awake POSTFIX ===");

            CachedObjects.playerInstance = __instance;
        }
    }
}