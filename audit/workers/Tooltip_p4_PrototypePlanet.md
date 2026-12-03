# Tooltip p4 —— 原型悬浮提示与行星悬浮提示 译文审计

- 范围：`Window_PrototypeInGameHoverEntityInfo.cs`、`Window_InGameHoverPlanetInfo.cs` 两片的残留英文字面量
- 输入：`audit/_dump/p4_prototype_and_planet.tsv`（两列 `source<TAB>literal`，共 **54** 条）
- 现役源码：`CodeExternal/AIWarExternalCode/src/UIs/InGamePassiveDisplay/`（游戏 6.011 对应，未使用仓库 `DLLSource` 旧分叉）
- 现役 DLL：`DLLBin/AIWarExternalCode.dll`；校验工具：`tools/ilpatch/bin/ilpatch.exe`
- 译文交付：`tools/ilpatch/manual_zh.AIWarExternalCode.tp4.tsv`（UTF-8 无 BOM、LF，每行一个 Tab，无表头无注释）

## 一、结论摘要

| 分类 | 条数 | 说明 |
|---|---:|---|
| 已译（写入 tp4.tsv） | 14 | 玩家可见的提示标签/说明句/拼接碎片 |
| 确认不翻 | 29 | 调试分支、内部键/字段名、单位代号、纯标签标点片段、驼峰标识 |
| 其他部件已覆盖（p4 不重复写入） | 11 | 已在 `tp1`/`tp2`/`tp3` 部件中译出，去重排除 |
| 存疑 | 0 | 无阻塞性存疑；碎片语序与个别术语选择记入「需要语序调整」 |
| **合计** | **54** | |

### 判定口径

- 已译：进入 tooltip 拼接流水线、玩家可见的人话文本；前缀能接住后面的数字、后缀能接住前面的数字；`</color>`/`<color=...>`/`</b>`/`</size>`/`%`/`x`/`+`/`/`/`:` 等符号标签原样保留；首尾空格按原样保留。
- 确认不翻：命中安全闸清单（`never_translate.txt`、`dll_key_strings.txt`、`xml_key_strings.txt`）、调试/设置门控分支、纯富文本标签/颜色码/标点片段、技术单位代号（gx/tX）、驼峰内部原因标识。
- 术语口径：`AIP` 保留原文；`Scourge→天灾`（本片清单未涉及）；`hop→跳`（沿用既有译文）；猎手舰队沿用既有译法。
- 去重比对：与 `manual_zh.AIWarExternalCode.tsv`（317 行）、`manual_zh.AIWarExternalCode.tp1.tsv`、`manual_zh.AIWarExternalCode.tp2.tsv`、`manual_zh.AIWarExternalCode.tp3.tsv` 逐条比对，无重复键。

### 校验记录

- 用 `ilpatch dump-ldstr` 导出现役 DLL 全部 18846 条唯一 ldstr，54 条原文逐条**精确命中**，且均不含中文（仍是英文）。
- 14 条已译键另用 `ilpatch inspect "DLLBin\AIWarExternalCode.dll" "<片段>"` 回查，完整字面量在 DLL 中存在且为英文。
- 译文自检：标签数量（`</color>`/`</b>`/`</size>`/`%`）、`\n` 数量、首尾空格与原文一致；唯一有意改动的标点是英文句点 `.`→中文 `。`、半角冒号 `:`→全角 `：`（标签行，沿用既有译文先例）。
- 共享字面量：原型文件与 `Window_InGameHoverEntityInfo.cs`（p3 范围）大量 ldstr 重复，一次补丁同时覆盖两文件。

## 二、已译表（14 条）

| # | 原文 | 译文 | 文件:行 | 依据 |
|---:|---|---|---|---|
| 1 | ` out of ` | ` / ` | Prototype:3219 | 外部无敌护盾计数行：`[仅/所需] N1 out of N2 [护盾单位]`，位于两个数字之间；中文计数写作 `N1 / N2` |
| 2 | ` required` | ` 所需` | Prototype:3224 | 同上计数行，N2 之后的 required（所需数量）；前导空格保留 |
| 3 | ` present` | ` 在场` | Prototype:3229 | 同上计数行句末 present（已在场）；前导空格保留 |
| 4 | ` AIP</color>.  ` | ` AIP</color>。  ` | Prototype:3441 | 占领成本行（简略档）：数字 + `AIP` + 闭合颜色标签 + 句号；AIP 按口径保留，句点转 `。`，首 1 空格、尾 2 空格原样 |
| 5 | ` against ` | ` 对抗 ` | Prototype:3930 | 威胁舰队状态行：`Threat against [阵营索引]：[阵营名]`，against 位于 Threat 与阵营索引之间；首尾空格保留 |
| 6 | `: players` | `: 玩家` | Prototype:3940 | 阵营解析为空时的兜底后缀 `: players`；半角冒号与空格保留 |
| 7 | ` away from this ship` | ` 距离本舰` | Prototype:7224 | 伤害修正距离行：`attacker < N away from this ship`，后缀接在距离数字之后；前导空格保留 |
| 8 | `: We will see current data unless the AI reconquers this planet. ` | `：除非 AI 重新占领这颗行星，否则我们将看到最新数据。 ` | Planet:397 | 行星情报行（Medium 档）已知情报说明句，玩家可见；句尾空格保留，半角冒号转全角 |
| 9 | `\nCapturing cost: ` | `\n占领成本： ` | Planet:468 | 行星占领 AIP 成本行（简略档）；`\n` 与尾空格原样，冒号转全角 |
| 10 | ` AIP</b>.` | ` AIP</b>。` | Planet:469 | 占领成本行：数字 + `AIP` + 闭合粗体标签 + 句号；AIP 保留，`</b>` 原样 |
| 11 | `%.</size>` | `%。</size>` | Planet:484 | 芬布尔之冬减速行：百分比数字 + `%` + 句号 + 闭合尺寸标签；`%` 与 `</size>` 原样 |
| 12 | ` From Adjacency To Player World)` | ` 与玩家世界相邻加成)` | Planet:760 | 科学/入侵点相邻加成后缀：`(+N From Adjacency To Player World)`；前导空格与半角右括号原样 |
| 13 | `\nHumans Last Owned This Planet: ` | `\n人类最后占领此行星： ` | Planet:924 | 行星最后被人类占领时间行；`\n` 与尾空格原样，冒号转全角 |
| 14 | ` seconds)` | ` 秒)` | Planet:926 | 同上时间行后缀：宽限秒数 + `seconds)`；前导空格与半角右括号原样 |

## 三、确认不翻表（29 条）

| # | 原文 | 文件:行 | 不翻依据 |
|---:|---|---|---|
| 1 | `null relatedEntityData` | Prototype:47 | 空值守卫早返回分支（`return false`），非 tooltip 正文，属内部诊断文案 |
| 2 | `relatedEntityData not a ship` | Prototype:52 | 同上守卫分支（类型非舰船时早返回），内部诊断文案 |
| 3 | `" color="#` | Prototype:240 | 富文本颜色码拼接片段（`<sprite="…" color="#…">`），无词汇可译 |
| 4 | ` FLEET-` | Prototype:442 | 受 `Debug_WriteFleetIDInTooltips` 设置控制的调试输出前缀 |
| 5 | `FireteamId ` | Prototype:1912 | 调试门控（`ShowEntityIDInHovertext \|\| showDebugInfoInTooltip`），内部字段标签；任务点名不翻 |
| 13 | `.</color>\n` | Prototype:3330 | 句点 + 闭合颜色标签 + 换行片段，纯格式符号 |
| 18 | ` instead of planet being viewed.</color>  ` | Prototype:4177 | `showDebugInfoInTooltip` 门控的 ERROR 诊断分支文案 |
| 19 | `[null flow]` | Prototype:4195 | 调试金属流列表的空值内部标记 |
| 21 | `Current ship coordinates: ` | Prototype:4835 | 受 `Debug_ShowShipCoordinates` 设置门控的调试坐标行 |
| 22 | ` No Guarding Offsets.` | Prototype:4837 | 同上调试门控（偏移点列表为空分支） |
| 23 | ` The first of ` | Prototype:4839 | 同上调试门控（偏移点计数前缀） |
| 24 | ` offsets is ` | Prototype:4839 | 同上调试门控（偏移点计数中缀） |
| 25 | `No planet related to this ship?  ` | Prototype:5047 | 受 `Debug_ShowLODInfoInShipTooltips` 门控的 LOD 诊断分支 |
| 26 | `\n<pos=40>LODDistancesFromVis Not Set For Some Reason!` | Prototype:5066 | LOD 调试分支；含内部字段名 `LODDistancesFromVis` |
| 27 | `\n<pos=40>LODMeshesFromVis Not Set For Some Reason!` | Prototype:5069 | LOD 调试分支；含内部字段名 `LODMeshesFromVis` |
| 29 | `)</color>` | Prototype:5081 | 括号 + 闭合颜色标签片段，LOD 调试行 |
| 33 | ` gx</color>` | Prototype:5961 | 技术单位代号 `gx`（引擎功率）+ 闭合标签，代号保留 |
| 34 | ` gx</color>.  ` | Prototype:5981 | 同上，单位代号 `gx` + 标签片段 |
| 35 | ` tX</color>.  ` | Prototype:6012 | 技术单位代号 `tX`（质量）+ 标签片段 |
| 36 | `None` | Prototype:6566 | 命中 `dll_key_strings.txt`；源码 `Scenario_BaseScenario.cs:373` 存在 `extraRandomness != "None"` 字符串比较，全局改译文会使比较失效 |
| 38 | `armor` | Prototype:6908 | 命中 `never_translate.txt` 安全闸（XML 属性名/查表键） |
| 39 | `albedo` | Prototype:6914 | 命中 `never_translate.txt` / `xml_key_strings.txt` 安全闸 |
| 40 | `mass` | Prototype:6917 | 命中 `dll_key_strings.txt` 键名（`ByMass` 等查表用途） |
| 41 | `type` | Prototype:6932 | 命中 `never_translate.txt` / `xml_key_strings.txt` 安全闸 |
| 43 | `foundProtectorButCouldNotHitDueToFiniteHitCountAOE` | Prototype:7720 | 驼峰内部原因标识（枚举/调试用键），非显示名 |
| 44 | ` (dist ` | Prototype:7808 | 受 `Debug_Tooltip` 设置门控的调试距离片段 |
| 45 | `:</color></b> ` | Prototype:9893 | 冒号 + 闭合颜色/粗体标签片段，纯排版符号 |
| 46 | `Planet is at (` | Planet:329 | 受 `Debug_ShowPlanetLocations` 设置门控的调试坐标行 |
| 47 | `). Angle ` | Planet:329 | 同上调试门控（坐标与角度中缀） |

## 四、其他部件已覆盖（11 条，p4 不重复写入）

| # | 原文 | 文件:行 | 已覆盖部件 | 备注 |
|---:|---|---|---|---|
| 6 | ` for the first 5 seconds after going through a wormhole or spawning  ` | Prototype:2624 | tp3 | RAPID DEPLOYMENT 速度倍率后缀，tp3 已译 |
| 7 | ` hops.  ` | Prototype:2752 | tp3 | RECON 跳数后缀（复数），tp3 已译 |
| 8 | ` hop.  ` | Prototype:2754 | tp3 | RECON 跳数后缀（单数），tp3 已译 |
| 9 | `The number of turrets and other defensive options added by ` | Prototype:2804 | tp3 | 防御设施上限说明前缀，tp3 已译 |
| 17 | `This ship will leave the threatfleet and join the Hunters after ` | Prototype:3972 | tp3 | 威胁舰队转猎手舰队计时前缀，tp3 已译 |
| 20 | `Decollision Detour To: ` | Prototype:4651 | tp3 | 按 p4 口径属调试分支（`showDebugInfoInTooltip` 门控）应不翻；tp3 已写入译文，p4 不重复，合并前建议主控复核 |
| 28 | ` Lasts Until Dist:</color> ` | Prototype:5077 | tp2 / tp3 | 按 p4 口径属 LOD 调试门控片段；tp2、tp3 均已写入译文，同上待复核 |
| 30 | `Enabled` | Prototype:5430 | tp1 | 状态词；该键同时命中 `dll_key_strings.txt`，tp1 已译「已启用」，合并前建议复核键用途 |
| 31 | `Disabled` | Prototype:5433 | tp1 | 状态词；同上命中键清单，tp1 已译「已禁用」 |
| 32 | `damage` | Prototype:5664 | tp3 | 命中 `dll_key_strings.txt`；tp3 已译「伤害」，合并前建议复核是否存在查表/比较用途 |
| 37 | `Cloaking` | Prototype:6711 | tp1 / tp3 | 悬浮提示标签；tp1 译「隐形」、tp3 译「隐身」，两份部件译文不一致，待主控统一；p4 不重复写入 |

## 五、存疑表（0 条）

本片 54 条均已判定完毕，无阻塞性存疑。以下两处仅作术语说明，不影响写入：

- `From Adjacency To Player World)`（Planet:760）：`Player World` 指玩家（人类）阵营所在世界，源码字段为 `IsAdjacentToHumanWorld`；本片无现成显示译文先例，取直译为「玩家世界」。若主控既有术语表定名为「人类世界」，合并时可统一替换。
- `: players`（Prototype:3940）：阵营索引解析为空时的兜底分支，极端情况才显示；译文「: 玩家」。

## 六、需要语序调整

tooltip 为 `buffer.Add(前缀).Add(数值,"颜色").Add(后缀)` 流水线拼接，中英文语序不同，且前缀/数值/后缀各为独立 ldstr，无法在单个字面量内整句重排。已译碎片按「接住数字」原则处理，下列条目语序与英文原句存在错位，合并后需结合整行阅读：

1. **计数行（Prototype:3219 / 3224 / 3229）**：英文 `Only 2 out of 5 Protectors required are present`；中文习惯为「所需 5 名护罩单位中已有 2 名在场」。碎片拆为 ` out of `→` / `、` required`→` 所需`、` present`→` 在场`，拼出的是「2 / 5 护罩单位 所需 是 在场」式计数碎片；同行其余中缀（`is`/`are`、护盾单位名）不在本片清单内。
2. **距离修正行（Prototype:7224）**：英文 `attacker is < N away from this ship`；中文应为「攻击者距本舰 < N」。后缀 ` away from this ship`→` 距离本舰` 接在数字之后，语序略逆于中文定语前置习惯。
3. **对抗关系行（Prototype:3930）**：英文 `Threat against [N]: [阵营]`；中文「威胁 对抗 N：阵营」，`against` 中置于 Threat 与阵营索引之间，保留中缀位置。
4. **防御设施上限说明（Prototype:2804，tp3 已覆盖）**：英文 `The number of turrets and other defensive options added by TSSes is N% …`；中文应为「由 TSSes 增加的炮塔及其他防御设施数量为 N%」。主语/介词跨前缀、`addedBy`（TSSes/ODSSes/GCAs）、` is ` 三个独立字面量，跨碎片语序无法调整。
5. **威胁转猎手计时行（Prototype:3972，tp3 已覆盖）**：英文 `leave the threatfleet and join the Hunters after [N1]s …, or after [N2]s …`；中文时间状语前置「在 N1 秒待命进攻后……」。前缀译文仅承接数字，其后缀 `s of waiting around to attack, or after `、`s more seconds of just existing. ` 不在本片清单内。

## 七、边界执行情况

- 未改动任何 `.cs` 源码、未改动 DLL、未跑 patch/deploy/build、未 git 提交、未启动游戏。
- 仅产出本报告与 `manual_zh.AIWarExternalCode.tp4.tsv` 两个交付物；校验用临时文件位于 agent 工作区，未写入仓库。
