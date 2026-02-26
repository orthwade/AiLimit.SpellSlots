using MelonLoader;
using MelonLoader.Utils;

namespace owd.SpellSlots
{
    internal static class Conf
    {
        private static MelonPreferences_Category _category;
        private static MelonPreferences_Entry<bool> _loggingEnabled;

        public class Entry<T>
        {
            public MelonPreferences_Entry<T> melonEntry;
            public string Name { get; }

            public Entry(string name, T defaultValue, MelonPreferences_Category category)
            {
                Name = name;
                melonEntry = category.CreateEntry(Name, defaultValue);
            }
        }

        public static void Init()
        {
            _category = MelonPreferences.CreateCategory("SpellSlots");

            _category.SetFilePath(Path.Combine(MelonEnvironment.UserDataDirectory, "owd.SpellSlots.cfg"));

            MelonPreferences.Load();

            _loggingEnabled = _category.CreateEntry("LoggingEnabled", true);
        }

        public static void Load()
        {
            MelonPreferences.Load();
        }

        public static Entry<T> CreateEntry<T>(string entryName, T defaultValue)
        {
            Entry<T> entry = new Entry<T>(entryName, defaultValue, _category);
            return entry;
        }

        public static bool IsLoggingEnabled()
            => _loggingEnabled?.Value ?? true;

        public static void SetLogging(bool value)
            => _loggingEnabled.Value = value;
    }
}