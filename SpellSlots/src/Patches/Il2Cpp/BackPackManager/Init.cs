using HarmonyLib;
using Il2Cpp;
using Il2CppArchiveDef;
using Il2CppGameDef;
using MelonLoader;

namespace owd.SpellSlots.Patches.Il2CppBackPackManagerPatches
{
    [HarmonyPatch(typeof(BackPackManager), "Init")]
    internal static class InitPatch
    {
        [HarmonyPostfix]
        private static void Postfix(BackPackManager __instance)
        {
            if(__instance == null)
            {
                return;
            }

            PluginLogger.LogInfo("=== Il2Cpp.BackPackManager.Init POSTFIX ===");
            
            Il2CppSystem.Collections.Generic.List<MagicInfo> magicInBackpack = MagicSystem.GetMagicsInBackpack();
            
            foreach(MagicInfo magicInfo in magicInBackpack)
            {
                MagicHelpers.ModMagic modMagic = MagicHelpers.AddInventoryRecord(magicInfo);

                if(modMagic != null)
                {
                    switch(modMagic.MagicType)
                    {
                        case MagicType.ElectroRailGun:
                            ModInput.Set(   ModInput.Slot.Id.Slot0, 
                                            modMagic.MagicType, 
                                            ModInput.VanillaOperation.InteractCheck);
                            break;
                        case MagicType.PartReform:
                            ModInput.Set(   ModInput.Slot.Id.Slot1, 
                                            modMagic.MagicType, 
                                            ModInput.VanillaOperation.UseLifeDew);
                            break;
                        case MagicType.NecroFireStorm:
                            ModInput.Set(   ModInput.Slot.Id.Slot2, 
                                            modMagic.MagicType, 
                                            ModInput.VanillaOperation.Sprint);
                            break;
                        case MagicType.ThunderBallCloud:
                            ModInput.Set(   ModInput.Slot.Id.Slot3, 
                                            modMagic.MagicType, 
                                            ModInput.VanillaOperation.Jump);
                            break;
                        case MagicType.SuperElectroRailGun:
                            ModInput.Set(   ModInput.Slot.Id.Slot4, 
                                            modMagic.MagicType, 
                                            ModInput.VanillaOperation.CastSpell);
                            break;
                        default:
                            break;
                    }
                }
            }

            CachedObjects.backPackManager = __instance;

            MagicHelpers.PrintBackpackMagicInfoDictionary(__instance);
        }
    }
}