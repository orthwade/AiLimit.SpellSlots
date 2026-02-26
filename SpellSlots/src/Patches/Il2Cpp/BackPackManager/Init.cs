using HarmonyLib;
using Il2Cpp;
using Il2CppArchiveDef;
using Il2CppGameDef;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppBackPackManagerPatches
{
    [HarmonyPatch(typeof(BackPackManager), "Init")]
    internal static class InitPatch
    {
        [HarmonyPostfix]
        private static void Postfix(BackPackManager __instance)
        {
            if(__instance == null)
            {
                return;
            }

            PluginLogger.LogInfo("=== Il2Cpp.BackPackManager.Init POSTFIX ===");

            CachedObjects.backPackManager = __instance;

            MagicHelpers.PrintBackpackMagicInfoDictionary(__instance);
        }
    }
}