// using HarmonyLib;
// using MelonLoader;

// namespace owd.SpellSlots.Patches.Il2CppUI_SlotBasicsPatches
// {
//     [HarmonyPatch(typeof(Il2Cpp.UI_SlotBasics), "get_Magic1ChangeTask")]
//     internal static class OnDestroyPatch
//     {
//         [HarmonyPostfix]
//         private static void Postfix(Il2Cpp.UI_SlotBasics __instance)
//         {
//             if (!__instance)
//             {
//                 return;
//             }

//             PluginLogger.LogInfo("=== Il2Cpp.UI_SlotBasics.get_Magic1ChangeTask POSTFIX ===");
//         }
//     }
// }