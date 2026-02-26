// using HarmonyLib;
// using Il2Cpp;
// using Il2CppGameDef;

// [HarmonyPatch(typeof(MagicSystem), nameof(MagicSystem.RunMagicAction))]
// public static class Patch_RunMagicAction
// {
//     static void Prefix(ref MagicType magictype)
//     {
//         // Modify parameter
//         // magictype = MagicType.Fire;

//         UnityEngine.Debug.Log($"Magic called: {magictype}");
//     }

//     static void Postfix(MagicType magictype)
//     {
//         UnityEngine.Debug.Log("Magic finished");
//     }
// }