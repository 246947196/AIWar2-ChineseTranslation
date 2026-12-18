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
    /// 渲染层采集 v2。
    ///
    /// v1 的问题：`if (Cjk.IsMatch(value)) return;` 把所有“半中文半英文”的怪句都滤掉了，
    /// 而正是这些拼接残句才需要拿到原文去做 display_zh.tsv 整句模板。且每次启动 File.WriteAllText
    /// 覆盖旧文件、StackTrace(3) 只取 1 帧常得到 OnUpdate 之类的空壳调用方。
    ///
    /// v2：
    ///   - 采集所有“含 2 个以上连续拉丁字母”的渲染串（纯英文 + 半中文半英文都收）
    ///   - 按文本去重，count 累加；启动时读回旧 captured_en.tsv 合并，落盘不丢历史
    ///   - 调用方取 3 帧并附上 TMP 对象名，方便回溯是哪个窗口/工具提示
    /// </summary>
    internal static class TextCapture
    {
        private const int MaxSeen = 8000;

        private sealed class Entry
        {
            public int Count;
            public string Src;
            public string Caller;
            public string Text;
        }

        private static readonly object Gate = new object();
        private static readonly Dictionary<string, Entry> Seen =
            new Dictionary<string, Entry>(StringComparer.Ordinal);
        private static readonly Regex HasLatin = new Regex(@"[A-Za-z]{2,}", RegexOptions.Compiled);
        private static readonly Regex NumberOnly = new Regex(@"^[\s\d\.,:%+\-*/()\[\]]+$", RegexOptions.Compiled);
        private static string _outPath;
        private static bool _dirty;
        private static bool _inited;

        public static void Init()
        {
            try
            {
                _outPath = Path.Combine(Paths.PluginPath, "ChineseTranslation", "captured_en.tsv");
                LoadExisting();
                Harmony.CreateAndPatchAll(typeof(TextCapture));
                _inited = true;
                BepInEx.Logging.Logger.CreateLogSource("TextCapture")
                    .LogInfo($"采集 v2 已启用（含半中半英、累加合并、多帧调用方）-> {_outPath}，已有 {Seen.Count} 条");
            }
            catch (Exception e)
            {
                BepInEx.Logging.Logger.CreateLogSource("TextCapture").LogWarning("采集 v2 启动失败: " + e.Message);
            }
        }

        private static void LoadExisting()
        {
            if (_outPath == null || !File.Exists(_outPath)) return;
            foreach (string raw in File.ReadAllLines(_outPath, Encoding.UTF8))
            {
                if (string.IsNullOrEmpty(raw) || raw[0] == '#' || raw.IndexOf('\t') < 0) continue;
                string[] p = raw.Split('\t');
                if (p.Length < 4) continue;
                int cnt;
                if (!int.TryParse(p[0], out cnt)) cnt = 1;
                string src = p[1];
                string caller = p[2];
                string text = Unescape(p[3]);
                if (text.Length == 0) continue;
                Entry e;
                if (Seen.TryGetValue(text, out e))
                {
                    if (cnt > e.Count) e.Count = cnt;
                }
                else
                {
                    Seen[text] = new Entry { Count = cnt, Src = src, Caller = caller, Text = text };
                    if (Seen.Count >= MaxSeen) break;
                }
            }
        }

        private static void Record(string value, string src, string objName)
        {
            if (!_inited || string.IsNullOrEmpty(value)) return;
            if (value.Length < 2 || value.Length > 4000) return;
            if (!HasLatin.IsMatch(value)) return;
            if (NumberOnly.IsMatch(value)) return;

            lock (Gate)
            {
                Entry e;
                if (Seen.TryGetValue(value, out e))
                {
                    e.Count++;
                    return;
                }
                if (Seen.Count >= MaxSeen) return;
                Seen[value] = new Entry
                {
                    Count = 1,
                    Src = src,
                    Caller = DescribeCaller(objName),
                    Text = value
                };
                _dirty = true;
            }
        }

        private static string DescribeCaller(string objName)
        {
            var parts = new List<string>(5);
            if (!string.IsNullOrEmpty(objName)) parts.Add("obj=" + objName);
            try
            {
                var st = new System.Diagnostics.StackTrace(false);
                int added = 0;
                for (int i = 0; i < st.FrameCount && added < 3; i++)
                {
                    var f = st.GetFrame(i);
                    var m = f == null ? null : f.GetMethod();
                    if (m == null) continue;
                    var dt = m.DeclaringType;
                    if (dt == null) continue;
                    string ns = dt.Namespace ?? "";
                    if (ns.StartsWith("HarmonyLib", StringComparison.Ordinal)) continue;
                    if (ns.StartsWith("WorldTMPFontPatch", StringComparison.Ordinal)) continue;
                    if (ns.StartsWith("System", StringComparison.Ordinal)) continue;
                    if (ns.StartsWith("UnityEngine", StringComparison.Ordinal)) continue;
                    if (ns.StartsWith("TMPro", StringComparison.Ordinal)) continue;
                    string nm = dt.Name + "." + m.Name;
                    if (parts.Count > 0 && parts[parts.Count - 1] == nm) continue;
                    parts.Add(nm);
                    added++;
                }
            }
            catch { }
            return string.Join("<", parts.ToArray());
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(TMP_Text), "set_text")]
        private static void OnTmpSetText(string value, TMP_Text __instance)
        {
            try { Record(value, "TMP", __instance != null ? __instance.name : ""); }
            catch { }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UnityEngine.UI.Text), "set_text")]
        private static void OnUiTextSetText(string value, UnityEngine.UI.Text __instance)
        {
            try { Record(value, "UI.Text", __instance != null ? __instance.name : ""); }
            catch { }
        }

        public static void Flush()
        {
            if (!_inited || _outPath == null) return;
            try
            {
                List<Entry> snap;
                lock (Gate)
                {
                    if (!_dirty) return;
                    _dirty = false;
                    snap = new List<Entry>(Seen.Values);
                }
                snap.Sort((a, b) => b.Count.CompareTo(a.Count));
                var sb = new StringBuilder(1 << 16);
                sb.Append("# count\tsrc\tcaller\ttext  (TextCapture v2: 含拉丁字母即收，半中半英也收；回车换行制表符转义；按文本去重累加)\n");
                foreach (Entry e in snap)
                {
                    sb.Append(e.Count).Append('\t')
                      .Append(e.Src).Append('\t')
                      .Append(e.Caller).Append('\t')
                      .Append(Escape(e.Text)).Append('\n');
                }
                File.WriteAllText(_outPath, sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                BepInEx.Logging.Logger.CreateLogSource("TextCapture").LogWarning("落盘失败: " + e.Message);
            }
        }

        private static string Escape(string s)
        {
            return s.Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t");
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
                    if (n == 'r') { sb.Append('\r'); i++; continue; }
                    if (n == 't') { sb.Append('\t'); i++; continue; }
                    if (n == '\\') { sb.Append('\\'); i++; continue; }
                }
                sb.Append(c);
            }
            return sb.ToString();
        }
    }
}