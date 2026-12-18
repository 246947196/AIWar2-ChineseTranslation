using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx;
using HarmonyLib;
using TMPro;

namespace WorldTMPFontPatch
{
    /// <summary>
    /// 路线A：显示层整句模板引擎。
    ///
    /// 过去碎片拼接问题一直是“原文词序被打碎”，词典只能补片段，补再多也拼不出通顺中文。
    /// 这里改为在最终渲染字符串进入 TMP_Text / UI.Text 之前，按整句匹配一次替换：
    ///   1. 精确整串替换（不含 {d} 的行）
    ///   2. 模板匹配：英文列里的 {d} 是数字槽位（匹配 -?12,345 / 0.5 / 25% 这类数字），
    ///      中文列用 {0} {1} ... 按槽位顺序回填
    ///   3. 整串不中时再逐行匹配（多行 tooltip 每行独立替换）
    ///
    /// 数据文件：BepInEx/plugins/ChineseTranslation/display_zh.tsv
    /// 格式：原句<TAB>译文   （\n \t 用转义写成 \\n \\t；# 开头为注释）
    /// 英文列示例：
    ///   ATTACK BONUS: If target armor >= {d}mm, then ...     （数字槽位）
    ///   ATTACK BONUS: If target armor >= 100mm, then ...     （精确整串）
    /// 中文列示例：
    ///   攻击加成：若目标装甲 ≥ {0}mm，则上述武器对目标造成 3x 伤害。
    /// </summary>
    public static class RuntimeZh
    {
        private const string FileName = "display_zh.tsv";
        private const int MaxCache = 5000;

        private sealed class Template
        {
            public Regex Regex;
            public string Zh;
            public int Priority;
        }

        private static readonly Dictionary<string, string> Exact =
            new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly List<Template> Templates = new List<Template>();
        private static readonly Dictionary<string, string> Cache =
            new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly object Gate = new object();
        private static readonly Regex PlaceholderRe = new Regex(@"\{(\d+)\}", RegexOptions.Compiled);
        private static bool _ready;

        public static void Init()
        {
            try
            {
                string path = Path.Combine(Paths.PluginPath, "ChineseTranslation", FileName);
                if (File.Exists(path))
                    Load(path);
                else
                    BepInEx.Logging.Logger.CreateLogSource("RuntimeZh").LogInfo("未找到 " + FileName + "，显示层模板未启用");
            }
            catch (Exception e)
            {
                BepInEx.Logging.Logger.CreateLogSource("RuntimeZh").LogWarning("载入 " + FileName + " 失败: " + e.Message);
            }

            try
            {
                Harmony.CreateAndPatchAll(typeof(TmpSetTextPatch));
                Harmony.CreateAndPatchAll(typeof(UiTextSetTextPatch));
                BepInEx.Logging.Logger.CreateLogSource("RuntimeZh").LogInfo("显示层 set_text 拦截已挂载");
            }
            catch (Exception e)
            {
                BepInEx.Logging.Logger.CreateLogSource("RuntimeZh").LogWarning("显示层补丁挂载失败: " + e.Message);
            }
        }

        private static void Load(string path)
        {
            int exactN = 0, tplN = 0;
            var pending = new List<Template>();
            foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (string.IsNullOrEmpty(raw) || raw[0] == '#' || raw.IndexOf('\t') < 0)
                    continue;
                int tab = raw.IndexOf('\t');
                string en = Unescape(raw.Substring(0, tab));
                string zh = Unescape(raw.Substring(tab + 1));
                if (en.Length == 0 || zh.Length == 0)
                    continue;
                if (en.IndexOf("{d}", StringComparison.Ordinal) >= 0)
                {
                    string[] parts = en.Split(new[] { "{d}" }, StringSplitOptions.None);
                    var sb = new StringBuilder(@"\A");
                    int lit = 0;
                    for (int i = 0; i < parts.Length; i++)
                    {
                        if (i > 0) sb.Append(@"(-?\d[\d,]*(?:\.\d+)?%?)");
                        sb.Append(Regex.Escape(parts[i]));
                        lit += parts[i].Length;
                    }
                    sb.Append(@"\z");
                    pending.Add(new Template
                    {
                        Regex = new Regex(sb.ToString(), RegexOptions.Compiled | RegexOptions.CultureInvariant),
                        Zh = zh,
                        Priority = lit
                    });
                    tplN++;
                }
                else
                {
                    Exact[en] = zh;
                    exactN++;
                }
            }
            pending.Sort((a, b) => b.Priority.CompareTo(a.Priority));
            Templates.AddRange(pending);
            _ready = exactN > 0 || tplN > 0;
            BepInEx.Logging.Logger.CreateLogSource("RuntimeZh")
                .LogInfo($"已载入 {FileName}: 精确 {exactN} 条，数字槽模板 {tplN} 条");
        }

        private static string Unescape(string s)
        {
            if (s.IndexOf('\\') < 0) return s;
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\\' && i + 1 < s.Length)
                {
                    char n = s[i + 1];
                    if (n == 'n') { sb.Append('\n'); i++; continue; }
                    if (n == 't') { sb.Append('\t'); i++; continue; }
                    if (n == 'r') { sb.Append('\r'); i++; continue; }
                    if (n == '\\') { sb.Append('\\'); i++; continue; }
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>返回替换后的文本；没有命中则原样返回 src。</summary>
        public static string Translate(string src)
        {
            if (!_ready || string.IsNullOrEmpty(src) || src.Length < 2) return src;
            lock (Gate)
            {
                string hit;
                if (Cache.TryGetValue(src, out hit)) return hit;
            }
            string result = TranslateUncached(src);
            lock (Gate)
            {
                if (Cache.Count >= MaxCache) Cache.Clear();
                Cache[src] = result;
            }
            return result;
        }

        private static string TranslateUncached(string src)
        {
            string whole = TranslateBlock(src);
            if (whole != null) return whole;
            if (src.IndexOf('\n') < 0) return src;

            string[] lines = src.Split('\n');
            bool changed = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string ln = lines[i];
                string suffix = "";
                if (ln.Length > 0 && ln[ln.Length - 1] == '\r')
                {
                    suffix = "\r";
                    ln = ln.Substring(0, ln.Length - 1);
                }
                if (ln.Length < 2) continue;
                string t = TranslateBlock(ln);
                if (t != null)
                {
                    lines[i] = t + suffix;
                    changed = true;
                }
            }
            return changed ? string.Join("\n", lines) : src;
        }

        private static string TranslateBlock(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            string zh;
            if (Exact.TryGetValue(s, out zh)) return zh;
            for (int i = 0; i < Templates.Count; i++)
            {
                Template t = Templates[i];
                Match m = t.Regex.Match(s);
                if (!m.Success) continue;
                return PlaceholderRe.Replace(t.Zh, mm =>
                {
                    int idx;
                    if (!int.TryParse(mm.Groups[1].Value, out idx)) return mm.Value;
                    if (idx >= 0 && idx < m.Groups.Count - 1) return m.Groups[idx + 1].Value;
                    return mm.Value;
                });
            }
            return null;
        }

        [HarmonyPatch(typeof(TMP_Text), "set_text")]
        public static class TmpSetTextPatch
        {
            [HarmonyPrefix]
            private static void Prefix(ref string value)
            {
                try
                {
                    if (value == null) return;
                    string t = Translate(value);
                    if (!ReferenceEquals(t, value)) value = t;
                }
                catch { }
            }
        }

        [HarmonyPatch(typeof(UnityEngine.UI.Text), "set_text")]
        public static class UiTextSetTextPatch
        {
            [HarmonyPrefix]
            private static void Prefix(ref string value)
            {
                try
                {
                    if (value == null) return;
                    string t = Translate(value);
                    if (!ReferenceEquals(t, value)) value = t;
                }
                catch { }
            }
        }
    }
}