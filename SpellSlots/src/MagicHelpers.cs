using Il2Cpp;
using Il2CppArchiveDef;
using Il2CppGameDef;
using MelonLoader;

namespace owd.SpellSlots
{
    internal static class MagicHelpers
    {
        public class ModMagic
        {
            public MagicDefine MagicDefine { get; }
            public MagicInfo MagicInfo { get; }

            public ModMagic(MagicDefine magicDefine, MagicInfo magicInfo)
            {
                MagicDefine = magicDefine ?? throw new ArgumentNullException(nameof(magicDefine));
                MagicInfo = magicInfo ?? throw new ArgumentNullException(nameof(magicInfo));
            }

            public MagicType MagicType => MagicDefine.Type;
        }

        private static Dictionary<int, ModMagic> magicInBackpackByDefineId = new Dictionary<int, ModMagic>();
        private static Dictionary<MagicType, ModMagic> magicInBackpackByType = new Dictionary<MagicType, ModMagic>();

        public static ModMagic AddInventoryRecord(MagicInfo magicInfo)
        {
            if (magicInfo == null)
                return null;

            if (GlobalConfig.ConfigData == null)
                return null;

            MagicDefine define = GlobalConfig.ConfigData.GetMagicByID(magicInfo.DefineId);

            if (define == null)
                return null;

            // Check if already exists in dictionary
            if (magicInBackpackByDefineId.ContainsKey(magicInfo.DefineId))
            {
                PluginLogger.LogInfo($"{magicInfo.Name} already in records");
                return null;
            }

            ModMagic modMagic = new ModMagic(define, magicInfo);

            magicInBackpackByDefineId.Add(magicInfo.DefineId, modMagic);
            magicInBackpackByType.Add(modMagic.MagicType, modMagic);

            string msg = magicInfo.Name + "added to records\n" +
            "Define ID:" + magicInfo.DefineId +
            "\nUnique ID: " + magicInfo.UniqueID +
            "\nFamily ID: " + magicInfo.FamilyID;

            PluginLogger.LogInfo(msg);

            return modMagic;
        }

        public static void ClearInventoryRecords()
        {
            magicInBackpackByDefineId.Clear();
            magicInBackpackByType.Clear();
        }

        public static ModMagic GetMagicByType(MagicType magicType)
        {
            if(magicInBackpackByType.TryGetValue(magicType, out ModMagic modMagic))
            {
                return modMagic;
            }

            return null;
        }

        public static bool IsMagicInInventory(MagicType magicType)
        {
            return magicInBackpackByType.ContainsKey(magicType);
        }
    }
}