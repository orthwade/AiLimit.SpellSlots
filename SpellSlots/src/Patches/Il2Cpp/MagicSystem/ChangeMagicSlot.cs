// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SpellSlots.Patches.Il2CppMagicSystemPatches
// {
//     [HarmonyPatch(typeof(MagicSystem), nameof(MagicSystem.ChangeMagicSlot),
//     new[] { typeof(MagicSystem.MagicSlotType), typeof(int) })]
//     internal static class ChangeMagicSlotPatch
//     {
//         [HarmonyPrefix]
//         private static void Prefix(MagicSystem.MagicSlotType slotType, ref int id)
//         {
//             PluginLogger.LogInfo("=== Il2Cpp.MagicSystem.ChangeMagicSlot PREFIX ===");
//             PluginLogger.LogInfo($"ChangeMagicSlot slotType: {slotType}, id: {id}");
//         }

//         [HarmonyPostfix]
//         private static void Postfix(MagicSystem.MagicSlotType slotType, int id)
//         {
//             PluginLogger.LogInfo("=== Il2Cpp.MagicSystem.ChangeMagicSlot POSTFIX ===");
//         }
//     }
// }
