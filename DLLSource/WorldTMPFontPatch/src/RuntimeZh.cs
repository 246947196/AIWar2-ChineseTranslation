using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx;

namespace WorldTMPFontPatch
{
    /// <summary>
    /// 渲染时替换表。
    ///
    /// 有些文本在磁盘上根本找不到源：不存在于 XML、不在任何 DLL 的 ldstr、
    /// 也不在资源包里 —— 它们是运行时拼接出来的，或来自存档/场景数据。
    /// 这类只能拦到最终字符串再替换。
    ///
    /// 数据文件：BepInEx/plugins/ChineseTranslation/runtime_zh.tsv
    /// 格式：英文<TAB>中文，换行用 \n 表示。支持「包含即替换」，用于拼接串。
    /// </summary>
    internal static class RuntimeZh
    {
        private static readonly Dictionary<string, string> Map = new Dictionary<string, string>();
        private static string[] _keys = new string[0];
        private static Regex[] _wordRx = new Regex[0];

        public static void Init()
        {
            try
            {
                string path = Path.Combine(Paths.BepInExRootPath, "plugins", "ChineseTranslation", "runtime_zh.tsv");
                if (!File.Exists(path))
                {
                    BepInEx.Logging.Logger.CreateLogSource("RuntimeZh").LogInfo("无 runtime_zh.tsv，跳过");
                    return;
                }
                foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                {
                    if (string.IsNullOrEmpty(raw) || raw[0] == '#' || raw.IndexOf('\t') < 0)
                        continue;
                    int i = raw.IndexOf('\t');
                    string en = Unescape(raw.Substring(0, i));
                    string zh = Unescape(raw.Substring(i + 1));
                    if (en.Length > 0 && zh.Length > 0)
                        Map[en] = zh;
                }
                _keys = new string[Map.Count];
                Map.Keys.CopyTo(_keys, 0);
                // 纯字母词预先编译「词边界」正则，避免 Metallics 这类误伤
                _wordRx = new Regex[_keys.Length];
                for (int i = 0; i < _keys.Length; i++)
                {
                    if (IsPlainWord(_keys[i]))
                        _wordRx[i] = new Regex(@"(?<![A-Za-z])" + Regex.Escape(_keys[i]) + @"(?![A-Za-z])",
                                               RegexOptions.Compiled);
                    else if (_keys[i].IndexOf(' ') >= 0)
                    {
                        // 多词片段：把空格换成 \s+，这样原文被换行/多空格断开时也能命中
                        string[] parts = _keys[i].Split(' ');
                        var sb = new StringBuilder();
                        for (int q = 0; q < parts.Length; q++)
                        {
                            if (q > 0) sb.Append(@"\s+");
                            sb.Append(Regex.Escape(parts[q]));
                        }
                        _wordRx[i] = new Regex(sb.ToString(), RegexOptions.Compiled);
                    }
                }
                BepInEx.Logging.Logger.CreateLogSource("RuntimeZh").LogInfo($"已载入 {Map.Count} 条渲染时替换");
            }
            catch (Exception e)
            {
                BepInEx.Logging.Logger.CreateLogSource("RuntimeZh").LogWarning("载入失败: " + e.Message);
            }
        }

        private static string Unescape(string s)
        {
            return s.Replace("\\n", "\n").Replace("\\t", "\t");
        }

        /// <summary>返回替换后的文本；无需替换返回 null。</summary>
        public static string Translate(string src)
        {
            if (string.IsNullOrEmpty(src) || Map.Count == 0)
                return null;

            string hit;
            if (Map.TryGetValue(src, out hit))
                return hit;

            // 拼接串：整句里包含某条英文，就替换掉那部分。
            //
            // 不设长度门槛 —— 短词（Metal / Stop）同样参与替换，但必须按**词边界**
            // 匹配，否则 "Metal" 会命中 "Metallic"，"Stop" 会命中 "Stopping"。
            // 这里只影响显示文本，不碰任何数据，所以不存在"改坏代码"的问题。
            string result = src;
            bool changed = false;
            for (int i = 0; i < _keys.Length; i++)
            {
                string k = _keys[i];
                if (result.IndexOf(k, StringComparison.Ordinal) < 0)
                    continue;

                if (_wordRx[i] != null)
                {
                    // 纯字母词：用词边界，避免命中更长单词的一部分
                    if (_wordRx[i].IsMatch(result))
                    {
                        result = _wordRx[i].Replace(result, Map[k]);
                        changed = true;
                    }
                }
                else
                {
                    // 含空格/标点/标签的碎片本身足够独特，直接替换
                    result = result.Replace(k, Map[k]);
                    changed = true;
                }
            }
            return changed ? result : null;
        }

        /// <summary>是否纯字母词（只有大小写字母）。</summary>
        private static bool IsPlainWord(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
                    return false;
            }
            return s.Length > 0;
        }
    }
}
