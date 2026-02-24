using System;
using HarmonyLib;
using UnityEngine;

namespace owd.SpellSlots
{
    internal static class Conf
    {
        public static bool IsLoggingEnabled() => true;
        
        // private static ConfigEntry<bool> enabled = null;

        // private static ConfigEntry<int> refreshRate = null; 

        // public static void Init(ConfigFile config)
        // {
        //     // enabled = config.Bind(
        //     //     "General",
        //     //     "TemplateEntry",
        //     //     true,
        //     //     new ConfigDescription(
        //     //         "",
        //     //         null,
        //     //         new ConfigurationManagerAttributes { Order = -2 }
        //     //     )
        //     // );

        //     // refreshRate = config.Bind(
        //     //     "General",
        //     //     "RefreshRate",
        //     //     60,
        //     //     new ConfigDescription(
        //     //         "",
        //     //         new AcceptableValueRange<int>(1, 10000),
        //     //         new ConfigurationManagerAttributes { Order = -3 }
        //     //     )
        //     // );

        //     // refreshRate.SettingChanged += (_, __) =>
        //     // {
        //     //     Time.fixedDeltaTime = 1f / refreshRate.Value; // for example, 180 FPS
        //     // };
            
        //     // enabled.SettingChanged += (_, __) =>
        //     // {
                
        //     // };
        // }

        // public static int RefreshRate()
        // {
        //     if (refreshRate == null)
        //     {
        //         return 60;
        //     }

        //     return refreshRate.Value;
        // }

        // public static bool IsEnabled()
        // {
        //     if(enabled == null)
        //     {
        //         return false;
        //     }

        //     return enabled.Value;
        // }
    }
}
