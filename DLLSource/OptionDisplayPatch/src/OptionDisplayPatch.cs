using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Arcen.Universal;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace OptionDisplayPatch
{
    [BepInPlugin("aiwar2.chinesetranslation.optiondisplay", "Option Display Patch", "1.0.0")]
    public class OptionDisplayPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;
        internal static System.Collections.Generic.Dictionary<string, string> Names =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal);

        private void Awake()
        {
            Log = BepInEx.Logging.Logger.CreateLogSource("OptionDisplay");
            LoadNames();

            MethodInfo target = AccessTools.Method(
                typeof(ArbitaryArcenOption), "Create",
                new[] { typeof(string), typeof(Expansion), typeof(XmlMod) });
            if (target == null)
            {
                Log.LogError("没有找到 ArbitaryArcenOption.Create(string, Expansion, XmlMod)");
                return;
            }

            Harmony harmony = new Harmony("aiwar2.chinesetranslation.optiondisplay");
            harmony.Patch(target,
                postfix: new HarmonyMethod(AccessTools.Method(
                    typeof(OptionDisplayPlugin), nameof(Postfix))));
            Log.LogInfo($"OptionDisplayPatch 已挂载，映射 {Names.Count} 条");
        }

        private static void LoadNames()
        {
            string path = Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                "option_display_zh.tsv");
            if (!File.Exists(path))
            {
                Log.LogWarning("没有找到 option_display_zh.tsv: " + path);
                return;
            }

            foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                int tab = line.IndexOf('\t');
                if (tab <= 0) continue;
                string key = line.Substring(0, tab).Trim();
                string value = line.Substring(tab + 1).Trim();
                if (key.Length > 0 && value.Length > 0)
                    Names[key] = value;
            }
        }

        private static int _applied;

        private static void Postfix(ArbitaryArcenOption __result)
        {
            if (__result == null) return;
            if (Names.TryGetValue(__result.InternalName, out string zh))
            {
                __result.DisplayName = zh;
                int n = System.Threading.Interlocked.Increment(ref _applied);
                if (n <= 5)
                    Log.LogInfo($"选项显示名: {__result.InternalName} -> {zh}");
            }
        }
    }
}
