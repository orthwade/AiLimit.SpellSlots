// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;
// using Il2CppInterop.Runtime;

// namespace owd.SpellSlots.Patches.Il2CppElectroRailGunPatches
// {
//     [HarmonyPatch(typeof(ElectroRailGun), nameof(ElectroRailGun.DoAction), 
//     new[] { typeof(Il2CppGameDef.MagicType) })]
//     internal static class DoActionPatch
//     {
//         [HarmonyPrefix]
//         private unsafe static bool Prefix(ElectroRailGun __instance, ref Il2CppGameDef.MagicType magictype)
//         {
//             if (__instance == null)
//             {
//                 return true;
//             }

//             PluginLogger.LogInfo("=== Il2Cpp.ElectroRailGun.DoAction PREFIX ===");
//             PluginLogger.LogInfo($"DoAction magictype: {magictype}");

//             // {
//             //     IL2CPP.Il2CppObjectBaseToPtrNotNull(__instance);
//             //     IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
//             //     *ptr = ref magictype;
//             //     IntPtr returnedException;
//             //     IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ElectroRailGun.NativeMethodInfoPtr_DoAction_Public_Virtual_Void_MagicType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref returnedException);
//             //     Il2CppException.RaiseExceptionIfNecessary(returnedException);
// 		    // }

//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(ElectroRailGun __instance)
//         {
//             if (__instance == null)
//             {
//                 return;
//             }

//             PluginLogger.LogInfo("=== Il2Cpp.ElectroRailGun.DoAction POSTFIX ===");
//         }
//     }
// }
