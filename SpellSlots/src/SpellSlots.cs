using MelonLoader;

[assembly: MelonInfo(typeof(owd.SpellSlots.SpellSlots), "SpellSlots", "0.0.1", "orthwade")]
[assembly: MelonGame("SenseGames", "AILIMIT")]

namespace owd.SpellSlots
{
    internal class SpellSlots : MelonMod
    {
        internal static SpellSlots Instance;
        private HarmonyLib.Harmony _harmony;

        public override void OnInitializeMelon()
        {
            Instance = this;

            PluginLogger.Init(this);
            PluginLogger.LogInfo("Initialized!");

            ModInput.Init();

            Conf.Init();
            Conf.SetLogging(false);
            MelonPreferences.Save();
            MelonLogger.Msg("LoggingEnabled set to false and saved.");

            _harmony = new HarmonyLib.Harmony("com.owd.AiLimit.SpellSlots");
            _harmony.PatchAll();

        }
        public override void OnUpdate()
        {
            ImGui.OnUpdate();
        }

        public override void OnGUI()
        {
            ImGui.OnGUI();
        }
    }
}