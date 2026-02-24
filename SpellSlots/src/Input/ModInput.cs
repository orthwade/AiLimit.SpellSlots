using Il2Cpp;
using Il2CppGameDef;

namespace owd.SpellSlots
{
    internal static class ModInput
    {
        public static bool SpellFrameActive { get; set; }

        public enum VanillaOperation
        {
            None,
            LockResetCamera,
            UseItem,
            UseLifeDew,
            InteractCheck,
            UseFrameAbility,
            CastSpell,
            Sprint,
            Jump
        } 
        public class Slot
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
        
            public static int ToIndex(Id slotId)
            {
                return (int)slotId;
            }
            public VanillaOperation Operation { get; set; }
            public MagicType AssignedMagic { get; set; }

            public Slot()
            {
                Operation = VanillaOperation.None;
                AssignedMagic = MagicType.None;
            }

            public Slot(VanillaOperation vanillaOperation, MagicType magicType)
            {
                Operation = vanillaOperation;
                AssignedMagic = magicType;
            }

            public bool CheckAndDo()
            {
                Player player = CachedObjects.playerInstance;

                if( !player && 
                    !player.IsCanControl(Il2CppGameDef.InputSettingType.UseMagic1))
                {
                    return false;
                }

                MagicHelpers.ModMagic modMagic = MagicHelpers.GetMagicByType(AssignedMagic);

                if(modMagic == null)
                {
                    return false;
                }

                if(!SpellFrameActive)
                {
                    return false;
                }
                    
                MagicSystem.ChangeMagicSlot(MagicSystem.MagicSlotType.R1, modMagic.MagicInfo.UniqueId);

                player.AddEvent(InputSettingType.UseMagic1);

                PluginLogger.LogInfo($"Attempting to cast spell: {AssignedMagic}");

                return true;
            }
        }
        private static readonly Slot[] slots = new Slot[Slot.ToIndex(Slot.Id.Slot7) + 1];

        public static void Init()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = new Slot();
            }
        }
        public static Slot GetSlot(Slot.Id slotId)
        {
            return slots[Slot.ToIndex(slotId)];
        }
        public static void SetMagicType(Slot.Id slotId, MagicType magicType)
        {
            GetSlot(slotId).AssignedMagic = magicType;
        }

        public static void SetVanillaOperation(Slot.Id slotId, VanillaOperation vanillaOperation)
        {
            if(vanillaOperation != VanillaOperation.None)
            {
                foreach (var s in slots)
                {
                    if (s.Operation == vanillaOperation)
                    {
                        s.Operation = VanillaOperation.None;
                        break;
                    }
                }
            }

            GetSlot(slotId).Operation = vanillaOperation;
        }

        public static void Set(Slot.Id slotId, MagicType magicType, VanillaOperation vanillaOperation)
        {
            SetMagicType(slotId, magicType);
            SetVanillaOperation(slotId, vanillaOperation);
        }

        public static Slot GetSlot(VanillaOperation vanillaOperation)
        {
            if (vanillaOperation == VanillaOperation.None)
                return null;

            foreach (var slot in slots)
            {
                if (slot.Operation == vanillaOperation)
                    return slot;
            }

            return null;
        }

        public static bool CheckVanillaOperationAndCastSpell(VanillaOperation vanillaOperation)
        {
            Slot slot = GetSlot(vanillaOperation);

            if(slot == null || slot.Operation == VanillaOperation.None)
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