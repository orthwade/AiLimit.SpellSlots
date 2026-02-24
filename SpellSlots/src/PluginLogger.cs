using MelonLoader;

namespace owd.SpellSlots
{
    /// <summary>
    /// Centralized logger for the SpellSlots plugin (MelonLoader version).
    /// </summary>
    public static class PluginLogger
    {
        private const string PluginName = "SpellSlots";
        private static MelonLogger.Instance _logger;

        /// <summary>
        /// Must be called once from your MelonMod OnInitializeMelon().
        /// </summary>
        public static void Init(MelonMod mod)
        {
            if (_logger == null)
                _logger = mod.LoggerInstance;
        }

        private static bool IsEnabled()
        {
            return Conf.IsLoggingEnabled();
        }

        public static void LogInfo(string message)
        {
            if (!IsEnabled() || _logger == null)
                return;

            _logger.Msg($"[{PluginName}] {message}");
        }

        public static void LogWarning(string message)
        {
            if (!IsEnabled() || _logger == null)
                return;

            _logger.Warning($"[{PluginName}] {message}");
        }

        public static void LogError(string message)
        {
            if (!IsEnabled() || _logger == null)
                return;

            _logger.Error($"[{PluginName}] {message}");
        }
    }
}