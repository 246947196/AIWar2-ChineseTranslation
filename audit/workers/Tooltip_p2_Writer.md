# 单位提示译 2 — EntityText.Writer 分片审计报告

- 输入：`audit/_dump/p2_entitytext_writer.tsv`，共 28 条
- 现役源码：`CodeExternal/AIWarExternalCode/src/EntityText/EntityText.Writer.cs`（对应游戏 6.011；未采用仓库内 `DLLSource` 7 月旧分叉）
- 现役 DLL：`DLLBin/AIWarExternalCode.dll`
- 译文文件：`tools/ilpatch/manual_zh.AIWarExternalCode.tp2.tsv`（7 条）
- 范围：仅处理单位悬浮提示链路中本片的英文残留；未改 .cs、未改 DLL、未跑 patch/deploy/build、未提交 git、未开游戏。

## 摘要

| 已译 | 确认不翻 | 存疑 | 合计 |
|------|----------|------|------|
| 7 | 19 | 2 | 28 |

## 已译表

| 原文 | 译文 | source 行号 | 依据（拼句方式 / 断句理由） |
|------|------|-------------|------------------------------|
| `Part of an Exostrike against ` | 隶属于星系外打击，进攻 | EntityText.Writer.cs:1472 | 外击/星系外打击目标行前缀，后接目标舰船名或行星名，再接 `" on "` + 行星 + `"."`。Exostrike 沿用 p1 已落盘口径「星系外打击」（p1：`Exo/Raid Engine: Spawns waves and exo strikes` → 星系外/突袭引擎：生成波次与星系外打击）。保留尾随空格；语序限制见末节第 1 条。 |
| ` Lasts Until Dist:</color> ` |  持续至距离：</color>  | EntityText.Writer.cs:1554 | LOD 状态行中缀：前接 `<pos=40><color=#aaaaaa>LOD` + 等级数字，后接距离值。`</color>` 闭合标签原样保留，前导/尾随空格原样保留。该行由 `Debug_ShowLODInfoInShipTooltips` 开关控制，按任务口径列入带标签状态行待译。 |
| `Construct Fleet` | 舰队建造 | EntityText.Writer.cs:5045 | `WriteSupportMetalFlows` 金属流行标签（目的 `FactoryConstructionForPlayerMobileFleets`：工厂建造舰队单位）；拼接为「标签 + 空格 + 数值 + `/秒`」。同方法相邻行 `Repair Hull/Shields/Engines` 已译「修复船体/护盾/引擎」，标签取名词短语风格。 |
| `Construction` | 协助建造 | EntityText.Writer.cs:5060 | 金属流标签（目的 `AssistSelfConstruction`：协助他舰自行建造）；与下一行 `Factory Construction` 靠措辞区分，见末节第 3 条。 |
| `Factory Construction` | 协助工厂建造 | EntityText.Writer.cs:5076 | 金属流标签（目的 `AssistFactoryConstruction`：协助工厂建造）；对应 Attr.cs `Assist Factory`、Popout 友好名 `Engineer Factory Assistance`。 |
| `Claim Neutrals` | 认领中立单位 | EntityText.Writer.cs:5093 | 金属流标签（目的 `ClaimingNeutrals`）；claim 既定译法「认领」（既有字典 `认领舰队旗舰`），neutral 既定译法「中立」。 |
| `Rebuild Remains` | 重建残骸 | EntityText.Writer.cs:5110 | 金属流标签（目的 `RebuildingRemains`）；remains 既定译法「残骸」（TM `wreckage / debris` → 残骸），重建动词同既有字典 `must rebuild them` → 必须重建。 |

## 确认不翻表

| 原文 | 行号 | 原因 |
|------|------|------|
| `null relatedEntityData` | 168 | `Write` 入口诊断兜底，`relatedEntityData` 为空时直接返回；规则明确不翻。 |
| `relatedEntityData not a ship` | 174 | 同上，诊断兜底分支；规则明确不翻。 |
| `FLEET-` | 1324 | 调试实体 ID 行内部前缀（与 `ID-`、`{`、`}` 同类），规则明确不翻。 |
| `Against ` | 1371 | 现役源码中位于 `//` 单行注释内，未编译进本片方法。DLL 中独立 `Against ` 字面量归属 `Fireteam::GetSpecificationForDisplay` 等其他方法（ctx 0024/0064/008F），另案处理，不在本片范围。 |
| ` No Guarding Offsets.` | 1498 | Writer.cs 当前源码位于 `/* */` 块注释（1490–1502）内。DLL 中同名字面量实际归属 `Window_InGameHoverEntityInfo::_GetTextForEntity` 与 `Window_PrototypeInGameHoverEntityInfo::_GetTextForEntity`（p3/p4 范围），由对应分片定夺；本片不写键。 |
| ` The first of ` | 1500 | 同上，注释块内；DLL 同名中缀归属 p3/p4 方法。 |
| ` offsets is ` | 1500 | 同上，注释块内；DLL 同名中缀归属 p3/p4 方法。 |
| `No InstancedRenderer on this ship` | 1513 | LOD 调试诊断兜底串；规则明确不翻。 |
| `No planet related to this ship?` | 1518 | 诊断分支问句（LOD 信息行内星球归属校验失败兜底），规则明确不翻；虽为英文问句，普通玩家正常路径不可见。 |
| `)</color>` | 1558 | 纯排版碎片：右括号 + `</color>` 颜色闭合，无可译文字。 |
| ` <size=50%>Mk</size>` | 2516 | 仅含技术型号代号缩写 `Mk`（Mark 等级），按既定口径保留 Mk；`<size=50%></size>` 标签原样保留，无其他人话。 |
| `Normal` | 2857 | 现役源码位于 `#if false` … `#endif` 编译排除块（Writer.cs 2822–2987），DLL 内 `EntityTextWriter::Write` 不含此 ldstr；且 `Normal` 列入 `dll_key_strings.txt` 安全键。DLL 裸词归属 `FactionCustomFieldExtensions` 三个自定义字段方法，另案。 |
| `Warden` | 2913 | 同上，`#if false` 编译排除；DLL 裸词归属 `NeinzulCustodiansParentFactionBaseInfo::DoRefreshFromFactionSettings` 与 `ThreatUISnapshot::ColumnLabel`（后者已由 OptionDisplayPatch 威胁列映射覆盖）。`Warden` 同时列入安全键。 |
| `Praetorian` | 2916 | 同上，`#if false` 编译排除；DLL 裸词仅归属 `ThreatUISnapshot::ColumnLabel`，OptionDisplayPatch 威胁列映射已译「禁卫军」。 |
| `Hunter` | 2919 | 同上，`#if false` 编译排除；DLL 裸词归属 `NeinzulCustodiansParentFactionBaseInfo::DoRefreshFromFactionSettings` 与 `ThreatUISnapshot::ColumnLabel`（威胁列映射「猎手」）。`Hunter` 同时列入安全键。 |
| `Wave` | 2922 | 同上，`#if false` 编译排除；DLL 裸词仅归属 `Window_NotificationsDisplay/btnNotification::UpdateContentFromVolatile`，另案。`Wave` 同时列入安全键。 |
| `Wormhole Invasion` | 2934 | 同上，`#if false` 编译排除；DLL 裸词归属 `InstigatorEffectData::GetHoverText` 与 `LocalPlayerWorldBaseInfo` 通知方法，另案。 |
| `:</color></b> ` | 4215 | 纯排版碎片：冒号 + `</color></b>` 闭合标签 + 尾随空格，无可译文字。 |
| `None` | 4382 | 安全键：`None` 列入 `dll_key_strings.txt`，源码中同时用于 `== "None"` 比较（`Scenario_BaseScenario.cs:373`、`Window_InGameSidebarOutguard.cs:204`、`AISentinelsFactionBaseInfo_WavePlanning.cs:355`）与下拉选项内部名（`DropdownFillers.cs:290/331`）；ldstr 全局共享，翻译会破坏比较/查表。此条虽为弱/强克制列表空值兜底显示，仍不翻。 |

## 存疑

| 原文 | 行号 | 存疑理由 | 候选译文（不入 tsv，待定夺） |
|------|------|----------|------------------------------|
| ` seconds since this unit has been checked by the host!</color>` | 1711 | 多人联机客户端诊断红字：仅 `Client && !fakeEntity` 且该单位超过 50 个周期未被主机校准时进入；前缀 `<pos=40><color=#ff6767>It has been </color> ` 不在本片。普通单机玩家不可见，是否按可见文案处理待确认。 | ` 秒前该单位尚未被主机校验！</color>` |
| `s since unit was checked by host.</color>` | 1720 | 同上灰字后缀，且仅 `Detail == Full` 时追加；与上一条同分支。 | `s 前该单位尚未被主机校验。</color>` |

## 需要语序调整 / 显示层干预

1. **`Part of an Exostrike against ` + 目标名 + `"."`**（1472）：英文「Part of an Exostrike against {目标}」，中文理想语序为「进攻 {目标} 的星系外打击舰队成员」，目标名需置于「的」之前；流水线把目标名夹在前缀 ldstr 之后，单段译文无法把「星系外打击」挪到目标名之后。当前折中译为「隶属于星系外打击，进攻 {目标}」，可读但语序偏英文；若要自然语序，需在源码层合并整句翻译。
2. **` Lasts Until Dist:</color> `**（1554）：英文「LOD{i} Lasts Until Dist: {距离}」，中文习惯「LOD{i} 持续至距离：{距离}」；本片中缀译文语序与英文一致，前接等级数字、后接距离值均可接住，不影响理解，暂不调整。
3. **五条金属流标签**（5045/5060/5076/5093/5110）：拼接为「标签 + 空格 + 数值 + `/秒`」，中文名词短语在前、数值在后，语序无需调整。注意 `Construction`（协助建造）与 `Factory Construction`（协助工厂建造）共用「建造」词根，靠「协助 / 协助工厂」区分；p3/p4 分片若对同名目的（`AssistSelfConstruction` / `AssistFactoryConstruction`）给出不同措辞，需回本侧对齐。

## 口径冲突 / 需上级确认

- 任务判定口径将 `Normal`、`Warden`、`Praetorian`、`Hunter`、`Wave`、`Wormhole Invasion` 列为可见舰队/威胁类型标签待译。核查现役源码后确认：Writer.cs 2822–2987 整段位于 `#if false` … `#endif` 编译排除块内，`tooltip_chain.tsv` 中 `EntityTextWriter::Write` 方法也不含这些裸词。`ilpatch inspect` 命中的同名裸词全部归属其他方法（`ThreatUISnapshot::ColumnLabel`、`NeinzulCustodiansParentFactionBaseInfo::DoRefreshFromFactionSettings`、通知按钮、`InstigatorEffectData::GetHoverText` 等），不在本片范围；其中威胁列标签已由 OptionDisplayPatch 的 `ThreatColumnMap` 覆盖（猎手 / 守卫者 / 禁卫军）。故本片未为这 6 条写键；若后续源码解除 `#if false` 编译排除，需重新评估并补译。
- 术语注意：`Exogalactic Strikeforce` / `Exostrike` 在 TM 中译法不统一（系外打击力量、外星系打击部队、河外打击力量、星系外打击部队、外击部队）。本片按 p1 已落盘口径取「星系外打击」；全局术语统一另案处理。

## 校验记录

- 28 条原文均经 `ilpatch.exe inspect "DLLBin\AIWarExternalCode.dll" "<片段>"` 核验：7 条拟译键在 DLL 中 exact 命中且仍为英文；其余条目按上表分别归入编译排除块、注释块、诊断分支、安全键或纯碎片。
- 译文 7 条：UTF-8 无 BOM、LF 换行、每行恰好一个 Tab；无 `{0}`/`%s`/`%d` 占位符；标签数量与原文一致（1554 一条含 1 个 `</color>`，译文保留 1 个）；首尾空格与原文逐条比对一致；除纯符号例外条目外译文均含中文。
- 与既有 `manual_zh.AIWarExternalCode.tsv`（317 行）及 `manual_zh.AIWarExternalDeepProcessingCode.tsv`、`manual_zh.AIWarExternalVisualizationCode.tsv` 比对：无重复键。术语对齐既定译法：Warden Fleet→守卫舰队、Hunter Fleet→猎手舰队、Praetorian Guard→禁卫军、CPA→CPA、Mk 保留缩写、认领/残骸/波次口径同 TM。
