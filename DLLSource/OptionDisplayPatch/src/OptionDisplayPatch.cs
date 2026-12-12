using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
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

        private Harmony _harmony;
        private bool _miscPatched;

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

            _harmony = new Harmony("aiwar2.chinesetranslation.optiondisplay");
            _harmony.Patch(target,
                postfix: new HarmonyMethod(AccessTools.Method(
                    typeof(OptionDisplayPlugin), nameof(Postfix))));
            Log.LogInfo($"OptionDisplayPatch 已挂载，映射 {Names.Count} 条");
        }

        private void Update()
        {
            if (_miscPatched) return;
            if (Type.GetType("Arcen.AIW2.External.SaveGameData, AIWarExternalCode") == null) return;
            TryPatchMisc();
        }

        private void TryPatchMisc()
        {
            try
            {
                Type saveType = Type.GetType("Arcen.AIW2.External.SaveGameData, AIWarExternalCode");
                MethodInfo setStuff = AccessTools.Method(saveType, "setStuff");
                if (setStuff != null)
                {
                    HarmonyMethod savePostfix = new HarmonyMethod(
                        AccessTools.Method(typeof(OptionDisplayPlugin), nameof(SavePostfix)));
                    _harmony.Patch(setStuff, postfix: savePostfix);
                }

                Type metaType = Type.GetType("Arcen.AIW2.External.SaveMetaField, AIWarExternalCode");
                if (metaType != null)
                {
                    MethodInfo setMeta = AccessTools.Method(
                        saveType, "Set_MetaField_FromString", new[] { metaType, typeof(string) });
                    if (setMeta != null)
                    {
                        HarmonyMethod metaPostfix = new HarmonyMethod(
                            AccessTools.Method(typeof(OptionDisplayPlugin), nameof(MetaPostfix)));
                        _harmony.Patch(setMeta, postfix: metaPostfix);
                    }
                }

                Type hackType = Type.GetType("Arcen.AIW2.External.Window_ResourceBar+tHacking, AIWarExternalCode");
                MethodInfo levelText = AccessTools.Method(hackType, "GetHackingLevelText");
                if (levelText != null)
                {
                    HarmonyMethod hackingPostfix = new HarmonyMethod(
                        AccessTools.Method(typeof(OptionDisplayPlugin), nameof(HackingPostfix)));
                    _harmony.Patch(levelText, postfix: hackingPostfix);
                }

                Type energyType = Type.GetType("Arcen.AIW2.External.Window_EnergyPopout, AIWarExternalCode");
                if (energyType != null)
                {
                    MethodInfo tabLabel = AccessTools.Method(energyType, "GetTabLabel");
                    if (tabLabel != null)
                    {
                        HarmonyMethod tabPostfix = new HarmonyMethod(
                            AccessTools.Method(typeof(OptionDisplayPlugin), nameof(EnergyTabPostfix)));
                        _harmony.Patch(tabLabel, postfix: tabPostfix);
                    }

                    MethodInfo columnLabel = AccessTools.Method(energyType, "GetColumnLabel");
                    if (columnLabel != null)
                    {
                        HarmonyMethod columnPostfix = new HarmonyMethod(
                            AccessTools.Method(typeof(OptionDisplayPlugin), nameof(EnergyColumnPostfix)));
                        _harmony.Patch(columnLabel, postfix: columnPostfix);
                    }
                }

                Type aipType = Type.GetType("Arcen.AIW2.External.Window_ResourceBar+tAIP, AIWarExternalCode");
                if (aipType != null)
                {
                    MethodInfo reasonLabel = AccessTools.Method(aipType, "GetAIPReasonLabel");
                    if (reasonLabel != null)
                    {
                        HarmonyMethod reasonPostfix = new HarmonyMethod(
                            AccessTools.Method(typeof(OptionDisplayPlugin), nameof(AIPReasonPostfix)));
                        _harmony.Patch(reasonLabel, postfix: reasonPostfix);
                        Log.LogInfo("AIP 原因标签补丁已挂载");
                    }
                    else
                        Log.LogInfo("AIP 原因标签方法未找到");
                }
                else
                    Log.LogInfo("AIP 类型未找到");

                Type protoHoverType = Type.GetType("Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo, AIWarExternalCode");
                if (protoHoverType != null)
                {
                    MethodInfo writeDamageModifier = AccessTools.Method(protoHoverType, "WriteDamageModifierData");
                    if (writeDamageModifier != null)
                    {
                        HarmonyMethod albedoTranspiler = new HarmonyMethod(
                            AccessTools.Method(typeof(OptionDisplayPlugin), nameof(AlbedoTranspiler)));
                        _harmony.Patch(writeDamageModifier, transpiler: albedoTranspiler);
                        Log.LogInfo("反照率显示补丁已挂载");
                    }
                    else
                        Log.LogInfo("伤害修正方法未找到");
                }
                else
                    Log.LogInfo("悬停信息类型未找到");

                PatchSettingsToggle("Arcen.AIW2.External.Window_SettingsMenu+bXmlModToggle");
                PatchSettingsToggle("Arcen.AIW2.External.Window_SettingsMenu+bExpansionToggle");
                PatchSettingsToggle("Arcen.AIW2.External.Window_SettingsMenu+tExpansionToggleDisabledDuringGame");
                PatchSettingsToggle("Arcen.AIW2.External.Window_SettingsMenu+tExpansionNotInstalled");

                PatchThreatColumn();
                PatchMetalPurpose();
                PatchMetalButtons();
                PatchScienceGroupHeader();
                PatchScienceGroupTooltip();
                PatchTractorRangeInfo();
                PatchPlanetResourceLabels();
                PatchFleetMetricsLabels();
                PatchShipSidebarHeaders();
                PatchQuickStartPlayerType();
                PatchEntityTooltipLiterals();
                PatchTrends();
                PatchFleetKeybindNone();
                PatchResourceNames();
                PatchFleetMetricsPanel();
                PatchCoreResourceNames();

                _miscPatched = true;
                Log.LogInfo("附加显示补丁已挂载: 存档难度、黑客反应等级、能量面板、AIP 原因");
            }
            catch (Exception ex)
            {
                _miscPatched = true;
                Log.LogError("附加显示补丁挂载失败: " + ex);
            }
        }

        private static readonly Regex DisplayWords = new Regex(
            @"\b(Easier|Very Easy|Easy|Slothful|Indifferent|Moderate|Hard|Brutal|SuperCat|High|Extreme|Terrifying|Adaptive|Random|Secret|Any|Full)\b",
            RegexOptions.Compiled);

        private static readonly System.Collections.Generic.Dictionary<string, string> DisplayMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Very Easy", "非常简单" },
                { "Easier", "简单" },
                { "Easy", "简单" },
                { "Slothful", "怠惰" },
                { "Indifferent", "漠然" },
                { "Moderate", "中等" },
                { "Hard", "困难" },
                { "Brutal", "残暴" },
                { "SuperCat", "极难" },
                { "High", "高" },
                { "Extreme", "极端" },
                { "Terrifying", "恐怖" },
                { "Adaptive", "自适应" },
                { "Random", "随机" },
                { "Secret", "秘密" },
                { "Any", "任意" },
                { "Full", "全难度" },
            };

        private static string CleanDisplay(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return DisplayWords.Replace(input,
                match => DisplayMap.TryGetValue(match.Value, out string zh) ? zh : match.Value);
        }

        private static FieldInfo _difficultyField;
        private static FieldInfo _masterAiField;

        private static void SavePostfix(object __instance)
        {
            if (__instance == null) return;
            Type type = __instance.GetType();
            if (_difficultyField == null) _difficultyField = type.GetField("difficulty");
            if (_masterAiField == null) _masterAiField = type.GetField("masterAIType");

            string difficulty = _difficultyField?.GetValue(__instance) as string;
            string masterAi = _masterAiField?.GetValue(__instance) as string;
            string newDifficulty = CleanDisplay(difficulty);
            string newMasterAi = CleanDisplay(masterAi);

            if (newDifficulty != difficulty) _difficultyField.SetValue(__instance, newDifficulty);
            if (newMasterAi != masterAi) _masterAiField.SetValue(__instance, newMasterAi);
        }

        private static readonly System.Collections.Generic.Dictionary<string, string> EnergyTabMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "By unit type", "按单位类型" },
                { "By fleet", "按舰队" },
                { "By planet", "按星球" },
                { "Production", "生产" },
            };

        private static readonly System.Collections.Generic.Dictionary<string, string> EnergyColumnMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Unit", "单位" },
                { "Count", "数量" },
                { "Each", "单个" },
                { "Hidden", "隐藏" },
                { "Fleet", "舰队" },
                { "Units", "单位数" },
                { "Planet", "星球" },
                { "Own", "自有" },
                { "From planet owner", "来自星球所有者" },
                { "Share", "占比" },
                { "Total", "总计" },
            };

        private static readonly System.Collections.Generic.Dictionary<string, string> AIPReasonMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Starting", "起始" },
                { "Kills", "击杀" },
                { "Captures", "占领" },
                { "Hacks", "入侵行动" },
                { "Failed Hacks", "失败的入侵行动" },
                { "Claims", "宣称" },
                { "Drilling", "钻探" },
                { "Risk Analyzers", "风险分析器" },
                { "Escalation", "升级" },
                { "Fleet Concentration", "舰队集结" },
                { "Auto Increase", "自动增加" },
                { "Debug", "调试" },
                { "Other", "其他" },
            };

        private static void AIPReasonPostfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result) && AIPReasonMap.TryGetValue(__result, out string zh))
                __result = zh;
        }

        private static IEnumerable<CodeInstruction> AlbedoTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldstr && (string)instruction.operand == "albedo")
                    instruction.operand = "反照率";
                else if (instruction.opcode == OpCodes.Ldstr && (string)instruction.operand == "armor")
                    instruction.operand = "装甲";
                yield return instruction;
            }
        }

        private void PatchSettingsToggle(string typeName)
        {
            Type type = Type.GetType(typeName + ", AIWarExternalCode");
            if (type == null)
            {
                Log.LogInfo("模组按钮类型未找到: " + typeName);
                return;
            }

            MethodInfo method = AccessTools.Method(type, "GetTextToShowFromVolatile");
            if (method == null)
            {
                Log.LogInfo("模组按钮方法未找到: " + typeName);
                return;
            }

            HarmonyMethod transpiler = new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), nameof(SettingsToggleTranspiler)));
            _harmony.Patch(method, transpiler: transpiler);
            Log.LogInfo("模组按钮显示补丁已挂载: " + typeName);
        }

        private static IEnumerable<CodeInstruction> SettingsToggleTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode != OpCodes.Ldstr)
                {
                    yield return instruction;
                    continue;
                }

                string text = (string)instruction.operand;
                switch (text)
                {
                    case "Enabled":
                        instruction.operand = "启用";
                        break;
                    case "Disabled":
                        instruction.operand = "禁用";
                        break;
                    case "<color=#666666>Disabled":
                        instruction.operand = "<color=#666666>禁用";
                        break;
                    case "<color=#666666>Disabled</color>":
                        instruction.operand = "<color=#666666>禁用</color>";
                        break;
                    case "Not Installed":
                        instruction.operand = "未安装";
                        break;
                }
                yield return instruction;
            }
        }

        private static readonly System.Collections.Generic.Dictionary<string, string> ThreatColumnMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Threat", "威胁" },
                { "Free Threat", "游离威胁" },
                { "Hunter", "猎手" },
                { "Warden", "守卫者" },
                { "Praetorian", "禁卫军" },
                { "Against other Factions", "对其他派系" },
                { "Vs Others", "对其他派系" },
            };

        private static void ThreatColumnPostfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result) && ThreatColumnMap.TryGetValue(__result, out string zh))
                __result = zh;
        }

        private void PatchThreatColumn()
        {
            // ColumnLabel 与 ColumnShortLabel 各返回一组字面量：短标签分支（Threat / Vs Others）
            // 只在 ColumnShortLabel 里，长标签分支在 ColumnLabel 里，两个都要挂同一个 postfix，
            // 否则表头会一半中文一半英文。
            Type type = Type.GetType("Arcen.AIW2.External.ThreatUISnapshot, AIWarExternalCode");
            foreach (string methodName in new[] { "ColumnLabel", "ColumnShortLabel" })
            {
                MethodInfo method = type == null ? null : AccessTools.Method(type, methodName);
                if (method == null)
                {
                    Log.LogInfo("威胁列标签方法未找到: " + methodName);
                    continue;
                }
                _harmony.Patch(method, postfix: new HarmonyMethod(
                    AccessTools.Method(typeof(OptionDisplayPlugin), nameof(ThreatColumnPostfix))));
                Log.LogInfo("威胁列标签补丁已挂载: " + methodName);
            }
        }

        private static readonly System.Collections.Generic.Dictionary<string, string> MetalPurposeMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Engineer Construction Assistance", "工程师建造协助" },
                { "Engineer Factory Assistance", "工程师工厂协助" },
                { "Claiming", "占领" },
                { "Factory Ship Production", "工厂舰船生产" },
                { "Rebuilding Remains", "重建残骸" },
                { "Repairing Engines", "维修引擎" },
                { "Repairing Hulls", "维修船体" },
                { "Repairing Shields", "维修护盾" },
                { "Direct Construction", "直接建造" },
                { "Building Drones", "建造无人机" },
            };

        private static void MetalPurposePostfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result) && MetalPurposeMap.TryGetValue(__result, out string zh))
                __result = zh;
        }

        private void PatchMetalPurpose()
        {
            Type type = Type.GetType("Arcen.AIW2.External.Window_MetalEconomyPopout, AIWarExternalCode");
            MethodInfo method = type == null ? null : AccessTools.Method(type, "PurposeFriendlyName");
            if (method == null)
            {
                Log.LogInfo("金属用途标签方法未找到");
                return;
            }
            _harmony.Patch(method, postfix: new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), nameof(MetalPurposePostfix))));
            Log.LogInfo("金属用途标签补丁已挂载");
        }

        private static IEnumerable<CodeInstruction> MetalButtonTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldstr)
                {
                    switch ((string)instruction.operand)
                    {
                        case "Stop": instruction.operand = "停止"; break;
                        case "Resume": instruction.operand = "继续"; break;
                        case "Pause": instruction.operand = "暂停"; break;
                        case "Held": instruction.operand = "保持"; break;
                    }
                }
                yield return instruction;
            }
        }

        private void PatchMetalButtons()
        {
            foreach (string typeName in new[]
            {
                "Arcen.AIW2.External.Window_MetalEconomyPopout+bPlanetHoldToggle",
                "Arcen.AIW2.External.Window_MetalEconomyPopout+bHoldFireToggle",
                "Arcen.AIW2.External.Window_MetalEconomyPopout+tRecipientAmount",
            })
            {
                Type type = Type.GetType(typeName + ", AIWarExternalCode");
                MethodInfo method = type == null ? null : AccessTools.Method(type, "GetTextToShowFromVolatile");
                if (method == null)
                {
                    Log.LogInfo("金属按钮方法未找到: " + typeName);
                    continue;
                }
                _harmony.Patch(method, transpiler: new HarmonyMethod(
                    AccessTools.Method(typeof(OptionDisplayPlugin), nameof(MetalButtonTranspiler))));
                Log.LogInfo("金属按钮补丁已挂载: " + typeName);
            }
        }

        private static readonly System.Collections.Generic.Dictionary<string, string> ScienceGroupMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Weapons", "武器" },
                { "Hulls", "舰体" },
                { "Economy", "经济" },
                { "Economy & Defense", "经济与防御" },
                { "Economy and Defense", "经济与防御" },
                { "Defense", "防御" },
                { "Logistics", "后勤" },
                { "Science", "科技" },
                { "Production", "生产" },
                { "Support", "支援" },
                { "Command", "指挥" },
                { "Other", "其他" },
                { "Ships", "舰船" },
                { "Structures", "建筑" },
                { "Tech", "科技" },
                { "Flagships", "旗舰" },
                { "Fleets/Flagships", "舰队/旗舰" },
                { "Battlestations", "战斗空间站" },
                { "Fleets/Battlestations", "舰队/战斗空间站" },
                { "Cities", "城市" },
                { "Fleets/Cities", "舰队/城市" },
                { "Fleets/Command Stations", "舰队/指挥站" },
                { "Command Stations", "指挥站" },
            };

        private static void ScienceGroupPostfix(object __instance, string Label)
        {
            if (__instance == null || string.IsNullOrEmpty(Label))
                return;
            if (!ScienceGroupMap.TryGetValue(Label, out string zh))
                return;
            FieldInfo field = __instance.GetType().GetField("GroupHeaderLabel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null)
                field.SetValue(__instance, zh);
        }

        private void PatchScienceGroupHeader()
        {
            Type type = Type.GetType("Arcen.AIW2.External.Window_InGameSidebarScience+btnScienceTech, AIWarExternalCode");
            MethodInfo method = type == null ? null : AccessTools.Method(type, "AssignAsGroupHeader");
            if (method == null)
            {
                Log.LogInfo("科技分组标题方法未找到");
                return;
            }
            _harmony.Patch(method, postfix: new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), nameof(ScienceGroupPostfix))));
            Log.LogInfo("科技分组标题补丁已挂载");
        }

        private void PatchScienceGroupTooltip()
        {
            PatchTooltipMethod("Arcen.AIW2.External.Window_InGameSidebarScience+btnScienceTech",
                "HandleMouseover", nameof(ScienceGroupTooltipTranspiler), "科技分组悬浮提示");
        }

        private static IEnumerable<CodeInstruction> ScienceGroupTooltipTranspiler(
            IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("Click to hide or show the ", "点击隐藏或显示 "),
                new LitRule(".", "。", 1, "Click to hide or show the "),
                new LitRule(" techs. Flagship upgrades are always shown.",
                    " 项科技。旗舰升级始终显示。"),
            });
        }

        private void PatchTractorRangeInfo()
        {
            PatchTooltipMethod("Arcen.AIW2.External.Window_InGameHoverEntityInfo",
                "WriteTractorRangeInfo", nameof(TractorRangeTranspiler), "游戏内牵引提示", 3);
            PatchTooltipMethod("Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo",
                "WriteTractorRangeInfo", nameof(TractorRangeTranspiler), "原型牵引提示", 3);
        }

        private static IEnumerable<CodeInstruction> TractorRangeTranspiler(
            IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("albedo", "反照率"),
                new LitRule("engine", "引擎功率"),
                new LitRule("mass", "质量"),
                new LitRule(".  ", "。  "),
            });
        }

        private static IEnumerable<CodeInstruction> PlanetResourceTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode != OpCodes.Ldstr)
                {
                    yield return instruction;
                    continue;
                }

                switch ((string)instruction.operand)
                {
                    case "Metal": instruction.operand = "金属"; break;
                    case "Science": instruction.operand = "科技"; break;
                    case "Hacking": instruction.operand = "入侵"; break;
                    case "Energy": instruction.operand = "能量"; break;
                    case "Argon Fuel": instruction.operand = "氩燃料"; break;
                    case "Radon Fuel": instruction.operand = "氡燃料"; break;
                    case "Xenon Fuel": instruction.operand = "氙燃料"; break;
                }
                yield return instruction;
            }
        }

        private void PatchPlanetResourceLabels()
        {
            Type type = Type.GetType("Arcen.AIW2.External.Window_InGameHoverPlanetInfo+bPanel, AIWarExternalCode");
            MethodInfo method = type == null ? null : AccessTools.Method(type, "GetTextToRender");
            if (method == null)
            {
                Log.LogInfo("星球资源标签方法未找到");
                return;
            }
            _harmony.Patch(method, transpiler: new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), nameof(PlanetResourceTranspiler))));
            Log.LogInfo("星球资源标签补丁已挂载");
        }

        private static readonly System.Collections.Generic.Dictionary<string, string> FleetColumnMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Line", "舰船线" },
                { "Ships", "舰船" },
                { "Str", "战力" },
                { "Score", "评分" },
                { "Dmg", "伤害" },
                { "Absorbed", "承受" },
                { "Avoided", "规避" },
                { "Kills", "击杀" },
                { "Losses", "损失" },
                { "Firing", "开火占比" },
                { "Listed %", "标称 %" },
                { "Bonus", "加成" },
                { "Reduced", "减免" },
                { "Overkill", "过量伤害" },
                { "Allies", "盟友" },
                { "Vs ships", "对舰船" },
                { "Shield %", "护盾 %" },
                { "Drawn", "吸引" },
                { "Metal", "金属" },
                { "Revived", "复活" },
                { "Kill str", "击杀战力" },
                { "Avd other", "规避其他" },
                { "Pinned", "钉住" },
                { "Debuff s", "减益秒" },
                { "CC kinds", "控制类型" },
                { "Enabled", "促成" },
                { "Enb other", "促成其他" },
                { "Healing", "治疗" },
                { "Lifesteal", "吸血" },
                { "Revives", "复活次数" },
                { "Stolen", "转化" },
                { "Metabol.", "代谢" },
                { "Score terms", "评分项" },
                { "Roles", "定位" },
            };

        private static readonly System.Collections.Generic.Dictionary<string, string> FleetTabMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Overview", "总览" },
                { "Damage", "伤害" },
                { "Durability", "耐久" },
                { "Control", "控制" },
                { "Support", "支援" },
                { "Roles", "定位" },
                { "Enemies", "敌人" },
                { "Matchups", "对位" },
            };

        private static void FleetColumnPostfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result) && FleetColumnMap.TryGetValue(__result, out string zh))
                __result = zh;
        }

        private static void FleetTabPostfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result) && FleetTabMap.TryGetValue(__result, out string zh))
                __result = zh;
        }

        private void PatchFleetMetricsLabels()
        {
            Type type = Type.GetType("Arcen.AIW2.External.Window_FleetMetricsPopout, AIWarExternalCode");
            if (type == null)
            {
                Log.LogInfo("舰队战力面板类型未找到");
                return;
            }

            MethodInfo columnMethod = AccessTools.Method(type, "GetColumnLabel");
            if (columnMethod != null)
            {
                _harmony.Patch(columnMethod, postfix: new HarmonyMethod(
                    AccessTools.Method(typeof(OptionDisplayPlugin), nameof(FleetColumnPostfix))));
                Log.LogInfo("舰队战力列标签补丁已挂载");
            }

            MethodInfo tabMethod = AccessTools.Method(type, "GetTabLabel");
            if (tabMethod != null)
            {
                _harmony.Patch(tabMethod, postfix: new HarmonyMethod(
                    AccessTools.Method(typeof(OptionDisplayPlugin), nameof(FleetTabPostfix))));
                Log.LogInfo("舰队战力页签补丁已挂载");
            }
        }

        private static readonly System.Collections.Generic.Dictionary<string, string> ShipSidebarHeaderMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "No Vision Here", "此处无视野" },
                { "Old Scans Show Nothing", "旧扫描无内容" },
                { "Group Ships By ", "舰船分组依据 " },
                { "Faction", "阵营" },
                { "Fac & Move", "阵营与移动" },
                { "Relationship", "关系" },
                { "Local Fleets ", "本地舰队 " },
                { "Above Ships", "舰船列表上方" },
                { "Below Ships", "舰船列表下方" },
                { "Not Shown", "不显示" },
                { "Watched Fleets ", "关注舰队 " },
                { " Allied Fleets", " 盟友舰队" },
                { "Show", "显示" },
                { "Hide", "隐藏" },
                { "Ships Shown As ", "舰船显示方式 " },
                { "Icons", "图标" },
                { "Text", "文字" },
                { "Don't Show", "不显示" },
                { " Ship Damage", " 舰船伤害" },
                { " Ship Metal Loss", " 舰船金属损失" },
            };

        private static IEnumerable<CodeInstruction> ShipSidebarHeaderTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldstr)
                {
                    string text = (string)instruction.operand;
                    if (ShipSidebarHeaderMap.TryGetValue(text, out string zh))
                        instruction.operand = zh;
                }
                yield return instruction;
            }
        }

        private void PatchShipSidebarHeaders()
        {
            Type type = Type.GetType("Arcen.AIW2.External.Window_InGameSidebarShips+txtHeader, AIWarExternalCode");
            MethodInfo method = type == null ? null : AccessTools.Method(type, "GetTextToShowFromVolatile");
            if (method == null)
            {
                Log.LogInfo("舰船侧栏表头方法未找到");
                return;
            }
            _harmony.Patch(method, transpiler: new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), nameof(ShipSidebarHeaderTranspiler))));
            Log.LogInfo("舰船侧栏表头补丁已挂载");
        }

        private static string TranslateQuickStartMeta(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;
            return text.Replace("Human Empire", "人类帝国")
                       .Replace("Spectator", "旁观者");
        }

        private static IEnumerable<CodeInstruction> QuickStartMetaTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                yield return instruction;
                if (instruction.opcode == OpCodes.Ldfld && instruction.operand is FieldInfo field &&
                    (field.Name == "difficulty" || field.Name == "playerType"))
                {
                    yield return new CodeInstruction(OpCodes.Call,
                        AccessTools.Method(typeof(OptionDisplayPlugin), nameof(TranslateQuickStartMeta)));
                }
            }
        }

        private void PatchQuickStartPlayerType()
        {
            Type type = Type.GetType("Arcen.AIW2.External.Window_LoadQuickStartMenu+bQuickStart, AIWarExternalCode");
            MethodInfo method = type == null ? null : AccessTools.Method(type, "GetTextToShowFromVolatile");
            if (method == null)
            {
                Log.LogInfo("快速开始卡片方法未找到");
                return;
            }
            _harmony.Patch(method, transpiler: new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), nameof(QuickStartMetaTranspiler))));
            Log.LogInfo("快速开始派系名补丁已挂载");
        }

        // ================== 单位悬浮提示（tooltip）显示层 ==================
        // 目的：1) Enabled/Disabled/Regenerate/damage 同时是数据键或比较键，不能改 DLL 字面量，
        //          只在具体显示方法的 ldstr 上替换；
        //       2) 跨碎片语序（If none remain in the Galaxy / If the last N … are destroyed /
        //          1 of N ship lines / X out of Y present）靠逐片段译文拼不通顺，
        //          在显示方法的 ldstr 上按"前一个 ldstr"做定向改写，实现等价于整句。
        // 规则一律写在具体方法上，不碰 case/比较/序列化路径。
        private sealed class LitRule
        {
            public readonly string From;
            public readonly string To;
            public readonly int Occurrence;   // 0 = 全部；n = 该方法内第 n 次出现的原文
            public readonly string After;     // 非空时，要求前一个 ldstr 等于它

            public LitRule(string from, string to, int occurrence = 0, string after = null)
            {
                From = from; To = to; Occurrence = occurrence; After = after;
            }
        }

        private static IEnumerable<CodeInstruction> ApplyLitRules(
            IEnumerable<CodeInstruction> instructions, LitRule[] rules)
        {
            System.Collections.Generic.Dictionary<string, int> counts =
                new System.Collections.Generic.Dictionary<string, int>(StringComparer.Ordinal);
            string prevLit = null;
            foreach (CodeInstruction ins in instructions)
            {
                if (ins.opcode == OpCodes.Ldstr && ins.operand is string raw)
                {
                    int seen = counts.TryGetValue(raw, out int c) ? c + 1 : 1;
                    counts[raw] = seen;
                    foreach (LitRule r in rules)
                    {
                        if (r.From == raw &&
                            (r.Occurrence == 0 || r.Occurrence == seen) &&
                            (r.After == null || r.After == prevLit))
                        {
                            ins.operand = r.To;
                            break;
                        }
                    }
                    prevLit = raw;
                }
                yield return ins;
            }
        }

        private static IEnumerable<CodeInstruction> EntityAttrTextTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // Regenerate 作为"不可再生"句子里的动词标签
                new LitRule("Regenerate", "再生"),
                // If none remain in the Galaxy +AIP.
                new LitRule("If none remain in the ", "若银河中无一幸存，则 "),
                new LitRule("若在 ", "若银河中无一幸存，则 "),
                new LitRule("Galaxy ", ""),
                new LitRule("银河 ", ""),
                // If the last N in the Galaxy are destroyed +AIP.
                new LitRule("If the last ", "若银河中最后 "),
                new LitRule("若最后 ", "若银河中最后 "),
                new LitRule(" in the ", " 个", 0, "If the last "),
                new LitRule(" 在全", " 个", 0, "若最后 "),
                new LitRule("are destroyed ", "被摧毁，"),
                new LitRule("被摧毁时， ", "被摧毁，"),
                // 1 of N ship lines
                new LitRule("1 of ", "共 "),
                new LitRule("1/", "共 "),
                new LitRule(" ship lines", " 条舰船线中的 1 条"),
                new LitRule(" 单位线路", " 条舰船线中的 1 条"),
            });
        }

        private static IEnumerable<CodeInstruction> SystemTextTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("Enabled", "已启用"),
                new LitRule("Disabled", "已禁用"),
                new LitRule(" due to being in ", "，处于 "),
                new LitRule("（处于 ", "，处于 "),
                new LitRule(" due to not being in ", "，不在 "),
                new LitRule(" 因为不在 ", "，不在 "),
            });
        }

        private static IEnumerable<CodeInstruction> PrototypeSystemInfoTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("Enabled", "已启用"),
                new LitRule("Disabled", "已禁用"),
                new LitRule(" due to being in ", "，处于 "),
                new LitRule("（处于 ", "，处于 "),
                new LitRule(" due to not being in ", "，不在 "),
                new LitRule(" 因为不在 ", "，不在 "),
                new LitRule("</color> targets with ", "</color> 个目标各受 "),
                new LitRule("</color> 个目标，附带", "</color> 个目标各受 "),
                new LitRule("damage", "伤害"),
            });
        }

        private static IEnumerable<CodeInstruction> InGameHoverSystemInfoTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("</color> targets with ", "</color> 个目标各受 "),
                new LitRule("</color> 个目标，附带", "</color> 个目标各受 "),
                new LitRule("damage", "伤害"),
            });
        }

        private static IEnumerable<CodeInstruction> PrototypeEntityTextTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // X out of Y … is/are present → 简洁陈述，去掉英文系动词与 required
                new LitRule(" is", ""),
                new LitRule(" are", ""),
                new LitRule(" required", ""),
                new LitRule(" 所需", ""),
            });
        }

        // ================== 派系状态面板（Get*StateForDisplay）显示层 ==================
        // 这几段是「数值 + 单位后缀」拼出来的句子，后缀字面量与其它面板共用，
        // 在字典里只能全局替换（如 " seconds.\n"）。这里按方法 + 前一个字面量
        // 定向改写，把共用后缀补成完整动词，避免"5 秒后入侵"串到先驱生成等句子上。
        private static IEnumerable<CodeInstruction> HunterStateTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // Total Hunter Strength: N.
                new LitRule(".\n", "。\n", 1),
            });
        }

        private static IEnumerable<CodeInstruction> WardenStateTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // Total Warden Strength: N.
                new LitRule(".\n", "。\n", 1),
            });
        }

        private static IEnumerable<CodeInstruction> MarauderStateTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // The marauders will invade in N seconds.
                new LitRule(" 秒后。\n", " 秒后入侵。\n", 0, "掠夺者将在 "),
            });
        }

        private static IEnumerable<CodeInstruction> ZenithArchitraveStateTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // Other Architraves will attack me in N seconds（无句号）
                new LitRule(" 秒\n", " 秒后攻击我\n", 0, "其他额枋将在 "),
                // Pioneers will spawn in N seconds.
                new LitRule(" 秒后。\n", " 秒后生成。\n", 0, "先驱将在 "),
                // The Architrave will add to its territory in N seconds.
                new LitRule(" 秒后。\n", " 秒后扩张领地。\n", 0, "额枋将在 "),
            });
        }

        // ================== 「总计 / Total」片段一族 ==================
        // 能量面板列头、哨站召唤战力、朝圣者历史、死灵法师获取历史、威胁面板里的
        // 半角括号/英文单位，字面量多为共用短串，只在具体显示方法上改写。
        private static IEnumerable<CodeInstruction> EnergyColumnLabelTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("Unit", "单位"),
                new LitRule("Units", "单位"),
                new LitRule("Count", "数量"),
                new LitRule("Each", "每个"),
                new LitRule("Hidden", "隐藏"),
                new LitRule("Own", "自有"),
                new LitRule("From planet owner", "来自星球所有者"),
                new LitRule("Share", "份额"),
                new LitRule("Total", "总计"),
            });
        }

        private static IEnumerable<CodeInstruction> OutguardSummonTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // (Mark N) → （等级 N）
                new LitRule(")", "）", 0, "（等级 "),
                // 半角括号的 +AIP 提示
                new LitRule("   <color=#888888>(+", "   <color=#888888>（+"),
            });
        }

        private static IEnumerable<CodeInstruction> PilgrimHistoryTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // N (Name Temen): → N（Name 特门）：
                new LitRule(" (", "（"),
            });
        }

        private static IEnumerable<CodeInstruction> NecromancerHistoryTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // 总计 5: 3 → 总计 5：3
                new LitRule(": ", "：", 0, "\n总计 "),
            });
        }

        private static IEnumerable<CodeInstruction> ThreatWindowTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                // (+N <1) → （+N <1）
                new LitRule(" (+", "（+"),
                new LitRule(")", "）", 0, "<1"),
                // 句末半角句号
                new LitRule(".\n", "。\n"),
            });
        }

        private void PatchEntityTooltipLiterals()
        {
            PatchTooltipMethod("Arcen.AIW2.External.EntityAttrText", "Write",
                nameof(EntityAttrTextTranspiler), "单位属性提示");
            PatchTooltipMethod("Arcen.AIW2.External.SystemText", "Write",
                nameof(SystemTextTranspiler), "单位系统提示");
            PatchTooltipMethod("Arcen.AIW2.External.Window_InGameHoverEntityInfo", "_WriteSystemInfo",
                nameof(InGameHoverSystemInfoTranspiler), "游戏内悬浮系统信息", 14);
            PatchTooltipMethod("Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo", "WriteSystemInfo",
                nameof(PrototypeSystemInfoTranspiler), "原型悬浮系统信息", 19);
            PatchTooltipMethod("Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo", "_GetTextForEntity",
                nameof(PrototypeEntityTextTranspiler), "原型悬浮单位说明", 14);
            PatchTooltipMethod("Arcen.AIW2.External.MarauderFactionBaseInfo", "GetMarauderStateForDisplay",
                nameof(MarauderStateTranspiler), "掠夺者状态面板", 1);
            PatchTooltipMethod("Arcen.AIW2.External.AIHunterFactionBaseInfo", "GetHunterFleetStateForDisplay",
                nameof(HunterStateTranspiler), "猎手状态面板", 1);
            PatchTooltipMethod("Arcen.AIW2.External.AIWardenFactionBaseInfo", "GetWardenFleetStateForDisplay",
                nameof(WardenStateTranspiler), "守卫状态面板", 1);
            PatchTooltipMethod("Arcen.AIW2.External.ZenithArchitraveFactionBaseInfo", "GetZenithArchitraveStateForDisplay",
                nameof(ZenithArchitraveStateTranspiler), "天顶额枋状态面板", 1);
            PatchTooltipMethod("Arcen.AIW2.External.Window_EnergyPopout", "GetColumnLabel",
                nameof(EnergyColumnLabelTranspiler), "能量面板列头");
            PatchTooltipMethod("Arcen.AIW2.External.Window_InGameSidebarOutguard", "GetExpectedSummonStrength",
                nameof(OutguardSummonTranspiler), "哨站召唤战力", 4);
            PatchTooltipMethod("Arcen.AIW2.External.Window_ResourceBar+tFactionResource3", "AppendPilgrimHistory",
                nameof(PilgrimHistoryTranspiler), "朝圣者历史", 3);
            PatchTooltipMethod("Arcen.AIW2.External.Window_ResourceBar+tNecromancerEsssence", "GetNecromancerAcquisitionHistory",
                nameof(NecromancerHistoryTranspiler), "死灵法师获取历史", 2);
            PatchTooltipMethod("Arcen.AIW2.External.Window_ResourceBar+tThreat", "ThreatWindow_FillText",
                nameof(ThreatWindowTranspiler), "威胁面板", 1);
        }

        private void PatchTooltipMethod(string typeName, string methodName, string transpilerName, string label,
            int parameterCount = 0)
        {
            Type type = Type.GetType(typeName + ", AIWarExternalCode");
            MethodInfo method = null;
            if (type != null)
            {
                if (parameterCount > 0)
                {
                    // Some tooltip methods have two overloads (one forwarding wrapper and the
                    // real implementation). AccessTools.Method(type, name) is ambiguous there,
                    // so select the real implementation by its parameter count.
                    foreach (MethodInfo candidate in type.GetMethods(
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance))
                    {
                        if (candidate.Name != methodName ||
                            candidate.GetParameters().Length != parameterCount)
                            continue;
                        if (method != null)
                        {
                            Log.LogError(label + "方法仍有多个同参数数量重载: " + typeName + "::" + methodName);
                            return;
                        }
                        method = candidate;
                    }
                }
                else
                {
                    method = AccessTools.Method(type, methodName);
                }
            }
            if (method == null)
            {
                Log.LogInfo(label + "方法未找到: " + typeName + "::" + methodName);
                return;
            }
            _harmony.Patch(method, transpiler: new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), transpilerName)));
            Log.LogInfo(label + "补丁已挂载: " + typeName + "::" + methodName);
        }
        private static void EnergyTabPostfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result) && EnergyTabMap.TryGetValue(__result, out string zh))
                __result = zh;
        }

        private static void EnergyColumnPostfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result) && EnergyColumnMap.TryGetValue(__result, out string zh))
                __result = zh;
        }

        private static void MetaPostfix(object __instance, object field)
        {
            if (__instance == null || field == null) return;
            string name = field.ToString();
            if (name != "Difficulty" && name != "MasterAIType") return;

            Type type = __instance.GetType();
            FieldInfo target = type.GetField(name == "Difficulty" ? "difficulty" : "masterAIType");
            if (target == null) return;
            string value = target.GetValue(__instance) as string;
            string cleaned = CleanDisplay(value);
            if (cleaned != value) target.SetValue(__instance, cleaned);
        }

        private static void HackingPostfix(ref string __result)
        {
            __result = CleanDisplay(__result);
            if (string.IsNullOrEmpty(__result)) return;
            __result = __result
                .Replace("AI response level for ", "AI 反应等级：")
                .Replace("Hacking points spent against this faction: ", "已对该派系投入的入侵点数：");
        }

        // ================== 数值趋势 / 快捷键 / 资源名 显示层 ==================
        // AddTrend 里的 " over " + 分钟数 + " min" 是运行时拼接，不是整句字面量，
        // 只能在这两个 AddTrend 方法上做方法级改写；不改任何数据键。
        private static IEnumerable<CodeInstruction> TrendTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("● steady", "● 稳定"),
                new LitRule(" over ", "，持续 "),
                new LitRule(" min", " 分钟"),
            });
        }

        private void PatchTrends()
        {
            PatchTooltipMethod("Arcen.AIW2.External.ThreatUISnapshot", "AddTrend",
                nameof(TrendTranspiler), "威胁趋势");
            PatchTooltipMethod("Arcen.AIW2.External.EnergyUISnapshot", "AddTrend",
                nameof(TrendTranspiler), "能量趋势");
        }

        // 舰队管理面板"快捷键"下拉项与悬浮说明里的 None（仅在显示方法内替换）
        private static IEnumerable<CodeInstruction> NoneToWuTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("None", "无"),
            });
        }

        private void PatchFleetKeybindNone()
        {
            PatchTooltipMethod("Arcen.AIW2.External.Window_FleetManagementSidebarPopout+DropdownOptionFleetKeybindIndexData",
                "GetOptionNameFromVolatile", nameof(NoneToWuTranspiler), "舰队快捷键项");
            PatchTooltipMethod("Arcen.AIW2.External.Window_FleetManagementSidebarPopout+tFleetKeybindHeader",
                "TooltipForFleetKeybind", nameof(NoneToWuTranspiler), "舰队快捷键说明");
        }

        // TextTerm.Science 的显示名走 ArcenExternalUIUtilities.Science，
        // 而那是 FixedTextFormatingStats 的 Name 字段（"Science" 字面量在 .cctor 里）。
        // 只改写读取显示名的属性，不动该字段本身：Style 查不到时自动回落到显式 hex/sprite，视觉不变。
        private static readonly System.Collections.Generic.Dictionary<string, string> ResourceNameMap =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Science", "科技" },
                { "AIPReduction", "AIP 削减" },
            };

        private static void ResourceNamePostfix(ref string __result)
        {
            if (!string.IsNullOrEmpty(__result) && ResourceNameMap.TryGetValue(__result, out string zh))
                __result = zh;
        }

        private void PatchResourceNames()
        {
            Type type = Type.GetType("Arcen.AIW2.External.FixedTextFormatingStats, AIWarExternalCode");
            PropertyInfo nameProp = type == null ? null : type.GetProperty("Name");
            MethodInfo getter = nameProp == null ? null : nameProp.GetGetMethod();
            if (getter == null)
            {
                Log.LogInfo("资源显示名属性未找到");
                return;
            }
            _harmony.Patch(getter, postfix: new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), nameof(ResourceNamePostfix))));
            Log.LogInfo("资源显示名补丁已挂载");
        }

        // ================== 舰队战力面板 / 资源差值 / 核心资源名 ==================
        // tSummary 把"Battle + 可选 最近/槽位 + 时间 + Dealt/Taken/Avoided + Kills/Losses"
        // 逐段拼接，标点与占位空格都是独立字面量，只有方法级改写才能连成顺读的中文。
        private static IEnumerable<CodeInstruction> FleetMetricsSummaryTranspiler(
            IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("Battle", "战斗"),
                new LitRule(" Recent", "（最近）"),
                new LitRule(", ", "，", 1),
                new LitRule(", ", "，", 2),
                new LitRule(", ", "，", 3),
                new LitRule(" battle", " 场战斗"),
                new LitRule(" battles", " 场战斗"),
                new LitRule(" fleet", " 个舰队"),
                new LitRule(" fleets", " 个舰队"),
                new LitRule("   Dealt ", "   造成 "),
                new LitRule("   Taken ", "   承受 "),
                new LitRule("   Avoided ", "   规避 "),
                new LitRule("\nKills ", "\n击杀 "),
                new LitRule("   Losses ", "   损失 "),
                new LitRule(" (", "（"),
                new LitRule("%)", "%）"),
                new LitRule(")", "）"),
                new LitRule(".", "。"),
            });
        }

        // 抬头右侧的快捷键提示："Click " + 按键 + " to toggle open and closed"
        private static IEnumerable<CodeInstruction> FleetMetricsHeaderTranspiler(
            IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("Click ", "点击 "),
                new LitRule(" to toggle open and closed", " 开关此面板"),
            });
        }

        // 战斗槽位标签：Slot 0 → "Now"，其余 "-N"。只在显示方法内改，槽位编号本身不动。
        private static IEnumerable<CodeInstruction> FleetBattleSlotTranspiler(
            IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("Now", "当前"),
            });
        }

        // 资源差值句：' 至 ' 改顺读，句末单独的 '.' 改中文句号（只在方法内，不全局翻标点）
        private static IEnumerable<CodeInstruction> ResourceDeltaTranspiler(
            IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule(" 至 ", " 提升到 "),
                new LitRule(".", "。"),
            });
        }

        private void PatchFleetMetricsPanel()
        {
            const string popout = "Arcen.AIW2.External.Window_FleetMetricsPopout";
            PatchTooltipMethod(popout + "+tSummary", "GetTextToShowFromVolatile",
                nameof(FleetMetricsSummaryTranspiler), "舰队战力摘要");
            PatchTooltipMethod(popout + "+tHeaderText", "GetTextToShowFromVolatile",
                nameof(FleetMetricsHeaderTranspiler), "舰队战力抬头");
            PatchTooltipMethod(popout, "GetBattleSlotLabel",
                nameof(FleetBattleSlotTranspiler), "舰队战斗槽位");
            PatchTooltipMethod("Arcen.AIW2.External.ShipListerUtils",
                "WriteTotalResourceDeltaForTechUpgradeOrDowngrade",
                nameof(ResourceDeltaTranspiler), "升级资源差值");
        }

        // 核心 DLL 的 Fleet/TechUpgrade::GetResourceNameNeededForNextLevelUp 直接返回
        // "Science" 字面量（这是 UI 资源标签，但同时也在 dll_key_strings 比较键表里，
        // 所以不能改核心 DLL 的字面量），只能在运行时对这两个方法做 ldstr 改写。
        private static IEnumerable<CodeInstruction> ScienceToTechTranspiler(
            IEnumerable<CodeInstruction> instructions)
        {
            return ApplyLitRules(instructions, new LitRule[]
            {
                new LitRule("Science", "科技"),
            });
        }

        private static Type FindCoreType(string fullName)
        {
            Type direct = Type.GetType(fullName + ", ArcenAIW2Core", false);
            if (direct != null) return direct;
            foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type found = asm.GetType(fullName, false);
                if (found != null) return found;
            }
            return null;
        }

        private void PatchCoreResourceNames()
        {
            HarmonyMethod transpiler = new HarmonyMethod(
                AccessTools.Method(typeof(OptionDisplayPlugin), nameof(ScienceToTechTranspiler)));
            foreach (string typeName in new[] { "Arcen.AIW2.Core.Fleet", "Arcen.AIW2.Core.TechUpgrade" })
            {
                Type type = FindCoreType(typeName);
                if (type == null)
                {
                    Log.LogInfo("核心类型未找到: " + typeName);
                    continue;
                }
                int count = 0;
                foreach (MethodInfo method in type.GetMethods(
                    BindingFlags.Public | BindingFlags.NonPublic |
                    BindingFlags.Instance | BindingFlags.Static))
                {
                    if (method.Name != "GetResourceNameNeededForNextLevelUp") continue;
                    _harmony.Patch(method, transpiler: transpiler);
                    count++;
                }
                Log.LogInfo("核心资源名补丁已挂载: " + typeName + " (" + count + " 个重载)");
            }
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
