using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace AITypeDisplayPatch
{
    [BepInPlugin("aiwar2.chinesetranslation.aitypedisplay", "AI Type Display Patch", "1.0.0")]
    public class AITypeDisplayPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;

        private Harmony _harmony;
        private bool _patched;

        private void Awake()
        {
            Log = BepInEx.Logging.Logger.CreateLogSource("AITypeDisplay");
            _harmony = new Harmony("aiwar2.chinesetranslation.aitypedisplay");
        }

        private void Update()
        {
            if (_patched) return;

            // AIWarExternalCode 是游戏启动后才加载的 ModdableLogicDLL，
            // 不能在 Awake 里直接 HarmonyPatch，否则类型还不存在。
            Type type = Type.GetType("Arcen.AIW2.External.AITypeData, AIWarExternalCode");
            if (type == null)
            {
                foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (asm.GetName().Name != "AIWarExternalCode") continue;
                    type = asm.GetType("Arcen.AIW2.External.AITypeData");
                    if (type != null) break;
                }
            }
            if (type == null) return;

            MethodInfo target = AccessTools.Method(type, "GetDisplayName");
            if (target == null)
            {
                Log.LogError("没有找到 AITypeData.GetDisplayName");
                _patched = true;
                return;
            }

            try
            {
                _harmony.Patch(target,
                    postfix: new HarmonyMethod(AccessTools.Method(
                        typeof(AITypeDisplayPlugin), nameof(Postfix))));
                _patched = true;
                Log.LogInfo("AITypeDisplayPatch 已挂载到 AITypeData.GetDisplayName");
            }
            catch (Exception ex)
            {
                _patched = true;
                Log.LogError("挂载 AITypeData.GetDisplayName 失败: " + ex);
            }
        }

        private static readonly Regex DifficultyToken = new Regex(
            @"\b(Adaptive|Random|Easier|Moderate|Hard|Brutal|SuperCat|Any|Full)\b",
            RegexOptions.Compiled);

        private static readonly Dictionary<string, string> Names =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Adaptive", "自适应" },
                { "Random", "随机" },
                { "Easier", "简单" },
                { "Moderate", "中等" },
                { "Hard", "困难" },
                { "Brutal", "残暴" },
                { "SuperCat", "极难" },
                { "Any", "任意" },
                { "Full", "全难度" },
            };

        private static int _postfixCount;

        private static void Postfix(ref string __result)
        {
            if (string.IsNullOrEmpty(__result)) return;
            __result = DifficultyToken.Replace(__result,
                match => Names.TryGetValue(match.Value, out string zh) ? zh : match.Value);
            _postfixCount++;
            if (_postfixCount == 1)
                Log.LogInfo("首次翻译 AI 类型显示名: " + __result);
        }
    }
}
