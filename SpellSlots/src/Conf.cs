using MelonLoader;
using MelonLoader.Utils;
using Il2CppGameDef;

namespace owd.SpellSlots
{
    internal static class Conf
    {
        private static MelonPreferences_Category _category;
        private static MelonPreferences_Entry<bool> _loggingEnabled;

        public class SpellSlotEntry
        {
            public MelonPreferences_Entry<ControlOverride> controlOverrideEntry;
            public MelonPreferences_Entry<MagicType> magicTypeEntry;

            public SpellSlotEntry(SpellSlot.Id slotId)
            {
                controlOverrideEntry = Conf.CreateEntry($"{slotId}_ControlOverride", ControlOverride.None);
                magicTypeEntry = Conf.CreateEntry($"{slotId}_MagicType", MagicType.None);
            }
        }

        private static Dictionary<SpellSlot.Id, SpellSlotEntry> spellSlotEntries = 
        new Dictionary<SpellSlot.Id, SpellSlotEntry>();

        public static SpellSlotEntry GetSpellSlotEntry(SpellSlot.Id slotId)
        {
            if (spellSlotEntries.TryGetValue(slotId, out var entry))
            {
                return entry;
            }
            else
            {
                PluginLogger.LogError($"No config entry found for Slot {slotId}");
                return null;
            }
        }

        public static void SetSpellSlotEntry(SpellSlot spellSlot)
        {
            if (spellSlotEntries.TryGetValue(spellSlot.ID, out var entry))
            {
                entry.controlOverrideEntry.Value = spellSlot.controlOverride;
                entry.magicTypeEntry.Value = spellSlot.magicType;
                MelonPreferences.Save();
            }
        }

        public static void Init()
        {
            _category = MelonPreferences.CreateCategory("SpellSlots");

            _category.SetFilePath(Path.Combine(MelonEnvironment.UserDataDirectory, "owd.SpellSlots.cfg"));

            MelonPreferences.Load();

            _loggingEnabled = _category.CreateEntry("LoggingEnabled", true);

            foreach (SpellSlot spellSlot in SpellSlot.GetSlots())
            {
                spellSlotEntries[spellSlot.ID] = new SpellSlotEntry(spellSlot.ID);
                PluginLogger.LogInfo($"Loaded config for Slot {spellSlot.ID}: ControlOverride={spellSlotEntries[spellSlot.ID].controlOverrideEntry.Value}, MagicType={spellSlotEntries[spellSlot.ID].magicTypeEntry.Value}");
                spellSlot.SetControlOverride(spellSlotEntries[spellSlot.ID].controlOverrideEntry.Value);
                spellSlot.SetMagicType(spellSlotEntries[spellSlot.ID].magicTypeEntry.Value);
                
            }
        }

        public static MelonPreferences_Entry<T> CreateEntry<T>(string entryName, T defaultValue)
        {
            return _category.CreateEntry(entryName, defaultValue);
        }

        public static bool IsLoggingEnabled()
            => _loggingEnabled?.Value ?? true;

        public static void SetLogging(bool value)
            => _loggingEnabled.Value = value;
    }
}