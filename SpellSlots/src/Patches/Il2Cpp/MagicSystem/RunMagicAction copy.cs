// using HarmonyLib;
// using MelonLoader;

// namespace owd.SpellSlots.Patches.Il2CppMagicSystemPatches
// {
//     [HarmonyPatch(typeof(Il2Cpp.MagicSystem), "RunMagicAction",  new[] { typeof(Il2CppGameDef.InputSettingType) })]
//     internal static class RunMagicActionPatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(Il2Cpp.MagicSystem __instance, Il2CppGameDef.InputSettingType controlEvent)
//         {
//             if(!__instance)
//             {
//                 return true;
//             }
            
//             PluginLogger.LogInfo("=== Il2Cpp.MagicSystem.RunMagicAction PREFIX ===");
//             PluginLogger.LogInfo($"RunMagicAction: {nameof(controlEvent) }");

//             return true;
//         }
//     }
// }