using Il2Cpp;
using Il2CppGameDef;

namespace owd.SpellSlots
{
    internal static class ModInput
    {
        public static bool SpellFrameActive { get; set; }


        public static SpellSlot GetSlot(ControlOverride ControlOverride)
        {
            if (ControlOverride == ControlOverride.None)
                return null;

            PluginLogger.LogInfo($"Checking for ControlOverride: {ControlOverride}");

            foreach (var slot in SpellSlot.GetSlots())
            {
                if (slot.controlOverride == ControlOverride)
                {
                    PluginLogger.LogInfo($"Found matching slot: {slot.ID} with MagicType: {slot.magicType}");
                    return slot;
                }
            }

            return null;
        }

        public static bool CheckControlOverrideAndCastSpell(ControlOverride ControlOverride)
        {
            PluginLogger.LogInfo($"Checking control override: {ControlOverride}");
            
            SpellSlot slot = GetSlot(ControlOverride);

            if(slot == null || slot.controlOverride == ControlOverride.None)
            {
                return false;
            }

            if(slot.CheckAndDo())
            {
                return true;
            }

            return false;
        }

    }
}