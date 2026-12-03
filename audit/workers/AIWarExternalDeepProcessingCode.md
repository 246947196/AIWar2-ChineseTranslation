# AIWarExternalDeepProcessingCode.dll 译文审计报告

- 目标 DLL：`DLLBin\AIWarExternalDeepProcessingCode.dll`
- 部署副本：`D:\Steam\steamapps\common\AI War 2\GameData\ModdableLogicDLLs\AIWarExternalDeepProcessingCode.dll`
- DLLBin SHA256：`C0A4B547F5B79AF751610B9764F094B76158CC3BF8C73B1436999E8DEF299606`
- 部署副本 SHA256：`C0A4B547F5B79AF751610B9764F094B76158CC3BF8C73B1436999E8DEF299606`
- 前 12 位：`C0A4B547F5B7`；主控基准前 12 位：`C0A4B547F5B7`；比对结果：**SAME**

## 一、结论摘要

| 桶 | 总数 | 已修 | 确认不翻 | 存疑 |
|---|---:|---:|---:|---:|
| UI | 20 | 1 | 19 | 0 |
| MAYBE | 4185 | 94 | 3662 | 429 |
| DEBUG | 1028 | 3 | 1025 | 0 |
| IDENT | 2025 | 0 | 2025 | 0 |
| SKIP | 124 | 0 | 124 | 0 |
| **合计** | **7382** | **98** | **6855** | **429** |

### 判定口径

- **已修**：经七月分叉源码方法体核对、第二轮反编译当前 DLL IL 复核，字面量进入 `QueueChatMessageOrCommand`（`LogToCentralChat`/本地提示，失败分支标记 `CannotDoThatThing`）或公告缓冲（`spawningBuffer.Add`/`output.Add`/`workingBuffer.Add`）拼接，属玩家可见的中央聊天/公告/提示文案；译文已写入 `tools/ilpatch/manual_zh.AIWarExternalDeepProcessingCode.tsv`。富文本标签（`<color=…>`、`</color>`、`<size=…>`）与未译专名按既有 TM 惯例原样保留。
- **确认不翻**：命中安全闸清单；调试/跟踪/异常/空值/线程诊断；规划/模拟/寻路/播种/编队内部逻辑拼接；驼峰键名/类型名/资源键；空串、纯符号、纯数字、颜色码、超长技术串；名称池专名；单位名称兜底默认值。
- **存疑**：七月分叉源码与当前 IL 中均未定位到明确 sink，未能确认拼接去向；需后续在 IL 中复核。条目见第六节。
- 安全闸清单：`tools/key_strings.txt`、`tools/ilpatch/dll_key_strings.txt`、`tools/ilpatch/xml_key_strings.txt`、`tools/ilpatch/never_translate.txt`、`tools/ilpatch/log_literals.txt`。
- 参考源码为 7 月分叉，行号可能漂移；类型.方法 与 IL 偏移以当前 DLL dump（`audit/_dump/`）为准。

### 第二轮复核说明

- 首轮 §6.1 列出的 24 条疑似公告/提示条目，第二轮逐条在当前 DLL 反编译 IL 中核对 sink：**22 条**确认为 `QueueChatMessageOrCommand` 公告/失败提示文案并补译（含同消息配套兄弟碎片 8 条）；**2 条**改判确认不翻（1 条为 `tracingBuffer` 调试追踪，1 条为单位名称兜底默认值），见 6.3。
- 新增译文键均经 `ilpatch.exe inspect` 回查为 DLL 真实 ldstr，与既有 `external.json` 无重复；专名按 TM：Nadir=天底基地、Malware=恶意软件、Apsu=阿普苏、Orichalcum=奥利哈钢、Cordomite=科博米特、Lapis=拉庇斯、Templar=圣殿骑士、Lamassu=拉玛苏、Vengeance Generator=复仇发生器、Chrysalis=茧。

## 二、已修条目（写入 manual_zh.AIWarExternalDeepProcessingCode.tsv，共 98 条）

| 原文 | 译文 | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|
|  spawning on   |  在   | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewUnitFromDepot ; Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain ; Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 00C3 ; 013A ; 01AC | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| . In  | 。再过  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe ; Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessary | 02A1 ; 02A9 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  and traveling to a depot on <color=#dd44dd> | ，正前往位于 <color=#dd44dd> | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 014B | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  and traveling to a depot somewhere in the galaxy | ，正前往银河系某处的 depot | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 01B7 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  and will travel between  | ，将往返于  | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::CreateSpireRelicTrain ; Arcen.AIW2.External.FallenSpireFactionDeepInfo::CreateSpireRelicTrain | 0155 ; 0155 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  from the galactic warp network, making it Nomadic. |  脱离星系跃迁网络，变为游牧状态。 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 0383 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  has built the following to complete a Mission:  |  已建造以下单位以完成任务：  | Arcen.AIW2.External.ScourgeFactionDeepInfo::HandleBuilderActions_OnMainSimOnly | 013E | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  has dealt with  |  已处置  | Arcen.AIW2.External.FireteamUtility::SortTargets | 01ED | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  has spawned on  |  已生成于  | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::CreateSpireRelicTrain ; Arcen.AIW2.External.FallenSpireFactionDeepInfo::CreateSpireRelicTrain | 0122 ; 0122 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  has succumbed to the Fimbulwinter. |  已屈服于芬布尔之冬。 | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::HandleFimbulwinter | 026A | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  seconds a Miner will appear on the planet |  秒后，一座天顶矿工将在此星球出现 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe ; Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe | 023F ; 02B8 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  seconds the Miner eat the planet |  秒后，天顶矿工将吞噬此星球 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessary | 0249 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  seconds the Miner will eat the planet |  秒后，天顶矿工将吞噬此星球 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessary | 02C0 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  spawning somewhere in the galaxy and travelling to a depot on  |  在银河系某处生成，正前往位于  | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 01FD | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  spawning somewhere in the galaxy and travelling to a depot somewhere in the galaxy |  在银河系某处生成，正前往银河系某处的 depot | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 0228 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  various destinations until going to the AI Homeworld. |  等多个目的地，直至抵达 AI 母星。 | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::CreateSpireRelicTrain ; Arcen.AIW2.External.FallenSpireFactionDeepInfo::CreateSpireRelicTrain | 0170 ; 0170 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| , destroying most of the available resources. | ，摧毁了此处大部分可用资源。 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 0224 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| </color> forces on  | </color> 势力，位于  | Arcen.AIW2.External.ElderlingsFactionDeepInfo::JoinAlliesIfNecessary ; Arcen.AIW2.External.SappersFactionDeepInfo::JoinAlliesIfNecessary | 0239 ; 0223 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| </color> invasion on  | </color> 入侵，位于  | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::JoinFriendlyPlanet ; Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::JoinFriendlyPlanet ; Arcen.AIW2.External.ScourgeFactionDeepInfo::JoinFriendlyPlanet ; Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::JoinAlliesIfNecessary | 007A ; 007A ; 007A ; 0139 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| >Astro Train Depot</color> spawning on   | >星际列车 depot</color> 在  生成 | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrainDepot | 0053 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| >Astro Train Depot</color> spawning somewhere in the galaxy | >星际列车 depot</color> 在银河系某处生成 | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrainDepot | 008C | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| A new city can't be built on  | 无法在  | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::ConvertRelicIntoCity ; Arcen.AIW2.External.FallenSpireFactionDeepInfo::ConvertRelicIntoCity | 009F ; 009F | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Allied Scourge</color> Nemesis is spawning in the galaxy! | Allied Scourge</color> 复仇女神正在银河系中生成！ | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::HandleNemesisSpawning_OnMainSimOnly ; Arcen.AIW2.External.ScourgeFactionDeepInfo::HandleNemesisSpawning_OnMainSimOnly | 018A ; 018A | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Allied Scourge</color> Subjugator has spawned in the galaxy! | Allied Scourge</color> 征服者已在银河系中出现！ | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::HandleSubjugatorSpawning_OnMainSimOnly ; Arcen.AIW2.External.ScourgeFactionDeepInfo::HandleSubjugatorSpawning_OnMainSimOnly | 02F0 ; 02F0 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Architrave</color> has conquered  | 拱心石</color> 已占领  | Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::ProduceSpawners | 0343 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| CPA Bunker</color> spawning on  | CPA 地堡</color> 在 生成 | Arcen.AIW2.External.AISentinelsFactionDeepInfo::SpawnCPABunkersIfNecessary | 00F1 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| CPA Bunker</color> spawning somewhere in the galaxy | CPA 地堡</color> 在银河系某处生成 | Arcen.AIW2.External.AISentinelsFactionDeepInfo::SpawnCPABunkersIfNecessary | 0120 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Chromatic Horror</color> on  | 多彩恐惧</color> 位于  | Arcen.AIW2.External.ChromaticHorrorFactionDeepInfo::DoOnFirstSightingOfFactionByPlayer | 0034 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Commander, we've sighted a  | 指挥官，我们发现了一处  | Arcen.AIW2.External.ChromaticHorrorFactionDeepInfo::DoOnFirstSightingOfFactionByPlayer | 0029 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Commander, we've spotted the Nanocaust | 指挥官，我们已发现纳米浩劫 | Arcen.AIW2.External.NanocaustFactionDeepInfo::DoOnFirstSightingOfFactionByPlayer | 0033 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Dark Spire Locus</color> spawning on  | 黑暗尖塔位点</color> 在 生成 | Arcen.AIW2.External.DarkSpireFactionDeepInfo::TryToSpawnNewLocus | 04A6 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Dark Spire Locus</color> spawning somewhere in the galaxy | 黑暗尖塔位点</color> 在银河系某处生成 | Arcen.AIW2.External.DarkSpireFactionDeepInfo::TryToSpawnNewLocus | 04D6 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Dark Zenith</color> have joined the  | 黑暗泽尼斯</color> 已加入  | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::JoinAlliesIfNecessary | 011D | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Dyson Antagonizer spawning on   | 戴森激怒者在  生成 | Arcen.AIW2.External.SphereFactionDeepInfo::SpawnAntagonizer | 0109 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Dyson Antagonizer spawning somewhere in the galaxy | 戴森激怒者在银河系某处生成 | Arcen.AIW2.External.SphereFactionDeepInfo::SpawnAntagonizer | 012D | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Elderlings</color> have appeared on  | 长者</color> 已出现在  | Arcen.AIW2.External.ElderlingsFactionDeepInfo::JoinAlliesIfNecessary | 0268 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Elderlings</color> have joined the  | 长者</color> 已加入  | Arcen.AIW2.External.ElderlingsFactionDeepInfo::JoinAlliesIfNecessary | 021D | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Instigator Base scanning is increasing AIP by  | 教唆者基地扫描使 AIP 增加  | Arcen.AIW2.External.InstigatorFactionDeepInfo::DoInstigatorEffect_AsPartOfMainSim | 0333 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Instigator Base</color> spawning on  | 教唆者基地</color> 在 生成 | Arcen.AIW2.External.InstigatorFactionDeepInfo::SpawnInstigatorBase_ReturnNullIfMPClient | 00C9 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Instigator Base</color> spawning somewhere in the galaxy | 教唆者基地</color> 在银河系某处生成 | Arcen.AIW2.External.InstigatorFactionDeepInfo::SpawnInstigatorBase_ReturnNullIfMPClient | 00F8 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Macrophage</color> Telium spawned on  | 巨噬细胞</color> 泰利姆已在 生成 | Arcen.AIW2.External.MacrophageFactionDeepInfoBase::SpawnTeliumOnPlanet | 00C3 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| My leige, your vassal  | 我的君主，你的附庸  | Arcen.AIW2.External.FireteamUtility::RemoveCompletedMissions ; Arcen.AIW2.External.FireteamUtility::RemoveCompletedMissions | 0286 ; 02D2 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Sappers</color> have joined the  | 工兵</color> 已加入  | Arcen.AIW2.External.SappersFactionDeepInfo::JoinAlliesIfNecessary | 0207 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Scourge</color> Nemesis is spawning in the galaxy! | Scourge</color> 复仇女神正在银河系中生成！ | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::HandleNemesisSpawning_OnMainSimOnly ; Arcen.AIW2.External.ScourgeFactionDeepInfo::HandleNemesisSpawning_OnMainSimOnly | 01AE ; 01AE | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Scourge</color> Subjugator has spawned in the galaxy! | Scourge</color> 征服者已在银河系中出现！ | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::HandleSubjugatorSpawning_OnMainSimOnly ; Arcen.AIW2.External.ScourgeFactionDeepInfo::HandleSubjugatorSpawning_OnMainSimOnly | 0323 ; 0323 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Templar</color> are launching a hacking response wave with <color=#ff0000> | 圣殿骑士</color> 正发动黑客反击波，派遣 <color=#ff0000> | Arcen.AIW2.External.TemplarFactionDeepInfo::ReactToHackingStep_AsPartOfMainSim | 01A0 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Templar</color> are now defending a newly opened rift on  | 圣殿骑士</color> 正在防守一处新开启的裂隙，位于  | Arcen.AIW2.External.TemplarFactionDeepInfo::SpawnRift | 0203 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| The AI and Reapers are allying against you | AI 与收割者正结盟对抗你 | Arcen.AIW2.External.DysonSidekickFactionDeepInfo::HandleSpheres | 0256 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Wormhole Invasion detected on  | 侦测到虫洞入侵，位于  | Arcen.AIW2.External.AISentinelsFactionDeepInfo::TryToSpendBudget_WormholeInvasion_ForExogalacticWormhole | 022A | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Architrave</color> has conquered  | 天顶拱心石</color> 已占领  | Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::ProduceSpawners | 069B | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Architrave</color> has resumed its truce with you. | 天顶拱心石</color> 已恢复与你的休战。 | Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::HandleJournalEntries | 0242 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> Golem has appeared on  | 天顶矿工</color> 魔像已出现在  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessary | 0298 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> Golem has appeared somewhere in the galaxy. In  | 天顶矿工</color> 魔像已在银河系某处出现。再过  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessary | 0232 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> has eaten  | 天顶矿工</color> 已吞噬  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 00E7 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> has permanently slowed all ships on   | 天顶矿工</color> 已永久减速  星球上的所有舰船 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 018F | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> has permanently sped up all ships on   | 天顶矿工</color> 已永久加速  星球上的所有舰船 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 02F1 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> has ravaged   | 天顶矿工</color> 蹂躏了  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 0213 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> has unmoored  | 天顶矿工</color> 已使  脱离 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 0372 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> probe has appeared on  | 天顶矿工</color> 探测器已出现在  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe | 028F | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Zenith Miner</color> probe has appeared somewhere in the galaxy. In  | 天顶矿工</color> 探测器已在银河系某处出现。再过  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe | 0228 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| a nearby planet | 一颗附近的星球 | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::CreateSpireRelicTrain ; Arcen.AIW2.External.FallenSpireFactionDeepInfo::CreateSpireRelicTrain | 0148 ; 0148 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Lesser Pilgrim:  | 次级朝圣者：  | Arcen.AIW2.External.ApkalluFactionDeepInfo::HandlePilgrimsSim | 02D9 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  are attacking friendly planet  |  正在攻击友方星球  | Arcen.AIW2.External.MarauderFactionDeepInfo::GenerateLogMessageForPlayer | 0130 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  attacking  |  正在攻击  | Arcen.AIW2.External.MarauderFactionDeepInfo::GenerateLogMessageForPlayer | 01CC | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
|  attacking neutral planet  |  正在攻击中立星球  | Arcen.AIW2.External.MarauderFactionDeepInfo::GenerateLogMessageForPlayer | 0283 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Dark Zenith Empire Overview | 暗天顶帝国概览 | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::ShowEmpireOverviewPopupIfNeeded | 0041 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Commander, we've made first contact with a giant  | 指挥官，我们首次接触到一只巨型  | Arcen.AIW2.External.DevourerFactionDeepInfo::DoOnFirstSightingOfFactionByPlayer | 0029 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Devourer Golem</color> on  | 吞噬者魔像</color> 位于  | Arcen.AIW2.External.DevourerFactionDeepInfo::DoOnFirstSightingOfFactionByPlayer | 0034 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| Insufficient  | 缺少  | Arcen.AIW2.External.GameCommand_BuildStronghold::Execute ; Arcen.AIW2.External.GameCommand_BuildSphere::Execute ; Arcen.AIW2.External.GameCommand_BuildStarbase::Execute ; Arcen.AIW2.External.GameCommand_BuildMine::Execute ; Arcen.AIW2.External.GameCommand_BuildArmadaStructure::Execute ; Arcen.AIW2.External.GameCommand_BuildZiggurat::Execute ; Arcen.AIW2.External.GameCommand_BuildDuru::Execute | 019D ; 0147 ; 019D ; 021E ; 021C ; 019D ; 018A | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| ; you need  | ；你需要  | Arcen.AIW2.External.GameCommand_BuildStronghold::Execute ; Arcen.AIW2.External.GameCommand_BuildSphere::Execute ; Arcen.AIW2.External.GameCommand_BuildStarbase::Execute ; Arcen.AIW2.External.GameCommand_BuildMine::Execute ; Arcen.AIW2.External.GameCommand_BuildArmadaStructure::Execute ; Arcen.AIW2.External.GameCommand_BuildZiggurat::Execute ; Arcen.AIW2.External.GameCommand_BuildDuru::Execute | 01AF ; 0159 ; 01AF ; 0230 ; 022E ; 01AF ; 0197 | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| Insufficient Lapis; you need  | 拉庇斯不足；你需要 | Arcen.AIW2.External.GameCommand_TransformApkalluFlagship::Execute | 0276 | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| Not enough Cordomite for  | 科博米特不足，无法进行  | Arcen.AIW2.External.GameCommand_TransformScourgeStructure::DoScourgeCommandMarkups | 01B7 | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
|  upgrade |  次升级 | Arcen.AIW2.External.GameCommand_TransformScourgeStructure::DoScourgeCommandMarkups | 01C9 | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| The planet is controlled by an enemy -- you can't place the  | 该星球由敌人控制——你无法在此放置  | Arcen.AIW2.External.GameCommand_BuildDuru::Execute | 012C | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
|  here! |  ！ | Arcen.AIW2.External.GameCommand_BuildDuru::Execute | 0137 | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| You are at the galaxy cap for  | 已达  | Arcen.AIW2.External.GameCommand_BuildNecropolis::Execute ; Arcen.AIW2.External.GameCommand_BuildStronghold::Execute ; Arcen.AIW2.External.GameCommand_BuildStarbase::Execute ; Arcen.AIW2.External.GameCommand_BuildZiggurat::Execute | 0247 ; 02CC ; 02FC ; 02FC | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| You can't Drill a planet with a Stronghold or Sphere. | 你不能在拥有要塞或球体的星球上钻探。 | Arcen.AIW2.External.GameCommand_BuildDrill::Execute | 017B | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| You cannot already have a fortress on  | 你在此处已经有一座要塞，位于  | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 0222 | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| You cannot already have a spawner on  | 你在此处已经有一座繁殖场，位于  | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 059E | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| You cannot already have an armory on  | 你在此处已经有一座军械库，位于  | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 05CC | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| You cannot already have a bestiary on  | 你在此处已经有一座兽栏，位于  | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 05FB | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| You do not have enough Cordomite. | 你的科博米特不足。 | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 0631 | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| You must have a <color=#a1ffa1>Zenith Stronghold</color> to build a Planetary Drill. You also can't Drill a planet with a Stronghold or Sphere. | 你必须拥有一座<color=#a1ffa1>天顶要塞</color>才能建造行星钻机。你也不能在拥有要塞或球体的星球上钻探。 | Arcen.AIW2.External.GameCommand_BuildDrill::Execute | 0164 | 已修 | GameCommand 建造/变形指令失败分支，QueueChatMessageOrCommand 回给玩家的提示文案（CannotDoThatThing），与既有中文兄弟碎片同口径 |
| A Nadir Base has spawned in the galaxy | 一座天底基地已在银河系中生成。 | Arcen.AIW2.External.NadirManager::TickDarkZenithSidekickDirector | 0282 | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| A new Orichalcum Planetoid is appearing on  | 一颗新的奥利哈钢小行星正在  | Arcen.AIW2.External.ReapersFactionDeepInfo::HandlePlanetoids | 00EA | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| The AI is now drilling the Orichalcum Planetoid on  | AI 正在钻探  | Arcen.AIW2.External.ReapersFactionDeepInfo::SpawnAIPlanetoidDrills | 0127 | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| The Anti-Dark Spire Coalition has succeeded in blowing up a Vengeance Generator on  | 反黑暗尖塔联盟已成功炸毁了位于  | Arcen.AIW2.External.SplinteringSpireFactionDeepInfo::DarkSpireInteraction | 021C | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| . Derelict Dark Spire shards have broken off onto neighboring systems. The Dark Spire are responding harshly. | 。废弃的黑暗尖塔碎片已散落到邻近星系。黑暗尖塔正在做出严厉回应。 | Arcen.AIW2.External.SplinteringSpireFactionDeepInfo::DarkSpireInteraction | 022C | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| The Chrysalis on  | 位于  | Arcen.AIW2.External.ReapersFactionDeepInfo::HandleChrysalises ; Arcen.AIW2.External.ReapersFactionDeepInfo::HandleChrysalises | 01E9 ; 0235 | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
|  has destabilized due to lack of orichalcum, and collapses. |  的茧因缺乏奥利哈钢而失稳，已崩溃。 | Arcen.AIW2.External.ReapersFactionDeepInfo::HandleChrysalises | 01FA | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
|  has hatched! |  的茧已孵化！ | Arcen.AIW2.External.ReapersFactionDeepInfo::HandleChrysalises | 0246 | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| The general mark level of <color=# | <color=# | Arcen.AIW2.External.AISentinelsFactionDeepInfo::CheckForIncreasingGeneralMarkLevel ; Arcen.AIW2.External.AISentinelsFactionDeepInfo::CheckForIncreasingGeneralMarkLevel ; Arcen.AIW2.External.AISentinelsFactionDeepInfo::CheckForIncreasingGeneralMarkLevel | 00F2 ; 024E ; 0367 | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| The Malware</color> are fighting back in the Apsu! They have sent reinforcements to resist your Dive on  | 恶意软件</color> 正在阿普苏反扑！它们已派遣增援，在  | Arcen.AIW2.External.MalwareFactionDeepInfo::HandleBreachWaves | 0121 | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| The Renegade Spire</color> have invaded  | Renegade</color> 已入侵  | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::HandleInvasionInProgress | 009D | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
|  and raised a new Fracture there. | ，并在那里竖起一道新裂隙。 | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::HandleInvasionInProgress | 00A8 | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| The Renegade Spire</color> have raised a Shard Reliquary on  | Renegade</color> 已在  | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::HandleReliquarySim | 017C | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| . Fractures will produce ships more quickly while it lives. Human Empires can hack it to steal a Renegade ship line. |  竖起一座碎片圣物。在它存续期间，裂隙生产舰船的速度更快。人类帝国可入侵它以夺取一条 Renegade 舰船线。 | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::HandleReliquarySim | 0187 | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |
| The Templar</color> have established a foothold on  | 圣殿骑士</color> 已在  | Arcen.AIW2.External.TemplarFactionDeepInfo::JoinAlliesIfNecessary | 012A | 已修 | 阵营生成/入侵/增援公告，QueueChatMessageOrCommand LogToCentralChat 公告缓冲拼接 |

## 三、UI 桶逐条审计（20 条）

| 原文 | 译文 | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|
| \t\tdo not search through  |  | Arcen.AIW2.External.WormholeInvasionManager/<>c__DisplayClass5_0::<GetInvasionScoreForPlanet>b__0 ; Arcen.AIW2.External.WormholeInvasionManager/<>c__DisplayClass5_0::<GetInvasionScoreForPlanet>b__0 | 0033 ; 0033 | 确认不翻 | 安全闸命中: log |
| \t prop for  |  | Arcen.AIW2.External.AIReservesFactionDeepInfo/<>c__DisplayClass11_0::<GetHopsToPlayerPlanet_DeepstrikeRules_ExtremelyExpensiveBackgroundThreadOnly>b__0 ; Arcen.AIW2.External.AIReservesFactionDeepInfo/<>c__DisplayClass11_0::<GetHopsToPlayerPlanet_DeepstrikeRules_ExtremelyExpensiveBackgroundThreadOnly>b__0 | 003E ; 003E | 确认不翻 | 安全闸命中: log |
| \tDue to the strength on this planet, don't path through  |  | Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 | 009A ; 009A | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
| \tPropogate No (enemies present):  |  | Arcen.AIW2.External.MalwareFactionDeepInfo/<>c__DisplayClass109_0::<getPlanetForNexus>b__0 ; Arcen.AIW2.External.MalwareFactionDeepInfo/<>c__DisplayClass109_0::<getPlanetForNexus>b__0 | 0070 ; 0070 | 确认不翻 | 安全闸命中: log |
| \tPropogate No (hostile controlling faction):  |  | Arcen.AIW2.External.MalwareFactionDeepInfo/<>c__DisplayClass109_0::<getPlanetForNexus>b__0 ; Arcen.AIW2.External.MalwareFactionDeepInfo/<>c__DisplayClass109_0::<getPlanetForNexus>b__0 | 0042 ; 0042 | 确认不翻 | 安全闸命中: log |
|  but not neighbors. Enemy strength  |  | Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass46_0::<DoLongRangePlanning_OnBackgroundNonSimThread_Subclass>b__2 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass46_0::<DoLongRangePlanning_OnBackgroundNonSimThread_Subclass>b__2 | 007F ; 007F | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
|  controller  |  | Arcen.AIW2.External.AIReservesFactionDeepInfo/<>c__DisplayClass11_0::<GetHopsToPlayerPlanet_DeepstrikeRules_ExtremelyExpensiveBackgroundThreadOnly>b__0 ; Arcen.AIW2.External.AIReservesFactionDeepInfo/<>c__DisplayClass11_0::<GetHopsToPlayerPlanet_DeepstrikeRules_ExtremelyExpensiveBackgroundThreadOnly>b__0 | 0049 ; 0049 | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
|  for potentially becoming a destionation. hostile strength:  |  | Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 | 0044 ; 0044 | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
|  for potentially becoming a destionation. SUCCESS\n |  | Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 | 010B ; 010B | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
|  friendlyStrength  |  | Arcen.AIW2.External.ElderlingsFactionDeepInfo::GetNextPlanetToGoTo ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass46_0::<DoLongRangePlanning_OnBackgroundNonSimThread_Subclass>b__2 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass46_0::<DoLongRangePlanning_OnBackgroundNonSimThread_Subclass>b__2 | 01E8 ; 0091 ; 0091 | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
|  hostile strength:  |  | Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 | 00AB ; 00AB | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
|  my strength  |  | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::GetFireteamLurkPlanet_OnBackgroundNonSimThread_Subclass ; Arcen.AIW2.External.ScourgeFactionDeepInfo::GetFireteamLurkPlanet_OnBackgroundNonSimThread_Subclass ; Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::CheckForWarFooting ; Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::CheckForWarFooting ; Arcen.AIW2.External.WormholeInvasionManager/<>c__DisplayClass5_0::<GetInvasionScoreForPlanet>b__0 ; Arcen.AIW2.External.WormholeInvasionManager/<>c__DisplayClass5_0::<GetInvasionScoreForPlanet>b__0 | 020E ; 020E ; 02BE ; 0555 ; 0060 ; 0060 | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
| , defensive Strength  |  | Arcen.AIW2.External.WormholeInvasionManager/<>c__DisplayClass5_0::<GetInvasionScoreForPlanet>b__0 ; Arcen.AIW2.External.WormholeInvasionManager/<>c__DisplayClass5_0::<GetInvasionScoreForPlanet>b__0 | 0044 ; 0044 | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |
| [NullFaction] |  | Arcen.AIW2.External.SpecialFactionPlanning::get_NameForDisplay | 0014 | 确认不翻 | 规划/模拟内部逻辑碎片、变量名/计数/距离/预算拼接，非玩家文案 |
| AllegianceDebug |  | Arcen.AIW2.External.HostOnlyJournalsAndAutosaveAndSimilarHandler::GeneratePersonalNotificationOnClientOrHost_BackgroundThread | 0049 | 确认不翻 | 调试/异常/空值措辞(flags=debug) |
| Considering  |  | Arcen.AIW2.External.AISentinelsFactionDeepInfo::UpdateExtragalacticBudgets ; Arcen.AIW2.External.MalwareFactionDeepInfo::LinkNewPlanets ; Arcen.AIW2.External.ElderlingsFactionDeepInfo::DoLongRangePlanning_OnBackgroundNonSimThread_Subclass ; Arcen.AIW2.External.ReapersFactionDeepInfo::GetNextLarvaPlanet ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass49_0::<GetNextLarvaPlanet>b__1 | 0123 ; 006D ; 0134 ; 010E ; 0033 ; 0100 ; 0033 ; 0100 | 确认不翻 | 安全闸命中: log |
| Dark Zenith Empire Overview | 暗天顶帝国概览 | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::ShowEmpireOverviewPopupIfNeeded | 0041 | 已修 | 玩家可见公告/提示拼接，已写入 manual_zh.AIWarExternalDeepProcessingCode.tsv |
| hit debugCode  |  | Arcen.AIW2.External.FireteamUtility::GetRegimentsForDisplay | 01AA | 确认不翻 | 安全闸命中: log |
| HostOnlyJournalsAndAutosaveAndSimilarHandler Error at debug stage  |  | Arcen.AIW2.External.HostOnlyJournalsAndAutosaveAndSimilarHandler::GeneratePersonalNotificationOnClientOrHost_BackgroundThread | 0169 | 确认不翻 | 安全闸命中: log |
| We will check  |  | Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass46_0::<DoLongRangePlanning_OnBackgroundNonSimThread_Subclass>b__2 ; Arcen.AIW2.External.ReapersFactionDeepInfo/<>c__DisplayClass46_0::<DoLongRangePlanning_OnBackgroundNonSimThread_Subclass>b__2 | 006E ; 006E | 确认不翻 | 源码中位于 ArcenDebugLog/tracingBuffer 调试追踪拼接 |

## 四、DEBUG 桶抽检（40/1028）

| 原文 | 类型.方法 | flags | 判定 | 依据 |
|---|---|---|---|---|
| '\t\tEnemy sphere planet ' | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::TraceEnemyPlanetsInTerritorialSphere | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| ' are attacking friendly planet ' | Arcen.AIW2.External.MarauderFactionDeepInfo::GenerateLogMessageForPlayer | 成句 | 已修 | 公告/提示缓冲拼接（Marauder GenerateLogMessageForPlayer 中央聊天公告），已写入译文 |
| ' DoPerSecond trace ends' | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| ' heading to ' | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::DoLongRangePlanning_OnBackgroundNonSimThread_Subclass;Arcen.AIW2.External.AstroTrainsFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| ' of ' | Arcen.AIW2.External.AIGuardPostAndCommandPlacer_Citadel::PlaceGuardPosts;Arcen.AIW2.External.DeathEffect_Necromancy::HandleDeathWithEffectApplied_AfterFullDeathOrPartOfStackDeath;Arcen.AIW2.External.AstroTrainsFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| ' spawning on planet ' | Arcen.AIW2.External.MarauderFactionDeepInfo::InvadePlanet;Arcen.AIW2.External.HumanResistanceFighterFactionDeepInfo::<DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly>g__SpawnOnTarget\|20_0 | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| ') is hostile  towards ' | Arcen.AIW2.External.HostOnlyJournalsAndAutosaveAndSimilarHandler::Debug_PrintAllFactionRelationships | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| '. My integer invasion time is ' | Arcen.AIW2.External.NanocaustFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| '>Risk Analyzers</color>: ' | Arcen.AIW2.External.RiskAnalyzerFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'AI spending ' | Arcen.AIW2.External.AISentinelsFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'AIReserves were in fully active, and total ms: ' | Arcen.AIW2.External.AIReservesFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'apkallu flagship is null' | Arcen.AIW2.External.ApkalluFactionDeepInfo::SpawnApkalluZiggurat | null | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Brute Force' | Arcen.AIW2.External.NanocaustFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Chromatic Horror</color> already reappeared on ' | Arcen.AIW2.External.ChromaticHorrorFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Could not find CPABunker in XML' | Arcen.AIW2.External.AISentinelsFactionDeepInfo::SpawnCPABunkersIfNecessary | could not | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Could not find Instigator Effect with id ' | Arcen.AIW2.External.InstigatorFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | could not | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Could not find tiberium vein type data' | Arcen.AIW2.External.TiberiumFactionDeepInfo::JoinAlliesIfNecessary;Arcen.AIW2.External.TiberiumFactionDeepInfo::SpawnNewVein | could not | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Dark Zenith LRP debugCode ' | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::DoLongRangePlanning_OnBackgroundNonSimThread_Subclass | debugcode | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Drones do not give the Dark Spire energy' | Arcen.AIW2.External.DarkSpireFactionDeepInfo::DoOnAnyDeathLogic_FromCentralLoop_NotJustMyOwnShips_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'DZ-HandlePrivateersLRP-trace' | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::HandlePrivateersLRP | trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Error in Outguard Update repair counters: ' | Arcen.AIW2.External.OutguardFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | error | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Exception in SpecialFaction_AstroTrains.DoOnAnyDeathLogic_MyFactionUnitsOnly_HostOnly stage ' | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::DoOnAnyDeathLogic_MyFactionUnitsOnly_HostOnly | exception | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Failed to initialize conversion list for ' | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::InitializeResourceConversionsIfNecessary | fail | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Handling request ' | Arcen.AIW2.External.OutguardFactionDeepInfo::DoPerSimStepLogic_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Hit exception during HandleUnitMarkups debugCode ' | Arcen.AIW2.External.ElderlingsFactionDeepInfo::HandleUnitMarkups | debugcode | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Hit exception in fallen spire LRP, debugCode ' | Arcen.AIW2.External.FallenSpireFactionDeepInfo::DoLongRangePlanning_OnBackgroundNonSimThread_Subclass | debugcode | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Hit exception in Helper_MakeThreatShipsFight debugCode ' | Arcen.AIW2.External.AISentinelsFactionDeepInfo::Helper_MakeThreatShipsFight | debugcode | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Hit exception in RelentlessWave AttackTargetPlanet debugCode ' | Arcen.AIW2.External.AIRelentlessAndBorderAggressionFactionDeepInfoRoot::AttackTargetPlanet | debugcode | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Hit exception in UpdateBeachheaders debugCode ' | Arcen.AIW2.External.SappersFactionDeepInfo::UpdateBeachheaders | debugcode | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Instigator-DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly-trace' | Arcen.AIW2.External.InstigatorFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | thread,trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Malware-GetFireteamLurkPlanet_OnBackgroundNonSimThread_Subclass-trace' | Arcen.AIW2.External.MalwareFactionDeepInfo::GetFireteamLurkPlanet_OnBackgroundNonSimThread_Subclass | thread,trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'No entries found for targeting list' | Arcen.AIW2.External.TargetListPlanningRoot::DoEntityFramePlanningLogic_TargetPrioritizing_SpecificSystem | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'planet ' | Arcen.AIW2.External.HumanResistanceFighterFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Reapers-IsPreferredTarget-trace' | Arcen.AIW2.External.ReapersFactionDeepInfo::IsPreferredTarget | trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Sappers-ProcessHabitats-trace' | Arcen.AIW2.External.SappersFactionDeepInfo::ProcessHabitats | trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Scourge-SendUnitToUpgradeStructureIfPossible-trace' | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::SendUnitToUpgradeStructureIfPossible;Arcen.AIW2.External.ScourgeFactionDeepInfo::SendUnitToUpgradeStructureIfPossible | trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'skipping because ForMark[system.DataForMark.MarkLevel.Ordinal].ShotsPerSalvo' | Arcen.AIW2.External.TargetListPlanningRoot::DoEntityFramePlanningLogic_TargetPrioritizing | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'SpireSidekick-HandleSpireDebris-trace' | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::HandleSpireDebris | trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Templar-IsPreferredTarget-trace' | Arcen.AIW2.External.TemplarFactionDeepInfo::IsPreferredTarget | trace | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |
| 'Triggering vengeance strike at ' | Arcen.AIW2.External.DarkSpireFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 成句 | 确认不翻 | 调试/跟踪/异常日志或规划追踪拼接；抽检方法体为 ArcenDebugLog/LogSingleLine/tracingBuffer |

## 五、IDENT 桶抽检（40/2025）

| 原文 | 类型.方法 | flags | 判定 | 依据 |
|---|---|---|---|---|
| '(bastion)' | Arcen.AIW2.External.MalwareFactionDeepInfo::LogAncientZigguratReach_ForDebug | 无空格短串 | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'AIGuardPostAndCommandPlacer_FourSpreadOutGuardPosts-pointsToAvoid' | Arcen.AIW2.External.AIGuardPostAndCommandPlacer_FourSpreadOutGuardPosts::.ctor | 键名/标识(驼峰11,长65) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'AIReservesFactionDeepInfo-UnassignedShipsByPlanet' | Arcen.AIW2.External.AIReservesFactionDeepInfo::.cctor | 键名/标识(驼峰7,长49) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'AISentinelsFactionDeepInfo-possibleDeploymentPointsOneAboveMark' | Arcen.AIW2.External.AISentinelsFactionDeepInfo::.ctor | 键名/标识(驼峰9,长63) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'Apkallu_InfusedEmpire_Start_ImmediateStart' | Arcen.AIW2.External.ApkalluInfusedHumanEmpireFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 键名/标识(驼峰3,长42) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'ApkalluFactionDeepInfo-TemenSpreadScratch' | Arcen.AIW2.External.ApkalluFactionDeepInfo::.ctor | 键名/标识(驼峰6,长41) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'ArkChiefOfStaff_DefeatWarpOut' | Arcen.AIW2.External.HumanResistanceFighterFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 键名/标识(驼峰6,长29) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'ArmadaGreaterMetalMine' | Arcen.AIW2.External.ArmadaFactionDeepInfo::TransformMine;Arcen.AIW2.External.ArmadaFactionDeepInfo::SpawnArmadaMine | 键名/标识(驼峰4,长22) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'Base_Lore_Reserves' | Arcen.AIW2.External.AIReservesFactionDeepInfo::DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly | 键名/标识(驼峰1,长18) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'BoringNecroNames' | Arcen.AIW2.External.NecromancerEmpireFactionDeepInfo::GetAvailableCityName | 键名/标识(驼峰3,长16) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'custom_int_DarkZenith_PercentTierOneForInvasion' | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::SpawnSidekickInitialStructures;Arcen.AIW2.External.GameCommand_CreateNewPlanet::DZPopulatePlanet | 键名/标识(驼峰6,长47) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'DarkZenithFactionDeepInfoRoot-LRPHarvesters' | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::.ctor | 键名/标识(驼峰6,长43) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'DefensiveDaemonTierTwo' | Arcen.AIW2.External.MalwareFactionDeepInfo::HandleFissures;Arcen.AIW2.External.MalwareFactionDeepInfo::ChooseNextDaemon;Arcen.AIW2.External.MalwareFactionDeepInfo::IsDefensiveDaemon | 键名/标识(驼峰4,长22) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'DysonFactionDeepInfo-DestForTransportsLRP' | Arcen.AIW2.External.DysonSidekickFactionDeepInfo::.cctor | 键名/标识(驼峰7,长41) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'DZ-GetNextConversion-WorkingStructuresOnThisPlanet' | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::GetNextConversion | 键名/标识(驼峰7,长50) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'EvuckDefenseTierThree' | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::getDefenseTag | 键名/标识(驼峰4,长21) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'FallenSpireFactionDeepInfo-KingKillersByPlanet' | Arcen.AIW2.External.SpireInfusedHumanEmpireFactionDeepInfo::.cctor;Arcen.AIW2.External.FallenSpireFactionDeepInfo::.cctor | 键名/标识(驼峰8,长46) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'Fuel_MajorArgonExtra' | Arcen.AIW2.External.StandardMapPopulator::SeedSpecialEntities_LateAfterAllFactionSeeding | 键名/标识(驼峰3,长20) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'HighHRFSpawn' | Arcen.AIW2.External.MarauderFactionDeepInfo::InvadePlanet;Arcen.AIW2.External.HumanResistanceFighterFactionDeepInfo::<DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_HostOnly>g__SpawnOnTarget\|20_0 | 单词(驼峰2) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'InstigatorPlacement_MeasureHopsToHumanPlanet' | Arcen.AIW2.External.NadirManager/<>c::<GetPlanetForNadirStructure>b__19_0;Arcen.AIW2.External.InstigatorFactionDeepInfo/<>c::<GetPlanetForInstigatorBase>b__16_0 | 键名/标识(驼峰6,长44) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'MajorDataCentersToSeed' | Arcen.AIW2.External.StandardMapPopulator::SeedSpecialEntities_LateAfterAllFactionSeeding | 键名/标识(驼峰5,长22) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'MalwareFactionDeepInfo-BreachResponseLRP' | Arcen.AIW2.External.MalwareFactionDeepInfo::.cctor | 键名/标识(驼峰6,长40) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'Mapgen_SeedStartingBaseUnit' | Arcen.AIW2.External.StandardMapPopulator::Helper_SeedStartingBaseUnit | 键名/标识(驼峰4,长27) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'Migrants-RepairOrWarpOutMigrants-friendlyTerritory' | Arcen.AIW2.External.MigrantFleetsFactionDeepInfo::RepairOrWarpOutMigrants | 键名/标识(驼峰6,长50) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'NA_Templar_Gameplay' | Arcen.AIW2.External.TemplarFactionDeepInfo::SpawnWaveLeaders | 键名/标识(驼峰1,长19) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'NecromancerEmpireFactionDeepInfo-NecropolisesLRP' | Arcen.AIW2.External.NecromancerEmpireFactionDeepInfo::.cctor | 键名/标识(驼峰6,长48) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'none' | Arcen.AIW2.External.FleetBehaviorLRP::DoLRP;Arcen.AIW2.External.FleetBehaviorLRP::RunHunterMode;Arcen.AIW2.External.MalwareFactionDeepInfo::HandleZigguratsLRP | 单词(驼峰1) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'PlanetsPerBubble' | Arcen.AIW2.External.Mapgen_D18_Bubbles::GenerateMapStructureOnly | 键名/标识(驼峰3,长16) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'RenegadeSpireFactionDeepInfo-DefilersLRP' | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::.cctor | 键名/标识(驼峰6,长40) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'SapperHabitatsLRP' | Arcen.AIW2.External.SappersFactionDeepInfo::DoLongRangePlanning_OnBackgroundNonSimThread_Subclass | 键名/标识(驼峰3,长17) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'ScourgeFactionDeepInfo-LongRangePlanningFortresses' | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::.ctor;Arcen.AIW2.External.ScourgeFactionDeepInfo::.ctor | 键名/标识(驼峰7,长50) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'ScourgeWarriorBase' | Arcen.AIW2.External.DeathEffect_Nanocaustation::HandleDeathWithEffectApplied_AfterFullDeathOrPartOfStackDeath;Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::upgradeThisWarriorOrBuilder_OnMainSimOnly;Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::UpgradeNeophytesIfNecessary_OnMainSimOnly | 键名/标识(驼峰3,长18) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'SpawnAntiScourgeOne' | Arcen.AIW2.External.ScourgeInfusedHumanEmpireFactionDeepInfo::SpawnNadir | 键名/标识(驼峰4,长19) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'SpireDefenderTierTwo' | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::getDefenseTag | 键名/标识(驼峰4,长20) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'SpireSidekickFactionDeepInfo-WorkingPlanetsLRP' | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::.cctor | 键名/标识(驼峰7,长46) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'StartingForcefieldGenerator' | Arcen.AIW2.External.ScourgeInfusedHumanEmpireFactionDeepInfo::SeedUnitsOnStartingPlanetDuringMapGen;Arcen.AIW2.External.ApkalluInfusedHumanEmpireFactionDeepInfo::SeedUnitsOnStartingPlanetDuringMapGen;Arcen.AIW2.External.SpireInfusedHumanEmpireFactionDeepInfo::SeedUnitsOnStartingPlanetDuringMapGen | 键名/标识(驼峰3,长27) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'TemplarHighTierStructure' | Arcen.AIW2.External.TemplarFactionDeepInfo::SeedStartingEntities_EarlyMajorFactionClaimsOnly;Arcen.AIW2.External.TemplarFactionDeepInfo::MarkUpCastles | 键名/标识(驼峰4,长24) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'TSR_Spire_InfusedEmpireIntroduction' | Arcen.AIW2.External.SpireInfusedHumanEmpireFactionDeepInfo::HandleJournal | 键名/标识(驼峰3,长35) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'WarpingInMarauderOutpost' | Arcen.AIW2.External.MarauderFactionDeepInfo::DoLongRangePlanning_OnBackgroundNonSimThread_Subclass;Arcen.AIW2.External.MarauderFactionDeepInfo::AddOrUpgradeOutposts;Arcen.AIW2.External.MarauderFactionDeepInfo::SpawnMark1Outpost_MayReturnNull | 键名/标识(驼峰4,长24) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |
| 'ZenithArchitravePerUnitBaseInfo' | Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::ProduceDefenses;Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::ProduceShipsIfNecessary;Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::ProduceRegularShips | 键名/标识(驼峰6,长31) | 确认不翻 | 驼峰键名/类型名/资源键/内部标识，不翻译 |

## 六、存疑清单（共 429 条）

### 6.2 其余存疑条目（429 条）

- 多为规划/寻路/播种方法中的英文碎片与无空格词，源码分叉中不存在；按规则暂不翻译，待 IL 复核。
- 形状分布：frag/text 371 条、单词 11 条、驼峰标识 70 条。

### 6.3 第二轮复核改判为确认不翻（2 条）

| 原文 | 类型.方法 | 判定 | 依据 |
|---|---|---|---|
| Not enough budget to invade: {0} < {1}\n | Arcen.AIW2.External.MarauderFactionDeepInfo::MaybeInvadePlanet | 确认不翻 | MaybeInvadePlanet 内 tracingBuffer.Add 调试/决策追踪（含 {0} < {1} 预算比较与换行），非玩家公告 |
| The Lamassu | Arcen.AIW2.External.ApkalluFactionDeepInfo::HandleLamassuStates | 确认不翻 | 单位名称兜底默认值（fleet.GetName() ?? "The Lamassu" 分支），属专名/名称占位，非公告或提示文案 |

## 七、批量规则与未逐条展开条目

- MAYBE 桶中除已修与第六节存疑外，其余按以下规则批量判为确认不翻：安全闸命中；调试/异常措辞；源码核对为 tracingBuffer/ArcenDebugLog 追踪拼接；规划/模拟内部变量、计数、距离、预算、档位拼接；名称池专名。
- IDENT/SKIP 桶整桶按键名/格式串规则不翻，抽检见第四、五节。
- 未改动：共享 `manual_zh.tsv`、`merged.json`、任何 DLL 二进制；未运行 build/deploy/patch 脚本，未做 git 提交。
