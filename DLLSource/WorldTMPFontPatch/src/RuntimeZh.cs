using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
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

            // 拼接串：整句里包含某条英文，就替换掉那部分
            string result = src;
            bool changed = false;
            for (int i = 0; i < _keys.Length; i++)
            {
                string k = _keys[i];
                if (k.Length >= 8 && result.IndexOf(k, StringComparison.Ordinal) >= 0)
                {
                    result = result.Replace(k, Map[k]);
                    changed = true;
                }
            }
            return changed ? result : null;
        }
    }
}
