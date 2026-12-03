# 审计报告 — ArcenAIW2Core.dll

- 仓库根：`D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation`
- 审计 DLL：`PatchedAssemblies\ArcenAIW2Core.dll`
- 审计依据：`audit\workers\PROTOCOL.md`、`AGENTS.md`；输入 `audit\_dump\ArcenAIW2Core.cand.tsv` / `.ctx.tsv`
- 译文产出：`tools\ilpatch\ArcenAIW2Core.part10.json`（新建，未改动 part1–part9）

## 一、结论摘要

| 桶 | 候选条数 | 已修 | 确认不翻 | 存疑 |
|---|---:|---:|---:|---:|
| UI | 91 | 0 | 66 | 25 |
| MAYBE | 1179 | 0 | 1170 | 9 |
| DEBUG | 1422 | 2 | 1420 | 0 |
| IDENT | 3332 | 0 | 3331 | 1 |
| SKIP | 215 | 0 | 215 | 0 |
| **合计** | **6239** | **2** | **6202** | **35** |

- 本轮新增译文 **2** 条，均为出坞/召唤单位（OutguardGroupData）tooltip 中漏译的英文；原被启发式归入 DEBUG 桶，复核确认为界面文案。
- 安全闸清单命中 1603 条，全部记“确认不翻”。
- UI 桶 91 条、MAYBE 桶 1179 条逐条判定（见第三、四节）；DEBUG / IDENT 各抽检 ≥30 条（第五、六节），未发现其他应翻界面文案漏入调试桶。
- 未为凑数翻译任何日志、异常、网络同步、平衡计算或序列化文本。

## 二、已修条目（写入 part10.json）

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| `\n<color=#880000>Can't pay the cost.</color>  ` | `\n<color=#880000>无法支付花费。</color>  ` | ArcenAIW2Core | `Arcen.AIW2.Core.OutguardGroupData::WriteTooltipPostfixBasedOnSidebarSpawn` | `0005` | 已修 | tooltip 界面文案；同方法兄弟条目已译；键在 extract.json 骨架、当前 DLL dump 为英文、未命中安全闸。 |
| `\nCost: ` | `\n花费： ` | ArcenAIW2Core | `Arcen.AIW2.Core.OutguardGroupData::WriteTooltipInfo` | `0136` | 已修 | tooltip 界面文案；同方法兄弟条目已译；键在 extract.json 骨架、当前 DLL dump 为英文、未命中安全闸。 |

- part10.json 已用 `json.dump(ensure_ascii=False, indent=2)` 生成，UTF-8 无 BOM、LF 换行；两条 key 均已在 `extract.json` 中复核存在。

## 三、UI 桶逐条审计表（91/91）

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| `\n<b><color=#` | `—` | ArcenAIW2Core | `AppendToDescriptionFromCategory` | `0042` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` )   source ` | `—` | ArcenAIW2Core | `AppendStateForInterfaceDisplay` | `0073` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay）；方法名指向界面，但为拼接成分词，语序/搭配风险高，缺运行时截图证据。 |
| ` and ` | `—` | ArcenAIW2Core | `GetNameOfPlayerOwnersOrEmptyString` | `013A` | 存疑 | [S2] 属主名单连接词（GetNameOfPlayerOwnersOrEmptyString），另见于地图生成；连接词语序风险高。 |
| ` City` | `—` | ArcenAIW2Core | `ApplyFleetTitle` | `005E` | 存疑 | [S1] 舰队称号后缀（ApplyFleetTitle），拼接进舰队显示名；未命中 extract.json 骨架，当前 DLL dump 为英文，需主控重抽骨架后再注入。 |
| ` Cmd` | `—` | ArcenAIW2Core | `GetName` | `0125` | 存疑 | [S1] 舰队称号后缀（GetName），拼接进舰队显示名；未命中 extract.json 骨架。 |
| ` Defenses` | `—` | ArcenAIW2Core | `GetName` | `00FB` | 存疑 | [S1] 舰队称号后缀（GetName）；未命中 extract.json 骨架。 |
| ` Elite` | `—` | ArcenAIW2Core | `ApplyFleetTitle` | `0052` | 存疑 | [S1] 舰队称号后缀（ApplyFleetTitle）；未命中 extract.json 骨架。 |
| ` Error while trying to sort sidebar items: ` | `—` | ArcenAIW2Core | `HandleSortingOfAllItemsAtVeryEnd` | `0033` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Exception: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0BEE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` finishedThrough=` | `—` | ArcenAIW2Core | `GetSlowestClientDescription_HostOnly` | `0080` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Fleet` | `—` | ArcenAIW2Core | `GetName` | `00A9` | 存疑 | [S1] 舰队称号后缀（GetName）；未命中 extract.json 骨架。 |
| ` for ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `1124` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` for planet ` | `—` | ArcenAIW2Core | `AppendStateForInterfaceDisplay` | `009B` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay / Fleet::Create_CallFromHostOnly）；跨方法复用，语序风险高。 |
| ` Guard` | `—` | ArcenAIW2Core | `ApplyFleetTitle` | `0046` | 存疑 | [S1] 舰队称号后缀（ApplyFleetTitle）；未命中 extract.json 骨架。 |
| ` lastAckAgeSec=` | `—` | ArcenAIW2Core | `GetSlowestClientDescription_HostOnly` | `0096` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` MB video memory, screen height ` | `—` | ArcenAIW2Core | `RefreshGraphicsSettings` | `00DA` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` more` | `—` | ArcenAIW2Core | `GetNameOfPlayerOwnersOrEmptyString` | `0189` | 存疑 | [S2] 属主名单“更多”后缀（GetNameOfPlayerOwnersOrEmptyString）；成分词，暂不翻。 |
| ` related point ` | `—` | ArcenAIW2Core | `AppendStateForInterfaceDisplay` | `003A` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay）；同上，暂不翻。 |
| ` relatedEntity ` | `—` | ArcenAIW2Core | `AppendStateForInterfaceDisplay` | `00C5` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay）；未命中骨架，成分词风险高。 |
| ` rttMs=` | `—` | ArcenAIW2Core | `GetSlowestClientDescription_HostOnly` | `00C5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` slowestClient=` | `—` | ArcenAIW2Core | `GetSlowestClientDescription_HostOnly` | `006F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` slowestClient=none` | `—` | ArcenAIW2Core | `GetSlowestClientDescription_HostOnly` | `0053` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` unmappedAcks=` | `—` | ArcenAIW2Core | `GetSlowestClientDescription_HostOnly` | `00FF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' at debugStage ` | `—` | ArcenAIW2Core | `GetOptions` | `0406` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' Disp: ` | `—` | ArcenAIW2Core | `GetNameForListLogging` | `002D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' Idx: ` | `—` | ArcenAIW2Core | `GetNameForListLogging` | `003E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' IN: '` | `—` | ArcenAIW2Core | `GetNameForListLogging` | `0006` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `(Index ` | `—` | ArcenAIW2Core | `Safe_DeepInfo_DoOnSpawnsOnDeath_AfterFullDeathOrPartOfStackDeath_HostOnly` | `0050,00B6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `), so will not run any more of those until a reload of the save.\n` | `—` | ArcenAIW2Core | `Safe_DeepInfo_DoOnSpawnsOnDeath_AfterFullDeathOrPartOfStackDeath_HostOnly` | `0066` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `), so will not run any more of those until a reload of the save.  Check error log to see prior recorded exception.` | `—` | ArcenAIW2Core | `Safe_DeepInfo_DoOnSpawnsOnDeath_AfterFullDeathOrPartOfStackDeath_HostOnly` | `00CC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, and ` | `—` | ArcenAIW2Core | `GetNameOfPlayerOwnersOrEmptyString` | `0162,0176` | 存疑 | [S2] 属主名单连接词（GetNameOfPlayerOwnersOrEmptyString）；连接词，暂不翻。 |
| `, so will not run any more of those until a reload of the save.  Check error log to see prior recorded exception.` | `—` | ArcenAIW2Core | `Safe_DoPerSimStepLogic_OnMainThreadAndPartOfSim_ClientAndHost` | `0077` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, which doesn't have IncludeFullCapOfEachType on, and thus won't really make sense.` | `—` | ArcenAIW2Core | `AppendToDescriptionFromCategory` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `</b>:</color> ` | `—` | ArcenAIW2Core | `AppendToDescriptionFromCategory` | `0090` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `<color=#` | `—` | ArcenAIW2Core | `GetFullListOfPlayerAccounts` | `0046,007A,0148,017C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Acid` | `—` | ArcenAIW2Core | `AppendFleetMetricsSpecialFeaturesLabel` | `00AB` | 存疑 | [S2] 舰队特性标签（AppendFleetMetricsSpecialFeaturesLabel）；是否作为可见标签缺运行时证据。 |
| `Against ` | `—` | ArcenAIW2Core | `ToDisplayString` | `0009,0044,0088` | 存疑 | [S2] 目标描述前缀（FireteamRequiredTarget::ToDisplayString，与 ToDebugString 共用）；共享调试/显示路径，暂不翻。 |
| `Ark ` | `—` | ArcenAIW2Core | `GetDefaultName` | `00FE` | 存疑 | [S1] 舰队称号前缀（GetDefaultName/ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `BuildCategory-Items` | `—` | ArcenAIW2Core | `.ctor` | `0032` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Called AppendToDescriptionFromCategory on ` | `—` | ArcenAIW2Core | `AppendToDescriptionFromCategory` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Cloaking` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `0213` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Corrosion` | `—` | ArcenAIW2Core | `AppendFleetMetricsSpecialFeaturesLabel` | `00C7` | 存疑 | [S2] 舰队特性标签（AppendFleetMetricsSpecialFeaturesLabel）；同上。 |
| `Drones` | `—` | ArcenAIW2Core | `GetName` | `0062,0069` | 存疑 | [S1] 舰队称号后缀（GetName）；未命中 extract.json 骨架。 |
| `Error in DataForFaction_CustomFieldDefinition.GetOptions for '` | `—` | ArcenAIW2Core | `GetOptions` | `03F5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ERROR: Could not find any BuildSidebarCategory with the name 'Uncategorized': that needs to be there to help protect modders against bugs.` | `—` | ArcenAIW2Core | `HandleSortingOfAllItemsAtVeryEnd` | `0059` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Error: trying to call {0}.Generator.GeneratePersonalABC (of type {1}).` | `—` | ArcenAIW2Core | `GenerateAllPersonalNotifications_FromBGThread` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Exception in DoPerSecondNonSimNotificationUpdates_OnBackgroundNonSimThread_NonBlocking_ClientOrHost for faction ` | `—` | ArcenAIW2Core | `Safe_BaseInfo_DoPerSecondNonSimNotificationUpdates_OnBackgroundNonSimThread_NonBlocking_ClientOrHost` | `0073` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Exception in DoPerSecondNonSimNotificationUpdates_OnBackgroundNonSimThread_NonBlocking_ClientOrHost for world-attached ` | `—` | ArcenAIW2Core | `Safe_DoPerSecondNonSimNotificationUpdates_OnBackgroundNonSimThread_NonBlocking_ClientOrHost` | `0024` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Exception in {0}() at debugstage {1}.\n{2}` | `—` | ArcenAIW2Core | `ClearPlayerStartingPlanets` | `00BB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction ` | `—` | ArcenAIW2Core | `GetDisplayNameInternal` | `00B9` | 存疑 | [S2] 阵营显示名前缀（GetDisplayNameInternal）；兄弟条目已译，但本前缀未命中骨架，缺搭配证据。 |
| `Faction: Int: '` | `—` | ArcenAIW2Core | `GetNameForListLogging` | `0008` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fake Entity` | `—` | ArcenAIW2Core | `SetInfoForFakeInUITooltipsOnlyDoNotUseThisAnywhereElse` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FakeA` | `—` | ArcenAIW2Core | `SetInfoForFakeInUITooltipsOnlyDoNotUseThisAnywhereElse` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FakeB` | `—` | ArcenAIW2Core | `SetInfoForFakeInUITooltipsOnlyDoNotUseThisAnywhereElse` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FakeC` | `—` | ArcenAIW2Core | `SetInfoForFakeInUITooltipsOnlyDoNotUseThisAnywhereElse` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GalaxyID ` | `—` | ArcenAIW2Core | `GetNameToGoWithGalaxyID` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GenerateAllPersonalNotifications_FromBGThread` | `—` | ArcenAIW2Core | `GenerateAllPersonalNotifications_FromBGThread` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `MSAA Auto uses ` | `—` | ArcenAIW2Core | `RefreshGraphicsSettings` | `009F` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `never` | `—` | ArcenAIW2Core | `GetSlowestClientDescription_HostOnly` | `00A6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No frigates for AddedToFleet were available for ` | `—` | ArcenAIW2Core | `<GetAddedToFleetsForEntity>g__ProcessShipType|0` | `019C,019C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No strikecraft for AddedToFleet were available for ` | `—` | ArcenAIW2Core | `<GetAddedToFleetsForEntity>g__ProcessShipType|0` | `0118,0118` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-BoolList` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-Complete` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-EntityList` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-EntityList2` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-FactionList` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-Int16List` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-Int64List` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-ObjectList` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-PlanetList` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Notification-StringList` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null RelatedTable on ` | `—` | ArcenAIW2Core | `GetOptions` | `0143` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null RelatedTableSubset on ` | `—` | ArcenAIW2Core | `GetOptions` | `01E4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null RelatedTableSubsetNames on ` | `—` | ArcenAIW2Core | `GetOptions` | `0214` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Officer ` | `—` | ArcenAIW2Core | `ApplyFleetTitle` | `007A` | 存疑 | [S1] 舰队称号前缀（ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `on ` | `—` | ArcenAIW2Core | `CalculateDisplayName` | `0092,00C5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Order ` | `—` | ArcenAIW2Core | `AppendStateForInterfaceDisplay` | `0012` | 存疑 | [S2] 订单描述前缀（AppendStateForInterfaceDisplay）；是否进入玩家可见界面缺证据。 |
| `Ran out of items in draw bag looking for {0}.` | `—` | ArcenAIW2Core | `<GetAddedToFleetsForEntity>g__ProcessShipType|0` | `0247,0247` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Strike ` | `—` | ArcenAIW2Core | `ApplyFleetTitle` | `0097` | 存疑 | [S1] 舰队称号前缀（ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `Support ` | `—` | ArcenAIW2Core | `GetDefaultName` | `00E8` | 存疑 | [S1] 舰队称号前缀（GetDefaultName/ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `temp` | `—` | ArcenAIW2Core | `GetOptions` | `023E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `tooltip` | `—` | ArcenAIW2Core | `NodeProcessor` | `0001` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Uncategorized` | `—` | ArcenAIW2Core | `DoPostInitializationPreSortingLogic_BackgroundThreads` | `0035` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Uncontrolled` | `—` | ArcenAIW2Core | `GetNameOfPlayerOwnersOrEmptyString` | `01ED` | 存疑 | [S2] 属主兜底状态名（GetNameOfPlayerOwnersOrEmptyString）；是否作为可见名称展示缺证据。 |
| `Unhandled enum value {0}` | `—` | ArcenAIW2Core | `GetOptions` | `02D2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unknown Exception in DoPerSecondNonSimNotificationUpdates_OnBackgroundNonSimThread_NonBlocking_ClientOrHost for faction ` | `—` | ArcenAIW2Core | `Safe_BaseInfo_DoPerSecondNonSimNotificationUpdates_OnBackgroundNonSimThread_NonBlocking_ClientOrHost` | `00D9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unknown Exception in DoPerSecondNonSimNotificationUpdates_OnBackgroundNonSimThread_NonBlocking_ClientOrHost for world-attached ` | `—` | ArcenAIW2Core | `Safe_DoPerSecondNonSimNotificationUpdates_OnBackgroundNonSimThread_NonBlocking_ClientOrHost` | `0067` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unknown_CannotTransportReason` | `—` | ArcenAIW2Core | `GetName` | `000C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unnamed` | `—` | ArcenAIW2Core | `GetName` | `016B` | 存疑 | [S1] 舰队兜底名（GetName）；未命中 extract.json 骨架。 |
| `Zombification` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `01B9` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `{Target}` | `—` | ArcenAIW2Core | `GetDisplayName` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |

## 四、MAYBE 桶逐条审计表（1179/1179）

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| `\tChecking for summoner tag ` | `—` | ArcenAIW2Core | `HasSummonerTagEnabled` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\tNo Summoner Tags` | `—` | ArcenAIW2Core | `HasSummonerTagEnabled` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\nEngine_AIW2.Instance.IsTestChamber：` | `—` | ArcenAIW2Core | `DoFinalBitsAfterMapGenerationOrFixingSavegame` | `0204` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\nentity {0} is forbidden because {1}\n` | `—` | ArcenAIW2Core | `GetEnemyEntitiesIntersectingInstaFireConicalShot` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\nentity {0} is not eligible because {1}\n` | `—` | ArcenAIW2Core | `GetEnemyEntitiesIntersectingInstaFireConicalShot` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\nFinal Result: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `0613,0613` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\nNewGalaxy.GetTotalPlanetCount：` | `—` | ArcenAIW2Core | `DoFinalBitsAfterMapGenerationOrFixingSavegame` | `0258` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\nShot Compression Stats: ActualHitEvents: ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\nthis.InSetupPhase：` | `—` | ArcenAIW2Core | `DoFinalBitsAfterMapGenerationOrFixingSavegame` | `0222` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `\nthis.IsFromQuickLoad：` | `—` | ArcenAIW2Core | `DoFinalBitsAfterMapGenerationOrFixingSavegame` | `023C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `    squadCapAdded=` | `—` | ArcenAIW2Core | `InnerHelper_FillFromDrawBagType` | `03BF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `   BaseInfo: ` | `—` | ArcenAIW2Core | `Create` | `049D,0587,061B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `   DeepInfo: ` | `—` | ArcenAIW2Core | `Create` | `04B9,05A3,0637` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `   PlayerType Central BaseInfoSource: ` | `—` | ArcenAIW2Core | `Create` | `018B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `   PlayerType Central DeepInfoSource: ` | `—` | ArcenAIW2Core | `Create` | `0227` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `   SpecialFactionTypeData Central BaseInfoSource: ` | `—` | ArcenAIW2Core | `Create` | `02F1` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `   SpecialFactionTypeData Central DeepInfoSource: ` | `—` | ArcenAIW2Core | `Create` | `0392` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `  -> pkid ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0650` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `  beam_chains_out_to_max_targets_from_each_source = {0}` | `—` | ArcenAIW2Core | `NodeProcessor` | `14A0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `  beam_chains_out_to_targets_x_times = {0}` | `—` | ArcenAIW2Core | `NodeProcessor` | `1482` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `  DPS to use: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `02A7,02A7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `  SpecialFactionData: ` | `—` | ArcenAIW2Core | `Create` | `00CF,0165,0201,02CB,036C,0561,05F5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `  theoretical_max ({0}^{1}+1) = {2}` | `—` | ArcenAIW2Core | `NodeProcessor` | `14BE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` && Damage == DamageSource.SomeSortOfEnemy` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (enum Length value is ` | `—` | ArcenAIW2Core | `GetData` | `005B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (frame ` | `—` | ArcenAIW2Core | `VerifyOneFromScan` | `00EF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (MyIndex: ` | `—` | ArcenAIW2Core | `SyncTeamColorToAndFromOthersIfNeeded` | `0191` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (name: ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `04C2,0713` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (Parent: ` | `—` | ArcenAIW2Core | `SyncTeamColorToAndFromOthersIfNeeded` | `0260` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (planet index ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `06E7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (same faction and type of ship).` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0509` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (This Is Me!)` | `—` | ArcenAIW2Core | `SyncTeamColorToAndFromOthersIfNeeded` | `02F3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` * multiplier ` | `—` | ArcenAIW2Core | `GetMaxHullPoints_PlayerFleetsOnly` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` + DPS: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `0496,0496` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` + Shield: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `0466,0466` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` / Center: ` | `—` | ArcenAIW2Core | `GetLocation` | `00A6,0195,02D4,03F6` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` / FOUND ` | `—` | ArcenAIW2Core | `GetLocation` | `01B1,02F0,0412` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` ; OverkillDamage = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` [clientFrame ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0C92` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` A : zero VeryBaseShotsPerSecond from ` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `0C00,0C00` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` actual ` | `—` | ArcenAIW2Core | `VerifySquadCounts` | `0096,0186` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` additional damage percentage per consumed weapon point, consumed weapon point count is ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` additional damage percentage per current weapon point, current weapon point count is ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` after doing a divergence fix!` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0AC7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` after GetOrAddMembershipGroupBasedOnSquadType_WithUniqueIDForDuplicate()` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` and it is now open to friends.` | `—` | ArcenAIW2Core | `OnLobbyCreated` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` and it should stay that faction and planet and type of ship, but update its details.` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `05DA` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` and planet count ` | `—` | ArcenAIW2Core | `GenerateMap_Inner` | `013F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` and seed ` | `—` | ArcenAIW2Core | `GenerateMap_Inner` | `0117` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Applying the full damage as corrosion` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` because it was nullified` | `—` | ArcenAIW2Core | `RequirementsOrNullApplyDecrementIfNot` | `0074` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` belonging to ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `03A8,0480,05F7,06BB,086A,0999,0A6E,0C2F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` but no defined external invulnerability region` | `—` | ArcenAIW2Core | `NodeProcessor` | `4072,40AE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` but now will be on planet ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `04F3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` but now will be something totally else, aka a ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `07B4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` but the ETDB is only ` | `—` | ArcenAIW2Core | `GetBudgetFor` | `0023` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` but the server wants ` | `—` | ArcenAIW2Core | `CreateAsNetworkClient` | `003F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` cached planets.` | `—` | ArcenAIW2Core | `GenerateMapStructureIfNeededOrRefillFromCacheIfUnchanged` | `0226` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` calculatedName ` | `—` | ArcenAIW2Core | `get_DifficultyEstimate` | `01E7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` came through as ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0A85` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` cannot be lower than autoplacement_max_distance of ` | `—` | ArcenAIW2Core | `NodeProcessor` | `2053` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` cannot be lower than autoplacement_min_distance of ` | `—` | ArcenAIW2Core | `NodeProcessor` | `1FE4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` clamp ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `02B9,02B9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` complete.` | `—` | ArcenAIW2Core | `OnLobbyMemberStateChanged` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` could not be unlocked for reason: ` | `—` | ArcenAIW2Core | `SetAchievement` | `002E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` count ` | `—` | ArcenAIW2Core | `SetColoursForDifficultyEstimates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` custom fields on it, but none of them were named '` | `—` | ArcenAIW2Core | `GetStringValueForCustomFieldOrDefaultValue` | `0095` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` damage multiplier due to damage amplification. New startingMultiplier = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` damage to the next unit in the stack because it only killed ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` DamageAmount = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` didn't apply at a distance of ` | `—` | ArcenAIW2Core | `Applies` | `0029` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` displayname ` | `—` | ArcenAIW2Core | `get_DifficultyEstimate` | `01F8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` distance ` | `—` | ArcenAIW2Core | `FixAnyShipsOutsideOfGravWells_OnLoadOnly` | `00F9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` due to lack of dark zenith` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `034C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` earned ` | `—` | ArcenAIW2Core | `GetAllFlowsData` | `03C7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` enabledNow: ` | `—` | ArcenAIW2Core | `IsModuleOn` | `00B9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` entries` | `—` | ArcenAIW2Core | `GetRandomRowByClass` | `00A7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` entries.` | `—` | ArcenAIW2Core | `Client_AcceptUltraFrequentSyncDataThatJustOverrides` | `012A,0210,048E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` error on row: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `0712,2662` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` error: max_damage_to_deal_per_target_hit_by_mark should be 8 entries long, but is only ` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `006C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` error: module_stat_adjuster_multiplier set to '` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `020F,028A,02FC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` error: module_stat_adjuster_radius set to '` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `035B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` error: ModuleStatAdjuster set to '` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `0406` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` error: This and another system '` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `0157` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` error: UniqueModuleIndex '` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `03B5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` factions (` | `—` | ArcenAIW2Core | `GenerateMap_Inner` | `01A3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` factions?` | `—` | ArcenAIW2Core | `get_Faction` | `0051` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` fast blast this destroyed planet to clients` | `—` | ArcenAIW2Core | `DestroyPlanet` | `0054` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` fireteams, new max ` | `—` | ArcenAIW2Core | `set_NumFireteams` | `00F8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` flat damage due to damage amplification. New flatDamageIncrease = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` for location '` | `—` | ArcenAIW2Core | `GetAndActivateISingleShip` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` for MapType ` | `—` | ArcenAIW2Core | `GetCustomInt` | `001E,0074` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` for reason ` | `—` | ArcenAIW2Core | `GetFriendByIndex` | `001D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` for reason: ` | `—` | ArcenAIW2Core | `GetAchievement` | `0022` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` for ship to ship line: ` | `—` | ArcenAIW2Core | `InitIfNeeded` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` fornaturalobjects:` | `—` | ArcenAIW2Core | `Populate` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` gives a bonus to incoming damage based on some sort of distance check.  This is kinda fine, but the AI won't adjust its targeting to handle that properly, so it's not really ideal.` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0D19,0D19` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` groupLimit ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0CC1` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Hacking` | `—` | ArcenAIW2Core | `GetSummonCostText` | `001D` | 存疑 | [S1] 召唤花费资源标签（GetSummonCostText）；未命中 extract.json 骨架。 |
| ` had a primary response interval of 0` | `—` | ArcenAIW2Core | `ProcessNode` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` had a secondary response interval of 0` | `—` | ArcenAIW2Core | `ProcessNode` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` had a tertiary response interval of 0` | `—` | ArcenAIW2Core | `ProcessNode` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` had an exo interval of 0` | `—` | ArcenAIW2Core | `ProcessNode` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` has a periodic spawn timer set up to spawn waves, exo strikes or both, but their strength is set to ` | `—` | ArcenAIW2Core | `RecalculateBalanceStats` | `0D7E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` has a periodic spawn timer set up, but no units, waves or exos are defined!` | `—` | ArcenAIW2Core | `RecalculateBalanceStats` | `0DB7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` has no NPCShipCap set!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0A8C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` has summons_near_prey, but its shot_type_data '` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0225` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` hookIsNull ` | `—` | ArcenAIW2Core | `get_DifficultyEstimate` | `01CA` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` in charge of lobby ` | `—` | ArcenAIW2Core | `OnLobbyDataRetrieveSuccess` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` in GameSecond_Neg1ToPos_Differential_Clamped.  Its value has been set to ` | `—` | ArcenAIW2Core | `AddGameSecond_Neg1ToPos_Differential_Clamped` | `0065` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` in reactive ship group code` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `061C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` included` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `01BF,01BF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` instead.` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` into ` | `—` | ArcenAIW2Core | `AddToAIReinforcementPointContents` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` is dead; ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `01EA` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` is not defined in GroupAllowedToSpawnOnPlanet` | `—` | ArcenAIW2Core | `GroupAllowedToSpawnOnPlanet` | `00AC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` is nullified at a distance of ` | `—` | ArcenAIW2Core | `IsNullified` | `001E` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` is registering as both an AI and a Human turret.  It should not be both!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0306` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` ItemCategory.Category ` | `—` | ArcenAIW2Core | `InnerHelper_FillFromDrawBagType` | `0099,02C6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` items ` | `—` | ArcenAIW2Core | `PostAllLoadingParseIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` kept ` | `—` | ArcenAIW2Core | `PickDistinctColors` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` lastExternalUnitTypeData ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0BAB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` lobbies.` | `—` | ArcenAIW2Core | `OnLobbyList` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Logging OFF` | `—` | ArcenAIW2Core | `GenerateMap_Inner` | `01E9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Logging On` | `—` | ArcenAIW2Core | `GenerateMap_Inner` | `01F0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` long!` | `—` | ArcenAIW2Core | `GetBudgetFor` | `003C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` mark data for mark ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0755,082F,0909,09B4,0755,082F,0909,09B4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` max DPS: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `0295,0295` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` message ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0DCE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` message number ` | `—` | ArcenAIW2Core | `Client_AcceptUltraFrequentSyncDataThatJustOverrides` | `0543` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` min DPS: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `0283,0283` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Mk` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `0428,0428` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` moved ` | `—` | ArcenAIW2Core | `PickDistinctColors` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` multiplier because target is tractored. New startingMultiplier ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` new min ` | `—` | ArcenAIW2Core | `set_NumFireteams` | `010E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` non-existent setting '` | `—` | ArcenAIW2Core | `ReportMissingSettingOnce` | `001E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` now at ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0661` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` numberOfCanary6Fails: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0B87` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` numberOfCanary6Successes: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0B99` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` numberOfExternalDeserializations: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0B75` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` numColors ` | `—` | ArcenAIW2Core | `SetColoursForDifficultyEstimates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` on faction ` | `—` | ArcenAIW2Core | `GetIntValueForCustomFieldOrDefaultValue` | `00E9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` onByDefault(at mark): ` | `—` | ArcenAIW2Core | `IsModuleOn` | `00A7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` OptionalImplementation.DoGameStartLogic( ` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0C12` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` out of ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` PK` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `05B0,0C72,0D55,1505,15EF,1C0C,21A7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` placing a ` | `—` | ArcenAIW2Core | `GetLocation` | `00FF` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` planets exist.` | `—` | ArcenAIW2Core | `GenerateMapStructureIfNeededOrRefillFromCacheIfUnchanged` | `02A4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` planets?` | `—` | ArcenAIW2Core | `get_Planet` | `0055` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` prior location was: ` | `—` | ArcenAIW2Core | `CheckWorldLocationAndThrowExceptionIfOff` | `00A4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Prior reason: ` | `—` | ArcenAIW2Core | `SetSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` radius ` | `—` | ArcenAIW2Core | `FixAnyShipsOutsideOfGravWells_OnLoadOnly` | `011E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` raw: ` | `—` | ArcenAIW2Core | `IsModuleOn` | `00CB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` ReasonCode ` | `—` | ArcenAIW2Core | `AddToAIReinforcementPointContents` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` ReasonForAdding: ` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` recorded ` | `—` | ArcenAIW2Core | `VerifySquadCounts` | `0084,0174` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Removed: ` | `—` | ArcenAIW2Core | `TransformInto` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` rollup ` | `—` | ArcenAIW2Core | `VerifySquadCounts` | `006C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` rows?` | `—` | ArcenAIW2Core | `get_TypeData` | `0041` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` s ago for ` | `—` | ArcenAIW2Core | `Client_PromoteStillMissingSquads` | `01DD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` seconds per` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `0C2C,0C2C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` secondsOnPlanet ` | `—` | ArcenAIW2Core | `FixAnyShipsOutsideOfGravWells_OnLoadOnly` | `0161` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` self-referential planet links in this map.  Harmless now.` | `—` | ArcenAIW2Core | `EnsureNoPlanetsLinkedToSelf` | `0042` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` ships in stack` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` ships out of ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` shots  ` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `0C16,0C16` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` should be ` | `—` | ArcenAIW2Core | `TransformInto` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` should be at ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0C76` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` should have faction index of ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `04AC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` should have lost ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `08AC,09DB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` should have type of ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `03D4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` shouldBeRemoved ` | `—` | ArcenAIW2Core | `FixAnyFactionsThatShouldBeRemovedBasedOnThemBeingAutoAddedOrRemovedIfLoadingAsTemplate` | `013E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` sim steps since its last host update; registry status ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `0200,0397` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` skipped because ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `0145,0145` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` so far` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Source1: ` | `—` | ArcenAIW2Core | `LoadGameNoCampaignNameSet` | `001E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Source2: ` | `—` | ArcenAIW2Core | `LoadGameNoCampaignNameSet` | `0036` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` speed ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0CAB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` splitter ` | `—` | ArcenAIW2Core | `SetColoursForDifficultyEstimates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` state ` | `—` | ArcenAIW2Core | `FixAnyShipsOutsideOfGravWells_OnLoadOnly` | `013A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` stats and achievements could not be retrieved, for reason ` | `—` | ArcenAIW2Core | `OnUserStatsAndAchievementsRetrieveFailure` | `0019,0019` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` that was being cleared for return to pool!` | `—` | ArcenAIW2Core | `BaseEarlyClearForReturningToPool` | `002F,0057` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` that was greater than the current world gamesecond ` | `—` | ArcenAIW2Core | `AddGameSecond_Neg1ToPos_Differential_Clamped` | `004B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` then setting Damage to 0 so as to not do anything else` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` to` | `—` | ArcenAIW2Core | `AppendToBuffer` | `018A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` to ` | `—` | ArcenAIW2Core | `GetAddedTextForCampaignType` | `00AB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` to a MembershipOrNullIfNotShip: ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` to be updated with new info from host.` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0420` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` to delete because host said it does not exist.` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `0439` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` to keep because ` | `—` | ArcenAIW2Core | `Client_DeleteEntitiesThatWereNotInPriorSync` | `0145` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` to the pool while it was still deserializing!` | `—` | ArcenAIW2Core | `ClearDataForBeingAddedBackToPool` | `0046` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` to the pool while it was still serializing!` | `—` | ArcenAIW2Core | `ClearDataForBeingAddedBackToPool` | `001B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` took ` | `—` | ArcenAIW2Core | `IterateEveryIArcenGameObjectResourcePoolable` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Tried to create an entity that was already in the central registry! ` | `—` | ArcenAIW2Core | `CreateNewWithExistingID_ReturnNullIfMPClient` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Tried to create an entity that was already marked as dead, and not marked for resurrection! ` | `—` | ArcenAIW2Core | `CreateNewWithExistingID_ReturnNullIfMPClient` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` tries!\nTried to place ` | `—` | ArcenAIW2Core | `GetLocation` | `023E` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` unlocked ` | `—` | ArcenAIW2Core | `UnlockTech` | `02CF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` value ` | `—` | ArcenAIW2Core | `SetRichPresence` | `0023` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` VisualObjectFail` | `—` | ArcenAIW2Core | `UpdateVisualObj` | `02B8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` VisualObjectFail - no pool to spawn from!` | `—` | ArcenAIW2Core | `UpdateVisualObj` | `0250` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` vs ` | `—` | ArcenAIW2Core | `SwapMembershipWithAnotherfleet` | `0080,0119` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` was ` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `053F,053F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` was less than 0!` | `—` | ArcenAIW2Core | `GetCustomInt` | `0034` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` was requested from a list with only ` | `—` | ArcenAIW2Core | `Client_AcceptUltraFrequentSyncDataThatJustOverrides` | `0102,01ED,046B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` was updated with new info from host.  New Planet: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0714` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` when MapType.Options.Count is only ` | `—` | ArcenAIW2Core | `GetCustomInt` | `009C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` which did not exist but will now be a ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `08C6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` which is a ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `038D,0465,05DC,06A0,084F,097E,0A53,0C14` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` which requires a SpecialType of ` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0F24` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` which was a ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `033A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` while it was deserializing!` | `—` | ArcenAIW2Core | `get_ToBeQueued` | `0048` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` while it was serializing!` | `—` | ArcenAIW2Core | `get_ToBeQueued` | `001B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` will be deleted in preparation of creating the new thing from the host, because this was a catastophic mismatch.` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `085B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` with a comparison type of ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0D72,0D72` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` with desired mark level of ` | `—` | ArcenAIW2Core | `SetCurrentMarkLevel` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` with extra ships ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0A9A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` with hull points lost ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0896` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` with ID ` | `—` | ArcenAIW2Core | `OnLobbyDataRetrieveSuccess` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` with location ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0C5B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` with minDistance: ` | `—` | ArcenAIW2Core | `GetLocation` | `0034,0121,0260,0384` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` with reason: ` | `—` | ArcenAIW2Core | `OnLobbyDataRetrieveFailure` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` with shield points lost ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `09C5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` color=#\t2\tArcen.AIW2.Core.PlayerTypeDataTable::GetIconAndColorPrefix;Arcen.AIW2.Core.TechHistoryEvent::GetIconAndColorPrefix\t成句\t中性方法\nMAYBE\t#b4ff23\t1\tArcen.AIW2.Core.GameEntityTypeData::.ctor\t格式碎片/后缀\t中性方法\nMAYBE\t' (BaseShipLineForBuildPoints)\t1\tArcen.AIW2.Core.GameEntityTypeData::ComputeBalanceStats_OneTimeOnly\t成句\t中性方法\nMAYBE\t' (only reported once)\t1\tArcen.AIW2.Core.GameSettings_AIW2::ReportMissingSettingOnce\t成句\t中性方法\nMAYBE\t' (UnitToMakeWithBuildPoints), and '\t1\tArcen.AIW2.Core.GameEntityTypeData::ComputeBalanceStats_OneTimeOnly\t成句\t中性方法\nMAYBE\t' -- did you (developer/modder) create the proper xml entry in the GameData\\Configuration\\GameCommand folder?\t1\tArcen.AIW2.Core.GameCommand::Execute\t成句\t中性方法\nMAYBE\t' both share the UniqueModuleIndex of '\t1\tArcen.AIW2.Core.EntitySystemTypeData::RecalculateSystemBalance_PostStrengthForSquadSet\t成句\t中性方法\nMAYBE\t' but none of those exist!\t1\tArcen.AIW2.Core.GameEntityTypeDataTable::GetRandomRowWithTag\t成句\t中性方法\nMAYBE\t' failed: \t1\tArcen.AIW2.Core.HarmonyDLLLoader::RegisterAssemblyResolver\t成句\t中性方法\nMAYBE\t' for \t1\tArcen.AIW2.Core.GameEntityTypeData::InitOnceOnlyEverOrBadThingsHappen\t成句\t中性方法\nMAYBE\t' for faction '\t1\tArcen.AIW2.Core.ConfigurationForFaction::SetCustomFieldValue\t成句\t中性方法\nMAYBE\t' for line type '\t1\tArcen.AIW2.Core.EntityLineTypeTable::DoActualLoading_IncludingUnwrappedUnityStuff\t成句\t中性方法\nMAYBE\t' for type '\t1\tArcen.AIW2.Core.GameEntityTypeData::NodeProcessor\t成句\t中性方法\nMAYBE\t' fornaturalobjects:\t2\tArcen.AIW2.Core.EntityTypeFactionVisualData::Populate;Arcen.AIW2.Core.EntityTypeFactionVisualData::DoInnerLoadForShip\t成句\t中性方法\nMAYBE\t' from '\t1\tArcen.AIW2.Core.HarmonyDLLLoader::OnAssemblyResolve\t成句\t中性方法\nMAYBE\t' from filename \t3\tArcen.AIW2.Core.ArcenGameObjectResourcePool::InitPrototype;Arcen.AIW2.Core.EntityTypeFactionVisualData::Populate;Arcen.AIW2.Core.EntityTypeFactionVisualData::DoInnerLoadForShip\t成句\t中性方法\nMAYBE\t' had an error inside EstimateTotalDifficulty: \t1\tArcen.AIW2.Core.HackingTypeTable::UpdateDifficultyEstimates\t成句\t中性方法\nMAYBE\t' in a modular system that is module_stat_adjuster BubbleForcefield.  This should be greater than zero.\t1\tArcen.AIW2.Core.EntitySystemTypeData::RecalculateSystemBalance_PostStrengthForSquadSet\t成句\t中性方法\nMAYBE\t' in a modular system that is module_stat_adjuster HullHealth.  This should be greater than zero, and not one.\t1\tArcen.AIW2.Core.EntitySystemTypeData::RecalculateSystemBalance_PostStrengthForSquadSet\t成句\t中性方法\nMAYBE\t' in a modular system that is module_stat_adjuster ShieldHealth.  This should be greater than zero, and not one.\t1\tArcen.AIW2.Core.EntitySystemTypeData::RecalculateSystemBalance_PostStrengthForSquadSet\t成句\t中性方法\nMAYBE\t' in asset bundle '\t1\tArcen.AIW2.Core.ArcenGameObjectResourcePool::GetFromPool\t成句\t中性方法\nMAYBE\t' InternalName: '\t1\tArcen.AIW2.Core.ConfigurationForFaction::Create\t成句\t中性方法\nMAYBE\t' is black, which would make the line invisible.\t1\tArcen.AIW2.Core.EntityLineType::TryParseHue\t成句\t中性方法\nMAYBE\t' is not a ship with forced_to_always_be_this_state_of_matter; the flag is ignored.\t1\tArcen.AIW2.Core.EntitySystemTypeData::ComputeBalanceStats_OneTimeOnly\t成句\t中性方法\nMAYBE\t' is not able to be upgraded by direct science, but still has a 'tech_upgrade_that_is_used_for_my_direct_science' assigned.  Maybe set it to'Direct_ActuallyUnused' if this is what you intend?\t1\tArcen.AIW2.Core.GameEntityTypeData::ComputeBalanceStats_OneTimeOnly\t成句\t中性方法\nMAYBE\t' is not valid hex.\t1\tArcen.AIW2.Core.EntityLineType::TryParseHue\t成句\t中性方法\nMAYBE\t' is set to be intentionally empty beyond its centerpiece, but has one or more Civilians assigned..\t1\tArcen.AIW2.Core.FleetDesignTemplateTable::PostAllParsingIntoFleetTemplates\t成句\t中性方法\nMAYBE\t' is set to be intentionally empty beyond its centerpiece, but has one or more Frigates assigned..\t1\tArcen.AIW2.Core.FleetDesignTemplateTable::PostAllParsingIntoFleetTemplates\t成句\t中性方法\nMAYBE\t' is set to be intentionally empty beyond its centerpiece, but has one or more OtherDefenses assigned..\t1\tArcen.AIW2.Core.FleetDesignTemplateTable::PostAllParsingIntoFleetTemplates\t成句\t中性方法\nMAYBE\t' is set to be intentionally empty beyond its centerpiece, but has one or more Strikecraft assigned..\t1\tArcen.AIW2.Core.FleetDesignTemplateTable::PostAllParsingIntoFleetTemplates\t成句\t中性方法\nMAYBE\t' is set to be intentionally empty beyond its centerpiece, but has one or more Turrets assigned..\t1\tArcen.AIW2.Core.FleetDesignTemplateTable::PostAllParsingIntoFleetTemplates\t成句\t中性方法\nMAYBE\t' is supposed to be upgradeable by direct science, but has no 'tech_upgrade_that_is_used_for_my_direct_science' assigned.\t1\tArcen.AIW2.Core.GameEntityTypeData::ComputeBalanceStats_OneTimeOnly\t成句\t中性方法\nMAYBE\t' longer than 2!  Use some sort of shortcode, instead.  On entity \t1\tArcen.AIW2.Core.GameEntityTypeData::NodeProcessor\t成句\t中性方法\nMAYBE\t' must be six hex digits (RRGGBB).\t1\tArcen.AIW2.Core.EntityLineType::TryParseHue\t成句\t中性方法\nMAYBE\t' never has any items added to it (centerpiece aside)!  This will cause some problems.  If you did mean for this to be the design, add is_intentionally_empty_beyond_centerpiece=true".` | `—` | ArcenAIW2Core | `PostAllParsingIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' on line type '` | `—` | ArcenAIW2Core | `TryParseHue` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' on modular system.  Must be between 0 and 254` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `00FC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' on non-modular system.  It should be 'None' for anything non-modular` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `0422` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' on system xml entry of entity ` | `—` | ArcenAIW2Core | `NodeProcessor` | `2C70` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' referenced in a tutorial.` | `—` | ArcenAIW2Core | `ParseXml` | `01B7,0202,024D,01B7,0202,024D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' set on non-modular system.  It should be -1 for anything non-modular` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `03CB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' since it has 'is_visible_on_menus="false"'.` | `—` | ArcenAIW2Core | `NodeProcessor` | `014B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' to either an integer or to true/false.` | `—` | ArcenAIW2Core | `SetCustomFieldValue` | `009F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' type ` | `—` | ArcenAIW2Core | `GetIntValueForCustomFieldOrDefaultValue` | `00CD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' wanted to be added to the sidebar category '` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `11C1` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' was actually a different type, ` | `—` | ArcenAIW2Core | `GetDataExtensionAs` | `00B2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' was in place for two beacons.  This will make hacks confused as to which is meant.` | `—` | ArcenAIW2Core | `NodeProcessorForBeaconFactionOption` | `01A6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' when the fleet already had a BaseInfoSource of type '` | `—` | ArcenAIW2Core | `CreateExternalBaseInfo` | `004A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' when the squad already had a BaseInfoSource of type '` | `—` | ArcenAIW2Core | `CreateExternalBaseInfo` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `' when the squad already had a DeepInfoSource of type '` | `—` | ArcenAIW2Core | `CreateExternalDeepInfo` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `', but that sidebar category could not be found.  Perhaps there is a mismatch between some expansions or mods?` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `11D9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `', which was requested by faction ` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `'.  This will not work!  Each modular system requires a unique ID.` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `017E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `'. Is: ` | `—` | ArcenAIW2Core | `InitOnceOnlyEverOrBadThingsHappen` | `0099` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `': there may only be one, and it is already faction ` | `—` | ArcenAIW2Core | `BelatedlyCreateFaction_ShouldBeCalledFromGameCommand` | `0054` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `'s lobby with ID ` | `—` | ArcenAIW2Core | `ConnectAsClient` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `(baseShotDamage + bonusDamage) * multiplier = result; ({0}+{1})*{2:0.0} = {3:0.0}` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `(DirectSet)` | `—` | ArcenAIW2Core | `SetInternalRef` | `003F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `(DirectSet:Null)` | `—` | ArcenAIW2Core | `SetInternalRef` | `0019` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `(DirectSetNull)` | `—` | ArcenAIW2Core | `Create` | `002C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `(NotApplicable)` | `—` | ArcenAIW2Core | `InitPrototype` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `) should be on planet index ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `06FD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `) SpecialFactionData: ` | `—` | ArcenAIW2Core | `Create` | `0477` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `) that the flagged list missed; in list: ` | `—` | ArcenAIW2Core | `VerifyOneFromScan` | `00DB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `) that the full scan would not reach (frame ` | `—` | ArcenAIW2Core | `VerifyRemovalAgainstFullScan` | `0177` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `) there are now ` | `—` | ArcenAIW2Core | `set_NumFireteams` | `00E6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `).  Check error log to see prior recorded exception.` | `—` | ArcenAIW2Core | `Safe_BaseInfo_DoOnLocalStartNonSimUpdates_OnMainThread` | `00BC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `)</color>` | `—` | ArcenAIW2Core | `GetFullListOfPlayerAccounts` | `010A,0240` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `*********** Client Notices Syncs Are Wrong! *********` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `017A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `*********** New Pass! *********` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `005B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `+R` | `—` | ArcenAIW2Core | `NodeProcessor` | `1174` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `+T` | `—` | ArcenAIW2Core | `NodeProcessor` | `1199` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, absoluteMaxDistance = ` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_CenterEntity` | `012C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, absoluteMaxDistance: ` | `—` | ArcenAIW2Core | `GetLocation` | `0092,0181,02C0,03E2` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `, actual damage done: ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, added as ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `022C,03A8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, and are now waiting on friends.` | `—` | ArcenAIW2Core | `OnLobbyEntered` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, because the lobby is currently not set to joinable.` | `—` | ArcenAIW2Core | `OnLobbyDataRetrieveSuccess` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, bonusDamage = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, but got ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, but is not actually a fleet leader!  Please correct your xml.` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0ECE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, but it was already dead here too.  Oh good!  Saves time.` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `02B7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, but this unit has a SpecialType of ` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0F45` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, but UseAlternateRateOfFireAfterXShots was not.` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `0611,0611` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, but UseAlternateRateOfFireForXShotsBeforeReverting was not.` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `063F,063F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, centering a ` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_CenterEntity` | `00B6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, centering the planet's combat center, minDistance = ` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_CenterOfPlanet` | `0070` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, closest ` | `—` | ArcenAIW2Core | `PickDistinctColors` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, CompressedShots: ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, Divisor: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `05F9,05F9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, factions ` | `—` | ArcenAIW2Core | `PickDistinctColors` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, FleetOrNullIfNotShip: ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, GetIsFleetLeader(): ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, Hull: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `043A,043A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, innerVarianceAdd = ` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_CenterEntity` | `00F2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, innerVarianceAdd: ` | `—` | ArcenAIW2Core | `GetLocation` | `0075,0164,02A3,03C5` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `, innerVarianceSub = ` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_CenterEntity` | `010F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, inverting gravity-well distance spawning to centering combat center spawning` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_GravityWell` | `0095` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, maxDistance = ` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_CenterEntity` | `00DE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, maxDistance: ` | `—` | ArcenAIW2Core | `GetLocation` | `0046,0133,0272,0396` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `, MaxStacksAllowedToKill: ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, minDistance = ` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_CenterEntity` | `00CC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, now ` | `—` | ArcenAIW2Core | `VerifyAddedToCommandStationsForEntity_DSSStyle` | `0123` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, removed here ` | `—` | ArcenAIW2Core | `Client_PromoteStillMissingSquads` | `01B7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, skipNormalFleetMembershipAdditions: ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, this field range is restricted to ` | `—` | ArcenAIW2Core | `GetAddedTextForCampaignType` | `0366,03E7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, when lookup only goes to ` | `—` | ArcenAIW2Core | `GetData` | `0041` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, which is a lump-sum hack.` | `—` | ArcenAIW2Core | `GetPerSecondCostToHack` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, which is a per-second cost hack.` | `—` | ArcenAIW2Core | `GetLumpSumCostToHack` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, which is too high.  So it has been reduced to 32,767` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `055A,055A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, which was already back in the pool!` | `—` | ArcenAIW2Core | `get_ToBeQueued` | `0075` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `.  First entry is markless, then marks 1 through 7.` | `—` | ArcenAIW2Core | `RecalculateSystemBalance_PostStrengthForSquadSet` | `008A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `.  Overflow?  Setting to -1 instead.` | `—` | ArcenAIW2Core | `SetOverrideSpeedLimit` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `.  Please correct your xml.` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0F61` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `.  Please don't do that, it will cause the AI to do stupid things and can create targeting paradoxes.` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0D8F,0D8F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `.  Result:` | `—` | ArcenAIW2Core | `OnLobbyEntered` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `.  Was asked to be planet: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0726` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `.  Xml as follows:\n` | `—` | ArcenAIW2Core | `NodeProcessor` | `2C36,2C81,2D46,2D8D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `. Enabled tag:  ` | `—` | ArcenAIW2Core | `HasSummonerTagEnabled` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `. innerVarianceSub: ` | `—` | ArcenAIW2Core | `GetLocation` | `0058,0147,03A8` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `. It has existed for ` | `—` | ArcenAIW2Core | `CreateExternalBaseInfo` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `. New multiplier ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `. of ` | `—` | ArcenAIW2Core | `HasSummonerTagEnabled` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `. Please report this as a bug.` | `—` | ArcenAIW2Core | `CreateAsNetworkClient` | `0051` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `. Set to 0 for now` | `—` | ArcenAIW2Core | `FillData` | `0010` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `. Ship line ` | `—` | ArcenAIW2Core | `GetMaxHullPoints_PlayerFleetsOnly` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `.innerVarianceSub: ` | `—` | ArcenAIW2Core | `GetLocation` | `0286` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `/P1` | `—` | ArcenAIW2Core | `GetPossibleNames` | `007F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `/P2` | `—` | ArcenAIW2Core | `GetPossibleNames` | `00A7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `0.25x` | `—` | ArcenAIW2Core | `get_AIPCostOnContact` | `002F` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `0.5x` | `—` | ArcenAIW2Core | `get_AIPCostOnContact` | `004B` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `0x` | `—` | ArcenAIW2Core | `get_AIPCostOnContact` | `0017` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `17e8ba91efa6d24917664ed41201070fac9cf07a3e5f6fc4598031d8325daa03` | `—` | ArcenAIW2Core | `Init` | `0005` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `1_The_Spire_Rises` | `—` | ArcenAIW2Core | `NodeProcessor` | `0005` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `1x` | `—` | ArcenAIW2Core | `get_AIPCostOnContact` | `0067` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `2_Zenith_Onslaught` | `—` | ArcenAIW2Core | `NodeProcessor` | `001A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `2x` | `—` | ArcenAIW2Core | `MSAALevelName` | `0012` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `3_The_Neinzul_Abyss` | `—` | ArcenAIW2Core | `NodeProcessor` | `0012` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `4x` | `—` | ArcenAIW2Core | `MSAALevelName` | `0018` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `8x` | `—` | ArcenAIW2Core | `MSAALevelName` | `001E` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `: ai_ship_group_membership ` | `—` | ArcenAIW2Core | `NodeProcessor` | `291A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: AlliedAttackMultiplier calculated for this mark ended up negative at ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0924,0924` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: AlliedSpeedMultiplier calculated for this mark ended up negative at ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0770,0770` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: autoplacement_absolute_max_distance of ` | `—` | ArcenAIW2Core | `NodeProcessor` | `203D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: autoplacement_max_distance of ` | `—` | ArcenAIW2Core | `NodeProcessor` | `1FCE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: autoplacement_max_tries must be greater or equal to 1` | `—` | ArcenAIW2Core | `NodeProcessor` | `212B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: autoplacement_variance_add must be greater or equal to 1` | `—` | ArcenAIW2Core | `NodeProcessor` | `20F4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: autoplacement_variance_sub must be greater or equal to 0, but less or equal to 1` | `—` | ArcenAIW2Core | `NodeProcessor` | `20B4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: blank assistance range but has metal flow ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0665,0665` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: blank external invulnerability unit and type but defined external invulnerability region ` | `—` | ArcenAIW2Core | `NodeProcessor` | `402B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: claimable: ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `1BEC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: ControlledByPlayerAccounts(` | `—` | ArcenAIW2Core | `SetPlayerAccountsToViewStartingPlanetAfterMapgen` | `001D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: defined external invulnerability type ` | `—` | ArcenAIW2Core | `NodeProcessor` | `4098` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: defined external invulnerability unit ` | `—` | ArcenAIW2Core | `NodeProcessor` | `4067` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: factionAfterAllFactionCycle: ` | `—` | ArcenAIW2Core | `AfterAllFactions_UpdateLocalFactionUIDataFromFlow` | `008C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: factory: ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `0D35` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: factoryoverlow: ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `0C52` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: fleet_membership ` | `—` | ArcenAIW2Core | `NodeProcessor` | `26FC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has a city_socket_cost='number' without a name_for_city_sockets='name'!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0AC8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has a city_socket_cost='number' without a name_for_city_sockets_short='name'!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0AF5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has a city_sockets='number' or added_city_sockets_per_mark='number' without a name_for_city_sockets='name'!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0B2B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has a city_sockets='number' or added_city_sockets_per_mark='number' without a name_for_city_sockets_short='name'!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0B61` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has a fleet leader type of ` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0EBE,0F0E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has a special_entity_type="CityCenter" without a name_for_city_center='name'!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0B8F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has a special_entity_type="CityCenter" without a name_for_city_sockets='name'!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0BBD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has a special_entity_type="CityCenter" without a name_for_city_sockets_short='name'!` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0BEB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: has problems with its Transform After Kills setup. Note this is only for the dyson sidekick. Transformation: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `4106` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: helper: ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `0590` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: HostileAttackMultiplier calculated for this mark ended up negative at ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `09CF,09CF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: HostileSpeedMultiplier calculated for this mark ended up negative at ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `084A,084A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: planet_grav_well_schema_membership ` | `—` | ArcenAIW2Core | `NodeProcessor` | `011B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: repair-FF: ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `15CF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: repair: ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `14E5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: self-const: ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `2187` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: ship_membership itemForLater ` | `—` | ArcenAIW2Core | `PostAllLoadingParseIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: this.MaxHullFinal (` | `—` | ArcenAIW2Core | `GetMaxHullPoints_PlayerFleetsOnly` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `: VALID` | `—` | ArcenAIW2Core | `GetRandomPlanet` | `00B9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `: worldlocation was ` | `—` | ArcenAIW2Core | `CheckWorldLocationAndThrowExceptionIfOff` | `0085` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `; boring gameplay and exciting track` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `03DB` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `; exciting gameplay and peaceful track` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `038E` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `; host-synced before: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `03B9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `<color=#999999>` | `—` | ArcenAIW2Core | `DoLocalTextReplacements` | `00F8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `<sprite="` | `—` | ArcenAIW2Core | `GetIconAndColorPrefix` | `0008` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `=============== Faction Dump =============== ` | `—` | ArcenAIW2Core | `SyncTeamColorToAndFromOthersIfNeeded` | `01C6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `======================= CreateGalaxyDetails()!! =======================` | `—` | ArcenAIW2Core | `CreateGalaxyDetails` | `003F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `======================= CreateGalaxyShape()!! =======================` | `—` | ArcenAIW2Core | `CreateGalaxyShape` | `0018` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `>() when '` | `—` | ArcenAIW2Core | `GetDataExtensionAs` | `0039,00A6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `>() when BaseInfo was actually a different type, ` | `—` | ArcenAIW2Core | `CreateExternalBaseInfo` | `0057,0129` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `>() when DeepInfo was actually a different type, ` | `—` | ArcenAIW2Core | `GetExternalDeepInfoAs` | `008A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `>TakeDamageDirectly; DamageAmount = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `[empty!?]` | `—` | ArcenAIW2Core | `SetPlanet` | `0060` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `].ApplyIfMeetCriterias( firingSystemParentOrNull, this, DamageAmount ) = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `].ApplyIfMeetCriterias( firingSystemParentOrNull, this, damageToShields ) = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `].ApplyIfMeetCriterias( parent, Target, result ) = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `].ApplyIfMeetCriterias( Target, parent, result ) = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `].ApplyIfMeetCriterias( this, firingSystemParentOrNull, DamageAmount ) = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `].ApplyIfMeetCriterias( this, firingSystemParentOrNull, damageToShields ) = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Absent: Host says to update pkid ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `08B5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Achievement ` | `—` | ArcenAIW2Core | `SetAchievement` | `0028` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Achievements definitions could not be retrived for reason: ` | `—` | ArcenAIW2Core | `RequestUserStatsAndAchievements` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Actually doing repair of ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `162E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ActualObjective` | `—` | ArcenAIW2Core | `.cctor` | `0006` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ActualObjectives` | `—` | ArcenAIW2Core | `.ctor` | `0056` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AddedToFleet_MinorFactionFrigate Faction: '` | `—` | ArcenAIW2Core | `PostAllLoadingParseIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AddedToFleet_MinorFactionStrikecraft Faction: '` | `—` | ArcenAIW2Core | `PostAllLoadingParseIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AddEntity (Squad): Tried to create byTypeList for ` | `—` | ArcenAIW2Core | `AddSquadIfNotAlreadyIn` | `00CE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AddEntity (Squad): Tried to create rollupList for ` | `—` | ArcenAIW2Core | `AddSquadIfNotAlreadyIn` | `0070` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Adding variant: ` | `—` | ArcenAIW2Core | `AllocVariantShipType` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AddToNewPlanet not used on shots!` | `—` | ArcenAIW2Core | `AddToNewPlanet` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AdmIRO` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0698` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `After Map From Cache: ` | `—` | ArcenAIW2Core | `GenerateMapStructureIfNeededOrRefillFromCacheIfUnchanged` | `0290` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AftgAte` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `00FB` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `AI` | `—` | ArcenAIW2Core | `SetUpDefaultFactionConfigurations` | `01A3,01E9` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `AI Ship Group '{0}' had some items in it, but was marked as being intentionally empty!  This is probably not intended.` | `—` | ArcenAIW2Core | `PostAllParsingIntoAIGroups` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AI Ship Group '{0}' never has any items added to it and is not marked as intentionally empty!  This will cause some problems.` | `—` | ArcenAIW2Core | `PostAllParsingIntoAIGroups` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AI Ship Group '{0}' never has any items added to it and was asking to copy from '{1}' in such a case, but the latter could not be found.` | `—` | ArcenAIW2Core | `PostAllParsingIntoAIGroups` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AI Ship Group '{0}' never has any items added to it, and '{1}' is trying to copy items out of it!` | `—` | ArcenAIW2Core | `PostAllParsingIntoAIGroups` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ai_ship_cat_i_am_in: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ai_ship_group_membership: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `2975` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIDefensePlacer` | `—` | ArcenAIW2Core | `.ctor` | `0001` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIDefensePlacers` | `—` | ArcenAIW2Core | `.ctor` | `0024` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIHunterFleet` | `—` | ArcenAIW2Core | `AddFaction` | `00EA` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIPCostOnContact set to '{0}' for '{1}' ({2},{3})` | `—` | ArcenAIW2Core | `set_AIPCostOnContact` | `0007` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIShipGroup` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIShipGroups` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIWar2GalaxySetting` | `—` | ArcenAIW2Core | `.ctor` | `0017` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIWar2GalaxySetting: ` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0C00` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIWar2GalaxySettings` | `—` | ArcenAIW2Core | `.ctor` | `0093` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `aiwar2goodiebox` | `—` | ArcenAIW2Core | `.ctor` | `005E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AIWarden` | `—` | ArcenAIW2Core | `AddFaction` | `00BC` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `AIWardenFleet` | `—` | ArcenAIW2Core | `AddFaction` | `00B2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `aiwc` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `02ED` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `AIZenithPurchase` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0982` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Albedo` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `054B` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `albedo` | `—` | ArcenAIW2Core | `NodeProcessor` | `1B4D` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Allegiance` | `—` | ArcenAIW2Core | `GetStringValueForCustomFieldOrDefaultValue` | `0026` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `AltSecondsPerSalvo set for ` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `0601,062F,0601,062F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AmmoDamageModifiers[AmmoType.RowIndexNonSim].Modify_AddBeforeMultiply( workingDamage ) = ` | `—` | ArcenAIW2Core | `ModifyShotDamage` | `0069` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `amount` | `—` | ArcenAIW2Core | `NodeProcessor` | `21E4,238B` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `AnyShip` | `—` | ArcenAIW2Core | `LoadDefaultPools` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Arc` | `—` | ArcenAIW2Core | `GetAutoMSAALevel` | `002B` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `ArcenAssetBundleCache.InstantiatedObjects: ` | `—` | ArcenAIW2Core | `MoveNext` | `01D9,01D9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AreaBoost` | `—` | ArcenAIW2Core | `.ctor` | `04BF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Armor` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `026D` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `As a network client, we got serialization information about newly created planets in the wrong order; the client wants index ` | `—` | ArcenAIW2Core | `CreateAsNetworkClient` | `0029` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Asked for affinity-tagged outguard state for '` | `—` | ArcenAIW2Core | `GetOutguardState` | `0028` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `assets/effects/deathmaterials/deatheffect_ship_last.mat` | `—` | ArcenAIW2Core | `NodeProcessor` | `3F8D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `assets/effects/deathmaterials/deatheffect_ship_nonlast.mat` | `—` | ArcenAIW2Core | `NodeProcessor` | `3F09` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `assets/effects/deathmaterials/deatheffect_structure_last.mat` | `—` | ArcenAIW2Core | `NodeProcessor` | `3F96` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `assets/effects/deathmaterials/deatheffect_structure_nonlast.mat` | `—` | ArcenAIW2Core | `NodeProcessor` | `3F12` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Assist` | `—` | ArcenAIW2Core | `GetStringFor` | `0050` | 存疑 | [S1] 行为/订单标签（GetStringFor）；未命中 extract.json 骨架。 |
| `AssistConstruction` | `—` | ArcenAIW2Core | `NodeProcessor` | `2ED3` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `AstroTrain` | `—` | ArcenAIW2Core | `Matches_CalculateRawndMaybeSuperSlowly` | `0412` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Attack` | `—` | ArcenAIW2Core | `GetStringFor` | `0044` | 存疑 | [S1] 行为/订单标签（GetStringFor）；未命中 extract.json 骨架。 |
| `Attempt ` | `—` | ArcenAIW2Core | `GetLocation` | `00ED` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Attempting GOG Lobby connection to ` | `—` | ArcenAIW2Core | `ConnectAsClient` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `author` | `—` | ArcenAIW2Core | `NodeProcessor` | `005C` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `auto_seeding_on_planets: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `22F3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `b!` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0DA3` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `b4s7ac` | `—` | ArcenAIW2Core | `Server_SendPeriodicFactionBasicSyncDataThatJustOverrides` | `009C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `base_galaxy_wide_cap_for_players_constructing was defined for {0}, but galaxy_wide_cap_match_string was not! It will not work properly without that tag.` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0DEB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Beacon` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `099C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `BeamEndpoint` | `—` | ArcenAIW2Core | `GetEnemyEntitiesIntersectingInstaFireConicalShot` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `BeamLength` | `—` | ArcenAIW2Core | `GetEnemyEntitiesIntersectingInstaFireConicalShot` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `BeamOrigin` | `—` | ArcenAIW2Core | `GetEnemyEntitiesIntersectingInstaFireConicalShot` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `because DamageAmount > currentHealth, DamageAmount = currentHealth = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `because damageToShields > currentShieldHealth, damageToShields = currentShieldHealth = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `because FiringSystemOrNull.TypeData.OverdrivesShields, DamageAmount = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `because of TypeData.ShipClass.ModifyExoticDamage(ShipClassData_ExoticDamageType.RevengeShot, DamageAmount) ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `behavior` | `—` | ArcenAIW2Core | `NodeProcessor` | `0774` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `black` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Blank FleetMembership for ship of type ` | `—` | ArcenAIW2Core | `TransformInto` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `BrzkR` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0402` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `BrzPC` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `037C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `BrzPF` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `03B1` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `BUG: found no ship types capable of being added to fleets` | `—` | ArcenAIW2Core | `PostAllLoadingParseIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `BUG: found no ship types for OtherHackables` | `—` | ArcenAIW2Core | `PostAllLoadingParseIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `BUG: overriding speed limit for group ` | `—` | ArcenAIW2Core | `SetOverrideSpeedLimit` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Bug: value ` | `—` | ArcenAIW2Core | `SetColoursForDifficultyEstimates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Build New` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `00B4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `BuildData` | `—` | ArcenAIW2Core | `BuildData` | `039B` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `bundle` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `CalculateAllTheAsteroidCountsPerPlanet for planet count: ` | `—` | ArcenAIW2Core | `CreateGalaxyDetails` | `06D6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Calculating ship-, shiptype-, fleet- and planet-based damage factors, startingMultiplier = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Called GetBoolValueForCustomFieldOrDefaultValue for non-bool field '` | `—` | ArcenAIW2Core | `GetBoolValueForCustomFieldOrDefaultValue` | `00AC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Called GetIntValueForCustomFieldOrDefaultValue for non-integer field '` | `—` | ArcenAIW2Core | `GetIntValueForCustomFieldOrDefaultValue` | `00BC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Called IncrementCycle on ArcenHostOnlySimContextChild.  This should really be on the parent object!` | `—` | ArcenAIW2Core | `IncrementCycle` | `0000` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `CameraType` | `—` | ArcenAIW2Core | `.ctor` | `0027` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `cap` | `—` | ArcenAIW2Core | `NodeProcessor` | `27A5` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Capturable` | `—` | ArcenAIW2Core | `Matches_CalculateRawndMaybeSuperSlowly` | `03F0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Catastrophic: Host says to update pkid ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `075C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `category` | `—` | ArcenAIW2Core | `NodeProcessor` | `035C` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Category For Objective Details Hook` | `—` | ArcenAIW2Core | `NodeProcessor` | `001A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `charge` | `—` | ArcenAIW2Core | `NodeProcessor` | `00CF` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `choice_value: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Citadel` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Citadel ` | `—` | ArcenAIW2Core | `GetDefaultName` | `0064` | 存疑 | [S1] 舰队称号后缀（GetDefaultName）；未命中 extract.json 骨架。 |
| `Claiming` | `—` | ArcenAIW2Core | `GetAllFlowsData` | `01AA` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `class` | `—` | ArcenAIW2Core | `NodeProcessor` | `00E3` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `ClearAllTrace exception in ClearAllTraceOfExistingGame: ` | `—` | ArcenAIW2Core | `ClearAllTraceOfExistingGame` | `0025` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ClearAllTrace exception in DoClearAllMyDataForQuitToMainMenuOrBeforeNewMap(): ` | `—` | ArcenAIW2Core | `ClearAllTraceOfExistingGame` | `010A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ClearAllTrace exception in EntityLineTypeTable.ClearAllCycleDrawsBecauseContextChanged(): ` | `—` | ArcenAIW2Core | `ClearAllTraceOfExistingGame` | `00E0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ClearAllTrace exception in GameCommandTypeTable.ResetCounts(): ` | `—` | ArcenAIW2Core | `ClearAllTraceOfExistingGame` | `0083` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ClearAllTrace exception in GameCommandTypeTable.ResetStaticCounts(): ` | `—` | ArcenAIW2Core | `ClearAllTraceOfExistingGame` | `00B1` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Clearing old DefaultSolomeshShipObjectPool because the path to it changed during the reload.  This leaks a bit of RAM until you restart the application, but not a huge amount.` | `—` | ArcenAIW2Core | `PostProcessAfterAllFiles` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ClearOrders` | `—` | ArcenAIW2Core | `ClearOrders` | `021C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ClearSelection` | `—` | ArcenAIW2Core | `ClearSelection` | `0020` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Cloaking at mark ` | `—` | ArcenAIW2Core | `Recalculate_PreStrengthForSquadSet` | `050E,050E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `color` | `—` | ArcenAIW2Core | `HandleChargeTypes` | `0074` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `colour pick: ` | `—` | ArcenAIW2Core | `PickDistinctColors` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ComboType` | `—` | ArcenAIW2Core | `ReplaceAllRandomlyChosenFactionCombosWithPlaceholders` | `0098` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `comment` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `ComputeFor` | `—` | ArcenAIW2Core | `ComputeFor` | `0203` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `condition` | `—` | ArcenAIW2Core | `ParseXml` | `0014,0014` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `condition: ` | `—` | ArcenAIW2Core | `ParseXml` | `004E,004E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Conditions:` | `—` | ArcenAIW2Core | `GetAllConditionsPrinted` | `001D` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `cooldown` | `—` | ArcenAIW2Core | `NodeProcessor` | `00E0` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `count` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Creating a new planet on MP client` | `—` | ArcenAIW2Core | `Client_AcceptPeriodicPlanetSyncDataThatJustOverrides` | `00DD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Creating Map From Cache: ` | `—` | ArcenAIW2Core | `GenerateMapStructureIfNeededOrRefillFromCacheIfUnchanged` | `020D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `custom_field: ` | `—` | ArcenAIW2Core | `ParseCustomFieldValuesIfAny` | `0060,0060` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `custom_hack_data: ` | `—` | ArcenAIW2Core | `ParseDataFromXml` | `009F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `CustomOrder` | `—` | ArcenAIW2Core | `.ctor` | `0118` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `CustomSystem` | `—` | ArcenAIW2Core | `set_CachedTypeForImplementation` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageAmount *= ActualShotsHitting= ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageAmount *= ExternalConstants.Instance.Balance_BonusDamageForUnderConstruction = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageAmount += damageToSkipShields = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageAmount += firingSystemParentOrNull.CalculatedAddedDamage = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageAmount -= (DamageAmount * FiringSystemOrNull.DataForMark.PercentDamageBypassesPersonalShields).IntValue = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageAmount -= damageToShields = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageAmount = FiringSystemOrNull.TypeData.OutgoingDamageModifiers_HullOnly[` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageAmount = this.TypeData.IncomingDamageModifiers_HullOnly[` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DamageModifiers` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `damageToShields = DamageAmount = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `damageToShields = FiringSystemOrNull.TypeData.OutgoingDamageModifiers_PersonalShieldsAndAllShields[` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `damageToShields = this.TypeData.IncomingDamageModifiers_PersonalShieldsAndAllShields[` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Dealing ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `death_effect_damage: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `1569` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Decollide` | `—` | ArcenAIW2Core | `GetStringFor` | `005C` | 存疑 | [S1] 行为/订单标签（GetStringFor）；未命中 extract.json 骨架。 |
| `defaultbody` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `defaulttrim` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Delay` | `—` | ArcenAIW2Core | `Server_SendOmniBlastDataIfAnyPresent` | `0191` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `DeLPckl` | `—` | ArcenAIW2Core | `Server_SendBatchOfDivergentSquadsToFix` | `0333` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DeployAIContents` | `—` | ArcenAIW2Core | `DeployAIReinforcementContents` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `deprecated` | `—` | ArcenAIW2Core | `NodeProcessor` | `011E` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `design` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Devour` | `—` | ArcenAIW2Core | `.ctor` | `01E2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Devour-insta-kill rule applies, result = (Target.GetMaxShieldPoints()+ Target.GetMaxHullPoints()) = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Did not load save: ` | `—` | ArcenAIW2Core | `LoadGameNoCampaignNameSet` | `0131` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DoImmediatelyAfterAllFactionsExist: Null BaseInfo on faction ` | `—` | ArcenAIW2Core | `DoImmediatelyAfterAllFactionsExist` | `0008` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DoImmediatelyAfterAllFactionsExist: Null DeepInfo on faction ` | `—` | ArcenAIW2Core | `DoImmediatelyAfterAllFactionsExist` | `0040` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `dr` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `01FF` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Drone` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0E7D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `duration` | `—` | ArcenAIW2Core | `NodeProcessor` | `00FD` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `DysonAntagonizer` | `—` | ArcenAIW2Core | `Matches_CalculateRawndMaybeSuperSlowly` | `0855` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `DysonStronghold` | `—` | ArcenAIW2Core | `IsActive` | `01B5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ef1` | `—` | ArcenAIW2Core | `Server_SendPeriodicFleetSyncDataThatJustOverrides` | `01D1` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ef2` | `—` | ArcenAIW2Core | `Server_SendPeriodicFleetSyncDataThatJustOverrides` | `0201` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Empty filename passed to ArcenGameObjectResourcePool for parent type ` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Empty planet list passed in to FindCentroidOfPlanetList!` | `—` | ArcenAIW2Core | `FindCentroidOfPlanetList` | `0008` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Energy` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `03D7` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Engine` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `0321` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Engine_AIW2.InitializeIntegrationsBeforeTCCheck: starting integration init.` | `—` | ArcenAIW2Core | `InitializeIntegrationsBeforeTCCheck` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `entity` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Entity Init` | `—` | ArcenAIW2Core | `InitializeBase` | `0002` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `EntityCollections` | `—` | ArcenAIW2Core | `.cctor` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `EntityOrderTypeData.ctor: no switch case defined for '` | `—` | ArcenAIW2Core | `.ctor` | `0168` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `EntityStacking.Clusters` | `—` | ArcenAIW2Core | `.ctor` | `0050` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `EntityStacking.Groups` | `—` | ArcenAIW2Core | `.ctor` | `0027` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `EntitySystems` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `error no planets in tier to return\n` | `—` | ArcenAIW2Core | `GetRandomPlanet` | `0257` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `error parsing entity {0} weapon system {1} 's  charge= value '{2}'. could not parse rval '{3}'` | `—` | ArcenAIW2Core | `NodeProcessor` | `02A9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `error parsing entity {0} weapon system {1} 's charge= value '{2}'. could not find a charge type named '{3}'` | `—` | ArcenAIW2Core | `NodeProcessor` | `0266` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `error parsing entity {0} weapon system {1} 's charge= value '{2}'. could not find the operator '=><+-'` | `—` | ArcenAIW2Core | `NodeProcessor` | `0218` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `exception allocating a FleetDesignTemplate {0} at debugstage {1}\n{2}\n` | `—` | ArcenAIW2Core | `Instanciate` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `exception at debugstage {0}\n{1}` | `—` | ArcenAIW2Core | `SplitStack_ReturnNewSquadOrNullIfNoneSplit` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `exception in ApplyDebuffs at debugstage {0}\n{1}` | `—` | ArcenAIW2Core | `ApplyDebuffs` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `exception reading {0} include line '{1}'\n{2}` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `exception while handling charge types for {0} at debugstage {1}\n{2}` | `—` | ArcenAIW2Core | `HandleChargeTypes` | `00E7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Exciting` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `0372,03BF,041D` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Execute error in '` | `—` | ArcenAIW2Core | `Execute` | `0081` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Executing ` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `1109` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Exhausted all 1000 attempts for seeding a fleet, may want to look into this. ItemCategory.DrawBag.InternalListSize=` | `—` | ArcenAIW2Core | `InnerHelper_FillFromDrawBagType` | `03A6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Explicit` | `—` | ArcenAIW2Core | `SetMark` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `ExternalConstants` | `—` | ArcenAIW2Core | `get_FolderName` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ExtragalacticWar` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0689` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `ExtraShips` | `—` | ArcenAIW2Core | `Server_SendBatchOfSquadsToSyncCheck` | `055D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ExtraShips-Mismatch: Client thinks squad with pkid ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0A3D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FacDn` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `02D8` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `FacExt` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `02BB` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `FacIn` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0276` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `FacRz` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `031F` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Faction` | `—` | ArcenAIW2Core | `.cctor` | `005C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `faction` | `—` | ArcenAIW2Core | `NodeProcessor` | `27CF` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Faction Configs present: ` | `—` | ArcenAIW2Core | `CreateGalaxyDetails` | `0296` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction Configs: ` | `—` | ArcenAIW2Core | `SyncTeamColorToAndFromOthersIfNeeded` | `02AA` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction Create: ` | `—` | ArcenAIW2Core | `Create` | `0442` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction-HackingHistory` | `—` | ArcenAIW2Core | `.ctor` | `016C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction-Mismatch: Client thinks squad with pkid ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `044F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction-TechHistory` | `—` | ArcenAIW2Core | `.ctor` | `017F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction-traceBuffer` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `10E8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction-VassalMission` | `—` | ArcenAIW2Core | `.ctor` | `01D8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Faction-workingMembers` | `—` | ArcenAIW2Core | `.cctor` | `00B5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `faction_initial_setup: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `00D6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FactionConfigCreation: LookupName:'` | `—` | ArcenAIW2Core | `Create` | `0003,004D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FactionGroups` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Factions present: ` | `—` | ArcenAIW2Core | `CreateGalaxyDetails` | `0324` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Facton External Data: ` | `—` | ArcenAIW2Core | `Client_AcceptPeriodicFactionExternalSyncDataThatJustOverrides` | `011F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Factoring in ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FactoryConstruction` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `0F50` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FacWhl` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `029E` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `false` | `—` | ArcenAIW2Core | `SetCustomFieldValue` | `0081` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fast blast of squad led to incorrect pikd!` | `—` | ArcenAIW2Core | `Client_TrulyProcessFastBlastDataOfCreatedObjects` | `06A3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FastBlast deserialize failed; requesting a clean full resync from the host to recover and avoid a permanent desync/freeze. (If you see this repeatedly, a faction's network serializer is asymmetric.)` | `—` | ArcenAIW2Core | `Client_TrulyProcessFastBlastDataOfCreatedObjects` | `0AB6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `filename` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FimbulParticles` | `—` | ArcenAIW2Core | `GeneralPerFrameCalculations_Threadsafe_InGameOnly` | `056B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Finish load save in {0}ms` | `—` | ArcenAIW2Core | `LoadGameNoCampaignNameSet` | `0295` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FINISH Server_FastBlast` | `—` | ArcenAIW2Core | `Server_SendBatchOfSyncsBasedOnCurrentSyncStage` | `00A0,0389` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FINISH Server_OmniBlast` | `—` | ArcenAIW2Core | `Server_SendBatchOfSyncsBasedOnCurrentSyncStage` | `0051` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FINISH Server_SendBatchOfSyncs` | `—` | ArcenAIW2Core | `Server_SendBatchOfSyncsBasedOnCurrentSyncStage` | `03E7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FINISH Server_UltraFreq` | `—` | ArcenAIW2Core | `Server_SendBatchOfSyncsBasedOnCurrentSyncStage` | `0359` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FirstPlayer` | `—` | ArcenAIW2Core | `SetUpDefaultFactionConfigurations` | `00A8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed attempt to read more faction data than we had FactionConfigurations on the client. (Index ` | `—` | ArcenAIW2Core | `Client_AcceptUltraFrequentSyncDataThatJustOverrides` | `00F0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed attempt to read more faction data than we had factions on the client. (Index ` | `—` | ArcenAIW2Core | `Client_AcceptUltraFrequentSyncDataThatJustOverrides` | `01DB,0459` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed dataForMark ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed incorrect count of ships to be granted.  Was ` | `—` | ArcenAIW2Core | `VerifyAddedToCommandStationsForEntity_DSSStyle` | `010D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed likely runaway loop in Client_AcceptDivergenceDataFromHost (deletions part).` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `045C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed likely runaway loop in Client_AcceptUltraFrequentSyncDataThatJustOverrides.` | `—` | ArcenAIW2Core | `Client_AcceptUltraFrequentSyncDataThatJustOverrides` | `026A,0349,03DB,04E2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed likely runaway loop in Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences.` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0D35` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed likely runaway loop in FromClientToServer_RequestSyncForSpecificDivergentSquads.` | `—` | ArcenAIW2Core | `Server_AddToListOfDivergentSquadsForNearTermSync` | `00F0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fixed typedata ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `fL` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0633` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `fleet` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fleet Design Template '` | `—` | ArcenAIW2Core | `PostAllParsingIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fleet Membership ClearEntities` | `—` | ArcenAIW2Core | `ClearEntities` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Fleet-MemberGroups` | `—` | ArcenAIW2Core | `.ctor` | `000E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `fleet_membership: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `288C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FleetItems` | `—` | ArcenAIW2Core | `.cctor` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FleetMembership` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FleetMemberships` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FleetMetrics OnFleetDamage error: ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FleetMetrics ReportMetricsHitExtras error: ` | `—` | ArcenAIW2Core | `ReportMetricsHitExtras` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FleetNames/` | `—` | ArcenAIW2Core | `GetPossibleNames` | `0074,009C,00C6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FLYPiG` | `—` | ArcenAIW2Core | `Server_SendBatchOfDivergentSquadsToFix` | `02A8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `For` | `—` | ArcenAIW2Core | `FactionTypeMatchesAffinity` | `0026,0045` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `FOR ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `040B,040B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Forcefield` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `00AE` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Found a location for ` | `—` | ArcenAIW2Core | `GetLocation` | `0362` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `found no instance renderer for {0} : {1} : {3}` | `—` | ArcenAIW2Core | `Populate` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `FramerateType` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Friend list couldn't be retrieved, for reason ` | `—` | ArcenAIW2Core | `OnFriendListRetrieveFailure` | `0000,0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Friendly To Players` | `—` | ArcenAIW2Core | `GetStringValueForCustomFieldOrDefaultValue` | `0063` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Galaxies` | `—` | ArcenAIW2Core | `.cctor` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Galaxy` | `—` | ArcenAIW2Core | `.cctor` | `000F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Galaxy Details` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0133,0B3C,0B5D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Galaxy-ConnectedPlanets` | `—` | ArcenAIW2Core | `.cctor` | `0036` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GameCommand` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GameCommands` | `—` | ArcenAIW2Core | `.ctor` | `0125` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GameEntity_Squad.InitializeSquad error at stage ` | `—` | ArcenAIW2Core | `InitializeSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GameEntityTypeData_Variant_Table.AllocVariantShipType called for {0}+{1} {2}` | `—` | ArcenAIW2Core | `AllocVariantShipType` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GameEntityTypeData_Variant_Table.DeallocVariantShipType called for {0}` | `—` | ArcenAIW2Core | `DeallocVariantShipType` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GameObjectResourcePool:` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Generated` | `—` | ArcenAIW2Core | `GetPossibleNames` | `0032,0114` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GenerateMapStructureOnly About To Be Called` | `—` | ArcenAIW2Core | `GenerateMapStructureIfNeededOrRefillFromCacheIfUnchanged` | `00B4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GenerateNewFactionConfigurationForNewlyJoinedPlayer。` | `—` | ArcenAIW2Core | `SetUpAnyMissingFactionsForPlayerAccounts` | `00F9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetAddedToFleetsForEntity error at stage ` | `—` | ArcenAIW2Core | `GetAddedToFleetsForEntity` | `00F3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetBoolValueForCustomFieldOrDefaultValue: Config sub-object was missing for the faction '{0}'` | `—` | ArcenAIW2Core | `GetBoolValueForCustomFieldOrDefaultValue` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetBoolValueForCustomFieldOrDefaultValue: The faction ` | `—` | ArcenAIW2Core | `GetBoolValueForCustomFieldOrDefaultValue` | `0055` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetCustomInt ` | `—` | ArcenAIW2Core | `GetCustomInt` | `000C,0062` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `GetIntValueForCustomFieldOrDefaultValue: Config sub-object was missing for the faction '{0}'` | `—` | ArcenAIW2Core | `GetIntValueForCustomFieldOrDefaultValue` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetIntValueForCustomFieldOrDefaultValue: The faction ` | `—` | ArcenAIW2Core | `GetIntValueForCustomFieldOrDefaultValue` | `0055` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetIsValid exception for ` | `—` | ArcenAIW2Core | `GetIsValid` | `0719` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetRandomPlanet() called with {0} candidate planets.\n` | `—` | ArcenAIW2Core | `GetRandomPlanet` | `001E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetStrengthPerSquad: A ` | `—` | ArcenAIW2Core | `GetStrengthPerSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetStrengthPerSquad: B ` | `—` | ArcenAIW2Core | `GetStrengthPerSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetStrengthPerSquad: C ` | `—` | ArcenAIW2Core | `GetStrengthPerSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetStringValueForCustomFieldOrDefaultValue: Config sub-object was missing for the faction '{0}'` | `—` | ArcenAIW2Core | `GetStringValueForCustomFieldOrDefaultValue` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GetStringValueForCustomFieldOrDefaultValue: The faction ` | `—` | ArcenAIW2Core | `GetStringValueForCustomFieldOrDefaultValue` | `0066` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GG` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `02B2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Ghost-Deleted: host confirmed pkid ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `018B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GodMode` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG NETWORKING: Created lobby with ID ` | `—` | ArcenAIW2Core | `OnLobbyCreated` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG NETWORKING: Disconnecting From Lobby` | `—` | ArcenAIW2Core | `Shutdown_Inner` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `GOG NETWORKING: Entered our lobby with ID ` | `—` | ArcenAIW2Core | `OnLobbyEntered` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG NETWORKING: Found joinable lobby of ` | `—` | ArcenAIW2Core | `OnLobbyDataRetrieveSuccess` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG NETWORKING: Investigating data for  ` | `—` | ArcenAIW2Core | `OnLobbyList` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG NETWORKING: Lobby connection from ` | `—` | ArcenAIW2Core | `OnLobbyMemberStateChanged` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG NETWORKING: Lobby connection success to lobby ID ` | `—` | ArcenAIW2Core | `OnLobbyEntered` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG NETWORKING: Shutting Down Our Lobby` | `—` | ArcenAIW2Core | `Shutdown_Inner` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `GOG NETWORKING: Skipped lobby of ` | `—` | ArcenAIW2Core | `OnLobbyDataRetrieveSuccess` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG NETWORKING: We successfully left the lobby ` | `—` | ArcenAIW2Core | `OnLobbyLeft` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG-AllFriends` | `—` | ArcenAIW2Core | `.ctor` | `0006` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GOG-foundNames` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `graphicsdone` | `—` | ArcenAIW2Core | `NodeProcessor` | `0079` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Gravity` | `—` | ArcenAIW2Core | `.ctor` | `04EF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Guard ` | `—` | ArcenAIW2Core | `GetDefaultName` | `004E` | 存疑 | [S1] 舰队称号后缀（GetDefaultName）；未命中 extract.json 骨架。 |
| `Hack ` | `—` | ArcenAIW2Core | `ProcessNode` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `hack_data: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `2A42` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HackDatas` | `—` | ArcenAIW2Core | `.ctor` | `0035` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HackingEvent` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HackingEvents` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HackingHistory` | `—` | ArcenAIW2Core | `DoOneSecondOfHackHandlingData_HostOnly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HackingType` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HackingType '` | `—` | ArcenAIW2Core | `UpdateDifficultyEstimates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HackingTypes` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HandleConclusion` | `—` | ArcenAIW2Core | `DoConclusionOfGame` | `001E,0052` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `HarshnessOverride` | `—` | ArcenAIW2Core | `.cctor` | `0000,000F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `hash` | `—` | ArcenAIW2Core | `Server_SendPeriodicPlanetFactionSyncDataThatJustOverrides` | `00F6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `have {0} items in playlist {1}` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `027C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Hello GOG user '` | `—` | ArcenAIW2Core | `OnAuthSuccess` | `007E,007E` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Hello Steam user '` | `—` | ArcenAIW2Core | `Update` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Helper_AddHumanPlayer。` | `—` | ArcenAIW2Core | `Helper_AddHumanPlayer` | `002D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HeOtter` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `05CF` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Hex color less than 6 characters long for team color '` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Hey!  Move order to ZeroZero!  That's a BUG!` | `—` | ArcenAIW2Core | `.ctor` | `0088` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Hey, you have set up a distance-based penalty on ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0D5C,0D5C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `High` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `HistoricalData-Int` | `—` | ArcenAIW2Core | `.ctor` | `0003` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HistoricalData-String` | `—` | ArcenAIW2Core | `.ctor` | `0016` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HistoricalDatas` | `—` | ArcenAIW2Core | `.ctor` | `0033` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Hit exception in ActualObjective::DifficultyEstimate hookName ` | `—` | ArcenAIW2Core | `get_DifficultyEstimate` | `01B9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Hit exception in UpdateDifficultyEstimates code ` | `—` | ArcenAIW2Core | `UpdateDifficultyEstimates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Host says to delete pkid ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `02A6,0329` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `hovered` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `hoveredselected` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `How could we not find a faction from ` | `—` | ArcenAIW2Core | `get_Faction` | `0035` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `How could we not find a mark 1 for ` | `—` | ArcenAIW2Core | `get_DataForMark` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `How could we not find a planet from ` | `—` | ArcenAIW2Core | `get_Planet` | `0039` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `How could we not find a typeData from ` | `—` | ArcenAIW2Core | `get_TypeData` | `0025` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `http://aiwar2.s3.amazonaws.com/` | `—` | ArcenAIW2Core | `GetDefaultUpdateCheckURLBase` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Hull-Mismatch: Client thinks squad with pkid ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0839` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Human` | `—` | ArcenAIW2Core | `SetUpDefaultFactionConfigurations` | `00B2` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `HunterFleet` | `—` | ArcenAIW2Core | `AddFaction` | `00F4` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `id` | `—` | ArcenAIW2Core | `HandleChargeTypes` | `002B` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Immediate` | `—` | ArcenAIW2Core | `GetStringValueForCustomFieldOrDefaultValue` | `0090` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `ImmediatelyRemoveFromSim entity {0} because {1} and reason is {2} from\n{3}` | `—` | ArcenAIW2Core | `OnlyInMapgenOrInActuallyGettingRidOfEntities_ImmediatelyRemoveFromSim` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Immobile` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `007A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `impact` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Impact` | `—` | ArcenAIW2Core | `ReplaceAllRandomlyChosenFactionWithRandomFaction` | `0046` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Implementation Null` | `—` | ArcenAIW2Core | `Safe_DeepInfo_DoLongRangePlanning_OnBackgroundNonSimThread_HostOnly` | `0023` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `include` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Infest` | `—` | ArcenAIW2Core | `.ctor` | `0203` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Initial Fleet Creation` | `—` | ArcenAIW2Core | `Create_CallFromHostOnly` | `0203` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Initial: #groups={0}, #clusters={1}, clusters[0]={2}, clusters[{3}]={4}.` | `—` | ArcenAIW2Core | `ComputeFor` | `04D8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Inner exception inside the Filter: ` | `—` | ArcenAIW2Core | `MoveNext` | `00F8,00F8,00F8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `InnerMapGenCall: ` | `—` | ArcenAIW2Core | `WorkThreadOnly_StartNewGame` | `006E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Instanciate` | `—` | ArcenAIW2Core | `Instanciate` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Instancing not enabled on material ` | `—` | ArcenAIW2Core | `InitIfNeeded` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Intel` | `—` | ArcenAIW2Core | `GetAutoMSAALevel` | `001C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `InternalCanary` | `—` | ArcenAIW2Core | `Server_SendBatchOfDivergentSquadsToFix` | `0549` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ion-insta-kill rule applies, result = (Target.GetMaxShieldPoints()+ Target.GetMaxHullPoints()) * damage = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `IronmanMode` | `—` | ArcenAIW2Core | `CalculateIsIronmanMode` | `0000` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `ji2` | `—` | ArcenAIW2Core | `Server_SendOmniBlastDataIfAnyPresent` | `0078` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `JournalEntries` | `—` | ArcenAIW2Core | `.ctor` | `0045` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `JournalEntrys` | `—` | ArcenAIW2Core | `.cctor` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Just a note: ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `0D09,0D09` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Just After Assigning Galaxy` | `—` | ArcenAIW2Core | `CreateGalaxyShape` | `00C2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Just After Assigning RandomSeedBase` | `—` | ArcenAIW2Core | `Create` | `0023` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `key` | `—` | ArcenAIW2Core | `ParseDataFromXml` | `005E` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Killing ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Killing all ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Line Sets That Had To Be Hidden` | `—` | ArcenAIW2Core | `DeactivateAndReturnToPoolAnyIArcenShipToShipLineIfActiveAndMistakenlyEnabled` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Linear Decline` | `—` | ArcenAIW2Core | `GetMaxGatheredScience` | `005D` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `link` | `—` | ArcenAIW2Core | `ParseLinksIfAny` | `0001,0001` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `link: ` | `—` | ArcenAIW2Core | `ParseLinksIfAny` | `0043,0043` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `LobbyID parsed from connection string to ` | `—` | ArcenAIW2Core | `ParseLobbyIDFromConnectionString` | `0028` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Location 1: Go back to main menu since save load failed.` | `—` | ArcenAIW2Core | `LoadGameNoCampaignNameSet` | `0144` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Location 2: Go back to main menu since save load failed.` | `—` | ArcenAIW2Core | `LoadGameNoCampaignNameSet` | `0306` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Location-Mismatch: Client thinks squad with pkid ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0BFE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Loosened ` | `—` | ArcenAIW2Core | `LoosenConditions` | `0038` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Low` | `—` | ArcenAIW2Core | `IsActive` | `0211` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `LRP` | `—` | ArcenAIW2Core | `.cctor` | `0049` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `LuckyCanary` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `01F3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Malkovich` | `—` | ArcenAIW2Core | `GetNextNameInBatch` | `007E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Map structure generated in ` | `—` | ArcenAIW2Core | `GenerateMapStructureIfNeededOrRefillFromCacheIfUnchanged` | `00ED` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `map_option: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MapConfig.Seed is already {0}` | `—` | ArcenAIW2Core | `set_Seed` | `0014` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MapConfig.Seed is now {0} (was {1})\n{2}` | `—` | ArcenAIW2Core | `set_Seed` | `003A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MapConfigurations` | `—` | ArcenAIW2Core | `.cctor` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MapGen` | `—` | ArcenAIW2Core | `GenerateMap_Inner` | `0206` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `mapGenStructuralContext first set up` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0119,0B26` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MapgenTime: ` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0D28` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MapType {0} GetOptionByName {1} does not exist!` | `—` | ArcenAIW2Core | `GetOptionByName` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Mass` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `048B` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Max loops exceeded, adding cluster.` | `—` | ArcenAIW2Core | `ComputeFor` | `0726` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Max squads exceeded, adding cluster.` | `—` | ArcenAIW2Core | `ComputeFor` | `087D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Melee` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `0105` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `mem: ` | `—` | ArcenAIW2Core | `IsModuleOn` | `0080` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MessageID` | `—` | ArcenAIW2Core | `StartNewGameSpecificMessage` | `0034` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `metalflow: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `308F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Mismatches` | `—` | ArcenAIW2Core | `Client_AlertServerToSyncMismatches` | `0046` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Mismatching Visuals for CallingTypeData '` | `—` | ArcenAIW2Core | `Populate` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Mismatching Visuals for CallingTypeData (inner other) '` | `—` | ArcenAIW2Core | `Populate` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Mismatching Visuals for CallingTypeData (inner ship) '` | `—` | ArcenAIW2Core | `DoInnerLoadForShip` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Mismatching Visuals for CallingTypeData (inner shot) '` | `—` | ArcenAIW2Core | `Populate` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Mismatching Visuals for game entity type '` | `—` | ArcenAIW2Core | `InitOnceOnlyEverOrBadThingsHappen` | `008E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `mo43j` | `—` | ArcenAIW2Core | `Server_SendOmniBlastDataIfAnyPresent` | `01D5` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Modifier: ` | `—` | ArcenAIW2Core | `GetCalculatedStrengthPerSquadForFleetOrNull` | `05BF,05BF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Move` | `—` | ArcenAIW2Core | `GetStringFor` | `003E` | 存疑 | [S1] 行为/订单标签（EntityOrder::GetStringFor），同方法兄弟条目已译；未命中 extract.json 骨架。 |
| `ms` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0D3C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ms Seed: ` | `—` | ArcenAIW2Core | `WorkThreadOnly_StartNewGame` | `0234` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ms.` | `—` | ArcenAIW2Core | `GenerateMapStructureIfNeededOrRefillFromCacheIfUnchanged` | `010A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Multiple non-quarantined entities on client waiting for Ghost check with ID ` | `—` | ArcenAIW2Core | `ClientGhostCheck` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Murdoch` | `—` | ArcenAIW2Core | `GetNextNameInBatch` | `0099,00AB,00B6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MyselfAsAFaction: ` | `—` | ArcenAIW2Core | `SyncTeamColorToAndFromOthersIfNeeded` | `01D3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `NastyPick` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `03FD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `NaturalObject` | `—` | ArcenAIW2Core | `SetUpDefaultFactionConfigurations` | `0058,0062` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `NecromancerEmpire` | `—` | ArcenAIW2Core | `CalculateTotalCitySockets` | `00BD` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `NecromancerSidekick` | `—` | ArcenAIW2Core | `CalculateTotalCitySockets` | `00AA` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `NetworkSound` | `—` | ArcenAIW2Core | `Server_SendOmniBlastDataIfAnyPresent` | `00D1` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `NetworkSync` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0543,0558` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Never Set` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Never was set to true!` | `—` | ArcenAIW2Core | `ProcessArbitraryFrameOnMainThread` | `015A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `New Type: ` | `—` | ArcenAIW2Core | `AllocVariantShipType` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `NewType` | `—` | ArcenAIW2Core | `Write` | `0069,007E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `NG2016UpdatesList` | `—` | ArcenAIW2Core | `GetDefaultUpdateCheckFilenameWithoutExtension` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `no` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `03CD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No 'name' tag on system xml entry of entity ` | `—` | ArcenAIW2Core | `NodeProcessor` | `2C2B,2D3B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No ArcenVisualShipBase-descendant defined on squad object ` | `—` | ArcenAIW2Core | `GetAndActivateISingleShip` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No GetDoesFactionMatch entry for faction index ` | `—` | ArcenAIW2Core | `GetDoesFactionMatch` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No IArcenGameObjectResourcePoolable found on '` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No IArcenGameObjectResourcePoolable found on object named '` | `—` | ArcenAIW2Core | `InitPrototype` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No implementation for CalculateDifficultyEstimate() and DifficultyMethod: '` | `—` | ArcenAIW2Core | `get_DifficultyEstimate` | `0177` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No implementation for RecalculateImportance() and ImportanceCalculation: '` | `—` | ArcenAIW2Core | `RecalculateImportance` | `0072` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No main Visuals game entity type '` | `—` | ArcenAIW2Core | `InitOnceOnlyEverOrBadThingsHappen` | `005C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No prototype found for path '` | `—` | ArcenAIW2Core | `GetFromPool` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No SubInstancedRenderer was able to be initialized on object named '` | `—` | ArcenAIW2Core | `DoInnerLoadForShip` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `No Visuals for game entity type '` | `—` | ArcenAIW2Core | `InitOnceOnlyEverOrBadThingsHappen` | `05A9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `NodeProcessor` | `—` | ArcenAIW2Core | `NodeProcessor` | `031F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `NoIronman` | `—` | ArcenAIW2Core | `CalculateIsIronmanMode` | `001D` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `NomadParticles` | `—` | ArcenAIW2Core | `GeneralPerFrameCalculations_Threadsafe_InGameOnly` | `05A9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `NonSim` | `—` | ArcenAIW2Core | `.cctor` | `0052` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Normal Finish Core` | `—` | ArcenAIW2Core | `Safe_DeepInfo_DoLongRangePlanning_OnBackgroundNonSimThread_HostOnly` | `019B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Normal-PlanetSwap: Host says to update pkid ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `049B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Normal-SamePlanet: Host says to update pkid ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0582` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Not creating a second '` | `—` | ArcenAIW2Core | `BelatedlyCreateFaction_ShouldBeCalledFromGameCommand` | `004E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Not fatal - just a warning: Client_AcceptDivergenceDataFromHost: Null faction found at index: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0166` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Not fatal - just a warning: Client_AcceptDivergenceDataFromHost: Null GameEntityTypeDataTable found.  Abandoning rest of sync fix data from this cycle.` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0265` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Not fatal - just a warning: Client_AcceptDivergenceDataFromHost: Null planet found at index: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `020C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Not fatal - just a warning: Client_AcceptPeriodicPlanetSyncDataThatJustOverrides: could not find planet with index: ` | `—` | ArcenAIW2Core | `Client_AcceptPeriodicPlanetSyncDataThatJustOverrides` | `010C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Not HasTop` | `—` | ArcenAIW2Core | `InitIfNeeded` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `notfound!` | `—` | ArcenAIW2Core | `NodeProcessor` | `2C0F,2C1F,2D1F,2D2F` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Null BaseInfo on faction ` | `—` | ArcenAIW2Core | `Create` | `014F,02B5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null DeepInfo on faction ` | `—` | ArcenAIW2Core | `Create` | `01EB,0356` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null EntitySystemTypeData passed to System creation method!` | `—` | ArcenAIW2Core | `GetFromPoolOrCreate` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null faction at index 0 for planet ` | `—` | ArcenAIW2Core | `GetControllingPlanetFaction` | `0054` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null faction passed in to Create_CallFromHostOnly!  This will not sync in multiplayer, or be properly cleaned up later.` | `—` | ArcenAIW2Core | `Create_CallFromHostOnly` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Null FactionCenterColor on faction ` | `—` | ArcenAIW2Core | `Create` | `054B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null FactionTrimColor on faction ` | `—` | ArcenAIW2Core | `Create` | `05DF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null field at index ` | `—` | ArcenAIW2Core | `set_SpecialFactionData` | `0050` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null GetDefaultValue_AnyKind for custom field ` | `—` | ArcenAIW2Core | `set_SpecialFactionData` | `008F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null hook passed in for objective! (` | `—` | ArcenAIW2Core | `AddActualObjective` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null ParentEntity passed to System creation method!` | `—` | ArcenAIW2Core | `GetFromPoolOrCreate` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null planet on Client_AcceptPeriodicPlanetFactionSyncDataThatJustOverrides, that's an error!` | `—` | ArcenAIW2Core | `Client_AcceptPeriodicPlanetFactionSyncDataThatJustOverrides` | `00AC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null PlayerTypeData on faction ` | `—` | ArcenAIW2Core | `Create` | `00BF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null SpriteIcon (icon_name) on ` | `—` | ArcenAIW2Core | `InitOnceOnlyEverOrBadThingsHappen` | `06C3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null SpriteIconBorder (icon_name) on ` | `—` | ArcenAIW2Core | `InitOnceOnlyEverOrBadThingsHappen` | `070D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Null TypeData for GameCommand -- did you (developer/modder) create the proper xml entry in the GameData\\Configuration\\GameCommand folder?` | `—` | ArcenAIW2Core | `Execute` | `0008` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Null TypeData.Implementation for GameCommand '` | `—` | ArcenAIW2Core | `Execute` | `0021` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `NullSet` | `—` | ArcenAIW2Core | `Create_Move_Normal` | `0004` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `numExtraStacksKilled = ExtraStackedSquadsInThis = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `numExtraStacksKilled = MaxStacksAllowedToKill - 1 = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `numExtraStacksKilled = OverkillDamage / totalUnitHealth = ( ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `numShips` | `—` | ArcenAIW2Core | `SetShipCount` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ObjectiveCategories` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ObjectiveCategory` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ObjectiveGenerator` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ObjectiveGenerators` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Off` | `—` | ArcenAIW2Core | `GetAddedTextForCampaignType` | `017C,0306,0347` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `offset` | `—` | ArcenAIW2Core | `NodeProcessor` | `00B5,067A` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Oi!  Tried to CreateNewWithExistingID over the FakeEntity!` | `—` | ArcenAIW2Core | `CreateSquadNewWithSpecifiedID` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OK` | `—` | ArcenAIW2Core | `WorkThreadOnly_StartNewGame` | `0147` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `On` | `—` | ArcenAIW2Core | `GetAddedTextForCampaignType` | `0183,030D,034E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OnCreate: PKID mismatch in initial registry setting! ` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OnDamage` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OnHealing` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `16E8,17A8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OnLoad: ship outside grav well: ` | `—` | ArcenAIW2Core | `FixAnyShipsOutsideOfGravWells_OnLoadOnly` | `00E7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Only single ship, adding cluster.` | `—` | ArcenAIW2Core | `ComputeFor` | `068D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OnSetSquad: PKID mismatch in registry setting! ` | `—` | ArcenAIW2Core | `SetSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OnUserStatsAndAchievementsStoreFailure: ` | `—` | ArcenAIW2Core | `OnUserStatsAndAchievementsStoreFailure` | `0000,0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `option` | `—` | ArcenAIW2Core | `NodeProcessor` | `0095` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OrderDeser` | `—` | ArcenAIW2Core | `.ctor` | `0043` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ordinal` | `—` | ArcenAIW2Core | `NodeProcessor` | `0001` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `OtherObject` | `—` | ArcenAIW2Core | `Client_TrulyProcessFastBlastDataOfCreatedObjects` | `043A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `outgoing_damage_modifier: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `1746` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Outguard` | `—` | ArcenAIW2Core | `GetOutguardBeacons` | `000B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OutguardBeacon` | `—` | ArcenAIW2Core | `.cctor` | `0026` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OutguardGroups` | `—` | ArcenAIW2Core | `.ctor` | `0018` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `OutguardInfos` | `—` | ArcenAIW2Core | `.ctor` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Output AddedToFleet_MinorFactionFrigate: ` | `—` | ArcenAIW2Core | `PostAllLoadingParseIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Output AddedToFleet_MinorFactionStrikecraft: ` | `—` | ArcenAIW2Core | `PostAllLoadingParseIntoFleetTemplates` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Overlapping squads, so split numerically.` | `—` | ArcenAIW2Core | `TrySplit` | `0088` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `parent` | `—` | ArcenAIW2Core | `NodeProcessor` | `0001` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Parsing lobbyID from connection string ` | `—` | ArcenAIW2Core | `ParseLobbyIDFromConnectionString` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Path A` | `—` | ArcenAIW2Core | `ProcessArbitraryFrameOnMainThread` | `0211` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Path A sim gate was held for ` | `—` | ArcenAIW2Core | `ReleasePathAGateIfHeldWithNoTask` | `0063` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Path B` | `—` | ArcenAIW2Core | `ProcessArbitraryFrameOnMainThread` | `026A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PauseOnly` | `—` | ArcenAIW2Core | `<HandleLocalWorldStart>g__SendIfPausedOrNot|286_0` | `0034` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Peaceful` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `03B1` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Peacful` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `042E` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `PendingTargetedAction is now {0} (was {1})` | `—` | ArcenAIW2Core | `set_PendingTargetedAction` | `000A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PerStep` | `—` | ArcenAIW2Core | `.cctor` | `0041` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `pFaxie3` | `—` | ArcenAIW2Core | `Server_SendPeriodicPlanetFactionSyncDataThatJustOverrides` | `00BC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PKID` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0169` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Planet '{0}' is t={1} r={2} {3}\n` | `—` | ArcenAIW2Core | `GetRandomPlanet` | `007A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Planet-containersLess` | `—` | ArcenAIW2Core | `.ctor` | `0262` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Planet-Factions` | `—` | ArcenAIW2Core | `.ctor` | `008E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Planet-LinkedIndices` | `—` | ArcenAIW2Core | `.ctor` | `0006` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Planet-Mismatch: Client thinks squad with pkid ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `05C6,068A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Planet-Missions` | `—` | ArcenAIW2Core | `.ctor` | `0124` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `planet_grav_well_schema_membership: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `0173` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `planet_ownership_and_spawning: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `0246` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PlanetDefinitions` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PlanetDying` | `—` | ArcenAIW2Core | `GeneralPerFrameCalculations_Threadsafe_InGameOnly` | `03B7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PlanetFactions` | `—` | ArcenAIW2Core | `.cctor` | `0000,000F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PlanetNames/` | `—` | ArcenAIW2Core | `GetPossibleNames` | `0013` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Planets` | `—` | ArcenAIW2Core | `.cctor` | `0000,000F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PlanetTypeData.ctor: no switch case defined for PlanetType '` | `—` | ArcenAIW2Core | `.ctor` | `0084` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PlayAs2D` | `—` | ArcenAIW2Core | `Server_SendOmniBlastDataIfAnyPresent` | `010C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Player` | `—` | ArcenAIW2Core | `DoLocalTextReplacements` | `01C8` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Player ` | `—` | ArcenAIW2Core | `AssignPlayersToFactionsAfterClearingAllPlayerFactionLinks` | `00F3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PlayerAccount ` | `—` | ArcenAIW2Core | `AssignPlayersToFactionsAfterClearingAllPlayerFactionLinks` | `014C,0223,0290` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PlayerTypeData {0} has attribute starts_on_empty_planet=true but this is not implemented!` | `—` | ArcenAIW2Core | `NodeProcessor` | `01B4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Playing nothing, will repopulate playlist next frame.` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `046E` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Playing {0}. Exciting? {1} Peaceful? {2}` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `040F` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Post Creation - Go To Parent` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Post Creation Latent Fix A` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Post Creation Latent Fix B` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Post-fix dataForMark ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Post-fix typedata ` | `—` | ArcenAIW2Core | `Helper_PostCreationOfSquad` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PostExternal` | `—` | ArcenAIW2Core | `Server_FinishAndSendDivergentFixMessage` | `0014` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `potential_ships: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PraetorianGuard` | `—` | ArcenAIW2Core | `AddFaction` | `0122,012C` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `PreExternal` | `—` | ArcenAIW2Core | `Server_SendBatchOfDivergentSquadsToFix` | `05EF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PrimaryTarget` | `—` | ArcenAIW2Core | `GetEnemyEntitiesIntersectingInstaFireConicalShot` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `processFully` | `—` | ArcenAIW2Core | `Server_SendBatchOfSquadsToSyncCheck` | `04D4,05C9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Processing ` | `—` | ArcenAIW2Core | `AllocVariantShipType` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ProgressReducer` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0945` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Protection` | `—` | ArcenAIW2Core | `.ctor` | `04CF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PrototypeObject failed to load for '` | `—` | ArcenAIW2Core | `DoActualLoading_IncludingUnwrappedUnityStuff` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `PrototypeObject Null` | `—` | ArcenAIW2Core | `InitIfNeeded` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `purpose` | `—` | ArcenAIW2Core | `NodeProcessor` | `2EB6` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `qu6tE` | `—` | ArcenAIW2Core | `Server_SendPeriodicWorldBasicSyncDataThatJustOverrides` | `0064` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `random rolled '{0}'\n` | `—` | ArcenAIW2Core | `GetRandomPlanet` | `01C4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `RandomFaction` | `—` | ArcenAIW2Core | `ReplaceAllRandomlyChosenFactionWithRandomFaction` | `0026,0036` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `range` | `—` | ArcenAIW2Core | `NodeProcessor` | `0C62` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `RavagedPlanet` | `—` | ArcenAIW2Core | `GeneralPerFrameCalculations_Threadsafe_InGameOnly` | `0487` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `reactive_trigger: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `read` | `—` | ArcenAIW2Core | `GetBool` | `003C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Recalculate_PreSystemRecalculate: Null MarkScaleStyle on ` | `—` | ArcenAIW2Core | `Recalculate_PreSystemRecalculate` | `000D,000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `RecalculateBalanceStats: ` | `—` | ArcenAIW2Core | `RecalculateBalanceStats` | `113A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `RegenerateAllObjectives_ClientOrHost error: ` | `—` | ArcenAIW2Core | `RegenerateAllObjectives_ClientOrHost` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Remaining stacks, hull / shield: ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Removal check mismatch: full scan found ` | `—` | ArcenAIW2Core | `VerifyOneFromScan` | `0073` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Removal check mismatch: the flagged list has ` | `—` | ArcenAIW2Core | `VerifyRemovalAgainstFullScan` | `012B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Removed ` | `—` | ArcenAIW2Core | `EnsureNoPlanetsLinkedToSelf` | `0036` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Removing entity {0} because {1}` | `—` | ArcenAIW2Core | `SetToBeRemovedAtEndOfThisFrameForReason` | `0020` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Resource Three` | `—` | ArcenAIW2Core | `GetSummonCostText` | `00AD` | 存疑 | [S3] 召唤花费兜底资源名（GetSummonCostText）；同上。 |
| `Resource Two` | `—` | ArcenAIW2Core | `GetSummonCostText` | `0041` | 存疑 | [S3] 召唤花费兜底资源名（GetSummonCostText）；虽在 extract 骨架内，但为 XML 缺失时的兜底标签，是否玩家可见、规范译名缺证据，本轮不翻。 |
| `resource_production: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `2248` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `resource_production_multiplier: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `23DA` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Restack` | `—` | ArcenAIW2Core | `Restack` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result *= forCompressedShots, new result = ` | `—` | ArcenAIW2Core | `CalculateAttackPower_FinalDamageLimitChecksAndShotCompression` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result *= fuelArgonRatio, new result = ` | `—` | ArcenAIW2Core | `CalculateAttackPower_FinalDamageLimitChecksAndShotCompression` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result *= fuelRadonRatio, new result = ` | `—` | ArcenAIW2Core | `CalculateAttackPower_FinalDamageLimitChecksAndShotCompression` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result *= fuelXenonRatio, new result = ` | `—` | ArcenAIW2Core | `CalculateAttackPower_FinalDamageLimitChecksAndShotCompression` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result = (FInt) limit, new result = ` | `—` | ArcenAIW2Core | `CalculateAttackPower_FinalDamageLimitChecksAndShotCompression` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result = 0 because we want to devour, but the food is too high mark or too massive.` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result = 0 because we're an ion cannon and the target has too high a mark level` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result = 0 because we're an ion cannon and the target has too high an albedo or mark level` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result = maxDamageCanTake, new result = ` | `—` | ArcenAIW2Core | `CalculateAttackPower_FinalDamageLimitChecksAndShotCompression` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result = myTData.OutgoingDamageModifiers_Everything[` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result = targetShipClassData.ModifyShotDamage( TypeData.GetAmmoTypeOrNull(), result ) = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `result = targetTData.IncomingDamageModifiers_Everything[` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `return early because DamageAmount == 0` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `return early because HonorFiniteHitCountAOE && Context.WorkingAOETargetsThatHaveBeenHitList.Contains( this )` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `return early because this.CountOfEntitiesProvidingExternalInvulnerability >= ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `return early because this.ToBeRemovedAtEndOfThisFrame \|\| this.HasBeenRemovedFromSim` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `return early because this.TypeData.ImmuneToAllDamage && Damage == DamageSource.SomeSortOfEnemy` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `return early because this.TypeData.ImmuneToAllDamageForSecondsAfterCreation > this.GetSecondsSinceCreation() && Damage == DamageSource.SomeSortOfEnemy` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `return early because this.TypeData.ImmuneToAllDamageFromPlayersInvisibly && Damage == DamageSource.SomeSortOfEnemy` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `returning now because early because OnlyDamageShieldNotHull` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `returning {0}#{1} (of {2} choices)\n` | `—` | ArcenAIW2Core | `GetRandomPlanet` | `01FC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Rich presence update failure for reason ` | `—` | ArcenAIW2Core | `OnRichPresenceChangeFailure` | `0000,0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `rollups` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `s with no task running; releasing it so the sim can run again.  (` | `—` | ArcenAIW2Core | `ReleasePathAGateIfHeldWithNoTask` | `007A` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `S1` | `—` | ArcenAIW2Core | `.cctor` | `0009` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `S2` | `—` | ArcenAIW2Core | `.cctor` | `0011` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `S2A` | `—` | ArcenAIW2Core | `.cctor` | `0019` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `S3Base` | `—` | ArcenAIW2Core | `.cctor` | `0021` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `S3Deep` | `—` | ArcenAIW2Core | `.cctor` | `0029` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `S4` | `—` | ArcenAIW2Core | `.cctor` | `0031` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `scale` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `scenario` | `—` | ArcenAIW2Core | `ParseXml` | `0041` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `ScenarioDatas` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Science` | `—` | ArcenAIW2Core | `GetResourceNameNeededForNextLevelUp` | `0066` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `SecBasics` | `—` | ArcenAIW2Core | `.cctor` | `0039` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SeedFirstReinforcementsAtVeryEnd for planet count: ` | `—` | ArcenAIW2Core | `CreateGalaxyDetails` | `0996` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SeedNormalEntities for planet count: ` | `—` | ArcenAIW2Core | `CreateGalaxyDetails` | `0722` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Setting quickstart campaign type to: ` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0095` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `shield drain restored to attacker = ` | `—` | ArcenAIW2Core | `TakeDamageDirectly` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Shield-Mismatch: Client thinks squad with pkid ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0968` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Ship` | `—` | ArcenAIW2Core | `Client_TrulyProcessFastBlastDataOfCreatedObjects` | `0619` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ship_membership: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ship_placement: ` | `—` | ArcenAIW2Core | `ParseXml` | `02AE,02AE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ShipBatch` | `—` | ArcenAIW2Core | `Server_SendBatchOfSquadsToSyncCheck` | `037C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ShipPKID` | `—` | ArcenAIW2Core | `Server_SendBatchOfSquadsToSyncCheck` | `0447,0627` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Shot` | `—` | ArcenAIW2Core | `Client_TrulyProcessFastBlastDataOfCreatedObjects` | `092B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Shot-containersLess` | `—` | ArcenAIW2Core | `.ctor` | `004D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Shot-containersOver` | `—` | ArcenAIW2Core | `.ctor` | `003B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Sidekick` | `—` | ArcenAIW2Core | `AddFactionToSpecialRollupsByTypeAndSpecialData` | `00D3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Silent` | `—` | ArcenAIW2Core | `NodeProcessor` | `3FF9` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SimPlanners` | `—` | ArcenAIW2Core | `.ctor` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SimulationProfiles` | `—` | ArcenAIW2Core | `.ctor` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Single squad, so split it.` | `—` | ArcenAIW2Core | `TrySplit` | `0052` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Size is {{{0:0.#},{1:0.#}}} so split by {2}.` | `—` | ArcenAIW2Core | `TrySplit` | `00AD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Sk34T` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0CF8` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `skipping ` | `—` | ArcenAIW2Core | `OnUpdateFromMainThread` | `0340,0382,03CF` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Skipping due to currentLost <= 0` | `—` | ArcenAIW2Core | `ExecutePlannedMetalFlows` | `11D7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Sniper` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `015F` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Soft Decline` | `—` | ArcenAIW2Core | `GetMaxGatheredScience` | `0050` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `SpaceboxDefinition` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SpaceboxDefinitions` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `spawn` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `SpecialFaction` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Spectator` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `09AF,0A0A` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `speed` | `—` | ArcenAIW2Core | `NodeProcessor` | `19D5` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `SpeedGroup` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SpeedGroups` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SpireCity` | `—` | ArcenAIW2Core | `IsActive` | `0136` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Split:` | `—` | ArcenAIW2Core | `SplitCluster` | `00E1` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SplitCluster` | `—` | ArcenAIW2Core | `SplitCluster` | `0160,0191` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `splitstack; this.ChargeAmounts.Length={0} newSquad.ChargeAmounts.Length={1} and expected <=` | `—` | ArcenAIW2Core | `SplitStack_ReturnNewSquadOrNullIfNoneSplit` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `splitstack; this.ChargeAmounts.Length={0} this.TypeData.ChargeTypes.Count={1} and >=` | `—` | ArcenAIW2Core | `SplitStack_ReturnNewSquadOrNullIfNoneSplit` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Splitting cluster.` | `—` | ArcenAIW2Core | `ComputeFor` | `0894` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Squad ` | `—` | ArcenAIW2Core | `Client_DeleteEntitiesThatWereNotInPriorSync` | `00FC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Squad-ChildSquads` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Squad-containersLess` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Squad-containersOver` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `StackUnits` | `—` | ArcenAIW2Core | `Restack` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Start Generate FULL Map with ` | `—` | ArcenAIW2Core | `GenerateMap_Inner` | `00F3` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Start Generate Partial Map with ` | `—` | ArcenAIW2Core | `GenerateMap_Inner` | `00EC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Start load save: ` | `—` | ArcenAIW2Core | `LoadGameNoCampaignNameSet` | `0012` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Start Main Mapgen` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0002` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `START Server_FastBlast` | `—` | ArcenAIW2Core | `Server_SendBatchOfSyncsBasedOnCurrentSyncStage` | `008C,0375` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `START Server_OmniBlast` | `—` | ArcenAIW2Core | `Server_SendBatchOfSyncsBasedOnCurrentSyncStage` | `003D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `START Server_SendBatchOfSyncs` | `—` | ArcenAIW2Core | `Server_SendBatchOfSyncsBasedOnCurrentSyncStage` | `0075` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `START Server_UltraFreq` | `—` | ArcenAIW2Core | `Server_SendBatchOfSyncsBasedOnCurrentSyncStage` | `0345` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `StartingHacking` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0740` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `StartingMetal` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0702` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `startingMultiplier *= myTData.DamageModifierWhileUnderForcefield = ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `StartingScience` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0721` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `StartPaused` | `—` | ArcenAIW2Core | `ArmPauseShortlyAfterStartIfWanted` | `0014` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Step ` | `—` | ArcenAIW2Core | `ApplyForcedSetupRules` | `0051` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `style` | `—` | ArcenAIW2Core | `NodeProcessor` | `0067` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `subcategory` | `—` | ArcenAIW2Core | `NodeProcessor` | `0101` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `subdir` | `—` | ArcenAIW2Core | `NodeProcessor` | `001C` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Sum of ratings in tier '{0}' is '{1}'\n` | `—` | ArcenAIW2Core | `GetRandomPlanet` | `0187` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `SwapMembershipWithAnotherfleet: Mem1 centerpice type mismatch!` | `—` | ArcenAIW2Core | `SwapMembershipWithAnotherfleet` | `0070` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `SwapMembershipWithAnotherfleet: Mem1 EntitiesOfFMem.GetFirst() entity mismatch with centerpiece!` | `—` | ArcenAIW2Core | `SwapMembershipWithAnotherfleet` | `00CF` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `SwapMembershipWithAnotherfleet: Mem2 centerpice type mismatch!` | `—` | ArcenAIW2Core | `SwapMembershipWithAnotherfleet` | `0109` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `SwapMembershipWithAnotherfleet: Mem2 EntitiesOfFMem.GetFirst() entity mismatch with centerpiece!` | `—` | ArcenAIW2Core | `SwapMembershipWithAnotherfleet` | `0168` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `SwapMembershipWithAnotherfleet: Tried to swap where fleet leader status did not match!` | `—` | ArcenAIW2Core | `SwapMembershipWithAnotherfleet` | `0018` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `SwitchToFaction error at stage ` | `—` | ArcenAIW2Core | `SwitchToFaction` | `0275` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `system` | `—` | ArcenAIW2Core | `NodeProcessor` | `2BE5,2CF5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `System with 'name' tag '` | `—` | ArcenAIW2Core | `NodeProcessor` | `2D6F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `tags` | `—` | ArcenAIW2Core | `NodeProcessor` | `03B4` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `TakeMembershipFromAnotherfleet: Tried to swap where fleet leader!` | `—` | ArcenAIW2Core | `TakeMembershipFromAnotherfleet` | `000D` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `TargetEvaluator` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TechUpgrade` | `—` | ArcenAIW2Core | `UnlockTech` | `0243` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TechUpgrades` | `—` | ArcenAIW2Core | `.ctor` | `0091` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TestChamber` | `—` | ArcenAIW2Core | `GetMapPopulator` | `0034` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `testchamber instruction entity='{0}' could not be found as an entity type` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `testchamber instruction must have a valid entity= attribute set` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TestChamber-Instructions` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TestChambers` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `The unit '` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `1100,1138,11B0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ThematicGroup` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ThematicGroups` | `—` | ArcenAIW2Core | `.ctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `There '{0}' unconnected planets (of {1}).` | `—` | ArcenAIW2Core | `IsGalaxyFullyConnected` | `010D` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `There was an attempt to have ` | `—` | ArcenAIW2Core | `DeployAIReinforcementContents` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Theseus failure: numberOfMainDeserializations: ` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceSingleSquadDataFromHost` | `0B63` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TheyCANRun!` | `—` | ArcenAIW2Core | `ProcessArbitraryFrameOnMainThread` | `02E0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `This combination of attributes does not make sense: beam_chains_out_to_target_min_range="{0}", beam_chains_out_to_targets_x_range="{1}"` | `—` | ArcenAIW2Core | `NodeProcessor` | `13E5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `This combination of attributes does not make sense: beam_chains_out_to_targets_x_times="{0}", beam_chains_out_to_targets_x_range="{1}"` | `—` | ArcenAIW2Core | `NodeProcessor` | `13A6` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `This combination of attributes does not make sense: cannot be a chain AND hits_all_intersecting_targets="true"` | `—` | ArcenAIW2Core | `NodeProcessor` | `1385` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `This combination of attributes does not make sense: cannot be a coilbeam AND aoe_spreads_damage_among_available_targets="true"` | `—` | ArcenAIW2Core | `NodeProcessor` | `135E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `This combination of attributes does not make sense: cannot be a coilbeam AND beam_length_multiplier="[<=0]"` | `—` | ArcenAIW2Core | `NodeProcessor` | `133A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `This combination of attributes does not make sense: cannot be a coilbeam AND hits_all_intersecting_targets="false"` | `—` | ArcenAIW2Core | `NodeProcessor` | `134C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `throughput` | `—` | ArcenAIW2Core | `NodeProcessor` | `2F57,3033` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `ThSeus` | `—` | ArcenAIW2Core | `Server_FinishAndSendDivergentFixMessage` | `000F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TipCategories` | `—` | ArcenAIW2Core | `.ctor` | `002F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TipCategory` | `—` | ArcenAIW2Core | `.ctor` | `002D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TipCategory-Tips` | `—` | ArcenAIW2Core | `.ctor` | `0011` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tips` | `—` | ArcenAIW2Core | `.ctor` | `0019` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `tr8n` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `0125` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tracing GetAttackPowerAgainst for shot from ` | `—` | ArcenAIW2Core | `GetAttackPowerAgainst` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tracing GetEnemyEntitiesIntersectingInstaFireShot` | `—` | ArcenAIW2Core | `GetEnemyEntitiesIntersectingInstaFireConicalShot` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TrainCanary` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `012A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TransportedShip` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TransportedShips` | `—` | ArcenAIW2Core | `.cctor` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to call GetHackPointCostForTarget on ` | `—` | ArcenAIW2Core | `GetHackPointCostForTarget` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to call GetLumpSumCostToHack on ` | `—` | ArcenAIW2Core | `GetLumpSumCostToHack` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to call GetPerSecondCostToHack on ` | `—` | ArcenAIW2Core | `GetPerSecondCostToHack` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to call GetSmallestExistingStackToAddToOnSamePlanetAsFleetLeader_NotTransporting on a fleet in transport mode.` | `—` | ArcenAIW2Core | `GetSmallestExistingStackToAddToOnSamePlanetAsFleetLeader_NotTransporting` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to call GetSmallestExistingStackToAddToOnSamePlanetAsFleetLeader_YesTransporting on a fleet not in transport mode.` | `—` | ArcenAIW2Core | `GetSmallestExistingStackToAddToOnSamePlanetAsFleetLeader_YesTransporting` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to call InitOnceOnlyEverOrBadThingsHappen for '` | `—` | ArcenAIW2Core | `InitOnceOnlyEverOrBadThingsHappen` | `0007` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to call InnerSetToDefaults() on an FramerateType, which doesn't support that sort of thing (by design).` | `—` | ArcenAIW2Core | `InnerSetToDefaults` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to call ReturnToPool() on an FramerateType, which doesn't support that sort of thing (by design).` | `—` | ArcenAIW2Core | `ReturnToPool` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to compost the fake entity!  Something has gone very wrong...` | `—` | ArcenAIW2Core | `DoMidCleanupWhenLeavingQuarantineBackIntoMainPool_ClearAsMuchAsPossibleIncludingOutgoingReferences` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to create a shot object and failed to get it from the pool (CreateNewWithExistingID)!` | `—` | ArcenAIW2Core | `CreateShotNewWithExistingID` | `001E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to GetData for an entity order with index ` | `—` | ArcenAIW2Core | `GetData` | `0006,002F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tried to put ` | `—` | ArcenAIW2Core | `AddToAIReinforcementPointContents` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Triggering achievement {0} for {1}: {2}` | `—` | ArcenAIW2Core | `TriggerAnyAchievementsRelatedToThisHack` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `true` | `—` | ArcenAIW2Core | `SetCustomFieldValue` | `0068` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Trying to find a spawn place for a ` | `—` | ArcenAIW2Core | `GetEntitySpawnPoint_CenterEntity` | `0094` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Trying to place ` | `—` | ArcenAIW2Core | `GetLocation` | `0012` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `TrySplit` | `—` | ArcenAIW2Core | `TrySplit` | `0117,0149` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tutorial` | `—` | ArcenAIW2Core | `GetMapPopulator` | `000D` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Tutorial-PlanetSetups` | `—` | ArcenAIW2Core | `.ctor` | `0035` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tutorial-Steps` | `—` | ArcenAIW2Core | `.ctor` | `0061` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `tutorial_planet: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `01CE` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `tutorial_step: ` | `—` | ArcenAIW2Core | `NodeProcessor` | `02BB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TutorialCategories` | `—` | ArcenAIW2Core | `.ctor` | `002F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TutorialCategory` | `—` | ArcenAIW2Core | `.ctor` | `0001` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Tutorials` | `—` | ArcenAIW2Core | `.ctor` | `007F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TutorialSettings` | `—` | ArcenAIW2Core | `CreateGalaxyDetails` | `03CF,03F0` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Two systems with the same 'name' tag '` | `—` | ArcenAIW2Core | `NodeProcessor` | `2C63` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `type` | `—` | ArcenAIW2Core | `NodeProcessor` | `1522` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Type mismatch after transformation! ` | `—` | ArcenAIW2Core | `TransformInto` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TypeData-Mismatch: Client thinks squad with pkid ` | `—` | ArcenAIW2Core | `Client_CheckSyncDataSentFromHostAndNotifyOfAnyDivergences` | `0377` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `u` | `—` | ArcenAIW2Core | `Server_SendPeriodicPlanetSyncDataThatJustOverrides` | `0122` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ulTR0` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `0088` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `UltraCanary` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `008D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unit ` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `025B,02FB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `UnitTest` | `—` | ArcenAIW2Core | `GenerateNewWorldThatIsBlankForLobbyOrIsPopulatedByTutorialOrTestChamber` | `010A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unknown attributeOrShipTypeToCheck ` | `—` | ArcenAIW2Core | `GetMarkLevelShipLines` | `0616` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unknown damageModifier.AppliesTo: DamageModifierAppliesTo.` | `—` | ArcenAIW2Core | `NodeProcessor` | `1708` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unknown damageModifier.BasedOn: DamageModifierBasedOn.` | `—` | ArcenAIW2Core | `CalculateDoesMeetCriteria` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unknown fuel_use_type:` | `—` | ArcenAIW2Core | `RecalculateBalanceStats` | `0B17` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `UnknownReason` | `—` | ArcenAIW2Core | `AddToAIReinforcementPointContents` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unlocked ` | `—` | ArcenAIW2Core | `UnlockTech` | `028E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `UnpauseOnly` | `—` | ArcenAIW2Core | `<HandleLocalWorldStart>g__SendIfPausedOrNot|286_0` | `003B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `UnregisterEntity-A` | `—` | ArcenAIW2Core | `UnregisterEntity` | `002F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `UnregisterEntity-B` | `—` | ArcenAIW2Core | `UnregisterEntity` | `005E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `UnS1Zor` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0AE8` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Unsorted` | `—` | ArcenAIW2Core | `ComputeBalanceStats_OneTimeOnly` | `0E61` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Updating fireteam size for ` | `—` | ArcenAIW2Core | `set_NumFireteams` | `00BF` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `User ` | `—` | ArcenAIW2Core | `OnUserStatsAndAchievementsRetrieveFailure` | `0007,0007` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `val` | `—` | ArcenAIW2Core | `ParseCustomFieldValuesIfAny` | `003B,003B` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `value` | `—` | ArcenAIW2Core | `ParseDataFromXml` | `0074` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Vassal` | `—` | ArcenAIW2Core | `GetStringValueForCustomFieldOrDefaultValue` | `0056,0083` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `VassalMissions` | `—` | ArcenAIW2Core | `.ctor` | `0020` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `vfw` | `—` | ArcenAIW2Core | `Server_SendPeriodicWorldExternalSyncDataThatJustOverrides` | `0044` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `visuals` | `—` | ArcenAIW2Core | `NodeProcessor` | `3732` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `vo` | `—` | ArcenAIW2Core | `Server_SendBatchOfDivergentSquadsToFix` | `0544` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `w` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `0361` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `w9or3` | `—` | ArcenAIW2Core | `Server_SendPeriodicWorldBasicSyncDataThatJustOverrides` | `0044` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `weight` | `—` | ArcenAIW2Core | `NodeProcessor` | `2766,294F` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `WhateverCanary` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `0366` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `white` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `WinnerCanary` | `—` | ArcenAIW2Core | `Server_SendUltraFrequentOverwritingSyncs` | `02B7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Wipe Old` | `—` | ArcenAIW2Core | `InnerMapGenCall` | `0032` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `workingDamage *= FinalIncomingNonExoticDamage_Multiplier = ` | `—` | ArcenAIW2Core | `ModifyShotDamage` | `0034` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `workingDamage += FinalIncomingNonExoticDamage_Added = ` | `—` | ArcenAIW2Core | `ModifyShotDamage` | `009D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `World faction: ` | `—` | ArcenAIW2Core | `SyncTeamColorToAndFromOthersIfNeeded` | `0202` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `WorldSetup-Settings-Int` | `—` | ArcenAIW2Core | `.ctor` | `0011` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `WorldSetups` | `—` | ArcenAIW2Core | `.ctor` | `0044` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `WormholeBorer` | `—` | ArcenAIW2Core | `Matches_CalculateRawndMaybeSuperSlowly` | `0875` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `write` | `—` | ArcenAIW2Core | `SetBool` | `003C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `wx` | `—` | ArcenAIW2Core | `Server_SendFastBlastDataIfAnyPresent` | `0219` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `x` | `—` | ArcenAIW2Core | `GetFauxFloatValueFromSettingByName_DuringGame` | `003D` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `y` | `—` | ArcenAIW2Core | `NodeProcessor` | `0161` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `yes` | `—` | ArcenAIW2Core | `Client_AcceptDivergenceDeletionsDataFromHost` | `03D4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `yt` | `—` | ArcenAIW2Core | `Server_SendPeriodicWorldExternalSyncDataThatJustOverrides` | `00E4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ZombifyEverything` | `—` | ArcenAIW2Core | `GetImmuneToCaptureReason` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{0} has {1} DirectInclude(s)` | `—` | ArcenAIW2Core | `ProcessDirectIncludes` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{0} {1}.{2} is {3} and {4}` | `—` | ArcenAIW2Core | `.ctor` | `0155,0155` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{0}() called.\n{1}` | `—` | ArcenAIW2Core | `PushUndoState` | `00B2` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `{0}() called. Context={1}\n{2}` | `—` | ArcenAIW2Core | `DestroyAllContents` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{0}.ClearOrders called for {1}. {2} {3} {4}\nFrom:\n{5}` | `—` | ArcenAIW2Core | `ClearOrders` | `001F` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{0}.InsertOrderAtStart: {1}\nFrom:\n{2}` | `—` | ArcenAIW2Core | `InsertOrderAtStart` | `000C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `{0}.Orders.Behavior is now {1} (was {2})\ncalled from:\n{3}` | `—` | ArcenAIW2Core | `set_Behavior` | `001D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{0}.QueueOrder: {1}\nFrom:\n{2}` | `—` | ArcenAIW2Core | `QueueOrder` | `000C` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `{0}.StartingIndex is now {1} (was {2})\n{3}` | `—` | ArcenAIW2Core | `set_StartingIndex` | `0026` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{FactionColor}` | `—` | ArcenAIW2Core | `DoLocalTextReplacements` | `0100` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{FactionName}` | `—` | ArcenAIW2Core | `DoLocalTextReplacements` | `008C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{PlanetName}` | `—` | ArcenAIW2Core | `DoLocalTextReplacements` | `0148` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{PlayerName}` | `—` | ArcenAIW2Core | `DoLocalTextReplacements` | `01C3,01DB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `{UnitTypeName}` | `—` | ArcenAIW2Core | `DoLocalTextReplacements` | `019D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `。</color>` | `—` | ArcenAIW2Core | `GetAddedTextForCampaignType` | `00D7,018B,01DB,022F,0315,0356,03CA,03FC,046F,04A1` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |

## 五、DEBUG 桶抽检表（30/1422）

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| `\tEnabled Summoner Tags is null` | `—` | ArcenAIW2Core | `HasSummonerTagEnabled` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` (skipped the remaining ` | `—` | ArcenAIW2Core | `Helper_SendMessageOnConnection` | `01EE` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| ` DataTableStaticBits` | `—` | ArcenAIW2Core | `DumpAllDataTablesToDiskNoYield` | `0255,02AD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Fast Blasts` | `—` | ArcenAIW2Core | `WriteNetworkingDetailedStats` | `0760` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Imm Fast Blasts` | `—` | ArcenAIW2Core | `WriteNetworkingDetailedStats` | `108A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Omni Blasts` | `—` | ArcenAIW2Core | `WriteNetworkingDetailedStats` | `07C5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| ` Srv Ships Needing Sync Fix` | `—` | ArcenAIW2Core | `WriteNetworkingDetailedStats` | `01B1` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `#Clusters = {0}` | `—` | ArcenAIW2Core | `Log` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `, we were looking for ` | `—` | ArcenAIW2Core | `DoPostInitializationAndSortingLogic_MainThread` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `[null planet]` | `—` | ArcenAIW2Core | `GetPlanetName_Safe` | `000A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AnotherCharge` | `—` | ArcenAIW2Core | `SerializeSquadTo` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Client_AcceptPeriodicPlanetFactionSyncDataThatJustOverrides exception at debugStage ` | `—` | ArcenAIW2Core | `Client_AcceptPeriodicPlanetFactionSyncDataThatJustOverrides` | `011C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Could not set the Steam networking send rate/buffer: ` | `—` | ArcenAIW2Core | `Update` | `-` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `description` | `—` | ArcenAIW2Core | `NodeProcessorForHackChoice` | `001C` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `Error in Client_TrulyProcessOmniBlastDataOfCreatedObjects, debugStage ` | `—` | ArcenAIW2Core | `ClientOrHost_TrulyProcessOmniBlastDataOfCreatedObjects` | `01D2` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Error!  Called CreateExternalDeepInfo() on squad with null DeepInfoSource: ` | `—` | ArcenAIW2Core | `CreateExternalDeepInfo` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Error!  Could not find deepSource named {0} when reading faction {1}\n` | `—` | ArcenAIW2Core | `DeserializeExternalFactionData` | `0286` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Error: Unimplemented Fleet Template Sub Category type: ` | `—` | ArcenAIW2Core | `WriteToBuffer` | `051E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Exception in ReadMessage_OnClient at debugStage ` | `—` | ArcenAIW2Core | `ReadMessage_OnClient` | `00AB` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `Fail sending to all clients, as not IWillAcceptP2PRequests!` | `—` | ArcenAIW2Core | `SendMessageToAllClientsRegardlessOfConnectionStatus_Inner` | `0009` | 确认不翻 | 中性方法，字面量为内部标识或拼接成分/兜底名，非玩家可见成句；未达可翻标准，缺界面证据。 |
| `For ` | `—` | ArcenAIW2Core | `ToDebugString` | `000F,0037,008C` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `h1` | `—` | ArcenAIW2Core | `SerializeTo` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Inner Error in AIWar2NetworkSync.Server_SendBatchOfSquadsToSyncCheck, debugStage ` | `—` | ArcenAIW2Core | `Server_SendBatchOfSquadsToSyncCheck` | `0698` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `MetalAmount` | `—` | ArcenAIW2Core | `SerializeFactionTo` | `08CD` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `null OriginalXmlData on EntitySystemTypeData for element with xml:\n` | `—` | ArcenAIW2Core | `NodeProcessor` | `005E` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Player Only Stuff` | `—` | ArcenAIW2Core | `SerializeFactionTo` | `0388` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `RequiredTag` | `—` | ArcenAIW2Core | `SerializeTo` | `0059` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Squad BaseInfo Source` | `—` | ArcenAIW2Core | `SerializeExternalSquadData` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `System Type: ` | `—` | ArcenAIW2Core | `SerializeTo` | `-` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `Unknown Exception in DoPerSecondNonSimUpdate_OnBackgroundNonSimThread_NonBlocking_ClientOrHost for faction ` | `—` | ArcenAIW2Core | `Safe_BaseInfo_DoPerSecondNonSimUpdate_OnBackgroundNonSimThread_NonBlocking_ClientOrHost` | `00D8` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |

## 六、IDENT 桶抽检表（30/3332）

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| ` rows for GameEntityReferenceData.csv and GameEntityStrengthList.txt.` | `—` | ArcenAIW2Core | `DumpBalanceStatsToCSV` | `0110` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `AICounterAttacksCurrentlyStalled` | `—` | ArcenAIW2Core | `SerializePlanetCoreTo` | `05CB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `aoe_spreads_damage_among_available_targets` | `—` | ArcenAIW2Core | `NodeProcessor` | `05AD` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `base_engine_stun_per_shot` | `—` | ArcenAIW2Core | `NodeProcessor` | `0D1E` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `can_be_fleet_supercharged_hull` | `—` | ArcenAIW2Core | `ReadData` | `059A` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `cost_for_ai_to_purchase` | `—` | ArcenAIW2Core | `NodeProcessor` | `194B` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `debug_all_step_text_on_load` | `—` | ArcenAIW2Core | `ParseXml` | `0081` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `DumpAllNetworkData` | `—` | ArcenAIW2Core | `ProcessMysteriousCommandOnClientsAndHost` | `0001` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `EntityTypeDrawingBag-AIBudgetSubCategoryList` | `—` | ArcenAIW2Core | `BuildData` | `04B5` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `faction_affinity` | `—` | ArcenAIW2Core | `NodeProcessor` | `0055` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `FleetItemCategories` | `—` | ArcenAIW2Core | `.cctor` | `0000` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GameCommand-RelatedIntegers4` | `—` | ArcenAIW2Core | `.ctor` | `00D7` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `GETypeData-SpawnOnDeath_EntityTypeDrawingBag` | `—` | ArcenAIW2Core | `.ctor` | `045B` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `HasAlreadyDoneOnFirstDeath` | `—` | ArcenAIW2Core | `SerializeTo` | `00D4` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `icon_name` | `—` | ArcenAIW2Core | `NodeProcessor` | `327D,32BE` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `is_disallowed_from_getting_any_ship_cap_bonuses_when_in_fleets` | `—` | ArcenAIW2Core | `NodeProcessor` | `0C2F` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `largestExtraShips` | `—` | ArcenAIW2Core | `Server_SendBatchOfSquadsToSyncCheck` | `0320` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `max_difficulty_index` | `—` | ArcenAIW2Core | `NodeProcessor` | `00B1` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `multiply_cost_in_resource_one_per_mark_level_above_one` | `—` | ArcenAIW2Core | `ProcessNode` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `ObjectiveDetailsHooks` | `—` | ArcenAIW2Core | `.ctor` | `003A` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `per_second_custom_logic_type` | `—` | ArcenAIW2Core | `NodeProcessor` | `3CEC` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `PlayerTargetSpeedMultiplier` | `—` | ArcenAIW2Core | `SerializeWorldTo` | `0291` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `ReactiveShipGroupTriggers` | `—` | ArcenAIW2Core | `.ctor` | `000D` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `secondary_response_strength_per_interval` | `—` | ArcenAIW2Core | `ProcessNode` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `should_not_be_shown` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `SpecialFactionData-allegiance_FactionsIAlwaysAllyList` | `—` | ArcenAIW2Core | `.ctor` | `01DB` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `StrengthOfLastSentinelReinforcements` | `—` | ArcenAIW2Core | `SerializePlanetCoreTo` | `02AC` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `TempPlanetDictOfInt64s` | `—` | ArcenAIW2Core | `<.cctor>b__378_5` | `0002,0002` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |
| `trigger_on_ship_type` | `—` | ArcenAIW2Core | `NodeProcessor` | `-` | 确认不翻 | 安全闸清单命中（查找键/属性名/枚举键/XML 键），按闸口不翻。 |
| `VassalOrderType` | `—` | ArcenAIW2Core | `.ctor` | `0001` | 确认不翻 | 内部方法（日志/异常/网络同步/序列化/解析/平衡计算/池化/属性存取等），字面量不进入玩家界面。 |

## 七、存疑清单（本轮不硬加）

原因码：S1＝真实 UI 拼接碎片但未命中 extract 骨架，需主控重抽骨架后再注入；S2＝连接词/成分词，可见性与语序风险高，缺运行时证据；S3＝兜底资源标签，译法/可见性缺证据。

| 原文 | DLL | 类型.方法 | IL偏移 | 判定 | 缺什么证据 / 原因 |
|---|---|---|---|---|---|
| ` City` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::ApplyFleetTitle` | `005E` | 存疑 | [S1] 舰队称号后缀（ApplyFleetTitle），拼接进舰队显示名；未命中 extract.json 骨架，当前 DLL dump 为英文，需主控重抽骨架后再注入。 |
| ` Cmd` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetName` | `0125` | 存疑 | [S1] 舰队称号后缀（GetName），拼接进舰队显示名；未命中 extract.json 骨架。 |
| ` Defenses` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetName` | `00FB` | 存疑 | [S1] 舰队称号后缀（GetName）；未命中 extract.json 骨架。 |
| ` Elite` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::ApplyFleetTitle` | `0052` | 存疑 | [S1] 舰队称号后缀（ApplyFleetTitle）；未命中 extract.json 骨架。 |
| ` Guard` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::ApplyFleetTitle` | `0046` | 存疑 | [S1] 舰队称号后缀（ApplyFleetTitle）；未命中 extract.json 骨架。 |
| ` Fleet` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetName` | `00A9` | 存疑 | [S1] 舰队称号后缀（GetName）；未命中 extract.json 骨架。 |
| `Drones` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetName` | `0062` | 存疑 | [S1] 舰队称号后缀（GetName）；未命中 extract.json 骨架。 |
| `Drones` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetName` | `0069` | 存疑 | [S1] 舰队称号后缀（GetName）；未命中 extract.json 骨架。 |
| `Officer ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::ApplyFleetTitle` | `007A` | 存疑 | [S1] 舰队称号前缀（ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `Strike ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::ApplyFleetTitle` | `0097` | 存疑 | [S1] 舰队称号前缀（ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `Support ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetDefaultName` | `00E8` | 存疑 | [S1] 舰队称号前缀（GetDefaultName/ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `Support ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::ApplyFleetTitle` | `00C2` | 存疑 | [S1] 舰队称号前缀（GetDefaultName/ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `Ark ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetDefaultName` | `00FE` | 存疑 | [S1] 舰队称号前缀（GetDefaultName/ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `Ark ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::ApplyFleetTitle` | `00CE` | 存疑 | [S1] 舰队称号前缀（GetDefaultName/ApplyFleetTitle）；未命中 extract.json 骨架。 |
| `Unnamed` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetName` | `016B` | 存疑 | [S1] 舰队兜底名（GetName）；未命中 extract.json 骨架。 |
| `Guard ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetDefaultName` | `004E` | 存疑 | [S1] 舰队称号后缀（GetDefaultName）；未命中 extract.json 骨架。 |
| `Citadel ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::GetDefaultName` | `0064` | 存疑 | [S1] 舰队称号后缀（GetDefaultName）；未命中 extract.json 骨架。 |
| `Move` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::GetStringFor` | `003E` | 存疑 | [S1] 行为/订单标签（EntityOrder::GetStringFor），同方法兄弟条目已译；未命中 extract.json 骨架。 |
| `Attack` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::GetStringFor` | `0044` | 存疑 | [S1] 行为/订单标签（GetStringFor）；未命中 extract.json 骨架。 |
| `Assist` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::GetStringFor` | `0050` | 存疑 | [S1] 行为/订单标签（GetStringFor）；未命中 extract.json 骨架。 |
| `Decollide` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::GetStringFor` | `005C` | 存疑 | [S1] 行为/订单标签（GetStringFor）；未命中 extract.json 骨架。 |
| `Wormhole` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::GetStringFor` | `004A` | 存疑 | [S1] 行为/订单标签（GetStringFor），另在初始化方法出现；未命中 extract.json 骨架。 |
| `Wormhole` | ArcenAIW2Core | `Arcen.AIW2.Core.GameEntityTypeDataTable::DoPostInitializationAndSortingLogic_BackgroundThreads` | `078C` | 存疑 | [S1] 行为/订单标签（GetStringFor），另在初始化方法出现；未命中 extract.json 骨架。 |
| ` Hacking` | ArcenAIW2Core | `Arcen.AIW2.Core.OutguardGroupData::GetSummonCostText` | `001D` | 存疑 | [S1] 召唤花费资源标签（GetSummonCostText）；未命中 extract.json 骨架。 |
| ` )   source ` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::AppendStateForInterfaceDisplay` | `0073` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay）；方法名指向界面，但为拼接成分词，语序/搭配风险高，缺运行时截图证据。 |
| ` related point ` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::AppendStateForInterfaceDisplay` | `003A` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay）；同上，暂不翻。 |
| ` for planet ` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::AppendStateForInterfaceDisplay` | `009B` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay / Fleet::Create_CallFromHostOnly）；跨方法复用，语序风险高。 |
| ` for planet ` | ArcenAIW2Core | `Arcen.AIW2.Core.Fleet::Create_CallFromHostOnly` | `0142` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay / Fleet::Create_CallFromHostOnly）；跨方法复用，语序风险高。 |
| ` relatedEntity ` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::AppendStateForInterfaceDisplay` | `00C5` | 存疑 | [S2] 接口状态描述连接成分（AppendStateForInterfaceDisplay）；未命中骨架，成分词风险高。 |
| `Order ` | ArcenAIW2Core | `Arcen.AIW2.Core.EntityOrder::AppendStateForInterfaceDisplay` | `0012` | 存疑 | [S2] 订单描述前缀（AppendStateForInterfaceDisplay）；是否进入玩家可见界面缺证据。 |
| ` and ` | ArcenAIW2Core | `Arcen.AIW2.Core.ConfigurationForFaction::GetNameOfPlayerOwnersOrEmptyString` | `013A` | 存疑 | [S2] 属主名单连接词（GetNameOfPlayerOwnersOrEmptyString），另见于地图生成；连接词语序风险高。 |
| ` and ` | ArcenAIW2Core | `Arcen.AIW2.Core.Mapgen::GenerateMap_Inner` | `017B` | 存疑 | [S2] 属主名单连接词（GetNameOfPlayerOwnersOrEmptyString），另见于地图生成；连接词语序风险高。 |
| `, and ` | ArcenAIW2Core | `Arcen.AIW2.Core.ConfigurationForFaction::GetNameOfPlayerOwnersOrEmptyString` | `0162` | 存疑 | [S2] 属主名单连接词（GetNameOfPlayerOwnersOrEmptyString）；连接词，暂不翻。 |
| `, and ` | ArcenAIW2Core | `Arcen.AIW2.Core.ConfigurationForFaction::GetNameOfPlayerOwnersOrEmptyString` | `0176` | 存疑 | [S2] 属主名单连接词（GetNameOfPlayerOwnersOrEmptyString）；连接词，暂不翻。 |
| ` more` | ArcenAIW2Core | `Arcen.AIW2.Core.ConfigurationForFaction::GetNameOfPlayerOwnersOrEmptyString` | `0189` | 存疑 | [S2] 属主名单“更多”后缀（GetNameOfPlayerOwnersOrEmptyString）；成分词，暂不翻。 |
| `Uncontrolled` | ArcenAIW2Core | `Arcen.AIW2.Core.ConfigurationForFaction::GetNameOfPlayerOwnersOrEmptyString` | `01ED` | 存疑 | [S2] 属主兜底状态名（GetNameOfPlayerOwnersOrEmptyString）；是否作为可见名称展示缺证据。 |
| `Faction ` | ArcenAIW2Core | `Arcen.AIW2.Core.Faction::GetDisplayNameInternal` | `00B9` | 存疑 | [S2] 阵营显示名前缀（GetDisplayNameInternal）；兄弟条目已译，但本前缀未命中骨架，缺搭配证据。 |
| `Against ` | ArcenAIW2Core | `Arcen.AIW2.Core.FireteamRequiredTarget::ToDisplayString` | `0009` | 存疑 | [S2] 目标描述前缀（FireteamRequiredTarget::ToDisplayString，与 ToDebugString 共用）；共享调试/显示路径，暂不翻。 |
| `Against ` | ArcenAIW2Core | `Arcen.AIW2.Core.FireteamRequiredTarget::ToDisplayString` | `0044` | 存疑 | [S2] 目标描述前缀（FireteamRequiredTarget::ToDisplayString，与 ToDebugString 共用）；共享调试/显示路径，暂不翻。 |
| `Against ` | ArcenAIW2Core | `Arcen.AIW2.Core.FireteamRequiredTarget::ToDisplayString` | `0088` | 存疑 | [S2] 目标描述前缀（FireteamRequiredTarget::ToDisplayString，与 ToDebugString 共用）；共享调试/显示路径，暂不翻。 |
| `Against ` | ArcenAIW2Core | `Arcen.AIW2.Core.FireteamRequiredTarget::ToDebugString` | `0009` | 存疑 | [S2] 目标描述前缀（FireteamRequiredTarget::ToDisplayString，与 ToDebugString 共用）；共享调试/显示路径，暂不翻。 |
| `Against ` | ArcenAIW2Core | `Arcen.AIW2.Core.FireteamRequiredTarget::ToDebugString` | `0035` | 存疑 | [S2] 目标描述前缀（FireteamRequiredTarget::ToDisplayString，与 ToDebugString 共用）；共享调试/显示路径，暂不翻。 |
| `Against ` | ArcenAIW2Core | `Arcen.AIW2.Core.FireteamRequiredTarget::ToDebugString` | `0074` | 存疑 | [S2] 目标描述前缀（FireteamRequiredTarget::ToDisplayString，与 ToDebugString 共用）；共享调试/显示路径，暂不翻。 |
| `Acid` | ArcenAIW2Core | `Arcen.AIW2.Core.GameEntityTypeData::AppendFleetMetricsSpecialFeaturesLabel` | `00AB` | 存疑 | [S2] 舰队特性标签（AppendFleetMetricsSpecialFeaturesLabel）；是否作为可见标签缺运行时证据。 |
| `Corrosion` | ArcenAIW2Core | `Arcen.AIW2.Core.GameEntityTypeData::AppendFleetMetricsSpecialFeaturesLabel` | `00C7` | 存疑 | [S2] 舰队特性标签（AppendFleetMetricsSpecialFeaturesLabel）；同上。 |
| `Resource Two` | ArcenAIW2Core | `Arcen.AIW2.Core.OutguardGroupData::GetSummonCostText` | `0041` | 存疑 | [S3] 召唤花费兜底资源名（GetSummonCostText）；虽在 extract 骨架内，但为 XML 缺失时的兜底标签，是否玩家可见、规范译名缺证据，本轮不翻。 |
| `Resource Three` | ArcenAIW2Core | `Arcen.AIW2.Core.OutguardGroupData::GetSummonCostText` | `00AD` | 存疑 | [S3] 召唤花费兜底资源名（GetSummonCostText）；同上。 |

## 八、部署副本哈希核对

| 副本 | 路径 | SHA256 |
|---|---|---|
| 仓库 | `PatchedAssemblies\ArcenAIW2Core.dll` | `2AC5D44D28DC94070579BD5BD1EE5606582DB16328A2CEC60EE554EE4C340BAA` |
| 部署 | `..\PatchedAssemblies\ArcenAIW2Core.dll` | `2AC5D44D28DC94070579BD5BD1EE5606582DB16328A2CEC60EE554EE4C340BAA` |

- 比对结果：**SAME**（两副本一致；前 12 位 `2AC5D44D28DC`，与主控记录吻合）。

## 九、数据质量备注

- cand.tsv 中有 **2** 条记录因字面量内含原始换行/制表符导致字段串列，无法可靠还原为单条字面量：
  - `MAYBE` / `FleetDesignTemplateTable::PostAllParsingIntoFleetTemplates`（片段起于 ` color=#`，后续并入另一行）
  - `SKIP` / `Stacking.Data::Log`（片段起于 `{0}-m{1} {2}`，字段串列）
  - 处置：不纳入已修/存疑判定，留待主控重抽 dump 后复核。

## 十、本轮未触碰

- 未改动 `merged.json`；未运行 `merge_all.py` / `ilpatch patch` / `build.ps1` / `deploy.ps1`；未做 git 提交。
- 未修改 part1–part9；未审计其他 DLL；未触碰他人工作目录文件。
