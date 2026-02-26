using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace owd.SpellSlots
{
    internal static class ImGui
    {
        private static bool _show;
        private static Rect _windowRect = new Rect(20, 20, 500, 768);

        // ✅ Scroll state
        private static Vector2 _scrollPosition;

        private static bool IsInitialized = false;

        public static void Init()
        {
            if(IsInitialized)
                return; 

            ImGuiSlots.Initialize();
            IsInitialized = true;
            _show = false;
        }

        /// <summary>
        /// Indicates whether the configuration window is currently shown.
        /// Can be polled by other code (including patches) to suppress input.
        /// </summary>
        public static bool IsOpen => _show;

        public static void OnUpdate()
        {
            if(!IsInitialized)
                return; 

            if (Input.GetKeyDown(KeyCode.F6))
            {
                _show = !_show;
            }
        }

        public static void OnGUI()
        {
            if(!IsInitialized)
                return; 

            if (!_show)
                return;

            _windowRect = GUI.Window(
                8484,
                _windowRect,
                (GUI.WindowFunction)DrawWindow, // ✅ REQUIRED in your setup
                "SpellSlots Settings"
            );
        }

        private static void DrawWindow(int id)
        {
            if(!IsInitialized)
                return; 

            GUILayout.BeginVertical();

            // ---------------- Logging Toggle ----------------

            bool logging = Conf.IsLoggingEnabled();
            bool newLogging = GUILayout.Toggle(logging, "Enable Logging");

            if (newLogging != logging)
            {
                Conf.SetLogging(newLogging);
                MelonPreferences.Save();
            }

            // ---------------- Scroll Area ----------------

            _scrollPosition = GUILayout.BeginScrollView(
                _scrollPosition,
                false,  // horizontal scrollbar
                true,   // vertical scrollbar
                GUILayout.ExpandHeight(true)
            );

            ImGuiSlots.Draw();

            GUILayout.EndScrollView();

            // ---------------- Close Button ----------------

            if (GUILayout.Button("Close"))
                _show = false;

            GUILayout.EndVertical();

            GUI.DragWindow();
        }
    }
}