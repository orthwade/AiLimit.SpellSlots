/*
using HarmonyLib;
using Il2Cpp;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppInputManagerPatches
{
    [HarmonyPatch(typeof(Il2Cpp.InputManager), nameof(Il2Cpp.InputManager.UIL2UpInput))]
    internal static class UIL2UpInputPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Il2Cpp.InputManager __instance, UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if(__instance == null)
            {
                return true;
            }
            
            PluginLogger.LogInfo("=== Il2Cpp.InputManager.UIL2UpInput PREFIX ===");
            
            return true;
        }

        [HarmonyPostfix]
        private static void Postfix(Il2Cpp.InputManager __instance, UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if (__instance == null)
            {
                return;
            }

            PluginLogger.LogInfo("=== Il2Cpp.InputManager.UIL2UpInput POSTFIX ===");
        }
    }
}


*/
