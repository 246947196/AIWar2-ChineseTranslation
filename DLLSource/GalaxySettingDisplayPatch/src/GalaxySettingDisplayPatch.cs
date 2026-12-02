using System;
using System.Collections.Generic;
using Arcen.AIW2.Core;
using Arcen.Universal;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace GalaxySettingDisplayPatch
{
    [BepInPlugin("aiwar2.chinesetranslation.galaxysettingdisplay", "Galaxy Setting Display Patch", "1.0.0")]
    public class GalaxySettingDisplayPlugin : BaseUnityPlugin
    {
        private void Awake()
        {
            Harmony.CreateAndPatchAll(typeof(GalaxySettingDisplayPatch));
        }
    }

    /// <summary>
    /// 只补数据层显示名：不改 UI 渲染、不碰 TMP。
    /// 原版加载器把 arbitrary_options 逐项交给
    /// ArbitaryArcenOption.Create(内部名)，DisplayName 默认等于内部名。
    /// 这里在 XML 行解析完成后读取 arbitrary_options_display，
    /// 按相同顺序填入 IOption.DisplayName；逻辑取值仍是 GetInternalName()。
    /// </summary>
    [HarmonyPatch(typeof(AIWar2GalaxySettingTable), "NodeProcessor")]
    internal static class GalaxySettingDisplayPatch
    {
        private static readonly ManualLogSource Log =
            Logger.CreateLogSource("GalaxySettingDisplay");

        [HarmonyPostfix]
        private static void Postfix(ArcenXMLElement Data, AIWar2GalaxySetting TypeDataObject)
        {
            if (TypeDataObject == null) return;
            if (TypeDataObject.Type != AIWar2GalaxySettingType.CustomDropdownArbitraryOptions) return;

            try
            {
                string raw = Data.GetString("arbitrary_options_display", string.Empty, false);
                if (string.IsNullOrEmpty(raw)) return;

                string[] parts = raw.Split(',');
                System.Collections.Generic.List<string> display =
                    new System.Collections.Generic.List<string>(parts.Length);
                for (int i = 0; i < parts.Length; i++)
                {
                    string s = parts[i].Trim();
                    if (s.Length > 0) display.Add(s);
                }

                if (display.Count != TypeDataObject.OptionsNormal.Count)
                {
                    Log.LogWarning($"{TypeDataObject.InternalName}: " +
                                   $"arbitrary_options={TypeDataObject.OptionsNormal.Count}, " +
                                   $"display={display.Count}, 跳过");
                    return;
                }

                for (int i = 0; i < display.Count; i++)
                {
                    TypeDataObject.OptionsNormal[i].DisplayName = display[i];
                }
                Log.LogInfo($"{TypeDataObject.InternalName}: 应用 {display.Count} 个选项显示名");
            }
            catch (Exception ex)
            {
                Log.LogWarning($"读取显示名失败: {ex.Message}");
            }
        }
    }
}
