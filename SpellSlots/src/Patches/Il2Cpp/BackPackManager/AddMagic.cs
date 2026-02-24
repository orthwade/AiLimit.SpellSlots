using HarmonyLib;
using Il2Cpp;
using Il2CppArchiveDef;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppBackPackManagerPatches
{
    [HarmonyPatch(typeof(BackPackManager), nameof(BackPackManager.AddMagic))]
    internal static class AddMagicPatch
    {
        [HarmonyPostfix]
        private static void Postfix(BackPackManager __instance, MagicInfo __result)
        {
            if (__instance == null)
            {
                return;
            }

            if (__result == null)
            {
                return;
            }

            PluginLogger.LogInfo("=== Il2Cpp.BackPackManager.AddMagic POSTFIX ===");

            // Pass the returned MagicInfo to your helper
            MagicHelpers.AddInventoryRecord(__result);
        }
    }
}