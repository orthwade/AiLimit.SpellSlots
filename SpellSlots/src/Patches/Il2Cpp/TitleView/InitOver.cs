using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using owd.SpellSlots;
using UnityEngine;

namespace owd.SkipLogo.Patches.Il2CppTitleViewPatches
{
    [HarmonyPatch(typeof(TitleView), nameof(TitleView.InitOver))]
    internal static class InitOverPatch
    {
        // [HarmonyPrefix]
        // private static bool Prefix(TitleView __instance)
        // {
        //     if (__instance == null)
        //         return true;
                
        //     return true;
        // }

        [HarmonyPostfix]
        private static void Postfix(TitleView __instance)
        {
            if (__instance == null)
                return;

            // PluginLogger.LogInfo("=== Il2Cpp.TitleView.InitOver POSTFIX ===");
            
            MagicHelpers.Init();
            ImGui.Init();
            // Conf.Load();
        }
    }
}
