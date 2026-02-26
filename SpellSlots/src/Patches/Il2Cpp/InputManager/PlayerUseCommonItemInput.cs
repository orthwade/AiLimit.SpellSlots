// using HarmonyLib;
// using MelonLoader;

// namespace owd.SpellSlots.Patches.Il2CppInputManagerPatches
// {
//     [HarmonyPatch(typeof(Il2Cpp.InputManager), nameof(Il2Cpp.InputManager.PlayerUseCommonItemInput))]
//     internal static class PlayerUseCommonItemInputPatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(Il2Cpp.InputManager __instance)
//         {
//             if(__instance == null)
//             {
//                 return true;
//             }
            
//             PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerUseCommonItemInput PREFIX ===");

//             if(ModInput.CheckControlOverrideAndCastSpell(ControlOverride.UseLifeDew))
//             {
//                 return false;
//             }
            
//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(Il2Cpp.InputManager __instance, UnityEngine.InputSystem.InputAction.CallbackContext obj)
//         {
//             if (__instance == null)
//             {
//                 return;
//             }

//             PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerUseCommonItemInput POSTFIX ===");
//         }
//     }
// }