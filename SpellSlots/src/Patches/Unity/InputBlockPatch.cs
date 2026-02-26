// using HarmonyLib;
// using UnityEngine;

// namespace owd.SpellSlots.Patches.UnityPatches
// {
//     // generic patch class containing multiple prefixes; each intercepts a UnityEngine.Input call
//     // and returns false when the config window is open.
//     internal static class InputBlockPatch
//     {
//         private static bool ShouldBlock()
//         {
//             return ImGui.IsOpen;
//         }

//         [HarmonyPatch(typeof(Input), "GetKeyDown", new[] { typeof(KeyCode) })]
//         private static class GetKeyDown
//         {
//             private static bool Prefix(KeyCode key, ref bool __result)
//             {
//                 if (ShouldBlock())
//                 {
//                     __result = false;
//                     return false;
//                 }
//                 return true;
//             }
//         }

//         [HarmonyPatch(typeof(Input), "GetKey", new[] { typeof(KeyCode) })]
//         private static class GetKey
//         {
//             private static bool Prefix(KeyCode key, ref bool __result)
//             {
//                 if (ShouldBlock())
//                 {
//                     __result = false;
//                     return false;
//                 }
//                 return true;
//             }
//         }

//         [HarmonyPatch(typeof(Input), "GetButtonDown", new[] { typeof(string) })]
//         private static class GetButtonDown
//         {
//             private static bool Prefix(string buttonName, ref bool __result)
//             {
//                 if (ShouldBlock())
//                 {
//                     __result = false;
//                     return false;
//                 }
//                 return true;
//             }
//         }

//         [HarmonyPatch(typeof(Input), "GetButton", new[] { typeof(string) })]
//         private static class GetButton
//         {
//             private static bool Prefix(string buttonName, ref bool __result)
//             {
//                 if (ShouldBlock())
//                 {
//                     __result = false;
//                     return false;
//                 }
//                 return true;
//             }
//         }

//         [HarmonyPatch(typeof(Input), "GetMouseButtonDown", new[] { typeof(int) })]
//         private static class GetMouseButtonDown
//         {
//             private static bool Prefix(int button, ref bool __result)
//             {
//                 if (ShouldBlock())
//                 {
//                     __result = false;
//                     return false;
//                 }
//                 return true;
//             }
//         }

//         [HarmonyPatch(typeof(Input), "GetMouseButton", new[] { typeof(int) })]
//         private static class GetMouseButton
//         {
//             private static bool Prefix(int button, ref bool __result)
//             {
//                 if (ShouldBlock())
//                 {
//                     __result = false;
//                     return false;
//                 }
//                 return true;
//             }
//         }

//         [HarmonyPatch(typeof(Input), "GetAxis", new[] { typeof(string) })]
//         private static class GetAxis
//         {
//             private static bool Prefix(string axisName, ref float __result)
//             {
//                 if (ShouldBlock())
//                 {
//                     __result = 0f;
//                     return false;
//                 }
//                 return true;
//             }
//         }

//         [HarmonyPatch(typeof(Input), "GetAxisRaw", new[] { typeof(string) })]
//         private static class GetAxisRaw
//         {
//             private static bool Prefix(string axisName, ref float __result)
//             {
//                 if (ShouldBlock())
//                 {
//                     __result = 0f;
//                     return false;
//                 }
//                 return true;
//             }
//         }
//     }
// }
