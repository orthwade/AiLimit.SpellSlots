using System;
using System.Linq;
using UnityEngine;
using MelonLoader;
using Il2CppGameDef;

namespace owd.SpellSlots
{
    public static class ImGuiSlots
    {
        // -------------------------
        // Cached Enums (IL2CPP Safe)
        // -------------------------

        private static readonly Dictionary<ControlOverride, string> _cachedOperations =
            Enum.GetValues(typeof(ControlOverride))
                .Cast<ControlOverride>()
                .ToDictionary(
                    op => op,
                    op => op.ToString()
                );

        private static readonly List<string> _cachedOperationNames = 
        _cachedOperations.Values.ToList();

        private static readonly List<ControlOverride> _cachedOperationValues = 
        _cachedOperations.Keys.ToList();

        private static readonly List<string> _cachedMagicTypeNames = 
        MagicHelpers.MagicNameByType.Values.ToList();

        private static readonly List<MagicType> _cachedMagicTypes = 
        MagicHelpers.MagicNameByType.Keys.ToList();

        internal static string SpellSlotControlOverrideName(SpellSlot slot)
        {
            if (slot == null)
            {
                PluginLogger.LogError("SpellSlotControlOverrideName received null slot");
                return "None";
            }

            return _cachedOperations[slot.controlOverride];
        }


        class ImGuiSlot
        {
            private SpellSlot spellSlot;
            private ImGuiDropDown controlDropdown;
            private ImGuiDropDown spellDropdown;

            public ImGuiSlot(SpellSlot spellSlot)
            {
                this.spellSlot = spellSlot;

                int controlIndex = _cachedOperationValues.IndexOf(spellSlot.controlOverride);
                int magicTypeIndex = _cachedMagicTypes.IndexOf(spellSlot.magicType);

                this.controlDropdown = new ImGuiDropDown(_cachedOperationNames, controlIndex);
                this.spellDropdown = new ImGuiDropDown(_cachedMagicTypeNames, magicTypeIndex);
            }

            public void Draw()
            {
                GUILayout.BeginVertical("box");

                GUILayout.Label($"Slot {spellSlot.IntId() + 1}");

                GUILayout.BeginHorizontal();

                GUILayout.BeginVertical(GUILayout.Width(130));
                int newControlIndex = controlDropdown.Draw();
                if (newControlIndex >= 0)
                {
                    PluginLogger.LogInfo($"Slot {spellSlot.IntId() + 1} Control Override changed to {_cachedOperationValues[newControlIndex]}");

                    ControlOverride newControl = _cachedOperationValues[newControlIndex];
                    spellSlot.SetControlOverride(newControl);
                    Conf.SetSpellSlotEntry(spellSlot);

                    if (newControl != ControlOverride.None)
                    {
                        PluginLogger.LogInfo($"Ensuring no duplicate control overrides for Slot {spellSlot.IntId() + 1} with Control Override {newControl}");

                        // collect slots that will be reset so the UI can be updated afterwards
                        var resetSlots = new System.Collections.Generic.List<SpellSlot>();

                        foreach (var slot in SpellSlot.GetSlots())
                        {
                            if (slot != spellSlot && slot.controlOverride == newControl)
                            {
                                PluginLogger.LogInfo($"Resetting Slot {slot.IntId() + 1} Control Override from {newControl} to None to avoid duplicates");
                                resetSlots.Add(slot);

                                slot.SetControlOverride(ControlOverride.None);
                                Conf.SetSpellSlotEntry(slot);
                            }
                        }

                        // update any ImGuiSlot dropdowns corresponding to the reset spell slots
                        foreach (var uiSlot in Slots)
                        {
                            if (uiSlot != null && resetSlots.Contains(uiSlot.spellSlot))
                            {
                                PluginLogger.LogInfo($"Resetting Slot {uiSlot.spellSlot.IntId() + 1} Control Dropdown to None to reflect change in underlying SpellSlot");
                                uiSlot.controlDropdown.SetSelected(_cachedOperationValues.IndexOf(ControlOverride.None));
                            }
                        }
                    }


                }
                GUILayout.EndVertical();

                GUILayout.BeginVertical(GUILayout.Width(130));
                int newSpellTypeIndex = spellDropdown.Draw();
                if (newSpellTypeIndex >= 0)
                {
                    spellSlot.SetMagicType(_cachedMagicTypes[newSpellTypeIndex]);
                    Conf.SetSpellSlotEntry(spellSlot);
                }
                GUILayout.EndVertical();

                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }
        }

        private static ImGuiSlot[] Slots = new ImGuiSlot[SpellSlot.Amount];



        private static bool IsInitialized = false;
        private static bool drawLoggedExceptionOnce = false;

        public static void Initialize()
        {
            if (IsInitialized)
                return;
            
            for (int i = 0; i < SpellSlot.Amount; i++)
            {
                SpellSlot.Id slotId = (SpellSlot.Id)i;

                Slots[i] = new ImGuiSlot(SpellSlot.GetSlot(slotId));
            }

            IsInitialized = true;
        }


        // -------------------------
        // Draw All slots
        // -------------------------
        public static void Draw()
        {
            if (!IsInitialized)
                return;

            try
            {
                GUILayout.Label("Slot Configuration");

                for (int i = 0; i < Slots.Length; i++)
                {
                    Slots[i]?.Draw();
                }
            }
            catch (Exception ex)
            {
                if (!drawLoggedExceptionOnce)
                {
                    drawLoggedExceptionOnce = true;
                    PluginLogger.LogError($"ImGuiSlots.Draw Exception:\n{ex}");
                }
            }
        }
    }
}
