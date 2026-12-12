using System;
using System.Collections;
using System.IO;
using System.Reflection;
using BepInEx;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace FontMetricsFix;

/// <summary>
/// Unity 6 下旧版（2021 构建）TMP SDF 资产的度量被错误解析：拉丁 advance 偏窄，
/// 字母挤在一起，长英文行量窄后溢出面板。这里用当前运行时的 TMP 从 TTF 重新生成
/// 动态字体，并把 WorldTMPFontPatch 的 cachedTMPFont 换成新资产。
/// </summary>
[BepInPlugin("aiwar2.chinesetranslation.fontmetricsfix", "Font Metrics Fix", "1.0.0")]
public class FontMetricsFixPlugin : BaseUnityPlugin
{
    internal static TMP_FontAsset RuntimeFont;

    private void Awake()
    {
        try
        {
            string fontPath = Path.Combine(Paths.PluginPath, "I18NFont4UnityGame", "mi_sans");
            if (!File.Exists(fontPath))
            {
                Logger.LogWarning($"font bundle not found: {fontPath}");
                return;
            }

            AssetBundle bundle = AssetBundle.LoadFromFile(fontPath);
            if (bundle == null) return;

            Font source = bundle.LoadAsset<Font>("mi_sans");
            if (source != null)
            {
                RuntimeFont = TMP_FontAsset.CreateFontAsset(
                    source, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048,
                    AtlasPopulationMode.Dynamic, true);
                if (RuntimeFont != null)
                {
                    RuntimeFont.name = "mi_sans SDF (runtime)";
                    RuntimeFont.boldStyle = 0.6f;
                    RuntimeFont.boldSpacing = 9f;
                    Logger.LogInfo($"runtime TMP font created (Unity {Application.unityVersion})");
                }
            }

            bundle.Unload(false);
        }
        catch (Exception ex)
        {
            Logger.LogError($"font rebuild failed: {ex}");
        }

        StartCoroutine(ApplyToWorldPatch());
    }

    private IEnumerator ApplyToWorldPatch()
    {
        for (int i = 0; i < 120 && RuntimeFont != null; i++)
        {
            Type t = Type.GetType("WorldTMPFontPatch.WorldTMPFontPatchPlugin, WorldTMPFontPatch");
            if (t != null)
            {
                FieldInfo f = t.GetField("cachedTMPFont", BindingFlags.NonPublic | BindingFlags.Static);
                if (f != null)
                {
                    f.SetValue(null, RuntimeFont);
                    Logger.LogInfo("WorldTMPFontPatch.cachedTMPFont -> runtime font");
                    yield break;
                }
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
