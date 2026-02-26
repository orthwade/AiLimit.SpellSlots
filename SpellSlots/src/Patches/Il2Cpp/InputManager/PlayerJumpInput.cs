using HarmonyLib;
using Il2Cpp;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppInputManagerPatches
{
    [HarmonyPatch(typeof(Il2Cpp.InputManager), nameof(Il2Cpp.InputManager.PlayerJumpInput))]
    internal static class PlayerJumpInputPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Il2Cpp.InputManager __instance, UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if(__instance == null)
            {
                return true;
            }
            
            PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerJumpInput PREFIX ===");

            if(ModInput.CheckControlOverrideAndCastSpell(ControlOverride.Jump))
            {
                return false;
            }
            
            return true;
        }

        // [HarmonyPostfix]
        // private static void Postfix(Il2Cpp.InputManager __instance, UnityEngine.InputSystem.InputAction.CallbackContext obj)
        // {
        //     if (__instance == null)
        //     {
        //         return;
        //     }

        //     PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerJumpInput POSTFIX ===");
        // }
    }
}
