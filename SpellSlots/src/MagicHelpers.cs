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

        public static readonly Dictionary<MagicType, string> MagicNameByType = 
        new Dictionary<MagicType, string>();


        public static void Init()
        {
            if (GlobalConfig.ConfigData == null)
                return;

            if(LocalizationManager.Instance == null)
            {
                return;
            }

            PluginLogger.LogInfo("Iterating magic types");

            foreach (var magicType in Enum.GetValues<MagicType>())
            {
                PluginLogger.LogInfo($"Attempting to store MagicType: {magicType}");
                
                if (magicType == MagicType.None)
                {
                    PluginLogger.LogInfo("Skipping None");
                    continue;
                }

                var define = GlobalConfig.ConfigData.GetMagicByType(magicType);
                if (define == null)
                {
                    PluginLogger.LogWarning("magicDefine is null");
                    continue;
                }

                var name = LocalizationManager.Instance.GetCurLocal(define.NameID);
                if (string.IsNullOrEmpty(name))
                {
                    PluginLogger.LogWarning("name is null or empty");
                    continue;
                }

                MagicNameByType[magicType] = name;

                PluginLogger.LogInfo(
                    $"Storing magic name:\nMagicType: {magicType}\nDisplayName: {name}");
            }

            MagicNameByType[MagicType.None] = "None";
        }

        public static void PrintBackpackMagicInfoDictionary(BackPackManager backPackManager)
        {
            PluginLogger.LogInfo("PrintBackpackMagicInfoDictionary");

            foreach(var kvp in backPackManager.MagicDic)
            {
                PluginLogger.LogInfo(kvp.Value.Name);
            }
        }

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

            string msg = "Magic added to records" +
            "\nDisplay Name: "  + magicInfo.Name +
            "\nMagicType: "     + modMagic.MagicType +
            "\nDefine ID:"      + magicInfo.DefineId +
            "\nUnique ID: "     + magicInfo.UniqueID +
            "\nFamily ID: "     + magicInfo.FamilyID;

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