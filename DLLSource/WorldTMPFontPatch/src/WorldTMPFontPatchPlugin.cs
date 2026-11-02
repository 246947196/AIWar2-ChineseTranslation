using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Arcen.Universal;
using BepInEx;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WorldTMPFontPatch;

[BepInPlugin("aiwar2.chinesetranslation.worldtmpfont", "World TMP Font Patch", "1.0.0")]
public class WorldTMPFontPatchPlugin : BaseUnityPlugin
{
    private static Font cachedLegacyFont;
    private static TMP_FontAsset cachedTMPFont;
    private static bool fontInitialized;
    private static bool _sampleSaved;

    private static readonly object captureLock = new object();
    private static System.Collections.Generic.List<string> capturedMessages = new System.Collections.Generic.List<string>();
    private const int MaxCaptures = 500;
    private static string LogPath;
    private static int renderCounter = 0;

    private void Awake()
    {
        LogPath = Path.Combine(Paths.BepInExRootPath, "ChatLogRestore.txt");
        try { File.WriteAllText(LogPath, $"[{DateTime.Now:HH:mm:ss}] Plugin Awake\n"); }
        catch { }

        PatchCharMapping.Ensure();
        Harmony.CreateAndPatchAll(typeof(WorldTMPFontPatchPlugin));
        TextCapture.Init();
        RuntimeZh.Init();
        EnsureFonts();
    }

    private void OnApplicationQuit()
    {
        TextCapture.Flush();
    }

    private float _nextCaptureFlush;

    private void Update()
    {
        // 定期落盘：强杀进程时 OnApplicationQuit 不会执行，靠这个保住数据
        if (Time.unscaledTime >= _nextCaptureFlush)
        {
            _nextCaptureFlush = Time.unscaledTime + 15f;
            TextCapture.Flush();
        }
    }

    /// <summary>供 TextCapture 调用的翻译入口。</summary>
    public static string RuntimeTranslate(string src)
    {
        return RuntimeZh.Translate(src);
    }

    /// <summary>供其它类写日志。</summary>
    public static void LogFromCapture(string msg)
    {
        Log(msg);
    }

    private static void Log(string msg)
    {
        try { File.AppendAllText(LogPath, $"[{DateTime.Now:HH:mm:ss}] {msg}\n"); }
        catch { }
    }

    private static void EnsureFonts()
    {
        if (fontInitialized) return;
        fontInitialized = true;
        try
        {
            // Legacy font for overlay
            try
            {
                Font sysFont = Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 48);
                if (sysFont != null) { cachedLegacyFont = sysFont; Log("Font: Microsoft YaHei 48pt"); }
            }
            catch { }

            // TMP font for world-space / canvas text (loading screen, map, planet names)
            string fontName = "mi_sans";
            string configPath = Path.Combine(Paths.ConfigPath, "xiaoye97.I18NFont4UnityGame.cfg");
            if (File.Exists(configPath))
            {
                foreach (string line in File.ReadAllLines(configPath))
                {
                    string t = line.Trim();
                    if (t.StartsWith("FontName", StringComparison.OrdinalIgnoreCase))
                    {
                        int eq = t.IndexOf('=');
                        if (eq > 0) fontName = t.Substring(eq + 1).Trim();
                        break;
                    }
                }
            }

            string fontPath = Path.Combine(Paths.PluginPath, "I18NFont4UnityGame", fontName);
            if (!File.Exists(fontPath))
            {
                Debug.LogWarning($"[WorldTMPFontPatch] Font bundle not found: {fontPath}");
                return;
            }

            AssetBundle bundle = AssetBundle.LoadFromFile(fontPath);
            if (bundle == null) return;

            if (cachedLegacyFont == null)
            {
                Font bundleFont = bundle.LoadAsset<Font>(fontName);
                if (bundleFont != null) cachedLegacyFont = bundleFont;
            }

            cachedTMPFont = bundle.LoadAsset<TMP_FontAsset>($"{fontName} SDF");
            if (cachedTMPFont != null) Log($"TMP Font: {fontName} SDF loaded");
            else Debug.LogWarning($"[WorldTMPFontPatch] TMP_FontAsset '{fontName} SDF' not found in bundle");

            bundle.Unload(false);
        }
        catch (Exception ex) { Debug.LogError($"[WorldTMPFontPatch] Font error: {ex.Message}"); }
    }

    // ========== LAYER: Capture serialization ==========
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ArcenSerializationBuffer), "AddString_Condensed")]
    private static void OnAddStringCondensed(string Item, string FieldNameForErrors)
    {
        if (FieldNameForErrors != "RelatedString") return;
        if (Item == null || Item.Length < 3) return;

        // Check for non-ASCII
        bool hasNonAscii = false;
        int nonAsciiCount = 0;
        for (int i = 0; i < Item.Length; i++)
        {
            if (Item[i] > 127) { hasNonAscii = true; nonAsciiCount++; }
        }
        if (!hasNonAscii) return;

        lock (captureLock)
        {
            capturedMessages.Add(Item);
            if (capturedMessages.Count > MaxCaptures)
                capturedMessages.RemoveRange(0, capturedMessages.Count - MaxCaptures);
            Log($"SERIALIZE(CAPTURE) #{capturedMessages.Count} len={Item.Length} nonAscii={nonAsciiCount}: {Item}");
        }
    }

    // ========== Content matching ==========
    private static bool IsContentMatch(string original, string damaged)
    {
        if (string.IsNullOrEmpty(original) || string.IsNullOrEmpty(damaged)) return false;
        if (original.Length != damaged.Length) return false;
        bool hasDiff = false;
        for (int i = 0; i < original.Length; i++)
        {
            if (damaged[i] != original[i])
            {
                // Character differs: original must be non-ASCII (Chinese/punctuation that got mangled)
                if (original[i] <= 127) return false;
                hasDiff = true;
            }
        }
        return hasDiff;
    }

    private static string Truncate(string s, int max = 80)
    {
        if (s == null) return "null";
        return s.Length <= max ? s : s.Substring(0, max) + "...";
    }


    /// <summary>
    /// TMP 实际使用的字号。
    ///
    /// TMP 开了自动缩放时，fontSize 是上限值，真正渲染用的是 textInfo 里每个字符的
    /// pointSize。用 fontSize 去算覆盖层字号，会得到偏大的结果 —— 表现就是字把框占满。
    /// </summary>
    private static float EffectivePointSize(TMP_Text tmp)
    {
        try
        {
            if (tmp.textInfo != null && tmp.textInfo.characterCount > 0)
            {
                float ps = tmp.textInfo.characterInfo[0].pointSize;
                if (ps > 1f) return ps;
            }
        }
        catch { }
        return tmp.fontSize;
    }

    // ========== Rich text stripping ==========
    private static readonly Regex StripRichTextRegex = new Regex(
        // 只剥「legacy UnityEngine.UI.Text 不认识」的 TMP 专有标签：
        // <pos=50> <sprite=...> <space=...> <voffset> <link> … 会被当正文画出来。
        // <color> <b> <i> <u> <s> <size> 老式 Text 都支持，必须保留，否则提示全白。
        @"</?(?:pos|sprite|space|voffset|cspace|mspace|link|indent|align|gradient|mark|nobr|margin|line-height|font-weight)[^>]*>",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);



    /// <summary>
    /// 把 TMP 的 &lt;size=108%&gt; 换算成老式 Text 认识的 &lt;size=24&gt;。
    ///
    /// 老式 Text 的 size 只接受纯数字，遇到带百分号的标签会整体放弃解析，
    /// 把后面所有内容当纯文本画出来。但直接剥掉又会丢失大小字分级，
    /// 所以按覆盖层的实际字号换算成绝对像素。
    /// </summary>
    private static readonly Regex SizeTagRegex = new Regex(
        @"<size=(\d+(?:\.\d+)?)(%?)>", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static string ConvertSizeTags(string s, int overlayFontSize)
    {
        if (string.IsNullOrEmpty(s) || s.IndexOf("<size=", StringComparison.OrdinalIgnoreCase) < 0)
            return s;
        return SizeTagRegex.Replace(s, m =>
        {
            double v;
            if (!double.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.Float,
                                 System.Globalization.CultureInfo.InvariantCulture, out v))
                return string.Empty;
            int px = m.Groups[2].Value == "%"
                ? (int)Math.Round(overlayFontSize * v / 100.0)   // 百分比 → 按当前字号折算
                : (int)Math.Round(v * 2);                        // 绝对点数 → 覆盖层是 2× 绘制再缩 0.5
            if (px < 6) px = 6;
            return "<size=" + px + ">";
        });
    }


    /// <summary>
    /// 用 TMP 自己的排版结果校准覆盖层字号 —— 不再靠人工试系数。
    ///
    /// TMP 的 preferredHeight 是它按当前字号排出来的高度；覆盖层是 2× 绘制再缩 0.5，
    /// 所以它的 prepreferredHeight/2 才是等效高度。两者一比就是该乘的系数，
    /// 差得不多（±12% 内）就不动，避免来回抖动。
    /// </summary>
    private static void FitToTmp(UnityEngine.UI.Text legacy, TMP_Text tmp)
    {
        try
        {
            if (legacy == null || tmp == null) return;
            float tmpH = tmp.preferredHeight;
            float legacyH = legacy.preferredHeight / 2f;
            if (tmpH <= 1f || legacyH <= 1f) return;

            float ratio = tmpH / legacyH;
            if (ratio > 0.9f && ratio < 1.12f) return;      // 已经接近，不动
            if (ratio < 0.5f) ratio = 0.5f;
            if (ratio > 1.8f) ratio = 1.8f;

            int next = (int)Math.Round(legacy.fontSize * ratio);
            if (next < 8) next = 8;
            if (next > 240) next = 240;
            legacy.fontSize = next;
        }
        catch { }
    }


    /// <summary>
    /// 最终兜底：处理完仍残留标签（说明有老式 Text 不认的写法），就全部剥掉。
    ///
    /// 老式 Text 遇到非法标签会把整段当纯文本画出来 —— 屏幕上出现
    /// &lt;b&gt;&lt;size=9&gt;&lt;color=#...&gt; 这种东西，比丢颜色难看得多。
    /// 所以宁可退化成纯文本，也不允许标签漏到界面上。
    /// </summary>
    private static string FinalGuard(string s)
    {
        if (string.IsNullOrEmpty(s) || s.IndexOf('<') < 0) return s;
        return Regex.Replace(s, "<[^>]{1,80}>", string.Empty);
    }

    /// <summary>
    /// 修正富文本标签的嵌套顺序。
    ///
    /// 游戏拼出来的串经常是 &lt;b&gt;&lt;color&gt;&lt;size&gt;…&lt;/color&gt;&lt;/b&gt;&lt;/size&gt;
    /// 这种「闭合顺序与打开顺序不一致」的写法。Unity 老式 Text 对这种写法很宽容，
    /// 但会出现颜色/字号串到下一行的现象。这里按栈重建闭合序列：
    /// 遇到 &lt;/X&gt; 就先把它上面未闭合的标签依次闭合，再闭合 X。
    /// </summary>
    private static string NormalizeTags(string s)
    {
        if (string.IsNullOrEmpty(s) || s.IndexOf('<') < 0) return s;

        var sb = new System.Text.StringBuilder(s.Length + 16);
        var stack = new System.Collections.Generic.List<string>();
        int i = 0;
        while (i < s.Length)
        {
            int lt = s.IndexOf('<', i);
            if (lt < 0) { sb.Append(s, i, s.Length - i); break; }
            sb.Append(s, i, lt - i);

            int gt = s.IndexOf('>', lt);
            if (gt < 0) { sb.Append(s, lt, s.Length - lt); break; }

            string tag = s.Substring(lt, gt - lt + 1);
            string inner = tag.Substring(1, tag.Length - 2).Trim();

            if (inner.StartsWith("/", StringComparison.Ordinal))
            {
                string name = inner.Substring(1).Trim().ToLowerInvariant();
                int idx = stack.LastIndexOf(name);
                if (idx >= 0)
                {
                    for (int k = stack.Count - 1; k >= idx; k--)
                        sb.Append("</").Append(stack[k]).Append('>');
                    stack.RemoveRange(idx, stack.Count - idx);
                }
                // 没有对应开标签的闭合标签直接丢弃
            }
            else
            {
                string name = inner.Split('=')[0].Trim().ToLowerInvariant();
                sb.Append(tag);
                if (name.Length > 0) stack.Add(name);
            }
            i = gt + 1;
        }
        for (int k = stack.Count - 1; k >= 0; k--)
            sb.Append("</").Append(stack[k]).Append('>');
        return sb.ToString();
    }

    // ========== Target detection (matches ChatLog and OngoingMessage TMP components) ==========
    // OngoingMessage uses "BasicText" (NOT "BasicTextUnderlay" — that's the prefab name, not the instance)
    private static bool NeedsChineseOverlay(TMP_Text instance)
    {
        string name = instance.name;
        return name == "ChatLog" || name == "BasicText";
    }

    private static bool IsChatLogTarget(TMP_Text instance) => instance.name == "ChatLog";
    private static bool IsOngoingTarget(TMP_Text instance) => instance.name == "BasicText";

    // ========== Legacy Text font replacement ==========
    [HarmonyPostfix]
    [HarmonyPatch(typeof(UnityEngine.UI.Text), "OnEnable")]
    private static void OnLegacyTextEnable(UnityEngine.UI.Text __instance)
    {
        if (cachedLegacyFont == null) return;
        if (__instance.font == cachedLegacyFont) return;
        __instance.font = cachedLegacyFont;
    }

    // ========== TMP font replacement (world-space: planet names, loading screen) ==========
    [HarmonyPostfix]
    [HarmonyPatch(typeof(TextMeshPro), "OnEnable")]
    private static void OnTextMeshProEnable(TextMeshPro __instance)
    {
        if (cachedTMPFont == null) return;
        if (__instance.font == cachedTMPFont) return;
        __instance.font = cachedTMPFont;
        __instance.UpdateFontAsset();
    }

    // ========== TMP font fallback (canvas UI, catches I18NFont4UnityGame timing gap) ==========
    [HarmonyPostfix]
    [HarmonyPatch(typeof(TextMeshProUGUI), "InternalUpdate")]
    private static void OnTextMeshProUGUIInternalUpdate(TextMeshProUGUI __instance)
    {
        if (cachedTMPFont == null) return;
        if (__instance.font == cachedTMPFont) return;
        if (NeedsChineseOverlay(__instance)) return;
        __instance.font = cachedTMPFont;
        __instance.UpdateFontAsset();
    }

    // ========== ChatLog overlay (child of TMP, pixelation accepted) ==========
    [HarmonyPostfix]
    [HarmonyPatch(typeof(TextMeshProUGUI), "OnEnable")]
    private static void OnChatLogOverlay(TextMeshProUGUI __instance)
    {
        if (cachedLegacyFont == null) return;
        if (!NeedsChineseOverlay(__instance)) return;

        Transform existing = __instance.transform.Find("TMP_LegacyOverlay");
        if (existing != null) { Log("OVERLAY: already exists"); return; }

        __instance.color = new Color(0, 0, 0, 0);

        int fontSize = Math.Max(11, (int)(EffectivePointSize(__instance) * 0.65f));

        var go = new GameObject("TMP_LegacyOverlay", typeof(RectTransform));
        go.transform.SetParent(__instance.transform, false);

        UnityEngine.UI.Text t = null;
        try { t = go.AddComponent<UnityEngine.UI.Text>(); }
        catch { t = go.GetComponent<UnityEngine.UI.Text>(); }
        if (t == null) { UnityEngine.Object.Destroy(go); Log("OVERLAY: AddComponent FAILED"); return; }

        // 2x render resolution to combat CanvasScaler pixelation
        Rect parentRect = __instance.rectTransform.rect;
        var rt = t.rectTransform;
        // [FIX] keep horizontal centered (x=0.5, same as original) but anchor vertical to
        // top (y=1) so the overlay top aligns with TMP's UpperLeft text origin. This fixes the
        // vertical drift on new messages without disturbing the horizontal position.
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);   // 顶部枢轴：行数变化时向下长，字不跳
        rt.sizeDelta = new Vector2(parentRect.width * 2f, parentRect.height * 2f);
        rt.anchoredPosition = new Vector2(0f, 0f);
        rt.localScale = new Vector3(0.5f, 0.5f, 1f);

        t.font = cachedLegacyFont;
        t.fontSize = fontSize * 2;
        t.lineSpacing = 0.9664f;
        t.alignment = TextAnchor.UpperLeft;
        t.supportRichText = true;
        t.resizeTextForBestFit = true;
        t.resizeTextMinSize = 8;
        t.resizeTextMaxSize = Math.Max(12, fontSize * 2);
        t.color = Color.white;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.raycastTarget = false;

        Log($"OVERLAY: created as child, fontSize={fontSize * 2} (2x), parent={parentRect.width}x{parentRect.height}");
        Log($"OVERLAY: anchor=(0.5,1) anchoredPos=({rt.anchoredPosition.x},{rt.anchoredPosition.y}) localPos=({rt.localPosition.x},{rt.localPosition.y}) parentRect=({parentRect.x},{parentRect.y},{parentRect.width},{parentRect.height})");
    }

    // ========== Message type classification ==========
    private static string ClassifyEntry(string content)
    {
        if (content.Contains("#3BF6D7")) return "JOURNAL";
        if (content.Contains("#ffba36")) return "TIP";
        if (content.Contains("#d35800")) return "WARDEN";
        if (content.Contains("#ffba00")) return "PLAYER_CHAT";
        if (content.Contains("#")) return "COLORED";
        return "PLAIN";
    }

    // ========== Overlay creation helper ==========
    private static UnityEngine.UI.Text EnsureOverlay(TMP_Text tmp)
    {
        Transform existing = tmp.transform.Find("TMP_LegacyOverlay");
        UnityEngine.UI.Text legacy = existing?.GetComponent<UnityEngine.UI.Text>();

        if (legacy == null)
        {
            // Create on-demand
            tmp.color = new Color(0, 0, 0, 0);
            int fontSize = Math.Max(11, (int)(EffectivePointSize(tmp) * 0.65f));

            var go = new GameObject("TMP_LegacyOverlay", typeof(RectTransform));
            go.transform.SetParent(tmp.transform, false);

            try { legacy = go.AddComponent<UnityEngine.UI.Text>(); }
            catch { legacy = go.GetComponent<UnityEngine.UI.Text>(); }
            if (legacy == null) { UnityEngine.Object.Destroy(go); return null; }

            var rt = legacy.rectTransform;
            // [FIX] same anchor as OnChatLogOverlay: horizontal centered, vertical top.
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            // pivot 必须在顶部：sizeDelta 随行数变化时，若 pivot 在中心，
            // 文本框会以中心为轴上下扩张，字就跟着上下跳（聊天框的抖动就是这个）
            rt.pivot = new Vector2(0.5f, 1f);
            rt.localScale = new Vector3(0.5f, 0.5f, 1f);

            legacy.font = cachedLegacyFont;
            legacy.fontSize = fontSize * 2;
            legacy.lineSpacing = 0.9664f;
            legacy.alignment = TextAnchor.UpperLeft;
            legacy.supportRichText = true;
            legacy.resizeTextForBestFit = true;      // 超出框时自动缩小，而不是把框撑满
            legacy.resizeTextMinSize = 8;
            legacy.resizeTextMaxSize = fontSize * 2;
            legacy.color = Color.white;
            legacy.verticalOverflow = VerticalWrapMode.Overflow;
            legacy.horizontalOverflow = HorizontalWrapMode.Wrap;
            legacy.raycastTarget = false;

            Log($"OVERLAY: on-demand created for '{tmp.name}', fontSize={fontSize * 2} (2x)");
        }

        // [FIX] Refresh sizeDelta from current parent rect. BasicText's height changes with
        // content and its on-demand creation path has no initial sizeDelta, so it MUST be set
        // here. For ChatLog this is a stable re-apply (size set at OnEnable). The vertical drift
        // was fixed by the top anchor (y=1), not by removing this line.
        Rect parentRect = tmp.rectTransform.rect;
        legacy.rectTransform.sizeDelta = new Vector2(parentRect.width * 2f, parentRect.height * 2f);
        Vector3 ap = legacy.rectTransform.anchoredPosition;
        Vector3 lp = legacy.rectTransform.localPosition;
        Log($"ENSURE: name='{tmp.name}' parentRect=({parentRect.x},{parentRect.y},{parentRect.width},{parentRect.height}) anchoredPos=({ap.x},{ap.y}) localPos=({lp.x},{lp.y}) sizeDelta=({legacy.rectTransform.sizeDelta.x},{legacy.rectTransform.sizeDelta.y})");

        return legacy;
    }


    // ========== LAYER: SetText(string, bool) 路径 ==========
    // 很多提示气泡不用 text 属性，而是 TMP_Text.SetText(string, bool)，
    // 这条路径绕开了 set_text，之前既采集不到、也替换不了。
    [HarmonyPrefix]
    [HarmonyPatch(typeof(TMP_Text), "SetText", new System.Type[] { typeof(string), typeof(bool) })]
    private static void OnTMPTextSetTextMethod(ref string __0)
    {
        // 用 __0 按位置取第一个参数：TMP 的形参名不一定是 text，按名匹配会失败
        if (string.IsNullOrEmpty(__0)) return;
        if (__0.IndexOf("<pos=", StringComparison.Ordinal) >= 0)
            Log("TAGDBG SetText len=" + __0.Length + " head=" + __0.Substring(0, Math.Min(60, __0.Length)));
        string zh = RuntimeZh.Translate(__0);
        if (zh != null) 
        {
            __0 = zh;
            // 直接在 TMP 上显示中文翻译，保留所有 HTML 标签
            Log($"TMD.SETTEXT translated: \"{Truncate(__0, 80)}\"");
        }
        else 
        {
            TextCapture.RecordExternal(__0, "TMP.SetText");
        }
    }

    // ========== LAYER: set_text display interception ==========
    [HarmonyPostfix]
    [HarmonyPatch(typeof(TMP_Text), "set_text")]
    private static void OnTMPTextSetText(TMP_Text __instance, string value)
    {
        if (cachedLegacyFont == null) return;
        string text = value ?? "";

        if (text.IndexOf("<b>", StringComparison.Ordinal) >= 0 && text.Length > 400)
            Log("BLOCKDBG set_text name=" + __instance.name + " richText=" + __instance.richText
                + " len=" + text.Length + " area=" + (__instance.rectTransform != null ? __instance.rectTransform.rect.width.ToString("F0") : "?")
                + " head=" + text.Substring(0, Math.Min(80, text.Length)));

        // 渲染时替换：覆盖那些磁盘上找不到源的文本（运行时拼接/存档固化）
        string zh = RuntimeZh.Translate(text);
        if (zh != null)
        {
            UnityEngine.UI.Text ov = EnsureOverlay(__instance);
            if (ov != null)
            {
                __instance.color = new Color(0, 0, 0, 0);
                int baseSize = Math.Max(12, (int)Math.Round(EffectivePointSize(__instance) * 2));
                ov.fontSize = baseSize;
                // 换算基准必须固定为「点值×2」：之前用 ov.fontSize 做基准，
                // 它会被自动校准改小，于是 108% 被算成 9，尺寸一路漂掉。
                string finalZh = FinalGuard(NormalizeTags(StripRichTextRegex.Replace(ConvertSizeTags(zh, baseSize), "")));
                ov.supportRichText = true;
                ov.text = finalZh;
                if (__instance.name == "SubjectSummaryText")
                {
                    Log("FINAL head=" + finalZh.Substring(0, Math.Min(160, finalZh.Length)));
                    // 长文本只存一次完整样本，用来定位老式 Text 解析中断的位置
                    if (finalZh.Length > 1200 && !_sampleSaved)
                    {
                        _sampleSaved = true;
                        try { File.WriteAllText(Path.Combine(Paths.BepInExRootPath, "subject_sample.txt"), finalZh, new System.Text.UTF8Encoding(false)); }
                        catch { }
                    }
                }
                return;
            }
        }
        bool hasDamage = text.Contains("_") || text.Contains("?");

        // Fast path: known targets
        if (NeedsChineseOverlay(__instance))
        {
            UnityEngine.UI.Text legacy = EnsureOverlay(__instance);
            if (legacy == null) return;

            renderCounter++;
            if (hasDamage)
            {
                string restored = IsChatLogTarget(__instance)
                    ? RestoreChatLogText(text) : RestoreOngoingText(text);
                if (restored == text)
                    Log($"RENDER#{renderCounter}: NO_RESTORE_NEEDED (or failed)");
                int baseSize = Math.Max(12, (int)Math.Round(EffectivePointSize(__instance) * 2));
                legacy.fontSize = baseSize;
                legacy.supportRichText = true;
                legacy.text = FinalGuard(NormalizeTags(StripRichTextRegex.Replace(ConvertSizeTags(restored, baseSize), "")));
            }
            else
            {
                int baseSize = Math.Max(12, (int)Math.Round(EffectivePointSize(__instance) * 2));
                legacy.fontSize = baseSize;
                legacy.supportRichText = true;
                legacy.text = FinalGuard(NormalizeTags(StripRichTextRegex.Replace(ConvertSizeTags(text, baseSize), "")));
            }
            return;
        }
    }

    private static readonly Regex EntryContentRegex = new Regex(
        @"<link=\d+><u>[^<]+</u>\s+(?<content>.*?)</link>",
        RegexOptions.Compiled | RegexOptions.Singleline);

    // OngoingMessage format: <link=N>content</link> (no <u> time prefix)
    private static readonly Regex OngoingEntryRegex = new Regex(
        @"<link=\d+>(?<content>.*?)</link>",
        RegexOptions.Compiled | RegexOptions.Singleline);

    private static string RestoreChatLogText(string fullText)
    {
        int matchCount = 0, underscoreCount = 0, restoredCount = 0;
        string result = EntryContentRegex.Replace(fullText, match =>
        {
            matchCount++;
            string rawContent = match.Groups["content"].Value;
            string content = StripRichTextRegex.Replace(rawContent, "");
            if (!content.Contains("_") && !content.Contains("?")) return match.Value;
            underscoreCount++;

            string restored = TryRestoreContent(content);
            if (restored == content)
            {
                Log($"RENDER#{renderCounter}: MATCH_FAILED raw=\"{Truncate(rawContent, 120)}\" stripped=\"{Truncate(content, 80)}\"");
                return match.Value;
            }

            restoredCount++;
            string type = ClassifyEntry(content);
            int prefixLen = match.Value.Length - rawContent.Length;
            string prefix = match.Value.Substring(0, prefixLen);
            string assembled = prefix + restored;
            // Fix duplicate <color= from regex eating it into prefix
            if (prefix.Length >= 7 && prefix.EndsWith("<color=") && restored.StartsWith("<color="))
                assembled = prefix.Substring(0, prefixLen - 7) + restored;
            Log($"RENDER#{renderCounter}: MATCH_OK type={type}");
            Log($"RENDER#{renderCounter}:  prefix[{prefixLen}]=\"{prefix}\"");
            Log($"RENDER#{renderCounter}:  content[{content.Length}]->\"{Truncate(restored, 80)}\"");
            Log($"RENDER#{renderCounter}:  assembled=\"{Truncate(assembled, 120)}\"");
            return assembled;
        });

        Log($"RENDER#{renderCounter}: RESTORE_SUMMARY matches={matchCount} underscored={underscoreCount} restored={restoredCount} captures_in_list={capturedMessages.Count}");
        return result;
    }

    private static string RestoreOngoingText(string fullText)
    {
        int matchCount = 0, underscoreCount = 0, restoredCount = 0;
        string result = OngoingEntryRegex.Replace(fullText, match =>
        {
            matchCount++;
            string rawContent = match.Groups["content"].Value;
            string content = StripRichTextRegex.Replace(rawContent, "");
            if (!content.Contains("_") && !content.Contains("?")) return match.Value;
            underscoreCount++;

            string restored = TryRestoreContent(content);
            if (restored == content) return match.Value;

            restoredCount++;
            int prefixLen = match.Value.Length - rawContent.Length;
            string prefix = match.Value.Substring(0, prefixLen);
            Log($"RENDER#{renderCounter}: ONGOING_MATCH_OK content->\"{Truncate(restored, 80)}\"");
            return prefix + restored;
        });

        Log($"RENDER#{renderCounter}: ONGOING_RESTORE_SUMMARY matches={matchCount} underscored={underscoreCount} restored={restoredCount} captures_in_list={capturedMessages.Count}");
        return result;
    }

    private static string TryRestoreContent(string content)
    {
        lock (captureLock)
        {
            // Log what we're searching with
            Log($"RENDER#{renderCounter}:  TRY_MATCH for content=\"{Truncate(content, 80)}\"");
            for (int i = capturedMessages.Count - 1; i >= 0; i--)
            {
                bool match = IsContentMatch(capturedMessages[i], content);
                if (match)
                {
                    Log($"RENDER#{renderCounter}:  FOUND_MATCH at index {i}: \"{Truncate(capturedMessages[i], 80)}\"");
                    return capturedMessages[i];
                }
            }
            Log($"RENDER#{renderCounter}:  NO_MATCH in {capturedMessages.Count} captures");
        }
        return content;
    }
}
