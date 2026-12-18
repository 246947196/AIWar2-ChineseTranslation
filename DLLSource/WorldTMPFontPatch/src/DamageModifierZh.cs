using System;
using Arcen.AIW2.Core;
using Arcen.AIW2.External;
using Arcen.Universal;
using HarmonyLib;

namespace WorldTMPFontPatch
{
    /// <summary>
    /// 路线B试点：DamageModifier（伤害修正）整句中文转写器。
    ///
    /// 伤害修正是“碎片拼接”最典型的受害区：原版 DamageModifierText 把
    /// “如果目标 / 装甲 / 至少 / 100 / mm / 则上述武器造成 / 3 / x 伤害 / 对船体”
    /// 一段段 Add 进 buffer，词典无论怎么翻都会得到乱序怪句。
    /// 这里在句块方法入口直接按语义重写整句中文，覆盖全部 BasedOn / ComparisonType /
    /// AppliesTo / MultiplesOf / 上限分支；任何未识别枚举或异常都返回 false，
    /// 由原版英文逻辑照常执行，不做半吊子输出。
    /// </summary>
    internal static class DamageModifierZh
    {
        private const string LabelColor = "f25e1c";
        private const string ValueColor = "ffdf72";
        private static bool _logged;
        private static bool _tooltipPatched;
        private static bool _compactPatched;

        /// <summary>由插件 Update 在 AIWarExternalCode 加载完成后调用；返回是否两个挂点都已就绪。</summary>
        public static bool Init()
        {
            if (!_tooltipPatched)
            {
                try
                {
                    Harmony.CreateAndPatchAll(typeof(DamageModifierTooltipPatch));
                    _tooltipPatched = true;
                    BepInEx.Logging.Logger.CreateLogSource("DamageModifierZh").LogInfo("已挂载 WriteDamageModifierData 转写");
                }
                catch (Exception e)
                {
                    BepInEx.Logging.Logger.CreateLogSource("DamageModifierZh").LogWarning("WriteDamageModifierData 挂载失败: " + e.Message);
                }
            }
            if (!_compactPatched)
            {
                try
                {
                    Harmony.CreateAndPatchAll(typeof(DamageModifierCompactPatch));
                    _compactPatched = true;
                    BepInEx.Logging.Logger.CreateLogSource("DamageModifierZh").LogInfo("已挂载 AddCompactLine 转写");
                }
                catch (Exception e)
                {
                    BepInEx.Logging.Logger.CreateLogSource("DamageModifierZh").LogWarning("AddCompactLine 挂载失败: " + e.Message);
                }
            }
            return _tooltipPatched && _compactPatched;
        }

        internal static void LogOnce(string where, Exception e)
        {
            if (_logged) return;
            _logged = true;
            try { BepInEx.Logging.Logger.CreateLogSource("DamageModifierZh").LogWarning(where + " 转写异常，已回退原版: " + e); }
            catch { }
        }

        // ---------------- 公共小工具（与原版 DamageModifierText 口径一致） ----------------

        private static bool IsBonus(DamageModifier m, FInt multiplier)
        {
            if (m.ComparisonType == DamageModifierComparisonType.MultiplesOf)
                return m.IsForOutgoingDamage ? multiplier > FInt.One : multiplier <= FInt.One;
            return m.IsForOutgoingDamage ? multiplier >= FInt.One : multiplier < FInt.One;
        }

        private static bool IsKnownComparison(DamageModifierComparisonType c)
        {
            switch (c)
            {
                case DamageModifierComparisonType.LessThan:
                case DamageModifierComparisonType.GreaterThan:
                case DamageModifierComparisonType.AtMost:
                case DamageModifierComparisonType.AtLeast:
                case DamageModifierComparisonType.MultiplesOf:
                case DamageModifierComparisonType.Equals:
                case DamageModifierComparisonType.NotEquals:
                    return true;
                default:
                    return false;
            }
        }

        private static bool IsKnownAppliesTo(DamageModifierAppliesTo a)
        {
            return a == DamageModifierAppliesTo.Everything
                || a == DamageModifierAppliesTo.HullOnly
                || a == DamageModifierAppliesTo.PersonalShieldOnly
                || a == DamageModifierAppliesTo.AllShields;
        }

        private static string GetLabelZh(DamageModifier m, FInt multiplier)
        {
            bool bonus = IsBonus(m, multiplier);
            if (m.IsForOutgoingDamage) return bonus ? "攻击加成" : "攻击惩罚";
            return bonus ? "防御加成" : "防御惩罚";
        }

        private static string GetSubjectZh(DamageModifier m, bool bonus)
        {
            if (m.ComparisonRefersToMyself) return "若本舰";
            if (!m.IsForOutgoingDamage && !bonus) return "若攻击方";
            return "若目标";
        }

        private static string GetConditionZh(DamageModifier m)
        {
            switch (m.BasedOn)
            {
                case DamageModifierBasedOn.MaxHull: return "的最大船体值";
                case DamageModifierBasedOn.CurrentHullPercentage:
                case DamageModifierBasedOn.MyCurrentHullPercentage: return "的当前船体值";
                case DamageModifierBasedOn.TargetHullPercentageMissing:
                case DamageModifierBasedOn.MyHullPercentageMissing: return "已损失的船体";
                case DamageModifierBasedOn.MaxPersonalShield: return "的最大个人护盾值";
                case DamageModifierBasedOn.CurrentPersonalShieldPercentage:
                case DamageModifierBasedOn.MyCurrentPersonalShieldPercentage: return "的当前个人护盾值";
                case DamageModifierBasedOn.TargetShieldPercentageMissing:
                case DamageModifierBasedOn.MyShieldPercentageMissing: return "已损失的个人护盾";
                case DamageModifierBasedOn.MaxBubbleForcefield: return "的最大护盾罩强度";
                case DamageModifierBasedOn.CurrentSpeedIfMoving: return "的当前移动速度";
                case DamageModifierBasedOn.Armor_mm: return "的装甲值";
                case DamageModifierBasedOn.EnergyUsage: return "的能量消耗";
                case DamageModifierBasedOn.Albedo: return "的反照率";
                case DamageModifierBasedOn.Mass_tX: return "的质量";
                case DamageModifierBasedOn.Engine_gx: return "的引擎功率";
                case DamageModifierBasedOn.TargetTimeAtPlanet:
                case DamageModifierBasedOn.MyTimeAtPlanet: return "已在该星球停留的时间";
                case DamageModifierBasedOn.TargetMobility:
                case DamageModifierBasedOn.TargetIsDrone: return "的类型";
                case DamageModifierBasedOn.FactionNetEnergy: return "阵营净能量";
                case DamageModifierBasedOn.AttackDistance: return "距离本舰";
                default: return null;
            }
        }

        private static string GetComparisonZh(DamageModifier m)
        {
            switch (m.ComparisonType)
            {
                case DamageModifierComparisonType.LessThan: return "小于";
                case DamageModifierComparisonType.GreaterThan: return "大于";
                case DamageModifierComparisonType.AtMost: return "不超过";
                case DamageModifierComparisonType.AtLeast: return "至少";
                case DamageModifierComparisonType.MultiplesOf: return "每";
                case DamageModifierComparisonType.Equals:
                    return (m.BasedOn == DamageModifierBasedOn.TargetMobility || m.BasedOn == DamageModifierBasedOn.TargetIsDrone) ? "是" : "恰好为";
                case DamageModifierComparisonType.NotEquals: return "不等于";
                default: return null;
            }
        }

        private static string GetValueUnitZh(DamageModifier m)
        {
            switch (m.BasedOn)
            {
                case DamageModifierBasedOn.CurrentHullPercentage:
                case DamageModifierBasedOn.CurrentPersonalShieldPercentage:
                case DamageModifierBasedOn.MyCurrentHullPercentage:
                case DamageModifierBasedOn.MyCurrentPersonalShieldPercentage:
                case DamageModifierBasedOn.TargetShieldPercentageMissing:
                case DamageModifierBasedOn.MyShieldPercentageMissing:
                case DamageModifierBasedOn.TargetHullPercentageMissing:
                case DamageModifierBasedOn.MyHullPercentageMissing:
                    return "%";
                case DamageModifierBasedOn.Armor_mm: return "mm";
                case DamageModifierBasedOn.Mass_tX: return " tX";
                case DamageModifierBasedOn.Engine_gx: return " gx";
                case DamageModifierBasedOn.MyTimeAtPlanet:
                case DamageModifierBasedOn.TargetTimeAtPlanet:
                    return " 秒";
                default:
                    return "";
            }
        }

        private static void AddComparedNumber(ArcenCharacterBufferBase buffer, DamageModifier m)
        {
            if (m.UsesInt)
                buffer.AddNumberMoreReadable(m.ComparedToInt);
            else
                buffer.Add(m.ComparedToFInt.ReadableString);
        }

        private static void AddComparedValue(ArcenCharacterBufferBase buffer, DamageModifier m)
        {
            if (m.BasedOn == DamageModifierBasedOn.TargetMobility)
                buffer.Add(m.ComparedToInt > 0 ? "移动" : "固定");
            else if (m.BasedOn == DamageModifierBasedOn.TargetIsDrone)
                buffer.Add(m.ComparedToInt > 0 ? "无人机" : "非无人机");
            else
                AddComparedNumber(buffer, m);
        }

        private static bool GetMultiplesPhraseZh(DamageModifier m, out string unitZh, out string phraseZh)
        {
            bool outgoing = m.IsForOutgoingDamage;
            unitZh = "";
            phraseZh = null;
            switch (m.BasedOn)
            {
                case DamageModifierBasedOn.MaxHull:
                    phraseZh = outgoing ? "点目标的最大船体值" : "点本舰的最大船体值";
                    return true;
                case DamageModifierBasedOn.MaxPersonalShield:
                    phraseZh = outgoing ? "点目标的最大个人护盾值" : "点本舰的最大个人护盾值";
                    return true;
                case DamageModifierBasedOn.MaxBubbleForcefield:
                    phraseZh = outgoing ? "点目标的最大护盾罩强度" : "点本舰的最大护盾罩强度";
                    return true;
                case DamageModifierBasedOn.CurrentHullPercentage:
                    unitZh = "%";
                    phraseZh = outgoing ? " 目标剩余的船体" : " 本舰剩余的船体";
                    return true;
                case DamageModifierBasedOn.CurrentPersonalShieldPercentage:
                    unitZh = "%";
                    phraseZh = outgoing ? " 目标剩余的个人护盾" : " 本舰剩余的个人护盾";
                    return true;
                case DamageModifierBasedOn.MyCurrentHullPercentage:
                    unitZh = "%";
                    phraseZh = " 本舰剩余的船体";
                    return true;
                case DamageModifierBasedOn.MyCurrentPersonalShieldPercentage:
                    unitZh = "%";
                    phraseZh = " 本舰剩余的个人护盾";
                    return true;
                case DamageModifierBasedOn.AttackDistance:
                    phraseZh = outgoing ? "点射程（目标与本舰的距离）" : "点射程（本舰与攻击方的距离）";
                    return true;
                case DamageModifierBasedOn.CurrentSpeedIfMoving:
                    phraseZh = outgoing ? "点目标当前移动速度" : "点本舰当前移动速度";
                    return true;
                case DamageModifierBasedOn.Armor_mm:
                    unitZh = "mm";
                    phraseZh = outgoing ? " 目标装甲" : " 本舰装甲";
                    return true;
                case DamageModifierBasedOn.EnergyUsage:
                    unitZh = " GW";
                    phraseZh = outgoing ? " 目标能量消耗" : " 本舰能量消耗";
                    return true;
                case DamageModifierBasedOn.Albedo:
                    phraseZh = outgoing ? "点目标反照率" : "点本舰反照率";
                    return true;
                case DamageModifierBasedOn.Mass_tX:
                    unitZh = " tX";
                    phraseZh = outgoing ? " 目标质量" : " 本舰质量";
                    return true;
                case DamageModifierBasedOn.Engine_gx:
                    unitZh = " gx";
                    phraseZh = outgoing ? " 目标引擎功率" : " 本舰引擎功率";
                    return true;
                case DamageModifierBasedOn.MyTimeAtPlanet:
                    unitZh = " 秒";
                    phraseZh = " 本舰在该星球的停留时间";
                    return true;
                case DamageModifierBasedOn.TargetTimeAtPlanet:
                    unitZh = " 秒";
                    phraseZh = " 目标在该星球的停留时间";
                    return true;
                case DamageModifierBasedOn.TargetHullPercentageMissing:
                    unitZh = "%";
                    phraseZh = " 目标已损失的船体";
                    return true;
                case DamageModifierBasedOn.MyHullPercentageMissing:
                    unitZh = "%";
                    phraseZh = " 本舰已损失的船体";
                    return true;
                case DamageModifierBasedOn.TargetShieldPercentageMissing:
                    unitZh = "%";
                    phraseZh = " 目标已损失的个人护盾";
                    return true;
                case DamageModifierBasedOn.MyShieldPercentageMissing:
                    unitZh = "%";
                    phraseZh = " 本舰已损失的个人护盾";
                    return true;
                case DamageModifierBasedOn.FactionNetEnergy:
                    phraseZh = "点本阵营净能量";
                    return true;
                default:
                    return false;
            }
        }

        private static void AppendAppliesToZh(ArcenCharacterBufferBase buffer, DamageModifier m,
            EntitySystemTypeData.MarkLevelStats stats, bool compact)
        {
            bool bubble = m.BasedOn == DamageModifierBasedOn.MaxBubbleForcefield;
            bool bypass = stats != null && stats.PercentDamageBypassesPersonalShields > FInt.Zero;
            switch (m.AppliesTo)
            {
                case DamageModifierAppliesTo.Everything:
                    return;
                case DamageModifierAppliesTo.PersonalShieldOnly:
                    if (compact) buffer.Add(bubble ? "（仅护盾罩）" : "（仅个人护盾）");
                    else buffer.Add(bubble ? "（仅作用于护盾罩）" : "（仅作用于个人护盾）");
                    return;
                case DamageModifierAppliesTo.HullOnly:
                    if (compact) buffer.Add("（仅船体）");
                    else buffer.Add(bypass ? "（仅作用于船体）" : "（仅作用于船体，假设护盾已失效）");
                    return;
                case DamageModifierAppliesTo.AllShields:
                    if (compact) buffer.Add(bubble ? "（仅护盾罩）" : "（仅护盾）");
                    else buffer.Add(bubble ? "（仅作用于护盾罩）" : "（仅作用于护盾：个人护盾或护盾罩）");
                    return;
            }
        }

        // ---------------- 1) 完整说明句（悬停/检视面板） ----------------

        internal static bool WriteFull(ArcenCharacterBufferBase buffer, byte markLevel, DamageModifier m,
            EntitySystemTypeData.MarkLevelStats stats)
        {
            if (buffer == null || m == null) return false;
            if (m.MultiplierForMark == null || markLevel < 0 || markLevel >= m.MultiplierForMark.Length) return false;
            if (!IsKnownComparison(m.ComparisonType) || !IsKnownAppliesTo(m.AppliesTo)) return false;
            string probe = GetConditionZh(m);
            if (probe == null) return false;

            FInt multiplier = m.MultiplierForMark[markLevel];
            bool fullDetail = EntityText.Detail >= TooltipDetail.Full;
            bool bonus = IsBonus(m, multiplier);

            buffer.Add("<color=#").Add(LabelColor).Add(">").Add(GetLabelZh(m, multiplier)).Add("</color>：");

            if (m.ComparisonType == DamageModifierComparisonType.MultiplesOf)
            {
                string unitZh, phraseZh;
                if (!GetMultiplesPhraseZh(m, out unitZh, out phraseZh)) return false;
                buffer.Add("每<color=#").Add(ValueColor).Add(">");
                AddComparedNumber(buffer, m);
                buffer.Add(unitZh).Add("</color>").Add(phraseZh).Add("，");
                if (m.IsForOutgoingDamage)
                    buffer.Add(m.MultiplierIsAdditive ? "额外造成 <color=#" : "造成 <color=#");
                else
                    buffer.Add(m.MultiplierIsAdditive ? "本舰额外受到 <color=#" : "本舰受到 <color=#");
                buffer.Add(ValueColor).Add(">").Add(multiplier.ReadableString).Add("x</color> 伤害");
                AppendAppliesToZh(buffer, m, stats, false);
                if (m.MaxMultiplier != int.MaxValue)
                {
                    buffer.Add(m.MultiplierIsAdditive ? "，最多额外 +" : "，最多 ").Add(m.MaxMultiplier).Add("x");
                }
                buffer.Add("。  ");
                return true;
            }

            // 普通句式
            buffer.Add(GetSubjectZh(m, bonus));
            if (m.BasedOn == DamageModifierBasedOn.AttackDistance)
                buffer.Add(m.ComparisonRefersToMyself ? "距离攻击方" : "距离本舰");
            else
                buffer.Add(probe);
            string comp = GetComparisonZh(m);
            if (comp == null) return false;
            buffer.Add(" ").Add(comp).Add(" <color=#").Add(ValueColor).Add(">");
            AddComparedValue(buffer, m);
            buffer.Add(GetValueUnitZh(m)).Add("</color>");
            if (fullDetail)
            {
                if (m.IsForOutgoingDamage)
                    buffer.Add("，则上述武器对目标造成 <color=#").Add(ValueColor).Add(">").Add(multiplier.ReadableString).Add("x</color> 伤害");
                else
                    buffer.Add("，则攻击方对本舰造成 <color=#").Add(ValueColor).Add(">").Add(multiplier.ReadableString).Add("x</color> 伤害");
            }
            else
            {
                if (m.IsForOutgoingDamage)
                    buffer.Add("，造成 <color=#").Add(ValueColor).Add(">").Add(multiplier.ReadableString).Add("x</color> 伤害");
                else
                    buffer.Add("，本舰受到 <color=#").Add(ValueColor).Add(">").Add(multiplier.ReadableString).Add("x</color> 伤害");
            }
            if (m.BasedOn == DamageModifierBasedOn.FactionNetEnergy)
                buffer.Add("（每个倍数独立生效）");
            AppendAppliesToZh(buffer, m, stats, false);
            buffer.Add("。  ");
            return true;
        }

        // ---------------- 2) 紧凑单行（战力/R 面板） ----------------

        internal static bool WriteCompact(ArcenCharacterBufferBase buffer, DamageModifier m, string multiplierText)
        {
            if (buffer == null || m == null) return false;
            if (!IsKnownComparison(m.ComparisonType) || !IsKnownAppliesTo(m.AppliesTo)) return false;
            string probe = GetConditionZh(m);
            if (probe == null) return false;

            if (m.ComparisonType == DamageModifierComparisonType.MultiplesOf)
            {
                string unitZh, phraseZh;
                if (!GetMultiplesPhraseZh(m, out unitZh, out phraseZh)) return false;
                buffer.Add("<color=#").Add(ValueColor).Add(">").Add(multiplierText)
                      .Add(m.MultiplierIsAdditive ? "x 额外" : "x").Add("</color>：每");
                AddComparedNumber(buffer, m);
                buffer.Add(unitZh).Add(phraseZh);
                AppendAppliesToZh(buffer, m, null, true);
                if (m.MaxMultiplier != int.MaxValue)
                {
                    if (m.MultiplierIsAdditive)
                        buffer.Add("，最多额外 +").Add(m.MaxMultiplier).Add("x");
                    else
                        buffer.Add("，最多 ").Add(m.MaxMultiplier).Add("x");
                }
                return true;
            }

            buffer.Add("<color=#").Add(ValueColor).Add(">").Add(multiplierText).Add("x</color>：");
            if (m.BasedOn == DamageModifierBasedOn.FactionNetEnergy)
            {
                buffer.Add("若本阵营净能量");
            }
            else
            {
                buffer.Add(m.ComparisonRefersToMyself ? "若本舰" : "若目标");
                if (m.BasedOn == DamageModifierBasedOn.AttackDistance)
                    buffer.Add(m.ComparisonRefersToMyself ? "距离攻击方" : "距离本舰");
                else
                    buffer.Add(probe);
            }
            string comp = GetComparisonZh(m);
            if (comp == null) return false;
            buffer.Add(" ").Add(comp).Add(" ");
            AddComparedValue(buffer, m);
            buffer.Add(GetValueUnitZh(m));
            AppendAppliesToZh(buffer, m, null, true);
            return true;
        }
    }

    [HarmonyPatch(typeof(Window_PrototypeInGameHoverEntityInfo), "WriteDamageModifierData")]
    internal static class DamageModifierTooltipPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(ArcenCharacterBufferBase __0, byte __1, DamageModifier __2,
            EntitySystemTypeData.MarkLevelStats __3)
        {
            try
            {
                if (DamageModifierZh.WriteFull(__0, __1, __2, __3)) return false;
            }
            catch (Exception e) { DamageModifierZh.LogOnce("WriteDamageModifierData", e); }
            return true;
        }
    }

    [HarmonyPatch(typeof(DamageModifierText), "AddCompactLine")]
    internal static class DamageModifierCompactPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(ArcenCharacterBufferBase __0, DamageModifier __1, string __2)
        {
            try
            {
                if (DamageModifierZh.WriteCompact(__0, __1, __2)) return false;
            }
            catch (Exception e) { DamageModifierZh.LogOnce("AddCompactLine", e); }
            return true;
        }
    }
}