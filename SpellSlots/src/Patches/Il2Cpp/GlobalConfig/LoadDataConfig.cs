// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SpellSlots.Patches.Il2CppGlobalConfigPatches
// {
//     [HarmonyPatch(typeof(Il2Cpp.GlobalConfig), nameof(Il2Cpp.GlobalConfig.LoadDataConfig))]
//     internal static class LoadDataConfigPatch
//     {

//         [HarmonyPostfix]
//         private static void Postfix()
//         {
//             PluginLogger.LogInfo("=== Il2Cpp.GlobalConfig.LoadDataConfig POSTFIX ===");

//             ModInput.SpellFrameActive = false;
//         }
//     }
// }
