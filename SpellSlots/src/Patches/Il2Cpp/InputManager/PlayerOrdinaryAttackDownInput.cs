// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SpellSlots.Patches.Il2CppInputManagerPatches
// {
//     [HarmonyPatch(typeof(Il2Cpp.InputManager), nameof(Il2Cpp.InputManager.PlayerOrdinaryAttackDownInput))]
//     internal static class PlayerOrdinaryAttackDownInputPatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(Il2Cpp.InputManager __instance, UnityEngine.InputSystem.InputAction.CallbackContext obj)
//         {
//             if(__instance == null)
//             {
//                 return true;
//             }
            
//             PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerOrdinaryAttackDownInput PREFIX ===");
            

//             if(ImGui.IsOpen)
//             {
//                 PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerOrdinaryAttackDownInput Blocking: ImGui.IsOpen ===");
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

//             PluginLogger.LogInfo("=== Il2Cpp.InputManager.PlayerOrdinaryAttackDownInput POSTFIX ===");
//         }
//     }
// }
