using HarmonyLib;
using Il2Cpp;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppInputManagerPatches
{
    [HarmonyPatch(typeof(Il2Cpp.InputManager), nameof(Il2Cpp.InputManager.PlayerUseMagic1Input_GamePad))]
    internal static class PlayerUseMagic1Input_GamePadPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Il2Cpp.InputManager __instance, UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if(__instance == null)
            {
                return true;
            }
            
            PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerUseMagic1Input_GamePad PREFIX ===");

            if(ModInput.CheckControlOverrideAndCastSpell(ControlOverride.CastSpell))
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

        //     PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerUseMagic1Input_GamePad POSTFIX ===");
        // }
    }
}
