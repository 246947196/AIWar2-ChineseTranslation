using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Arcen.Universal;
using BepInEx;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace WorldTMPFontPatch;

[BepInPlugin("aiwar2.chinesetranslation.worldtmpfont", "World TMP Font Patch", "1.0.0")]
public class WorldTMPFontPatchPlugin : BaseUnityPlugin
{
    private static Font cachedLegacyFont;
    private static TMP_FontAsset cachedTMPFont;
    private static bool fontInitialized;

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
    private float _nextDamageModifierTry;
    private int _damageModifierTries;
    private bool _damageModifierReady;

    private void Update()
    {
        // 定期落盘：强杀进程时 OnApplicationQuit 不会执行，靠这个保住数据
        if (Time.unscaledTime >= _nextCaptureFlush)
        {
            _nextCaptureFlush = Time.unscaledTime + 15f;
            TextCapture.Flush();
        }

        // AIWarExternalCode 由游戏稍后加载，等它出现后再挂伤害修正转写
        if (!_damageModifierReady && _damageModifierTries < 15 && Time.unscaledTime >= _nextDamageModifierTry)
        {
            _nextDamageModifierTry = Time.unscaledTime + 2f;
            _damageModifierTries++;
            try
            {
                if (Type.GetType("Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo, AIWarExternalCode") != null)
                {
                    if (DamageModifierZh.Init()) _damageModifierReady = true;
                }
            }
            catch { }
        }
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
            // 私有副本：Unity 不允许同一路径的 AssetBundle 被加载两次（第二次 LoadFromFile 直接返回
            // null，静默跳过）。其它字体插件（FontMetricsFix）也会加载 I18NFont4UnityGame\mi_sans，
            // 谁先谁后就决定了这里能不能拿到包。改用自备副本，互不干扰。
            string privatePath = Path.Combine(Paths.PluginPath, "ChineseTranslation", fontName + ".bundle");
            if (File.Exists(privatePath)) fontPath = privatePath;
            Log($"STEP fontName={fontName} path={fontPath} exists={File.Exists(fontPath)}");
            if (!File.Exists(fontPath))
            {
                Debug.LogWarning($"[WorldTMPFontPatch] Font bundle not found: {fontPath}");
                return;
            }

            AssetBundle bundle = AssetBundle.LoadFromFile(fontPath);
            bool ownsBundle = bundle != null;
            Font bundleFont = null;
            if (bundle != null)
            {
                bundleFont = bundle.LoadAsset<Font>(fontName);
                Log($"STEP bundle loaded from file, font={(bundleFont == null ? "null" : "ok")}");
            }
            else
            {
                // Unity 按**文件内容**去重：即使是我们自己的副本，只要同一个包已经被别的插件
                // 加载过（FontMetricsFix 会先加载却因 CreateFontAsset 抛错而从不 Unload），
                // LoadFromFile 就直接返回 null，报 "another AssetBundle with the same files is
                // already loaded"。这里改为复用已经加载的那个包。
                foreach (AssetBundle b in AssetBundle.GetAllLoadedAssetBundles())
                {
                    if (b == null) continue;
                    Font f = null;
                    try { f = b.LoadAsset<Font>(fontName); } catch { }
                    if (f != null) { bundleFont = f; bundle = b; Log("STEP reused already-loaded bundle"); break; }
                }
            }

            if (bundle == null)
            {
                Debug.LogError($"[WorldTMPFontPatch] no AssetBundle available for font '{fontName}'");
                return;
            }

            if (bundleFont == null)
                Log($"WARN: bundle font '{fontName}' is null in {Path.GetFileName(fontPath)}");
            if (cachedLegacyFont == null && bundleFont != null) cachedLegacyFont = bundleFont;

            // Unity 6 的 TMP 对旧版（2021 构建）SDF 资产的度量解析会出错：
            // 拉丁字形的 advance 偏窄，字挤在一起、长英文行还会量窄后溢出面板。
            // 不再加载旧资产，直接用当前运行时的 TMP 从 TTF 重新生成动态字体，
            // 让 FaceInfo / advance 按 Unity 6 的口径来。
            //
            // 参数矩阵：21:27 实测 90/9/2048 这组在 Unity 6 的 TMP 上抛
            // "Failed to create texture because of invalid parameters"，所以逐组试，
            // 每组的成败都写进 ChatLogRestore.txt，方便一眼看出哪组能用。
            if (bundleFont != null)
            {
                var trials = new (int size, int pad, int atlas, bool multi, string tag)[]
                {
                    (72, 5, 1024, true, "72/5/1024/multi"),
                    (90, 9, 2048, true, "90/9/2048/multi"),
                    (64, 4, 512, true, "64/4/512/multi"),
                    (72, 5, 1024, false, "72/5/1024/single"),
                    (90, 9, 1024, false, "90/9/1024/single"),
                };
                foreach (var t in trials)
                {
                    try
                    {
                        cachedTMPFont = TMP_FontAsset.CreateFontAsset(
                            bundleFont, t.size, t.pad, GlyphRenderMode.SDFAA, t.atlas, t.atlas,
                            AtlasPopulationMode.Dynamic, t.multi);
                        if (cachedTMPFont != null)
                        {
                            Log($"TMP Font: runtime rebuild OK with [{t.tag}] (Unity {Application.unityVersion})");
                            break;
                        }
                        Log($"TMP Font: [{t.tag}] returned null");
                    }
                    catch (Exception ex)
                    {
                        Log($"TMP Font: [{t.tag}] FAILED: {ex.GetType().Name}: {ex.Message}");
                        cachedTMPFont = null;
                    }
                }

                if (cachedTMPFont != null)
                {
                    cachedTMPFont.name = $"{fontName} SDF (runtime)";
                    cachedTMPFont.boldStyle = 0.6f;
                    cachedTMPFont.boldSpacing = 9f;
                }
            }

            if (cachedTMPFont == null)
            {
                cachedTMPFont = bundle.LoadAsset<TMP_FontAsset>($"{fontName} SDF");
                if (cachedTMPFont != null) Log($"TMP Font: {fontName} SDF loaded (fallback legacy asset)");
            }

            if (cachedTMPFont == null)
                Debug.LogWarning($"[WorldTMPFontPatch] TMP_FontAsset '{fontName} SDF' not created or found");

            // 只卸载自己 LoadFromFile 拿到的包；复用的是别人的包，卸载会把对方弄坏
            if (ownsBundle) bundle.Unload(false);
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

    // ========== Rich text stripping ==========
    private static readonly Regex StripRichTextRegex = new Regex(
        @"</?(?:link|u|s|mark|size|voffset|cspace|mspace|sub|sup)[^>]*>",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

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

        int fontSize = Math.Max(11, (int)(__instance.fontSize * 0.65f));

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
            int fontSize = Math.Max(11, (int)(tmp.fontSize * 0.65f));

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

    // ========== LAYER: set_text display interception ==========
    [HarmonyPostfix]
    [HarmonyPatch(typeof(TMP_Text), "set_text")]
    private static void OnTMPTextSetText(TMP_Text __instance, string value)
    {
        if (cachedLegacyFont == null) return;
        string text = value ?? "";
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
                legacy.text = StripRichTextRegex.Replace(restored, "");
            }
            else
            {
                legacy.text = StripRichTextRegex.Replace(text, "");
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
