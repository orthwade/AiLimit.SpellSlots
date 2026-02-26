using HarmonyLib;
using Il2Cpp;
using Il2CppArchiveDef;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppInputManagerPatches
{
    [HarmonyPatch(typeof(Il2Cpp.InputManager), "PlayerUseMagic1Input",  
    new[] { typeof(UnityEngine.InputSystem.InputAction.CallbackContext) })]
    internal static class PlayerUseMagic1InputPatch
    {
        
        [HarmonyPrefix]
        private static bool Prefix(Il2Cpp.InputManager __instance, 
        UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if(__instance == null)
            {
                return true;
            }
            
            PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerUseMagic1Input PREFIX ===");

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

        //     PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerUseMagic1Input POSTFIX ===");
        // }
    }
}