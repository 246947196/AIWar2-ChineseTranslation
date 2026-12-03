# 审计报告：AIWarExternalVisualizationCode.dll

- 仓库根：`D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation`
- 审计对象：`DLLBin\AIWarExternalVisualizationCode.dll`（当前版本 DLL + IL 译文补丁）
- 输入：`audit\_dump\AIWarExternalVisualizationCode.cand.tsv`（去重 756 条）、`audit\_dump\AIWarExternalVisualizationCode.ctx.tsv`（类型::方法 / IL 偏移 / 字面量）
- 参考源码：`DLLSource\AIWarExternalVisualizationCode\src\`（7 月分叉，仅上下文参考）
- 译文文件：`tools\ilpatch\manual_zh.AIWarExternalVisualizationCode.tsv`（UTF-8 无 BOM、LF；未改动共享 `manual_zh.tsv`）

## 一、结论摘要

| bucket | 条数 | 已修 | 确认不翻 | 存疑 |
|---|---:|---:|---:|---:|
| UI | 15 | 0 | 15 | 0 |
| MAYBE | 299 | 10 | 284 | 5 |
| DEBUG | 72 | 1 | 71 | 0 |
| IDENT | 308 | 0 | 308 | 0 |
| SKIP | 62 | 0 | 61 | 1 |
| **合计** | **756** | **11** | **739** | **6** |

- 已修（写入译文 TSV）：**11** 条，均为玩家可见的聊天提示/悬浮提示/结局旁白片段；原文已逐条用 `dump-ldstr` 回查，确为 DLL 中真实存在的字面量。
- 存疑：**6** 条，证据不足，暂不翻译（详见第三节）。
- 确认不翻：**739** 条，含调试/异常日志、内部枚举与标签键、着色器属性名、资源路径、富文本标签、安全闸命中串。

### 部署副本哈希核对（SHA256）

| 副本 | SHA256（前 12 位） | 全量 | 结论 |
|---|---|---|---|
| `DLLBin\AIWarExternalVisualizationCode.dll`（审计目标） | `16A65C7C55C7` | `16A65C7C55C79C71DB13F196930B57C5BC23EE0746383B7F9687047561A0D81B` | — |
| `GameData\ModdableLogicDLLs\AIWarExternalVisualizationCode.dll`（部署副本） | `16A65C7C55C7` | `16A65C7C55C79C71DB13F196930B57C5BC23EE0746383B7F9687047561A0D81B` | **SAME**（与主控预期 `16A65C7C55C7` 一致） |
| `ReliableDLLStorage\ArcenDLLs\AIWarExternalVisualizationCode.dll`（原始基线，仅供参照） | `DA16B83C1C10` | `DA16B83C1C107B0A67305CE76696787D02EAEB113E9731FBE4F5BBCAB76CBDA6` | 不同属正常，未改动 |

## 二、已修条目明细（11 条，已写入译文 TSV）

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
|  are immobile |  个单位无法移动 | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 08F7 | 已修 | 玩家可见：选中单位无法移动的派遣失败原因，经 `QueueChatMessageOrCommand(ShowLocallyOnly)` 发出；片段拼接在数量之后。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
|  are station-keepers |  个驻防单位 | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 092E | 已修 | 玩家可见：驻防单位无法派遣的原因提示，聊天消息片段。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
|  are loading into a transport |  个正在登上运输舰 | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 0965 | 已修 | 玩家可见：正在登船运输舰的单位无法派遣的原因提示，聊天消息片段。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
| Builders present here cannot do the work because:  | 此处的建造单位无法执行建造，原因： | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 0280 | 已修 | 玩家可见：直接建造时建造单位不可用的原因前缀，聊天消息（后接拒绝原因枚举）。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
| No builders available here, or all of the builders are crippled or nonfunctional for some other reason! | 此处没有可用的建造单位，或所有建造单位均已瘫痪、因其他原因无法工作！ | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 0149 | 已修 | 玩家可见：星球上无可用建造单位的整句聊天提示。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
| \nRemaining Orichalcum:  | \n剩余奥利哈钢： | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_CuendillarAmount::WriteToPlanetTooltip | 000B | 已修 | 玩家可见：星球悬浮提示中的剩余资源标签；Orichalcum 资源显示名依 XML `display_name` 作“奥利哈钢”。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
|  was settled out of desperation.  We now have an entire galaxy in which humans can grow and learn in peace.\n\n |  是出于绝望才定居的。如今人类已拥有一整个可以和平成长与求知的银河。\n\n | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 068A | 已修 | 玩家可见：胜利结局旁白（人类分支）拼接段；译文对照 7 月源码同段既有中文措辞，保留前导空格与结尾换行。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
|  becomes a pilgrimage location for future Spire, Zenith, Templar and Neinzul to visit and remember the struggle that forged your coalition into iron.\n\nYour  |  将成为未来尖塔族、赞尼西族、圣殿骑士与尼因祖尔族前来朝圣、铭记铸就你联盟之斗争的地方。\n\n你的  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 06D7 | 已修 | 玩家可见：胜利结局旁白（戴森侧支分支）拼接段；专名依 7 月源码既有译名（尖塔族/赞尼西族/圣殿骑士/尼因祖尔族）；结尾 `Your ` 对应后接中文“舰队”，译作“你的 ”。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
|  is transformed into a vast essence harvesting facility, powering your empire.\n\nYour  |  被改造成一座巨型精华采集设施，为你的帝国供给能量。\n\n你的  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0717 | 已修 | 玩家可见：胜利结局旁白（亡灵法师分支）拼接段；对照 7 月源码同段中文。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
|  is the new home of your flourishing people; Terran and Skarrith united in peace.\n\nYour  |  是你繁荣人民的新家园；人类与基尔拉提人和平团结在一起。\n\n你的  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0757 | 已修 | 玩家可见：胜利结局旁白（舰队/Armada 分支）拼接段；Skarrith 依 7 月源码作“基尔拉提人”。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |
|  fleet was instrumental in your victory. |  舰队对你的胜利起到了关键作用。 | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 07D6 | 已修 | 玩家可见：胜利结局旁白收尾片段；措辞与同 DLL 既有译文“舰队对你的胜利起到了关键作用”对齐。；已写入 `manual_zh.AIWarExternalVisualizationCode.tsv` |

## 三、存疑清单（6 条，暂不翻译）

| 原文 | DLL | 类型.方法 | IL偏移 | 缺什么证据 |
|---|---|---|---|---|
| The machine menace has finally been put to rest, thanks to your efforts. After this climactic struggle, the last of their processors have been brutally destroyed by the enraged Skarrith.\n\nThe Starbase on  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 074A | 结局旁白拼接段；尾部 “The Starbase on ” 跨星球名插入，7 月分叉源码无对应整段既有中文；需在当前版本 IL 中核对拼接顺序，并确认“基尔拉提人”专名既有译法后再翻。 |
| The machine menace has been put to rest, and the Apostate has fallen. Now you can resume your journey in peace.\n\nYour  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 07AD | 结局旁白；该胜利分支未见于 7 月分叉源码；Apostate 专名中文译名缺既有依据，需对照游戏内文本或术语表确认。 |
| The machine menace has finally been put to rest, thanks to your efforts. The Malware rule the Apsu, but perhaps you can find peace in this galaxy.\n\nYour  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 07CF | 结局旁白；Malware、Apsu 专名中文译名缺既有依据，且与后接中文“舰队…”片段的人称衔接需在游戏内核验。 |
| When the Apostate fell, the Apkallu rejoiced. Now they can continue their journey in peace.\n\n | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 062C | 结局旁白；Apkallu、Apostate 专名译名缺既有依据，需对照势力 display_name 与术语表确认。 |
| From: Exaron the Seventh. Thanks. Joy. A victory, but not without pain.\n\n | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 065F | 结局旁白信件落款；Exaron the Seventh 专名与整句口吻缺既有译法对照，暂不猜译。 |
| , because it has not been explored via scouting and the "Hide Unexplored Planets" setting was enabled. | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 03E4 | 聊天提示原因片段（派遣单位路径）；7 月源码仅在镜头移动路径给出整句中文与设置名「隐藏未探索星球」，派遣路径当前版本的片段—星球名衔接语序未在源码中对照，需游戏内核验后再翻。 |

## 四、UI bucket 逐条判定（15 条）

UI 方法（Display/Tooltip/Window 等）命中的候选，逐条核对 ctx 偏移与参考源码。

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| ApkalluFissure |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_Targets/<>c::<PickOtherThingsToShow>b__0_0;GalaxyMapDisplayMode_Targets/<>c::<PickOtherThingsToShow>b__0_0 | 0079,0079 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Capturable |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_Targets/<>c::<PickOtherThingsToShow>b__0_0;GalaxyMapDisplayMode_Targets/<>c::<PickOtherThingsToShow>b__0_0;GalaxyMapDisplayMode_DeepstrikeIntegration/<>c__DisplayClass1_0::<ShowNormalIcons>b__0;GalaxyMapDisplayMode_DeepstrikeIntegration/<>c__DisplayClass1_0::<ShowNormalIcons>b__0;GalaxyMapDisplayMode_SpyNetwork::<PickOtherThingsToShow>g__evaluator\|3_0;GalaxyMapDisplayMode_Normal::ShowNormalIconsEvaluator | 0031,0031,0049,0049,0081,0048 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| CorruptedZiggurat |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_Targets/<>c::<PickOtherThingsToShow>b__0_0;GalaxyMapDisplayMode_Targets/<>c::<PickOtherThingsToShow>b__0_0 | 008B,008B | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| EssenceGranter |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_Necromancer::PickOtherThingsToShow | 005B | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Friendly To Players |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0 | 01F5,0202,0211,021E,01F5,0202,0211,021E | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| GalaxyMapDisplayMode_ElderlingInformation.WriteLeftRightTextPerDisplayModeType Error at debug stage  |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_ElderlingInformation::WriteLeftRightTextPerDisplayModeType | 02E2 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Hit exception in SortFactionsForDisplay cb_factionSortDebugCode  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::ExpensiveCalculateSortedListOfFactionsForDisplay | 0075 | 确认不翻 | 调试/异常日志输出（异常体/警告/计时），不面向玩家 |
| Hostile To All |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0;BattlefieldVisualSingleton/<>c::<ExpensiveCalculateSortedListOfFactionsForDisplay>b__94_0 | 022D,023A,0249,0256,022D,023A,0249,0256 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| MalwareNexus |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_Targets/<>c::<PickOtherThingsToShow>b__0_0;GalaxyMapDisplayMode_Targets/<>c::<PickOtherThingsToShow>b__0_0 | 0055,0055 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| NecromancerAmplifier |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_Necromancer::PickOtherThingsToShow | 00A3 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| ProgressReducer |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_Reducers/<>c::<PickOtherThingsToShow>b__0_0;GalaxyMapDisplayMode_Reducers/<>c::<PickOtherThingsToShow>b__0_0;GalaxyMapDisplayMode_DeepstrikeIntegration/<>c__DisplayClass1_0::<ShowNormalIcons>b__0;GalaxyMapDisplayMode_DeepstrikeIntegration/<>c__DisplayClass1_0::<ShowNormalIcons>b__0;GalaxyMapDisplayMode_SpyNetwork::<PickOtherThingsToShow>g__evaluator\|3_0;GalaxyMapDisplayMode_Normal::ShowNormalIconsEvaluator | 0010,0010,0037,0037,006F,0036 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Spy |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_SpyNetwork::GetHumanSpyCount;GalaxyMapDisplayMode_SpyNetwork::<PickOtherThingsToShow>g__evaluator\|3_0 | 002D,0022 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| TemplarRift |  | AIWarExternalVisualizationCode.dll | GalaxyMapDisplayMode_Necromancer::PickOtherThingsToShow | 0091 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Warning: WriteEntityPlanetViewText encountered exception on debugLine== |  | AIWarExternalVisualizationCode.dll | BaseGalaxyMapDisplayMode::WriteEntityPlanetViewText | 049B | 确认不翻 | 调试/异常日志输出（异常体/警告/计时），不面向玩家 |
| Warning: WriteNameText found planet == null |  | AIWarExternalVisualizationCode.dll | BaseGalaxyMapDisplayMode::WriteNameText | 0003 | 确认不翻 | 调试/异常日志输出（异常体/警告/计时），不面向玩家 |

## 五、MAYBE bucket 逐条判定（299 条）

中性方法候选，逐条核对：绝大多数为可视化器（Shot/Squad/Ship/Render）调试片段、实体标签/类型键与着色器属性名；玩家可见条目已在第二、三节单列。

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
|    Checking granted '{0}' |  | AIWarExternalVisualizationCode.dll | GalaxyMapTextboxFunction_FindAnything::PickOtherThingsToShow | 01A3 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|    Is a match! |  | AIWarExternalVisualizationCode.dll | GalaxyMapTextboxFunction_FindAnything::PickOtherThingsToShow | 01D7 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|   but only got  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 077F | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|   ordering a ship  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleLODsAndShipPartAnimationsForSquad | 0282 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  (LOD crossfade) |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 00DD,00DD | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  (multi shot case) |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 0942 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  (single shot case). Prev  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 0A67 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  (unknown ship) |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff | 0321 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  accumulated time  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::UpdateShotViaLerpToCurrentTarget;ShotVisualizer::UpdateShotViaLerpToFinalLocation | 03C4,04F6,0243,01B2 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  are immobile |  个单位无法移动 | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 08F7 | 已修 | 玩家可见文本，译文见第二节 |
|  are loading into a transport |  个正在登上运输舰 | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 0965 | 已修 | 玩家可见文本，译文见第二节 |
|  are station-keepers |  个驻防单位 | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 092E | 已修 | 玩家可见文本，译文见第二节 |
|  at  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::EmitOnAOEParticles | 0139 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  at end of shot movement |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::DoShotMovement | 052C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  at start of shot movement. Elapsed time:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::DoShotMovement | 00AA | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  becomes a pilgrimage location for future Spire, Zenith, Templar and Neinzul to visit and remember the struggle that forged your coalition into iron.\n\nYour  |  将成为未来尖塔族、赞尼西族、圣殿骑士与尼因祖尔族前来朝圣、铭记铸就你联盟之斗争的地方。\n\n你的  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 06D7 | 已修 | 玩家可见文本，译文见第二节 |
|  code path  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::TryWiringUpShotToTarget | 0544 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  current location:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToFinalLocation | 01E1 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  CurrentPosition being forcibly updated to:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff | 0122 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  CurrentSimFrameVisualOnly  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates | 03EC | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  delay before showing:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::TryWiringUpShotToTarget | 0573 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  destination  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToFinalLocation | 01FE | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  dist  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::SetLocationBasedOnComplicatedStuff | 0407,0539 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  dithered instances in  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 0131,01A4,0131,01A4 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  draw calls, on top of  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 0148,01BB,0148,01BB | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  dying progress  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates;SquadVisualizer::CheckSquadForUpdates;SquadVisualizer::CheckSquadForUpdates;SquadVisualizer::CheckSquadForUpdates | 00E3,014B,02CF,0337 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  fatalDamageTaken:  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates | 0440 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  fleet was instrumental in your victory. |  舰队对你的胜利起到了关键作用。 | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 07D6 | 已修 | 玩家可见文本，译文见第二节 |
|  for ship:  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.ctor | 037D | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  for shot:  |  | AIWarExternalVisualizationCode.dll | ShotRenderManagerGroup::.ctor;ShotRenderManagerGroup::.ctor | 0186,0296 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  fornatobject:  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::DealWithNullSubInstanceRenderer | 00BC | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  frames.  Busiest ship frame:  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 011C,011C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  from  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeScorchOverlayMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeScorchOverlayMaterialOrNull | 0295,0295 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  from. |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeDimmedAdditiveOverlayMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeDimmedAdditiveOverlayMaterialOrNull | 000E,000E | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  Gimbal |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::.ctor;GimbalVisualizer::UpdateValuesIfDirty | 023D,0156 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  has landed a hit! |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToFinalLocation | 0274 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  has taken fatal damage (multi shot):  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 055E | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  has taken fatal damage (single shot):  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 0610 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  hitting squad  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 0703 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  idx  |  | AIWarExternalVisualizationCode.dll | GenericObjectVisualizer::GetWormholeStatus | 0094 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  instances in  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 015F,01D2,015F,01D2 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  is aiming for sqaud  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad;ShotVisualizer::ReactToShotHittingSquad | 01C8,02C4 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  is in display mode  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::DoShotMovement;ShotVisualizer::DoShotMovement | 008E,0510 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  is not going to show until  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToCurrentTarget | 0073 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  is removed from the burning list deactivated |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleLODsAndShipPartAnimations | 0234 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  is the new home of your flourishing people; Terran and Skarrith united in peace.\n\nYour  |  是你繁荣人民的新家园；人类与基尔拉提人和平团结在一起。\n\n你的  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0757 | 已修 | 玩家可见文本，译文见第二节 |
|  is transformed into a vast essence harvesting facility, powering your empire.\n\nYour  |  被改造成一座巨型精华采集设施，为你的帝国供给能量。\n\n你的  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0717 | 已修 | 玩家可见文本，译文见第二节 |
|  lerping to current target  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::UpdateShotViaLerpToCurrentTarget | 038E,04C0,0203 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  lerping to final destination  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToFinalLocation | 017C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  new location requested; the current location is  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::SetLocationBasedOnComplicatedStuff | 041B,054D | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  new speed  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::SetLocationBasedOnComplicatedStuff | 03F3,0525 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  non-shield. Trying to kill  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 02F0 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  OriginalDisplay:  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleForcefieldIfAny | 0139 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  other ship draw calls. |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 01E9,01E9 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  other ship draw calls.  Most ships fading:  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 0176,0176 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  overlay from, so multi-phased ships draw as normal. |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeMultiPhaseOverlayMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeMultiPhaseOverlayMaterialOrNull | 000E,000E | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  owned by  |  | AIWarExternalVisualizationCode.dll | GenericObjectVisualizer::GetWormholeStatus | 0082 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  previous location  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToCurrentTarget | 0272 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  previous speed speed  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::SetLocationBasedOnComplicatedStuff | 03DB,050D | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ready to die |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates;SquadVisualizer::CheckSquadForUpdates | 0161,034D | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  RelatedTypeData:  |  | AIWarExternalVisualizationCode.dll | ShipVisualizer::Activate | 004E | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  removal, lastFrame path. lastFrame  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates | 03DA | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  requested for  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff | 00F6 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  Resulting shotdisplay:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::TryWiringUpShotToTarget | 0556 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  setting needsToExplode |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleLODsAndShipPartAnimationsForSquad | 0081 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  shield path |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 01F4 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ships dying  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates | 041F | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ships dying:  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::AddSingleShip | 00B2 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ships in  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad;ShotVisualizer::ReactToShotHittingSquad | 0407,0BF4 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ships living  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates | 03FE | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ships living:  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::AddSingleShip | 0094 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ships), last  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 0107,0107 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ships,  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 018D,018D | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  ships. EntireSquadKiller:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 0304 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  Shot Display Type! |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::DoShotMovement | 04C1 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  shot location  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToCurrentTarget | 0223 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  Skip GenericObjectVisualizer init!  Already did it? selfT:  |  | AIWarExternalVisualizationCode.dll | GenericObjectVisualizer::Init | 0039 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  speed  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToCurrentTarget;ShotVisualizer::UpdateShotViaLerpToFinalLocation | 025A,01C9 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  squad  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad;ShotVisualizer::ReactToShotHittingSquad;ShotVisualizer::ReactToShotHittingSquad | 041E,0543,05F5 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  steps have elapsed. Currently at  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::UpdateShotViaLerpToCurrentTarget | 0089 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  target is  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::SetLocationBasedOnComplicatedStuff | 0466,0598 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  theoretical max 1 |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::AddSingleShip | 00D0 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  Time remaining:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::SetLocationBasedOnComplicatedStuff;ShotVisualizer::UpdateShotViaLerpToFinalLocation | 03AE,04E0,019C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  to take lethal damage because the squad is dying |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleLODsAndShipPartAnimationsForSquad | 0298 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  TryWiringUpShotToTarget early exit (shot already has information) |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::TryWiringUpShotToTarget | 0051 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  TryWiringUpShotToTarget: Heading toward  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::TryWiringUpShotToTarget | 0524 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  was attempted to be used as type  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::.ctor | 014F | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
|  was settled out of desperation.  We now have an entire galaxy in which humans can grow and learn in peace.\n\n |  是出于绝望才定居的。如今人类已拥有一整个可以和平成长与求知的银河。\n\n | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 068A | 已修 | 玩家可见文本，译文见第二节 |
|  with a  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 0791 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ' could not be found! |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::PlayNetworkSoundPlaybackRequest | 006C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ' from filename  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::DealWithNullSubInstanceRenderer | 0059 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ' has not been properly set up. |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 41A3 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| '; expected edge colour hex,noise tiling,skin brightness. |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::TryParseBurnVariant | 0061 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| '; expected hex,intensity or -. |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::ParseDeathExplosionTints | 00AD | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| (NotApplicable) |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::DealWithNullSubInstanceRenderer | 0073 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ) can't be made additive, so hull pops use hard-edged discs. |  | AIWarExternalVisualizationCode.dll | ShotRenderManagerGroup::MakeHullGlowMaterialOrNull | 0068 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| , because it has not been explored via scouting and the "Hide Unexplored Planets" setting was enabled. |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 03E4 | 存疑 | 聊天提示原因片段（派遣单位路径）；7 月源码仅在镜头移动路径给出整句中文与设置名「隐藏未探索星球」，派遣路径当前版本的片段—星球名衔接语序未在源码中对照，需游戏内核验后再翻。 |
| , figuring out colour |  | AIWarExternalVisualizationCode.dll | GenericObjectVisualizer::GetWormholeStatus | 00AB | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| , which is more than 1023, so not allowed... |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::Render;ShipRenderManagerGroup/RenderStatusRenderer::Render | 0055,0055 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| . Shot is at ZEROZERO |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff | 0475 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| : could not read ' |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::TryParseBurnVariant | 005B | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| <pos=100> |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded | 02E8,0302,031C,0336,0350,036A,0384,039E,03B8,03D2 | 确认不翻 | 富文本位置/尺寸/颜色标签，原样保留 |
| <pos=70> |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded | 0246,0270,028A,02A4 | 确认不翻 | 富文本位置/尺寸/颜色标签，原样保留 |
| <pos=80> |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded | 02CE | 确认不翻 | 富文本位置/尺寸/颜色标签，原样保留 |
| <pos=90> |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::AddTextIfNeeded | 0212,022C | 确认不翻 | 富文本位置/尺寸/颜色标签，原样保留 |
| [perf] ClickHandling() took {0} ms |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate | 082F | 确认不翻 | 调试/异常日志输出（异常体/警告/计时），不面向玩家 |
| [perf] FindHoveredSquadByRadius() took {0} ms |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate | 05C4 | 确认不翻 | 调试/异常日志输出（异常体/警告/计时），不面向玩家 |
| [perf] FindHoveredSquadByRaycast() took {0} ms |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate | 0449 | 确认不翻 | 调试/异常日志输出（异常体/警告/计时），不面向玩家 |
| ActiveShots |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::.ctor | 002D | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| after hit:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 0BD4 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| AggroInvisible |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0D02 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| AIAccelerator |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 08E8 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| AIPOnClaim |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 11D4 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| AIPOnDeath |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 11BF | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| AIW2/ArcFlicker |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0049 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| AIW2ProcGen/EventHorizon |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0041 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| AIW2ProcGen/ZonePreview |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.ctor;ShipRenderManagerGroup::.cctor | 01DC,0039 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| AIWarpPoint |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0DAA | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ApkalluEmpire |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 052B | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ApkalluLamassu |  | AIWarExternalVisualizationCode.dll | ShipVisualizer::GetDormantSlump | 004D | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| ApkalluSidekick |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 05A7 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Arcen/Clay Vertex Triplanar |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0071 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Comb-Em CubeM HSV |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0061 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Comb-Em CubeM HSV Animated Diffuse |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0069 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Comb-Em CubeM HSV Radial UVS |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0094 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Comb-Em Mul2x Diffuse Plus Double Diff And Emiss HSV |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0079 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Parallax F-Interior Unlit Rot V-Rot |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0059 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Parallax F-Interior Unlit Rot V-Rot Cracked |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0051 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Parallax F-Interior Unlit Rotational |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 008B | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Shot Emissive |  | AIWarExternalVisualizationCode.dll | ShotRenderManagerGroup::BuildPopMeshAndMaterials | 0073 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Arcen/Standard Specular LODDither |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.cctor | 0082 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| ArmadaEmpire |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0554 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| assets/effects/factionpip/factionpip.mat |  | AIWarExternalVisualizationCode.dll | FactionPipVisuals::GetMaterials | 002F | 确认不翻 | 资源路径/文件名，非显示文本 |
| assets/effects/factionrim/factionrim.mat |  | AIWarExternalVisualizationCode.dll | FactionRimVisuals::GetMaterialOrNull | 0024 | 确认不翻 | 资源路径/文件名，非显示文本 |
| assets/effects/orderline/orderline.mat |  | AIWarExternalVisualizationCode.dll | OrderLineVisuals::GetMaterial | 0022 | 确认不翻 | 资源路径/文件名，非显示文本 |
| Attempted to kill  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 0756 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Attempting to add ship to  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::AddSingleShip | 0068 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| AttractantField |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0A0E | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Attritioner |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0D95 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Attritions |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 11E9 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Before hit:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 03E7 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| BlackHole |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0ACB | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| BUG: a squad is ordered to explode but has not taken lethal damage |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates | 0231 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| BUG: Ship is no longer spawning, so it should not have called UpdateAntiSpawnStatus |  | AIWarExternalVisualizationCode.dll | ShipVisualizer::UpdateAntiSpawnStatus | 0008 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| BUG: Ship is no longer spawning, so it should not have called UpdateSpawnStatus |  | AIWarExternalVisualizationCode.dll | ShipVisualizer::UpdateSpawnStatus | 0008 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| BUG: shipsTakingHits[ |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 08F1 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Builders present here cannot do the work because:  | 此处的建造单位无法执行建造，原因： | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 0280 | 已修 | 玩家可见文本，译文见第二节 |
| ByAICost |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::SortAllCategories | 014A,027C | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ByAIValue |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::SortAllCategories | 01F4,0324 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ByAlbedo |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::SortAllCategories | 0128,0252 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ByArmor |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::SortAllCategories | 0106,0228 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ByEngine |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::SortAllCategories | 0139,0267 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ByMass |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::SortAllCategories | 015B,01BF | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ByName |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::SortAllCategories | 01AA | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| BySpeed |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::AddTextIfNeeded;UnitEncyclopediaSortStyle_Main::SortAllCategories | 0117,023D | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| C |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::TryUpdatingTargetPoint | 00A3 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| can't deploy outguard: no currentPlanet |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 0328 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| can't deploy outguard: no local player faction found |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 0315 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Ceasefire |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0AE0 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Checking for match on '{0}' |  | AIWarExternalVisualizationCode.dll | GalaxyMapTextboxFunction_FindAnything::PickOtherThingsToShow | 0116 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| CheckSquadForUpdates error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 008B | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| Cloaking |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 06EF | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Colors |  | AIWarExternalVisualizationCode.dll | ShotRenderManagerGroup::MakePopMaterial | 002C | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Custom/ShipExplosion New Additive |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::GetEvenBurnNoiseOrNull;ShipRenderManagerGroup/RenderStatusRenderer::GetEvenBurnNoiseOrNull | 0099,0099 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| death_explosion_variant_colors: could not read ' |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::ParseDeathExplosionTints | 00A6 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| DeathSpawn |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 11AA | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| deploying outguard {0} at {1} on planet {2} |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 033B | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| DrawSquadRanges error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 0237 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| DroneSpawner |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 07E6 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Dropping an effect for shot  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::EmitOnAOEParticles | 0112 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| DysonEmpire |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0541 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| DysonSidekick |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0515 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Electrotoxic |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0810 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Elite |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 1213 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| exception at debugstage {0}\n{1} |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::UpdateSquadForcefieldsAndSuch | 0056 | 确认不翻 | 调试/异常日志输出（异常体/警告/计时），不面向玩家 |
| exception in PlanetViewSelector.RunUpdate()\n{0} |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate | 09C1 | 确认不翻 | 调试/异常日志输出（异常体/警告/计时），不面向玩家 |
| Exeption in HandleMouseEvent_GalaxyView right-click code:  |  | AIWarExternalVisualizationCode.dll | GalaxyViewSelector::HandleMouseEvent_GalaxyView | 08E8 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| FactionPip |  | AIWarExternalVisualizationCode.dll | FactionPipVisuals::GetMaterials;FactionPipVisuals::GetMaterials | 00E0,0169 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| FFHarmonics |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0DBF | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| FFImmune |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0743 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Filling array [{0}] with '{1}' |  | AIWarExternalVisualizationCode.dll | GalaxyMapTextboxFunction_FindAnything::PickOtherThingsToShow | 0374 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Forcefield |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 1195 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| From: Exaron the Seventh. Thanks. Joy. A victory, but not without pain.\n\n |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 065F | 存疑 | 结局旁白信件落款；Exaron the Seventh 专名与整句口吻缺既有译法对照，暂不猜译。 |
| FuelArgon |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0A77 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| FuelRadon |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0AA1 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| FuelXenon |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0A8C | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| GimbalVisualizers |  | AIWarExternalVisualizationCode.dll | GimbalVisualizer::.cctor | 0000 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| GravityField |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 07A7 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| GreaterMetabolization |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter;UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 3B7F,3C80 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| GuardFreer |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 1180 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Hackable |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0704 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| handleLODsAndShipPartAnimations. Burning  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleLODsAndShipPartAnimations | 01C8 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| HandleSquadShipCreationRequests error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 03E1 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| Hardened |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0719 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Harmonic |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 072E | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| HIT |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate;PlanetViewSelector::RunUpdate | 0392,03CC | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Hit Null shot when rewiring |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 07E7 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Impact pops:  |  | AIWarExternalVisualizationCode.dll | ShotRenderManagerGroup::MakeHullGlowMaterialOrNull | 002C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Impact pops: no loaded shot material uses Arcen/Shot Emissive yet, so pops are off until one loads. |  | AIWarExternalVisualizationCode.dll | ShotRenderManagerGroup::BuildPopMeshAndMaterials | 00B1 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Instancing not enabled on material  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup::.ctor;ShotRenderManagerGroup::.ctor;ShotRenderManagerGroup::.ctor | 0371,017B,028A | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Invulnerability |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0A4D | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Is a match! |  | AIWarExternalVisualizationCode.dll | GalaxyMapTextboxFunction_FindAnything::PickOtherThingsToShow | 0150 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| itr is not an IRelatedEntity?? its {0} |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::<RunUpdate>g__CheckHit\|10_0 | 001D | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Lethal damage, moved to dying:  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleLODsAndShipPartAnimationsForSquad | 001C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| list IDs:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleLODsAndShipPartAnimations;ShotVisualizer::ReactToShotHittingSquad;ShotVisualizer::ReactToShotHittingSquad;SquadVisualizer::HandleLODsAndShipPartAnimationsForSquad | 0172,035B,0B48,02E9 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| LOD crossfade ( |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 00DD,00DD | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Looking for '{0}' in string '{1}' found match! |  | AIWarExternalVisualizationCode.dll | GalaxyMapTextboxFunction_FindAnything::<PickOtherThingsToShow>g__IsMatch\|4_0;GalaxyMapTextboxFunction_FindAnything::<PickOtherThingsToShow>g__IsMatch\|4_0;GalaxyMapTextboxFunction_FindAnything::<PickOtherThingsToShow>g__IsMatch\|4_0 | 001C,0056,00AD | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| matrixArrayLength of  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::Render;ShipRenderManagerGroup/RenderStatusRenderer::Render | 0049,0049 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Metabolization |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 3B68 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| MISS |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate;PlanetViewSelector::RunUpdate | 038B,03C5 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Multi shot stage 1 |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 049D | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Multi-phase filter material made from  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeMultiPhaseFilterMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeMultiPhaseFilterMaterialOrNull | 00E8,00E8 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Multi-phase overlay material made from  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeMultiPhaseOverlayMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeMultiPhaseOverlayMaterialOrNull | 011F,011F | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Nanocaustation |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 3966 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| NecromancerEmpire |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0577 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| NecromancerSidekick |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 0567 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Necromancy |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 3A67 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| new location  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff | 00CF | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No ArcenGimbalSprite found on object ' |  | AIWarExternalVisualizationCode.dll | GimbalVisualizer::InitializeGimbal | 0052 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No builders available here, or all of the builders are crippled or nonfunctional for some other reason! | 此处没有可用的建造单位，或所有建造单位均已瘫痪、因其他原因无法工作！ | AIWarExternalVisualizationCode.dll | PlanetViewSelector::HandleMouseEvent_PlanetView | 0149 | 已修 | 玩家可见文本，译文见第二节 |
| No EntityTypeFactionVisualData defined on squad object  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleSquadShipCreationRequests;SquadVisualizer::AddStartingShips;SquadVisualizer::AddSingleShip;SquadVisualizer::ReactToSquadReplacementShipJustDeployed;SquadVisualizer::ShowBurningAndDyingEffectForShipInStackIfVisualObjectExistsForStack | 004B,0046,0015,005E,004C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No ff object for |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleForcefieldIfAny | 012E | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No GameEntityTypeData defined on squad object  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleSquadShipCreationRequests;SquadVisualizer::AddStartingShips;SquadVisualizer::ReactToSquadReplacementShipJustDeployed;SquadVisualizer::ShowBurningAndDyingEffectForShipInStackIfVisualObjectExistsForStack | 001C,0016,002F,001C | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No multi-phase material to make the  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeMultiPhaseOverlayMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeMultiPhaseOverlayMaterialOrNull | 0008,0008 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No RelatedEntity defined for squad of RelatedFactionData of  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::AddStartingShips | 0098 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No root switch entry found for  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::DoShotMovement | 04AB | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| no shader |  | AIWarExternalVisualizationCode.dll | ShotRenderManagerGroup::MakeHullGlowMaterialOrNull | 0053 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No state material to make  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeDimmedAdditiveOverlayMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeDimmedAdditiveOverlayMaterialOrNull | 0008,0008 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| No SubInstancedRenderer was able to be initialized on object named ' |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::DealWithNullSubInstanceRenderer | 0049 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| None |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 06DA | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| NorrisEffect |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 07FB | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Nothing set up for ShipRenderStatus |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 05A7,05A7 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null BattlefieldVisualSingleton.Instance |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::Activate | 00FA | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipLastDeathMaterial on  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 0210,0210 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipMultiPhasingMaterial_Still! |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 0370,0370 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipMultiPhasingMaterial_VertexAnimated! |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 03A0,03A0 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipNonLastDeathMaterial on  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 0266,04C1,0266,04C1 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipRemainsMaterial! |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 02B0,02B0 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipSoloPhasingMaterial_Still! |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 0310,0310 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipSoloPhasingMaterial_VertexAnimated! |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 0340,0340 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipSpawnMaterial! |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 0144,0174,02E0,0144,0174,02E0 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipUnderConstructionMaterial! |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 01A4,01A4 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null ShipUnderConstructionStalledMaterial! |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 01D4,01D4 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Null UnityObject on Gimbal for squad  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::Activate | 0148 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Oops!  Squad with display type of  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::.ctor | 0139 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| OutguardFlagship |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::DrawCursorStateForPlanetView | 03A6 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| PeriodicSpawns |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0D17 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Phasing |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 1228 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| PlacementGimbal |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::SetPlacementGimbal | 0015 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| PlayNetworkSoundPlaybackRequeste error! The sound clip ' |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::PlayNetworkSoundPlaybackRequest | 0061 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Progenitor |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 1156 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| ReactToShotHittingSquad on GimbalVisualizer! |  | AIWarExternalVisualizationCode.dll | GimbalVisualizer::ReactToShotHittingSquad | 0000 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ReactToShotHittingSquad:  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad;ShotVisualizer::ReactToShotHittingSquad | 017E,027A | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Recon |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 11FE | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Regenerating |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 07BC | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| RenderShip error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 0503 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| RenderSquad error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 0483 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| rewire shot  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad;ShotVisualizer::ReactToShotHittingSquad | 092C,0A4B | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| s, budget  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/LODCrossfadeStats::EndFrame;ShipRenderManagerGroup/LODCrossfadeStats::EndFrame | 00EF,00EF | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Scorch overlay material made for  |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeScorchOverlayMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeScorchOverlayMaterialOrNull | 0280,0280 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ScorchOverlay |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::MakeScorchOverlayMaterialOrNull;ShipRenderManagerGroup/RenderStatusRenderer::MakeScorchOverlayMaterialOrNull | 0046,0046 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Setup error!  No sort implemented for ' |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaSortStyle_Main::SortAllCategories | 06AC | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Ship  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleLODsAndShipPartAnimations;ShotVisualizer::ReactToShotHittingSquad;ShotVisualizer::ReactToShotHittingSquad | 0223,0521,05DA | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ShipVisualizers |  | AIWarExternalVisualizationCode.dll | ShipVisualizer::.cctor | 0000 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Shot sim ID  |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::ReactToShotHittingSquad | 06CF | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ShotVisualizers |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::.cctor | 0000 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| SpecialEffects |  | AIWarExternalVisualizationCode.dll | SpecialEffect::.cctor | 0000 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Squad |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::.ctor | 0220 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Squad  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates;SquadVisualizer::CheckSquadForUpdates;SquadVisualizer::CheckSquadForUpdates;SquadVisualizer::CheckSquadForUpdates;SquadVisualizer::CheckSquadForUpdates | 00B3,011B,029F,0307,03AE | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| Squad sat around for 0.8 seconds after death, so was cleaned up. |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::CheckSquadForUpdates | 0035 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| SquadVis: Squad  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleLODsAndShipPartAnimationsForSquad | 0256 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| SquadVisualizers |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::.cctor | 0006 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Still |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 03E0,0444,03E0,0444 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| SubInstancedRenderer had to be fixed for RelatedFactionData of  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::DealWithNullSubInstanceRenderer | 008D | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| TachyonBeam |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0D80 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| The machine menace has been put to rest, and the Apostate has fallen. Now you can resume your journey in peace.\n\nYour  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 07AD | 存疑 | 结局旁白；该胜利分支未见于 7 月分叉源码；Apostate 专名中文译名缺既有依据，需对照游戏内文本或术语表确认。 |
| The machine menace has finally been put to rest, thanks to your efforts. The Malware rule the Apsu, but perhaps you can find peace in this galaxy.\n\nYour  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 07CF | 存疑 | 结局旁白；Malware、Apsu 专名中文译名缺既有依据，且与后接中文“舰队…”片段的人称衔接需在游戏内核验。 |
| TOTAL PASS took only ms:  |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate | 0884 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| TractorBeam |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0D6B | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| TractorReverse |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0CD8 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Transforming |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 07D1 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Typo! UnitEncyclopediaListFilterStyle ' |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 4198 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| unknown |  | AIWarExternalVisualizationCode.dll | ShotVisualizer::SetLocationBasedOnComplicatedStuff | 02F6 | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| UpdateSquadForcefieldsAndSuch error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 00F5 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| UpdateSquadMovementAndRotation error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 02A1 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| UpdateSquadShips error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 0373 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| UpdateSquadStatusFromEntity error:  |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::HandleSquadAndShipUpdates | 030A | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| VertexAnim |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 0412,0476,0412,0476 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Visual: Squad  |  | AIWarExternalVisualizationCode.dll | SquadVisualizer::HandleLODsAndShipPartAnimationsForSquad | 0055 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| VonNeumann |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 116B | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| WarpOverlay |  | AIWarExternalVisualizationCode.dll | ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded;ShipRenderManagerGroup/RenderStatusRenderer::InitMaterialsIfNeeded | 0576,0576 | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| When the Apostate fell, the Apkallu rejoiced. Now they can continue their journey in peace.\n\n |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::RunUpdate | 062C | 存疑 | 结局旁白；Apkallu、Apostate 专名译名缺既有依据，需对照势力 display_name 与术语表确认。 |
| WormholeAcceleration |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0E91 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| WormholeBlocked |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 0A62 | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| Wrong type send to ShipVisualizer.Activate():  |  | AIWarExternalVisualizationCode.dll | ShipVisualizer::Activate | 002E | 确认不翻 | 中性方法中的内部标识符或调试片段，非玩家可见文本 |
| ZenithSphere |  | AIWarExternalVisualizationCode.dll | BattlefieldVisualSingleton::ClaimPlanet;BattlefieldVisualSingleton::ClaimPlanet | 0027,006B | 确认不翻 | 内部标识：实体标签/类型名/着色器属性名/字典键，翻译会失配 |
| Zombification |  | AIWarExternalVisualizationCode.dll | UnitEncyclopediaListFilterStyle_Main::CalculateDoesUnitMatchFilter | 374D | 确认不翻 | 命中安全闸清单：比较键/阵营关系串/资源枚举，翻译会导致 ==/switch/查表失配 |
| {0}: Check vs Collider (entities) |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate | 03B4 | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |
| {0}: Check vs Collider (wormholes) |  | AIWarExternalVisualizationCode.dll | PlanetViewSelector::RunUpdate | 037A | 确认不翻 | 调试/异常日志输出（调试分支/校验报错），不面向玩家 |

## 六、DEBUG / IDENT 抽检结论

- **DEBUG（72 条）**：全量逐条过筛（≥30 达标）。除 `\nRemaining Orichalcum: ` 一条经核为星球悬浮提示标签（已修，见第二节）外，其余均为 `ArcenDebugLog`/`LOG.Err`/异常体/`[perf]` 计时输出、调试阶段编号与富文本标签，不面向玩家，确认不翻。
- **IDENT（308 条）**：抽检 60 条以上并按类别归纳（≥30 达标）。全部为：着色器属性名（`_Albedo`/`_Color`/`_MainTex` 等）、输入/动作键、对象池与字典键、实体/阵营/武器筛选 `InternalName` 比较键、Bundle 与 prefab 路径、阵营 BaseInfo 类型名；翻译会导致查表或比较失配，确认不翻。
- 安全闸清单（`key_strings.txt`、`dll_key_strings.txt`、`xml_key_strings.txt`、`never_translate.txt`）命中条目一律确认不翻；其中 `Friendly To Players`、`Hostile To All` 为阵营关系分支串，`Capturable`/`ProgressReducer`/`Spy`/`Elderling` 等为实体标签或类型名。
- **SKIP（62 条）**：按协议不逐条审计；其中 1 条长结局旁白拼接段（`074A`，Armada 分支前缀）虽被 dumper 归入 SKIP，经复核为玩家可见文本，已列入第三节存疑清单，未猜译。其余 SKIP 为空串/纯符号/富文本/颜色/超长串，无需处理。

## 七、备注与边界

- 本 DLL 现存中文 ldstr 约百条；本次新增译文仅来自上表 11 条，未改动任何 DLL 二进制、`merged.json`、其他 worker 译文文件。
- 结局旁白为多片段 IL 拼接（中文前缀 + 星球名 + 英文片段 + 中文“舰队…”片段）；凡跨星球名插入、且 7 月源码无既有中文对照的片段，均列入存疑，未猜译。
- 枚举名（`DysonSidekick`、`ApkalluEmpire` 等）为内部键，玩家所见势力名走 XML `display_name`，本 DLL 内不翻译。
- 未运行 `build.ps1` / `deploy.ps1` / `patch_external_dlls.py`，未做 git 提交。