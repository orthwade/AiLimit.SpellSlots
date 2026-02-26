using HarmonyLib;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppPlayerPatches
{
    [HarmonyPatch(typeof(Il2Cpp.Player), "AddEvent",  new[] { typeof(Il2CppGameDef.InputSettingType) })]
    internal static class AddEventPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Il2Cpp.Player __instance, Il2CppGameDef.InputSettingType controlEvent)
        {
            if(!__instance)
            {
                return true;
            }
            PluginLogger.LogInfo("=== Il2Cpp.Player.AddEvent PREFIX ===");
            PluginLogger.LogInfo($"AddEvent: {(controlEvent) }");

            switch(controlEvent)
            {
                case Il2CppGameDef.InputSettingType.CheckStatus:
                    ModInput.SpellFrameActive = true;
                    break;

                case Il2CppGameDef.InputSettingType.UseSpecialMagic:
                    if(ModInput.CheckControlOverrideAndCastSpell(ControlOverride.UseFrameAbility))
                    {
                        return false;
                    }
                    break;

                case Il2CppGameDef.InputSettingType.Interaction:
                    if(ModInput.CheckControlOverrideAndCastSpell(ControlOverride.InteractCheck))
                    {
                        return false;
                    }
                    break;

                case Il2CppGameDef.InputSettingType.UseCommonItem:
                    if(ModInput.CheckControlOverrideAndCastSpell(ControlOverride.UseLifeDew))
                    {
                        return false;
                    }
                    break;

                case Il2CppGameDef.InputSettingType.UseItem:
                    if(ModInput.CheckControlOverrideAndCastSpell(ControlOverride.UseLifeDew))
                    {
                        return false;
                    }
                    break;
                    
                default:
                    break;
            }

            return true;
        }
    }
}