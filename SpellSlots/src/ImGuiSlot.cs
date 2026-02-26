using System;
using System.Linq;
using UnityEngine;
using MelonLoader;
using Il2CppGameDef;

namespace owd.SpellSlots
{
    internal class ImGuiSlot
    {
        // -------------------------
        // Cached Enums (IL2CPP Safe)
        // -------------------------

        private static readonly Dictionary<ModInput.VanillaOperation, string> _cachedOperations =
            Enum.GetValues(typeof(ModInput.VanillaOperation))
                .Cast<ModInput.VanillaOperation>()
                .ToDictionary(
                    op => op,
                    op => op.ToString()
                );

        private static readonly MagicType[] _cachedMagicTypes =
            (MagicType[])Enum.GetValues(typeof(MagicType));

        // -------------------------
        // Slot Data
        // -------------------------

        public Conf.Entry<ModInput.VanillaOperation> confEntryControls;
        public Conf.Entry<MagicType> confEntrySpell;

        // -------------------------
        // Static Slot Array (8 Slots)
        // -------------------------

        public static ImGuiSlot[] Slots = new ImGuiSlot[8];

        private static bool IsInitialized = false;

        public static void Initialize()
        {
            if(IsInitialized)
                return;

            for (int i = 0; i < 8; i++)
            {
                Slots[i] = new ImGuiSlot
                {
                    confEntryControls = Conf.CreateEntry<ModInput.VanillaOperation>(
                        $"Slot{i}_Control",
                        ModInput.VanillaOperation.None
                    ),

                    confEntrySpell = Conf.CreateEntry<MagicType>(
                        $"Slot{i}_Spell",
                        default
                    )
                };
            }

            IsInitialized = true;
        }

        // -------------------------
        // Draw All Slots
        // -------------------------

        private static bool drawLoggedExceptionOnce = false;

        public static void Draw()
        {
            if (!IsInitialized)
                return;

            try
            {
                GUILayout.Label("Slot Configuration");

                for (int i = 0; i < Slots.Length; i++)
                {
                    var slot = Slots[i];

                    GUILayout.BeginVertical("box"); // each slot boxed

                    GUILayout.Label($"Slot {i}");

                    // ✅ Columns
                    GUILayout.BeginHorizontal();

                    // ---------------- CONTROL COLUMN ----------------
                    GUILayout.BeginVertical(GUILayout.Width(130));

                    DrawEnumDropdown(
                        $"Control##{i}",
                        slot?.confEntryControls,
                        _cachedOperations
                    );

                    GUILayout.EndVertical();

                    // ---------------- SPELL COLUMN ----------------
                    GUILayout.BeginVertical(GUILayout.Width(130));

                    DrawEnumDropdown(
                        $"Spell##{i}",
                        slot?.confEntrySpell,
                        MagicHelpers.MagicNameByType
                    );

                    GUILayout.EndVertical();

                    GUILayout.EndHorizontal();

                    GUILayout.EndVertical();
                }
            }
            catch (Exception ex)
            {
                if (!drawLoggedExceptionOnce)
                {
                    drawLoggedExceptionOnce = true;
                    PluginLogger.LogError($"ImGuiSlot.Draw Exception:\n{ex}");
                }
            }
        }
        private static string _dropdownOpenLabel;
                // -------------------------
                // Generic Enum Dropdown
                // -------------------------
        private static void DrawEnumDropdown<T>(
            string label,
            Conf.Entry<T> entry,
            Dictionary<T, string> values
        ) where T : Enum
        {
            if (entry == null || values == null || values.Count == 0)
                return;

            GUILayout.BeginVertical();

            try
            {
                GUILayout.Label(label);

                if (GUILayout.Button(values[entry.melonEntry.Value]))
                {
                    _dropdownOpenLabel = label;
                }

                if (_dropdownOpenLabel == label)
                {
                    GUILayout.BeginVertical("box");

                    foreach (var kvp in values)
                    {
                        if (GUILayout.Button(kvp.Value))
                        {
                            if (!EqualityComparer<T>.Default.Equals(entry.melonEntry.Value, kvp.Key))
                            {
                                entry.melonEntry.Value = kvp.Key;
                                MelonPreferences.Save();
                            }
                            _dropdownOpenLabel = null;
                            break;
                        }
                    }

                    if (GUILayout.Button("Close"))
                        _dropdownOpenLabel = null;

                    GUILayout.EndVertical();
                }
            }
            catch (Exception ex)
            {
                PluginLogger.LogWarning($"DrawEnumDropdown failed for {label}: {ex.Message}");
            }
            finally
            {
                GUILayout.EndVertical();
            }
        }
    }
    
}
