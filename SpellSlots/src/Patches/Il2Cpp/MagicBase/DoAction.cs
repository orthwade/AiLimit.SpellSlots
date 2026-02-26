// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SpellSlots.Patches.Il2CppMagicBasePatches
// {
//     [HarmonyPatch(typeof(MagicBase), nameof(MagicBase.DoAction),
//     new[] { typeof(Il2CppGameDef.MagicType) })]
//     internal static class DoActionPatch
//     {
//         [HarmonyPrefix]
//         private static void Prefix(MagicBase __instance, ref Il2CppGameDef.MagicType magictype)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.MagicBase.DoAction PREFIX ===");
//             PluginLogger.LogInfo($"DoAction magictype: {magictype}");
//         }

//         [HarmonyPostfix]
//         private static void Postfix(MagicBase __instance, ref Il2CppGameDef.MagicType magictype)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.MagicBase.DoAction POSTFIX ===");
//             PluginLogger.LogInfo($"DoAction magictype: {magictype}");
//         }
//     }
// }
