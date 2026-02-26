using Il2Cpp;
using Il2CppGameDef;
using MelonLoader;

namespace owd.SpellSlots
{
    public class SpellSlot
    {
        public enum Id
        {
            Slot0,
            Slot1,
            Slot2,
            Slot3,
            Slot4,
            Slot5,
            Slot6,
            Slot7
        }

        public readonly Id ID;

        public static readonly int Amount = Enum.GetValues(typeof(Id)).Length;
    
        public int IntId()
        {
            return (int)ID;
        }
        public ControlOverride controlOverride { get; set; }
        public MagicType magicType { get; set; }

        public void SetControlOverride(ControlOverride newOverride)
        {
            controlOverride = newOverride;
        }
        public void SetMagicType(MagicType newMagicType)
        {
            magicType = newMagicType;
        }

        public string MagicName()
        {
            return MagicHelpers.MagicNameByType.TryGetValue(magicType, out var name) ? name : "None";
        }

        public SpellSlot(Id slotId)
        {
            ID = slotId;
            controlOverride = ControlOverride.None;
            magicType = MagicType.None;
        }

        public bool CheckAndDo()
        {
            Player player = CachedObjects.playerInstance;

            if (!player)
            {
                PluginLogger.LogInfo("Check failed: player is null");
                return false;
            }

            if (!player.IsCanControl(Il2CppGameDef.InputSettingType.UseMagic1))
            {
                PluginLogger.LogInfo("Check failed: player cannot control UseMagic1");
                return false;
            }

            if (player.IsDown)
            {
                PluginLogger.LogInfo("Check failed: player is down");
                return false;
            }

            if (!player.CanTargetOther)
            {
                PluginLogger.LogInfo("Check failed: player cannot target other");
                return false;
            }

            if (player._IsSleeping)
            {
                PluginLogger.LogInfo("Check failed: player is sleeping");
                return false;
            }

            if (!player.IsGrounded())
            {
                PluginLogger.LogInfo("Check failed: player is not grounded");
                return false;
            }

            if (!player.IsRealGrounded())
            {
                PluginLogger.LogInfo("Check failed: player is not real grounded");
                return false;
            }

            if (!player.CanChangeWeapon())
            {
                PluginLogger.LogInfo("Check failed: player cannot change weapon");
                return false;
            }

            var magicData = MagicHelpers.GetMagicByType(magicType);
            if (magicData == null)
            {
                PluginLogger.LogInfo($"Check failed: magicData is null for AssignedMagic={magicType}");
                return false;
            }

            if (!player.CanUseMagicArm(magicData.MagicDefine))
            {
                PluginLogger.LogInfo("Check failed: player cannot use magic arm");
                return false;
            }

            if (player.IsHide())
            {
                PluginLogger.LogInfo("Check failed: player is hidden");
                return false;
            }

            if (!ModInput.SpellFrameActive)
            {
                PluginLogger.LogInfo("Check failed: SpellFrameActive is false");
                return false;
            }

            MagicSystem.ChangeMagicSlot(MagicSystem.MagicSlotType.R1, magicData.MagicInfo.UniqueId);
            player.AddEvent(InputSettingType.UseMagic1);

            PluginLogger.LogInfo($"Attempting to cast spell: {magicType}");

            return true;
        }

        private static SpellSlot[] spellSlots;

        private static bool IsInitialized = false;

        public static void Init()
        {
            if (IsInitialized)
                return;

            spellSlots = new SpellSlot[Amount];

            for (int i = 0; i < spellSlots.Length; i++)
            {
                spellSlots[i] = new SpellSlot((Id)i);
            }

            IsInitialized = true;
        }

        public static SpellSlot[] GetSlots()
        {
            if (!IsInitialized)
                throw new InvalidOperationException("SpellSlot.GetSlots called before initialization");

            return spellSlots;
        }

        public static SpellSlot GetSlot(Id slotId)
        {
            if (!IsInitialized)
                throw new InvalidOperationException("SpellSlot.GetSlot called before initialization");

            return spellSlots[(int)slotId];
        }
    }
}