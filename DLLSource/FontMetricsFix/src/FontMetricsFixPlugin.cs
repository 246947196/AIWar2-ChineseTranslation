using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using TMPro;
using UnityEngine;

namespace FontMetricsFix;

/// <summary>
/// Unity 6 无法用旧版 TMP 资产重建动态字体（Alpha8 图集参数被判非法）。
/// 改用「原生拉丁字体 + mi_sans 只做 CJK 回退」：
/// 拉丁字母/数字由游戏自带、度量正常的 SDF 字体渲染，中文缺字时回退到 mi_sans。
/// 这样不再让整段文本走度量错误的 mi_sans。
/// </summary>
[BepInPlugin("aiwar2.chinesetranslation.fontmetricsfix", "Font Metrics Fix", "1.0.1")]
public class FontMetricsFixPlugin : BaseUnityPlugin
{
    private static TMP_FontAsset cjkFont;
    private static TMP_FontAsset latinFont;

    private void Awake()
    {
        try
        {
            cjkFont = FindLoadedFont("mi_sans SDF");
            if (cjkFont == null)
            {
                string fontPath = Path.Combine(Paths.PluginPath, "I18NFont4UnityGame", "mi_sans");
                if (File.Exists(fontPath))
                {
                    AssetBundle bundle = AssetBundle.LoadFromFile(fontPath);
                    if (bundle != null)
                        cjkFont = bundle.LoadAsset<TMP_FontAsset>("mi_sans SDF");
                }
            }

            latinFont = FindLoadedFont("LiberationSans SDF");
            if (latinFont == null) latinFont = FindLoadedFont("TitilliumWeb-Regular SDF");
            if (latinFont == null) latinFont = cjkFont;

            if (cjkFont != null && latinFont != null && !ReferenceEquals(cjkFont, latinFont))
            {
                List<TMP_FontAsset> globalFallbacks = TMP_Settings.fallbackFontAssets;
                if (globalFallbacks != null && !globalFallbacks.Contains(cjkFont))
                    globalFallbacks.Add(cjkFont);

                if (latinFont.fallbackFontAssetTable == null)
                    latinFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
                if (!latinFont.fallbackFontAssetTable.Contains(cjkFont))
                    latinFont.fallbackFontAssetTable.Add(cjkFont);

                Logger.LogInfo($"latin font = {latinFont.name}, CJK fallback = {cjkFont.name}");
            }
        }
        catch (Exception ex)
        {
            Logger.LogError($"font fallback setup failed: {ex}");
        }

        StartCoroutine(ApplyToWorldPatch());
    }

    private static TMP_FontAsset FindLoadedFont(string name)
    {
        foreach (TMP_FontAsset f in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            if (f != null && f.name == name) return f;
        return null;
    }

    private IEnumerator ApplyToWorldPatch()
    {
        bool fieldSet = false;
        for (int i = 0; i < 120; i++)
        {
            // 原生字体资产可能比本插件晚加载，逐秒重试直到找到
            if (latinFont == null || ReferenceEquals(latinFont, cjkFont))
            {
                TMP_FontAsset found = FindLoadedFont("LiberationSans SDF");
                if (found == null) found = FindLoadedFont("TitilliumWeb-Regular SDF");
                if (found != null && !ReferenceEquals(found, cjkFont))
                {
                    latinFont = found;
                    if (cjkFont != null)
                    {
                        if (latinFont.fallbackFontAssetTable == null)
                            latinFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
                        if (!latinFont.fallbackFontAssetTable.Contains(cjkFont))
                            latinFont.fallbackFontAssetTable.Add(cjkFont);
                        List<TMP_FontAsset> gf = TMP_Settings.fallbackFontAssets;
                        if (gf != null && !gf.Contains(cjkFont)) gf.Add(cjkFont);
                    }
                }
            }

            Type t = Type.GetType("WorldTMPFontPatch.WorldTMPFontPatchPlugin, WorldTMPFontPatch");
            if (t != null && latinFont != null && !ReferenceEquals(latinFont, cjkFont))
            {
                FieldInfo f = t.GetField("cachedTMPFont", BindingFlags.NonPublic | BindingFlags.Static);
                if (f != null)
                {
                    f.SetValue(null, latinFont);
                    if (!fieldSet)
                    {
                        Logger.LogInfo($"WorldTMPFontPatch.cachedTMPFont -> {latinFont.name}");
                        fieldSet = true;
                    }
                }

                // 插件加载前已经生成/启用的 TMP 文本还挂在 mi_sans 上，
                // 这里逐秒把仍在用 CJK 字体的活动文本改回原生拉丁字体；
                // 中文由 fallbackFontAssetTable 缺字回退，不受影响。
                foreach (TMP_Text txt in Resources.FindObjectsOfTypeAll<TMP_Text>())
                {
                    if (txt == null || txt.gameObject == null || !txt.gameObject.activeInHierarchy) continue;
                    if (txt.font == null || ReferenceEquals(txt.font, cjkFont))
                        txt.font = latinFont;
                }
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
