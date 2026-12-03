# Tooltip p3 · Window_InGameHoverEntityInfo 汉化审计报告

- 仓库：`AIWar2_ChineseTranslation`
- 现役源码：`CodeExternal\AIWarExternalCode\src\UIs\InGamePassiveDisplay\Window_InGameHoverEntityInfo.cs`（对应游戏 6.011；未采用仓库内 `DLLSource` 旧分叉）
- 输入清单：`audit\_dump\p3_hover_entity_info.tsv`，共 **64** 条
- 译表产出：`tools\ilpatch\manual_zh.AIWarExternalCode.tp3.tsv`（UTF-8 无 BOM、LF、每行单 Tab、无表头注释）

## 一、摘要

| 分类 | 条数 | 说明 |
|---|---:|---|
| 本片新译（收录进 tp3.tsv） | 11 | 玩家悬浮提示中可读的说明 / 状态 / 标签及其前后缀、中缀 |
| 不翻 · 调试诊断分支 | 41 | `showDebugInfoInTooltip` / `Debug_*` 设置 / ERROR 块 / null 回退 / 调试列表碎片 |
| 不翻 · 纯排版与单位代号碎片 | 10 | 标签括号收尾、倍率/单位缩写（`x`、`DPS`、`gx`、`tX`）、保留词 AIP |
| 存疑 | 1 | `None` 空列表回退，措辞待主控定夺 |
| 已由其他分片译出（去重剔除） | 1 | `Cloaking` 已在 `manual_zh.AIWarExternalCode.tp1.tsv` 译「隐形」，不重复收录 |

校验口径：`Scourge→天灾`、`Renegade→叛军`、`Hunters→猎人`、`Warden→守卫舰队`、`AIP→AIP`。本片清单内未出现 Scourge / Renegade / Warden。

## 二、已译表（11 条）

| # | 行号 | 原文（literal） | 译文 | 拼接依据 |
|---:|---:|---|---|---|
| 1 | 3301 | ` for the first 5 seconds after going through a wormhole or spawning  ` | ` 在通过虫洞或生成后的最初 5 秒内  ` | 前缀 `<color=#f25e1c>RAPID DEPLOYMENT</color>: This unit has a speed multiplier of `（DLL 内已译「快速部署：此单位在通过虫洞或生成后前5秒内拥有」）+ 数值 + 本后缀。 |
| 2 | 3417 | ` hops.  ` | ` 跳。  ` | 前缀 `: Watches all planets within `（tp1 已译「: 监视 」）+ 数值（>1）+ 本后缀；hop 沿用既有惯例「跳」。 |
| 3 | 3419 | ` hop.  ` | ` 跳。  ` | 同上，单数分支。 |
| 4 | 3471 | `The number of turrets and other defensive options added by ` | `由 所增加的炮塔及其他防御设施数量 ` | 本前缀 + addedBy（TSSes / ODSSes / GCAs）+ ` is ` + 数值 + `%` + 后置说明句。 |
| 5 | 4804 | `This ship will leave the threatfleet and join the Hunters after ` | `本舰将在 ` | 本前缀 + 数值 + 已译后缀「 秒的待机攻击时间后离开威胁舰队加入猎手，或在经过 」+ 数值 +「 秒的存在时间后离开。」。动作语义由后缀承载，前缀仅领起数字。 |
| 6 | 5601 | `Decollision Detour To: ` | `去碰撞绕行目标： ` | 调试开关块内的防撞绕行目标行（口径明确列入翻）；后接坐标 `X,Y`。 |
| 7 | 6158 | ` Lasts Until Dist:</color> ` | ` 持续至距离:</color> ` | `<pos=40><color=#aaaaaa>LOD` + 序号 + 本后缀 + 距离值（口径明确列入翻）；`</color>` 保留。 |
| 8 | 6453 | `Drags an enemy into the Apsu for ` | `将敌人拉入阿普苏，持续 ` | 本前缀 + 秒数 + 第 9 条中缀。Apsu 沿用既有译名「阿普苏」。 |
| 9 | 6455 | `s when it strikes the hull of a target with no personal shields left that uses less than ` | `秒；击中已无个人护盾、能量消耗低于 的目标船体时 ` | 秒数 + 本后缀 + 能量值 + ` energy.  `。 |
| 10 | 6473 | `s when it strikes a target that uses less than ` | `秒；击中能量消耗低于 的目标时 ` | 秒数 + 本后缀 + 能量值 + ` energy.  `。 |
| 11 | 6710 | `damage` | `伤害` | AOE 描述：`…targets with ` +（有倍率分支为 `% damage`，无倍率分支为本词）+ ` divided evenly…`；相邻后缀 6711 在 DLL 内已译「 平均分摊，每束最大伤害 …」。 |

## 三、不翻表（51 条）

### 3.1 调试 / 诊断分支（41 条）

| 行号 | 原文（literal） | 不翻理由 |
|---:|---|---|
| 496 | `null relatedEntityData` | 实体类型为空的提前返回分支。 |
| 501 | `relatedEntityData not a ship` | 类型不符的提前返回分支。 |
| 928 | ` FLEET-` | `Debug_WriteFleetIDInTooltips` 调试开关下的舰队 ID 前缀。 |
| 4660 | `\n- ShouldNotBeConsideredAsThreatToHumanTeam: ` | `showDebugInfoInTooltip` 调试块内字段（口径明确）。 |
| 4661 | `\n- Orders.BehaviorRelatedFaction (index ` | 调试块内行为派系索引（口径明确）。 |
| 4668 | ` (type: ` | 调试块内派系类型括注。 |
| 4671 | `\n- Fireteam (id ` | 调试块内火力队 ID（口径明确）。 |
| 4677 | `(null team)` | 调试块内空火力队回退。 |
| 4680 | `\n - Required Target:` | 调试块内需求目标标题。 |
| 4683 | `(inactive) ` | 调试块内未激活标注（口径明确）。 |
| 4685 | `\n   - AgainstFaction: ` | 调试块内针对派系字段。 |
| 4688 | `null` | 调试块内空值回退。 |
| 4693 | `\n   - AgainstFactionAllegiance: ` | 调试块内派系效忠字段。 |
| 4694 | `\n   - RequiredTag: ` | 调试块内需求标签字段。 |
| 4695 | `\n   - AgainstGameEntity: ` | 调试块内针对实体字段。 |
| 4702 | ` faction ` | 调试块内派系拼接碎片。 |
| 4761 | ` against ` | 位于 4719 行 `showDebugInfoInTooltip` 块内，威胁目标派系拼接。 |
| 4772 | `: players` | 同上块内派系为空时的兜底显示。 |
| 5110 | ` instead of planet being viewed.</color>  ` | 5093 行调试 ERROR 检查块内行星不符报错后缀。 |
| 5128 | `[null flow]` | 同调试块内金属流空回退占位标记。 |
| 5627 | `targetPriorityList for ` | 武器目标优先级调试列表（口径明确）。 |
| 5630 | `targetPriorityList is empty!` | 同上调试列表空提示。 |
| 5634 | `targetPriorityList.Count: ` | 同上调试列表计数。 |
| 5644 | ` (Planet: ` | 同上调试列表内行星括注碎片。 |
| 5652 | `Squad Faction ReasonCode: ` | 调试原因码输出（口径明确）。 |
| 5653 | `\nSquad Planet ReasonCode: ` | 调试原因码输出。 |
| 5654 | `\nSquad Fleet Squad Fleet ReasonCode List: ` | 调试原因码输出。 |
| 5655 | `\nSquad Pool status history: ` | 调试池状态历史输出。 |
| 5681 | `Autotargeting Per Weapon (` | 逐武器自动目标调试段（口径明确）。 |
| 5723 | ` (In Range)` | 逐武器调试列表内「射程内」碎片。 |
| 5729 | `, etc.` | 同上列表省略碎片。 |
| 5732 | ` (None In Range)` | 同上列表「无射程内目标」碎片。 |
| 5909 | `Current ship coordinates: ` | `Debug_ShowShipCoordinates` 调试开关（口径明确）。 |
| 5911 | ` No Guarding Offsets.` | 同调试坐标块内无守卫偏移提示。 |
| 5913 | ` The first of ` | 同调试坐标块内偏移列表前缀。 |
| 5913 | ` offsets is ` | 同调试坐标块内偏移列表中缀。 |
| 6124 | `No planet related to this ship?  ` | `Debug_ShowLODInfoInShipTooltips` 调试块内空行星回退。 |
| 6145 | `\n<pos=40>LODDistancesFromVis Not Set For Some Reason!` | LOD 调试块内未设置报错（口径明确）。 |
| 6149 | `\n<pos=40>LODMeshesFromVis Not Set For Some Reason!` | 同上 LOD 调试报错。 |
| 7862 | `foundProtectorButCouldNotHitDueToFiniteHitCountAOE` | 伤害免疫原因调试标识符（口径明确）。 |
| 7979 | ` (dist ` | `Debug_Tooltip` 开关下金属流接收方距离调试碎片。 |

### 3.2 纯排版 / 单位代号碎片（10 条）

| 行号 | 原文（literal） | 不翻理由 |
|---:|---|---|
| 457 | `.</color>  ` | 句号 + 关色标签 + 排版空格的收尾碎片，无英文实词。 |
| 723 | `" color="#` | `<sprite=…>` 图标属性拼接碎片。 |
| 2913 | `x</color> ` | 倍率单位后缀（口径明确列 `x</color>` 为碎片）。 |
| 3175 | `)</color>` | 闭括号 + 关色标签碎片。 |
| 4113 | `.</color>\n` | 句号 + 关色 + 换行收尾碎片。 |
| 4224 | ` AIP</color>.  ` | AIP 按口径保留；片段内无其他英文实词，标签与标点原样保留。 |
| 6312 | ` DPS, ` | DPS 为单位缩写；DLL 内同类数字后缀 ` DPS`、` DPS至`、`当前 DPS：` 均保留拉丁写法，故此处不译。 |
| 7009 | ` gx</color>` | 引擎功率单位代号后缀（gx），属技术代号，保留。 |
| 7029 | ` gx</color>.  ` | 同上，句号与排版空格保留。 |
| 7060 | ` tX</color>.  ` | 质量单位代号后缀（tX），属技术代号，保留。 |

## 四、存疑表（1 条）

| 行号 | 原文（literal） | 情况说明 | 候选译法 |
|---:|---|---|---|
| 8319 | `None` | 弱点 / 克制倍率列表在无任何条目时的空回退。相近先例：`None visible.` → 「无可见目标。」；裸 `None` 在本面板是否需要更完整措辞，请主控定夺。 | 拟译「无」。 |

## 五、需要语序调整的条目

1. **3471（防御设施数量前缀）**：英文为后置定语 `The number of … added by X`，中文调整为「由 X 所增加的……数量」；X（TSSes/ODSSes/GCAs）夹在前缀与数量之间，译文按此切分，前缀尾保留一个空格接 X。
2. **6455 / 6473（状态物质中缀）**：英文时间状语后置「N s when it strikes a target …」，中文前置为「N 秒；击中……能量消耗低于 M 的目标（船体）时」；`s` 复数后缀并入中文「秒」，译文首字符不再保留英文前导空格，后缀尾空格按原文保留。
3. **4804（威胁舰队转猎人前缀）**：英文「leave the threatfleet and join the Hunters after Ns」的动作部分，在 DLL 既有后缀译文中已承载（「离开威胁舰队加入猎手」）；前缀若再译出派系名会造成中文重复，故前缀仅译「本舰将在 」领起数字。
4. **3301（快速部署后缀）**：前缀既有译文已含「前 5 秒内」时间条件，本后缀语义与之重复；中文装配时略显叠床架屋，若主控要求精简，可考虑将本后缀置空，此处先按原意直译保留。

## 六、校验记录

- **DLL 原文核验**：用 `tools\ilpatch\bin\ilpatch.exe dump-ldstr` 全量导出 `DLLBin\AIWarExternalCode.dll` 共 18846 条唯一 ldstr；64 条清单逐条精确匹配，均仍在 DLL 中且为英文（无一条已被汉化）。
- **译文自查**：11 条译文均无 `{0}` 类占位符；标签数量与原文一致（仅 6158 保留一对 `</color>`）；前导 / 尾随空格逐条比对一致；`%`、`x`、`+`、`/`、`:` 等符号标签未丢失。
- **去重比对**：与 `manual_zh.AIWarExternalCode.tsv`、`manual_zh.AIWarExternalDeepProcessingCode.tsv`、`manual_zh.AIWarExternalVisualizationCode.tsv`、`manual_zh.tsv` 及 `manual_zh.AIWarExternalCode.tp1.tsv` 全量键值比对，本片 11 条新译键无重复；`Cloaking` 命中 tp1 既有译文（`隐形`），已从本片剔除，未重复收录。
- **译名备注**：既有 DLL 译文中 Hunters 多作「猎手 / 猎手舰队」，本片口径要求「猎人」；4804 前缀刻意不出现派系名以规避与既有后缀「猎手」的字面冲突。全仓 Hunters 译名是否统一，请主控后续裁定。

## 七、边界遵守

未修改任何 `.cs` 源码；未改动 DLL；未执行 patch / deploy / build；未做 git 提交；未启动游戏。
