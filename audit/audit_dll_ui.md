# AI War 2 汉化 · DLL 隐藏英文字段审计清单

审计对象：`D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation`（审计基线 `28bd798`；增量见第九节（`7551721`）与第十节（单位 tooltip 轮））。
口径：只处理**会长到玩家眼前**的 IL 字面量与 BepInEx 显示补丁文本；XML 键、序列化键、控制绑定、调试日志、名称查表键一律不碰。
方法：每帧一条 `ldstr` 上下文（`tools\dump_literals_ctx.ps1`，dnlib 导出 asm/类型::方法/IL偏移/字面量）→ 按方法名与字面量形状分桶（`tools\audit_dll_literals.py`：UI / MAYBE / DEBUG / IDENT / SKIP）→ 六路并行人工判定 → `tools\verify_audit_entries.py` 四道机检（原文在 DLL ldstr 池、未命中安全闸、占位符数量一致、跨文件译法不冲突）。

## 一、汇总

| DLL | 判定条数 | 本次新增/改写译文 | 源码已译·回查核对 | 确认不翻 | 存疑未定 |
|---|---:|---:|---:|---:|---:|
| ArcenAIW2Core | 6,239 | 10 | — | 6,194 | 35 |
| ArcenUniversal | 3,184 | 3 | — | 3,177 | 4 |
| ArcenAIW2Visualization | 527 | 0 | — | 527 | 0 |
| AIWarExternalCode | 13,582 | 407 | — | 10,245 | 3,020 |
| AIWarExternalDeepProcessingCode | 7,382 | 98 | — | 6,855 | 429 |
| AIWarExternalVisualizationCode | 756 | 11 | — | 739 | 6 |
| OptionDisplayPatch | 211 | 0（另有 1 处显示层补丁，见第九节） | 148 | 63 | 0 |
| AITypeDisplayPatch | 17 | 0 | — | 17 | 0 |
| GalaxySettingDisplayPatch | 4 | 0 | — | 4 | 0 |
| WorldTMPFontPatch | 94 | 0 | — | 94 | 0 |
| ArcenUIAssetRedirect | 7 | 0 | — | 7 | 0 |
| **合计** | **32,003** | **529** | **148** | **27,922** | **3,494** |

`本次新增/改写译文` 全部已落进对应 DLL（`verify_audit_entries.py` 错误 0、警告 0、占位符不一致 0、译法冲突 0）。

## 二、分桶口径与骨架扩容

- **UI 桶**：方法名命中 `Display|Tooltip|GetText|GetName|DisplayName|Title|Label|Button|Header|Sidebar|Popup|Window|Menu|Options|Description|GetDetails|AppendStateForInterface|StateForDisplay|Notification|ChatLog|HUD|Refresh|SetText|Legend` —— 直接进玩家视野的候选。
- **MAYBE 桶**：中性方法名里但"像人话"的字面量，需逐条看方法体确认是否写入 TMP.text / tooltip / 聊天缓冲。
- **DEBUG / IDENT / SKIP 桶**：调试与追踪、驼峰标识与查找键、上下文不足；默认不翻，只在能证明写入路径时改判。
- **安全闸**：`tools\ilpatch\dll_key_strings.txt`（含本轮补入的 `NO`/`YES`/`yes`）、`xml_key_strings.txt`（2,530 条 XML 键）、`never_translate.txt` —— 命中即强制保留英文。
- **骨架扩容（本轮关键修复）**：旧 `ilpatch extract` 带 `LooksTranslatable` 过滤（Trim 后短于 3 字符、或无空格无标点即剔除），导致 ` Cmd`、` Fleet`、` Drones`、` Hacking`、` Move`、` Attack`、` Unnamed` 这类"像代码、其实是舰队称号/订单标签"的碎片永远进不了骨架，2026-07-16 已译过的 ` Cmd→ 中枢` 因此被静默清空。本轮用 `dump-ldstr` 生成 `<asm>.full.json`（Core 7,043 / Universal 3,341 / Visualization 540 条全量字面量），把骨架改为 `extract ∪ full`，并在注入分片时从上一版 `merged.json` 承接已有译文，安全闸与回归检查保留。

## 三、已修明细（逐条）

下表每行即一次字面量替换：`原文` 是未替换前的 ldstr，`译文` 是打进 DLL 的新 ldstr，`类型::方法` 与 `IL 偏移` 是该字面量在程序集中的位置（同一原文出现在多处时取第一处）。


### 核心逻辑 ArcenAIW2Core（PatchedAssemblies）

本次新增/改写译文 **10** 条（来源：merged.json 与 before_audit 差异）。

| # | 原文 | 译文 | 类型::方法 | IL 偏移 |
|---|---|---|---|---|
| 1 | \nCost:  | \n花费：  | Arcen.AIW2.Core.OutguardGroupData::WriteTooltipInfo | 0136 |
| 2 | \n<color=#880000>Can't pay the cost.</color>   | \n<color=#880000>无法支付花费。</color>   | Arcen.AIW2.Core.OutguardGroupData::WriteTooltipPostfixBasedOnSidebarSp… | 0005 |
| 3 | Move | 移动 | Arcen.AIW2.Core.EntityOrder::GetStringFor | 003E |
| 4 | Attack | 攻击 | Arcen.AIW2.Core.EntityOrder::GetStringFor | 0044 |
| 5 | Assist | 协助 | Arcen.AIW2.Core.EntityOrder::GetStringFor | 0050 |
| 6 | Decollide | 散开 | Arcen.AIW2.Core.EntityOrder::GetStringFor | 005C |
| 7 | Unlocked  | 已解锁  | Arcen.AIW2.Core.Faction::UnlockTech | 028E |
| 8 |  earned  |  获得了  | Arcen.AIW2.Core.Faction::GetAllFlowsData | 03C7 |
| 9 |  Cmd |  中枢 | Arcen.AIW2.Core.Fleet::GetName | 0125 |
| 10 | Unnamed | 未命名 | Arcen.AIW2.Core.Fleet::GetName | 016B |

### 通用层 ArcenUniversal（PatchedAssemblies）

本次新增/改写译文 **3** 条（来源：merged.json 与 before_audit 差异）。

| # | 原文 | 译文 | 类型::方法 | IL 偏移 |
|---|---|---|---|---|
| 1 | Enable | 启用 | Arcen.Universal.ContentLoadWarning::GetWarningText | 016C |
| 2 | Disable | 禁用 | Arcen.Universal.ContentLoadWarning::GetWarningText | 01C9 |
| 3 | No | 否 | Arcen.Universal.ContentLoadWarning::HandleMe | 00B2 |

### 渲染层 ArcenAIW2Visualization（PatchedAssemblies）

本次新增/改写译文 **0** 条（来源：merged.json 与 before_audit 差异）。

| # | 原文 | 译文 | 类型::方法 | IL 偏移 |
|---|---|---|---|---|

### 外部代码 AIWarExternalCode（DLLBin + IL 补丁）

本次新增/改写译文 **407** 条（来源：manual_zh.AIWarExternalCode.tsv）。

| # | 原文 | 译文 | 类型::方法 | IL 偏移 |
|---|---|---|---|---|
| 1 | \tNeeds:  | \t需求：  | Arcen.AIW2.External.DarkZenithDescriptionAppender::AddNextConversionTo… | 008E |
| 2 | \tTotal:   | \t总计：   | Arcen.AIW2.External.Window_ResourceBar/tFactionResource3::AppendPilgri… | 018A |
| 3 | \n\n<b><color=#ffc87a>Random Galaxy Type</color></b>\nPick a random galaxy type. | \n\n<b><color=#ffc87a>随机星系类型</color></b>\n随机选择一种星系类型。 | Arcen.AIW2.External.Window_SetupMapTabLeft/dMapType::HandleItemMouseov… | 0024 |
| 4 | \n\nApplies to one Epistyle, then goes back to Auto. Existing Epistyles keep their role. If you have no Infrastructure Epistyle yet, the request waits… | \n\n作用于一个额枋，随后回到自动。已有额枋保留其角色。若你还没有基础设施额枋，该请求将顺延到下一个额枋。再次点击取消。 | Arcen.AIW2.External.Window_DZEconomySidebarPopout/bNextRole::HandleMou… | 004F |
| 5 | \n\nBuilding structures like an Eanna at a Temen can grant resources.\n\n | \n\n在特门建造埃安纳之类的建筑可产出资源。\n\n | Arcen.AIW2.External.ApkalluResourceIncome::TooltipHandler | 00EF |
| 6 | \n\nClaimed Temen increase Pilgrim rewards as they travel.\n\n | \n\n已认领的特门会在朝圣者旅行时提升其奖励。\n\n | Arcen.AIW2.External.ApkalluResourceIncome::TooltipHandler | 00B9 |
| 7 | \n\nClick to see all of your allies that you could rescue. | \n\n点击查看所有可营救的盟友。 | Arcen.AIW2.External.RallyScatteredFleet::TooltipHandler | 0019 |
| 8 | \n\nDiving through a Malware Fissure can allow you to claim resources.\n\n | \n\n潜入恶意软件裂隙可让你获取资源。\n\n | Arcen.AIW2.External.ApkalluResourceIncome::TooltipHandler | 0083 |
| 9 | \n\nEach Ziggurat you reclaim will unlock a larger Pilgrim that can generate better resources:\n | \n\n每夺回一座金字形神塔，都会解锁体型更大、能产出更好资源的朝圣者：\n | Arcen.AIW2.External.ApkalluResourceIncome::TooltipHandler | 01B3 |
| 10 | \n\nIn the early game, your army will be mostly basic units, and you'll have many of them. Investing science in them early is a very science-efficient… | \n\n游戏前期你的军队将以基础单位为主，数量众多。早期把科技投入它们，是强化舰队性价比很高的方式。\n\n | Arcen.AIW2.External.EarlyUpgrades::TooltipHandler | 00F3 |
| 11 | \n\nOff for All fleets here. | \n\n对此处所有舰队关闭。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bBattle::HandleMouseover | 01B1 |
| 12 | \n\nOff for all fleets here. | \n\n对此处所有舰队关闭。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLens::HandleMouseover | 0061 |
| 13 | \n\nOff on the Enemies tab.  Share and Raw work here. | \n\n在敌方标签页关闭。此处显示占比与原始值。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLens::HandleMouseover | 008F |
| 14 | \n\nPilgrims gather resources by visiting unique Temen, and deposit them at a Ziggurat. On each trip, a Pilgrim:\n | \n\n朝圣者通过造访独特特门收集资源，并存放到金字形神塔。每趟行程中，朝圣者：\n | Arcen.AIW2.External.ApkalluResourceIncome::TooltipHandler | 0127 |
| 15 | \n\nThe Dark Zenith economy manages itself on autopilot, but you can provide manual input if desired through the Fleets menu.\n\n | \n\n暗黑天顶经济会自动运转，但你也可以通过舰队菜单手动干预。\n\n | Arcen.AIW2.External.DZEconomy::TooltipHandler | 0156 |
| 16 | \n\nThe lens changes the amount columns only. | \n\n该筛选器仅改变数值列。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLens::HandleMouseover | 00DC |
| 17 | \n\nThe lens doesn't change this column. | \n\n该筛选器不改变此列。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bColumnHeader::HandleMou… | 0094 |
| 18 | \n\nThe lens is off on Roles. | \n\n角色视图下筛选器关闭。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLens::HandleMouseover | 0033 |
| 19 | \n\nThe lens is off while Score terms is showing. | \n\n显示得分项时筛选器关闭。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLens::HandleMouseover | 002C |
| 20 | \n\nUsing Minor Drills to extract Orichalcum will weaken a Chrysalis, reducing the strength of enemies that will spawn at hatch time. | \n\n用小型钻机开采奥利哈钢会削弱茧，降低孵化时生成敌人的强度。 | Arcen.AIW2.External.PublicReaperChrysalisNotifier::MouseoverHandler | 01D0 |
| 21 | \n  Guaranteed:  | \n  保底：  | Arcen.AIW2.External.ApkalluDescriptionAppender::AppendPilgrimPayoutPre… | 013F |
| 22 | \n  Plus one of: | \n  另加以下之一： | Arcen.AIW2.External.ApkalluDescriptionAppender::AppendPilgrimPayoutPre… | 0165 |
| 23 | \n  Total:   | \n  总计：   | Arcen.AIW2.External.Window_InGameSidebarOutguard::GetExpectedSummonStr… | 0445 |
| 24 | \n<b>AIP above the Floor:  | \n<b>超出下限的 AI 进度：  | Arcen.AIW2.External.Window_ResourceBar/tAIP::HandleMouseover | 07AA |
| 25 | \n<b>Unused AIP Reduction:  | \n<b>未使用的 AI 进度削减：  | Arcen.AIW2.External.Window_ResourceBar/tAIP::HandleMouseover | 0773 |
| 26 | \n<color=#d18444>Right Click</color> to see the unit details. | \n<color=#d18444>右键</color>查看单位详情。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLineName::HandleMouseov… | 004B |
| 27 | \nClick to cycle the view through them. | \n点击可在它们之间切换查看。 | Arcen.AIW2.External.MalwareFissureNotifier::MouseoverHandler | 0280 |
| 28 | \nExperience:  | \n经验：  | Arcen.AIW2.External.Window_ScourgeCommandPopout/bGoToStructure::Handle… | 00FB |
| 29 | \nIf it finishes growing it will become a Cordomite Crystal and can be destroyed to grant Cordomite.\n | \n若生长完成，它将成为科博米特水晶，摧毁后可获得科博米特。\n | Arcen.AIW2.External.ScourgeFlowerNotifier::MouseoverHandler | 00BF |
| 30 | \nIf it reached a Ziggurat now: | \n若现在抵达金字形神塔： | Arcen.AIW2.External.ApkalluDescriptionAppender::AppendPilgrimPayoutPre… | 011F |
| 31 | \nIf you can drill out all the Orichalcum, it will collapse. | \n若采空所有奥利哈钢，它就会崩塌。 | Arcen.AIW2.External.PublicReaperChrysalisNotifier::MouseoverHandler | 01E0 |
| 32 | \nJourney quality:  | \n行程品质：  | Arcen.AIW2.External.ApkalluDescriptionAppender::AppendPilgrimPayoutPre… | 00BD |
| 33 | \nOff for All fleets here. | \n对此处所有舰队关闭。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bTab::HandleMouseover | 0028 |
| 34 | \nRangers:  | \n游侠：  | Arcen.AIW2.External.Window_ResourceBar::GetApkalluOverview | 0215 |
| 35 | \nSorts by how many kinds the line applied. | \n按该舰船线施加的种类数量排序。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bColumnHeader::HandleMou… | 00AE |
| 36 | \nSorts by the score. | \n按得分排序。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bColumnHeader::HandleMou… | 00CF |
| 37 | \nTemen visited:  | \n造访特门数：  | Arcen.AIW2.External.ApkalluDescriptionAppender::AppendPilgrimPayoutPre… | 0076 |
| 38 | \nThe scourge will then want to interact with those planets. Low is the least important, Override the most.\n | \n随后天灾会试图与这些行星互动。低为最不重要，覆盖为最重要。\n | Arcen.AIW2.External.ScourgeUpgradableStructureNotifier::MouseoverHandl… | 026F |
| 39 | \nThis is how many wave leaders will be spawned:  | \n将生成的波次首领数量：  | Arcen.AIW2.External.TemplarFactionBaseInfo::AppendHackResponseTooltipT… | 0039 |
| 40 | \nThis line wasn't on the battle planet during combat, so it has no per-ship figure. | \n此战中该舰船线不在战斗行星上，因此没有单舰数据。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::AddAmountTooltip | 00C3 |
| 41 | \nThis line wasn't on the battle planet during combat, so it has no per-strength figure. | \n此战中该舰船线不在战斗行星上，因此没有按强度统计的数据。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::AddAmountTooltip | 0138 |
| 42 | \nYou can give your scourge vassals some instructions:\n | \n你可以给天灾附庸下达一些指令：\n | Arcen.AIW2.External.ScourgeUpgradableStructureNotifier::MouseoverHandl… | 01DB |
| 43 | \n• <indent=1em>Importance:  | \n• <indent=1em>重要性：  | Arcen.AIW2.External.Window_InGameSidebarObjectives/btnObjective::Handl… | 0182 |
| 44 |          Techs:  |          科技：  | Arcen.AIW2.External.HackShipGranter::TooltipHandler | 0325 |
| 45 |     Dire Rangers:  |     精英游侠：  | Arcen.AIW2.External.Window_ResourceBar::GetApkalluOverview | 0234 |
| 46 |   Damage from an attacker whose type wasn't known isn't in this table, so the total can be below the fleet's damage taken. |   类型未知的攻击者造成的伤害未计入本表，因此总数可能低于舰队承受的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tEnemyCell::HandleMouseo… | 00EA |
| 47 |   If the AI has no warp gates adjacent to your planets, it can save its Wave Budget until it has a target (leading to one very large wave).\n\n |   若 AI 的跃迁门不与你的行星相邻，它会把波次预算攒到有目标为止（可能导致一波大规模进攻）。\n\n | Arcen.AIW2.External.GateRaiding::TooltipHandler | 00B8 |
| 48 |   Metal lost:  |   损失金属：  | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::AddAmountTooltip | 0078 |
| 49 |   • Stops enemy ship production.\n |   • 停止敌方舰船生产。\n | Arcen.AIW2.External.DZNadir::TooltipHandler | 006A |
| 50 |  The AI Overlord is allowed to flee from your forces, you may need to hunt it down. |  AI 霸主可从你的部队面前逃走，你可能需要将其追猎到底。 | Arcen.AIW2.External.AIOverlordDescriptionAppender::AddToDescriptionBuf… | 002D |
| 51 |  The other structures of both are destroyed, so you must rebuild them. |  双方的其余建筑都会被摧毁，必须重建。 | Arcen.AIW2.External.Window_HackChoicesSidebarPopout/bChooseASpecificAp… | 00E7 |
| 52 |  Upgrade costs can increase this total. |  升级成本可能使该总数上升。 | Arcen.AIW2.External.Hacking_RiftHack::GetDynamicDescription | 0020 |
| 53 | <color=#d18444>Left Click</color> to hide this line's details. | <color=#d18444>左键</color>隐藏该舰船线详情。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLineName::HandleMouseov… | 0046 |
| 54 | <color=#d18444>Left Click</color> to hide which lines damaged this enemy type. | <color=#d18444>左键</color>隐藏是哪些舰船线造成了该敌方类型的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bEnemyName::HandleMouseo… | 0037 |
| 55 | <color=#d18444>Left Click</color> to see the line's full Fleet Metrics block below the table. | <color=#d18444>左键</color>在表格下方查看该舰船线的完整舰队指标区块。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLineName::HandleMouseov… | 0038 |
| 56 | <color=#d18444>Left Click</color> to show the enemy types this line damaged, and its full Fleet Metrics block, below the table. | <color=#d18444>左键</color>在表格下方显示该舰船线伤害的敌方类型及其完整舰队指标区块。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bLineName::HandleMouseov… | 003F |
| 57 | <color=#d18444>Left Click</color> to show which of the fleet's lines damaged this enemy type, below the table. | <color=#d18444>左键</color>在表格下方显示舰队中哪些舰船线伤害了该敌方类型。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bEnemyName::HandleMouseo… | 0030 |
| 58 | A base warrior can evolve into that Armory's race, becoming a much stronger Evolved Warrior. An Evolved Warrior from another race can also hybridize, … | 基础勇士可在军械库进化为该军械库种族的进化勇士，实力大幅增强。其他种族的进化勇士也可混合，获得两个种族的优势。\n\n | Arcen.AIW2.External.ScourgeArmories::TooltipHandler | 0028 |
| 59 | A base Warrior. It can evolve if it visits an Armory, and both the Armory and Warrior are at a high enough level. | 基础勇士。造访军械库后，若军械库与勇士等级都足够高，即可进化。 | Arcen.AIW2.External.Window_ScourgeCommandPopout/tWarrior::HandleMouseo… | 00B1 |
| 60 | A hybrid: an evolved Warrior can hybridize if it visits the Armory of another race.\n\n | 混合体：进化勇士造访其他种族的军械库后即可混合。\n\n | Arcen.AIW2.External.Window_ScourgeCommandPopout/tWarrior::HandleMouseo… | 00FA |
| 61 | A Malware Nexus is active.\n | 恶意软件枢纽已激活。\n | Arcen.AIW2.External.MalwareNexusNotifier::MouseoverHandler | 012E |
| 62 | A Malware ship is emerging imminently!\n | 一艘恶意软件舰船即将出现！\n | Arcen.AIW2.External.MalwareFissureNotifier::MouseoverHandler | 01C1 |
| 63 | A planet can have a Spawner, Armory or Bestiary. Spawners also cannot be on adjacent planets.\n\n | 一颗行星上可拥有一个生成器、军械库或兽栏；生成器也不能建在相邻行星上。\n\n | Arcen.AIW2.External.ScourgeSpawners::TooltipHandler | 0034 |
| 64 | A planet can only have one of a Spawner, an Armory, or a Bestiary, and only one Fortress.\n\n | 一颗行星只能拥有生成器、军械库、兽栏中的各一个，外加一座要塞。\n\n | Arcen.AIW2.External.ScourgeArmories::TooltipHandler | 0076 |
| 65 | A player hasn't finished joining; the game is on hold until they do. | 有玩家尚未加入；游戏将暂停等待其加入。 | Arcen.AIW2.External.Window_HostWaitingOnJoiners/tHeaderText::GetTextTo… | 001C |
| 66 | A second Ziggurat is controlled by the Malware. Reclaiming it for the Apkallu may reveal more about the Malware's agenda.\n\n | 第二座金字形神塔已被恶意软件控制。为阿普卡鲁夺回它，或许能揭露恶意软件更多的图谋。\n\n | Arcen.AIW2.External.ReclaimDepths::TooltipHandler | 0001 |
| 67 | A table with the battle summary. Click on a specific ship line to see a detailed breakdown below the table | 战斗汇总表。点击某条舰船线，可在表格下方查看详细分项。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabDescription | 0028 |
| 68 | AI Command Station | AI 指挥站 | Arcen.AIW2.External.Extensions::AddTypeGrantingInvul | 0041 |
| 69 | All fleets here:  | 此处所有舰队：  | Arcen.AIW2.External.Window_FleetMetricsPopout/tSummary::HandleMouseove… | 0016 |
| 70 | Allows you to see per-ship line enemy matchups; who they fought, and the damage done. In this view, click on any ship line to see the fields below the… | 查看各舰船线的对手战况：交战对象与造成的伤害。在此视图中点击任意舰船线，可查看表格下方的字段。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabDescription | 004C |
| 71 | Already at its lowest mark. | 已处于最低等级。 | Arcen.AIW2.External.MalwareDescriptionAppender::AddToDescriptionBuffer | 0424 |
| 72 | An Epistyle is a production center for the Dark Zenith; there are 4 types:\n | 额枋是暗黑天顶的生产中心，共 4 种：\n | Arcen.AIW2.External.Window_DZEconomySidebarPopout/bConversionChoice::H… | 0178 |
| 73 | At mark 3 engineers gain cloaking making them much less vulnerable. | 等级 3 工程师获得隐身，脆弱性大幅降低。 | Arcen.AIW2.External.BuildEngineers::TooltipHandler | 0041 |
| 74 | Back to Scourge Command. | 返回天灾指挥界面。 | Arcen.AIW2.External.Window_ScourgeThresholdsPopout/bBackToCommand::Han… | 000B |
| 75 | Battle Recent:  | 最近战斗：  | Arcen.AIW2.External.Window_FleetMetricsPopout/tSummary::HandleMouseove… | 005A |
| 76 | Biggest fleet:   | 最大舰队：   | Arcen.AIW2.External.ArcenExternalUIUtilities::GetEnergyTooltip | 0120 |
| 77 | Biggest planet:  | 最大行星：  | Arcen.AIW2.External.ArcenExternalUIUtilities::GetEnergyTooltip | 019B |
| 78 | Breaching Malware Fissures is a key source of resources. You can also rescue pilgrims, who will travel between unique player-owned Temen and deposit t… | 突破恶意软件裂隙是主要资源来源。你也可以营救朝圣者，他们会在你拥有的独特特门之间旅行，并把取得的资源存放到金字形神塔。 | Arcen.AIW2.External.ResourcesOfDeep::TooltipHandler | 000D |
| 79 | Bringing the Dyson Sphere Tech to Mark 7 will cause your spheres to produce more powerful golems, at the cost of very significant AI response. | 将戴森球科技提升至7级会让你的球体产出更强力的魔像，但 AI 的反击也会显著增强。 | Arcen.AIW2.External.DysonSphere::TooltipHandler | 0037 |
| 80 | Build a Minor Drill here to extract its Orichalcum and send it to your Dyson Sphere. | 在此建造小型钻机，开采其奥利哈钢并送往你的戴森球。 | Arcen.AIW2.External.CuendillarAsteroid::TooltipHandler | 0091 |
| 81 | Build a Minor Drill on the planet to extract its Orichalcum over time. | 在行星上建造小型钻机，随时间开采其奥利哈钢。 | Arcen.AIW2.External.CuendillarPlanetoid::TooltipHandler | 0091 |
| 82 | Building the Nebular Disruptor will trigger an alternate win condition with a climactic battle. Prepare accordingly.\n\n | 建造星云干扰器将触发一条附带决战的另类胜利条件。请做好相应准备。\n\n | Arcen.AIW2.External.BuildDestabilizer::TooltipHandler | 001C |
| 83 | Campaigns are grouped quickstarts with thematic or story connections. | 战役是带有主题或剧情关联的分组快速开局。 | Arcen.AIW2.External.Window_MainMenu/bCampaigns::HandleMouseover | 0019 |
| 84 | Can appear at a Nexus. | 可能出现在枢纽。 | Arcen.AIW2.External.Window_ApkalluRosterPopout/tEntryDetail::GetTextTo… | 0086 |
| 85 | Can appear in a Fissure. | 可能出现在裂隙。 | Arcen.AIW2.External.Window_ApkalluRosterPopout/tEntryDetail::GetTextTo… | 008D |
| 86 | Cannot transform right now! | 现在无法变形！ | Arcen.AIW2.External.Window_ScienceFlagshipUpgradesPopout::TryTransform | 00CD |
| 87 | Check the Tyderian section of the Resource Bar for a breakdown of your current mining income. | 查看资源栏的泰德部分，了解当前采矿收入的明细。 | Arcen.AIW2.External.ArmadaMining::TooltipHandler | 0061 |
| 88 | Civil War (Defensive).  | 内战（防御）。  | Arcen.AIW2.External.ArchitraveIncomeModifier::ToString | 002B |
| 89 | Civil War (Offensive Only).  | 内战（仅进攻）。  | Arcen.AIW2.External.ArchitraveIncomeModifier::ToString | 003F |
| 90 | Click a line to see the enemy types it damaged. | 点击一条舰船线，查看其伤害的敌方类型。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tPanelHeader::GetTextToS… | 009C |
| 91 | Click an enemy type to see which of the fleet's lines damaged it. | 点击一个敌方类型，查看舰队中哪些舰船线伤害了它。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tPanelHeader::GetTextToS… | 0013 |
| 92 | Click to open the Scourge Command window to spend Cordomite to upgrade your structures. | 点击打开天灾指挥窗口，消耗科博米特升级建筑。 | Arcen.AIW2.External.ScourgeCorbomite::TooltipHandler | 0077 |
| 93 | Click to open the Scourge Command window to upgrade your structures. | 点击打开天灾指挥窗口升级建筑。 | Arcen.AIW2.External.ScourgeSpawners::TooltipHandler | 0047 |
| 94 | Click to see a readout of the balance thresholds for your Vassals:\n\n | 点击查看你附庸的平衡阈值明细：\n\n | Arcen.AIW2.External.ScourgeThresholds::TooltipHandler | 0008 |
| 95 | Click to show each line's score terms in place of the Overview columns. | 点击以各舰船线的得分项替换概览列显示。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bScoreTerms::HandleMouse… | 0012 |
| 96 | Click to show the Overview columns again. | 点击重新显示概览列。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bScoreTerms::HandleMouse… | 0019 |
| 97 | Command Stations | 指挥站 | Arcen.AIW2.External.Window_InGameSidebarScience::.cctor | 00B7 |
| 98 | Cordomite is used for building Scourge structures and upgrading them.\n\nClick to manage the Scourge infrastructure. | 科博米特用于建造和升级天灾建筑。\n\n点击管理天灾基础设施。 | Arcen.AIW2.External.Window_ResourceBar/tNecromancerEsssence::HandleMou… | 0048 |
| 99 | Cordomite is used for building Scourge structures and upgrading them.\n\nYou upgrade your structures with hacking. | 科博米特用于建造和升级天灾建筑。\n\n你通过入侵来升级建筑。 | Arcen.AIW2.External.Window_ResourceBar/tNecromancerEsssence::HandleMou… | 0041 |
| 100 | Cost:  | 成本：  | Arcen.AIW2.External.Window_DZEconomySidebarPopout/bConversionChoice::H… | 0068 |
| 101 | Current race:  | 当前种族：  | Arcen.AIW2.External.Window_ScourgeCommandPopout/bTransform::HandleMous… | 004D |
| 102 | Damage dealt as a % of the line's listed DPS. | 造成的伤害，以该舰船列示秒伤的百分比计。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00CF |
| 103 | Damage not dealt by this line due to its targets' incoming-damage modifiers. | 因目标受到伤害修正而未由该舰船线打出的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00DB |
| 104 | Damage the fleet dealt to this enemy type that isn't in the rows above. | 舰队对该敌方类型造成、但未列入上方各行的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tPanelCell::HandleMouseo… | 0050 |
| 105 | Damage the fleet dealt to this enemy type. | 舰队对该敌方类型造成的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetEnemyColumnDescripti… | 0024 |
| 106 | Damage the line dealt (including any ships it spawned). | 该舰船造成的伤害（含其生成的单位）。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00AB |
| 107 | Damage the line dealt that other lines' acid, tractors, attack auras or supercharge made possible. | 该舰船线借助其他舰船线的酸液、牵引、攻击光环或超荷才得以造成的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00E7 |
| 108 | Damage the line took (both hull and shields). | 该舰船承受的伤害（船体与护盾合计）。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00B1 |
| 109 | Damage the line's killing hits had left over after the target died. | 目标死亡后，该舰船线击杀攻击溢出的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00E1 |
| 110 | Damage this enemy type dealt to the fleet, to hull and shields. | 该敌方类型对舰队船体与护盾造成的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetEnemyColumnDescripti… | 001E |
| 111 | Damage this fleet dealt to enemies this line was holding in place through its crowd control. | 舰队对被该舰船线控场牵制住的敌人造成的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0111 |
| 112 | Damage this line dealt that isn't in the rows above. | 该舰船线造成、但未列入上方各行的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tPanelCell::HandleMouseo… | 0065 |
| 113 | Damage this line took from its shot attraction (that would have been dealt to allies otherwise). | 该舰船线因吸引火力而承受的伤害（否则本会打在盟友身上）。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00F9 |
| 114 | Defends its planet and produces defensive units that patrol nearby planets. | 守卫所属行星，并产出在附近行星巡逻的防御单位。 | Arcen.AIW2.External.Window_ScourgeCommandPopout/bGoToStructure::Handle… | 0295 |
| 115 | Destroy it to cut off the flow of Malware ships here. | 摧毁它即可切断此处恶意软件舰船的来源。 | Arcen.AIW2.External.DestroyMalwareNexus::TooltipHandler | 0059 |
| 116 | Destroy this Chrysalis before it hatches to eliminate the threat and recover its Orichalcum. | 在茧孵化前摧毁它，即可消除威胁并回收其奥利哈钢。 | Arcen.AIW2.External.ReaperChrsyalis::TooltipHandler | 00DF |
| 117 | Detailed information about healing, zombification and other supportive mechanics for each ship line | 各舰船线的治疗、尸变及其他辅助机制详情。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabDescription | 0040 |
| 118 | Detailed information about the Crowd Control for each ship line | 各舰船线的群体控制详情。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabDescription | 003A |
| 119 | Detailed information on the damage dealt by each ship line | 各舰船线造成伤害的详情。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabDescription | 002E |
| 120 | Detailed information on the damage taken by each ship line | 各舰船线承受伤害的详情。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabDescription | 0034 |
| 121 | Diving back into the Apsu through a Malware Nexus or Fissure can allow you to rescue your allies. | 通过恶意软件枢纽或裂隙潜回阿普苏，即可营救你的盟友。 | Arcen.AIW2.External.RallyScatteredFleet::TooltipHandler | 000D |
| 122 | Each amount as a % of that column's total over every enemy type. | 每项数值为该列在所有敌方类型上总计的百分比。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetLensDescription | 0026 |
| 123 | Each amount as a % of the fleet's total for that column. | 每项数值为舰队该列总计的百分比。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetLensDescription | 0020 |
| 124 | Each amount as recorded. | 各项数值按记录原值显示。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetLensDescription | 0038 |
| 125 | Each amount divided by the line's average number of ships on the battle planet. | 每项数值除以该舰船线在战斗行星上的平均舰船数。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetLensDescription | 002C |
| 126 | Each amount per 1 str of the line, using its average strength on the battle planet. | 按该舰船线在战斗行星上的平均强度，每项数值折算为每 1 强度。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetLensDescription | 0032 |
| 127 | Each Spawner generates Scourge Warriors, and the rate increases with the Mark Level. Building Spawners is a key way to strengthen your Scourge fleet.\… | 每个生成器都会产出天灾勇士，产出速度随等级提升。建造生成器是强化天灾舰队的关键途径。\n\n | Arcen.AIW2.External.ScourgeSpawners::TooltipHandler | 001C |
| 128 | Enemy damage aimed at other fleets' ships that this line's crowd control stopped (estimated). | 本会打向其他舰队舰船、但被该舰船线控场拦截的敌方伤害（估算值）。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 010B |
| 129 | Enemy ships killed by this ship line. | 此舰船线击杀的敌方舰船。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00BD |
| 130 | Enemy ships the line converted (zombified, necromanced or nanocausted), counted as their max hull plus shields. | 该舰船线转化的敌方舰船（亡灵化、死灵化或纳米化），按其最大船体加护盾计。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0147 |
| 131 | Epistyles can also be upgraded to produce permanent passive resource income. | 额枋也可升级，以提供永久的被动资源收入。 | Arcen.AIW2.External.DZTechTree::TooltipHandler | 0141 |
| 132 | Essence is used for flagship and necropolis related upgrades.  Essence is primarily obtained from fighting Elderlings, but you can also get some from … | 精华用于旗舰与亡者之城相关升级。精华主要通过击杀长者获得，也可从裂隙入侵中取得。 | Arcen.AIW2.External.Window_ResourceBar/tNecromancerEsssence::HandleMou… | 0098 |
| 133 | Experimental | 实验性调试 | Arcen.AIW2.External.UseTooltipWriter_DropdownFiller::GetListOfDropdown… | 002A |
| 134 | Extra damage added by this line's damage modifiers. | 该舰船线伤害加成额外增加的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00D5 |
| 135 | Extra damage other fleets dealt because of this line's acid, tractors, attack auras or supercharge. | 因该舰船线的酸液、牵引、攻击光环或超荷，其他舰队额外造成的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0129 |
| 136 | Extra damage other lines in this fleet dealt because of this line's acid, tractors, attack auras or supercharge. | 因该舰船线的酸液、牵引、攻击光环或超荷，本舰队其他舰船线额外造成的伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0123 |
| 137 | Flagship Form | 旗舰形态 | Arcen.AIW2.External.MalwareNexusText::GetLabelForBreachUnlockType | 003A |
| 138 | Fleet is Under Player Control (default). It will respond to your orders as normal.\n\nClick the button to cycle to the next behavior: Warden Mode, the… | 舰队由玩家控制（默认）。它将按常规响应你的指令。\n\n点击按钮循环切换到下一行为：守卫模式，然后是猎手模式。 | Arcen.AIW2.External.Window_FleetManagementSidebarPopout/tFleetBehavior… | 0042 |
| 139 | From the Fleets sidebar you can:\n | 在舰队侧边栏中你可以：\n | Arcen.AIW2.External.DZFleetMenu::TooltipHandler | 003C |
| 140 | Galaxy is currently {0}% Infected.\n\n | 银河目前已被感染 {0}%。\n\n | Arcen.AIW2.External.WildHivesNotifier::MouseoverHandler | 0045 |
| 141 | Gate Raiding | 虫洞突袭 | Arcen.AIW2.External.GateRaiding::TooltipHandler | 0001 |
| 142 | Gives an overview of your Fleet's performance in recent battles | 概览你的舰队在近期战斗中的表现。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bRecent::HandleMouseover | 0040 |
| 143 | Good targets:\n | 优质目标：\n | Arcen.AIW2.External.EarlyExpansion::TooltipHandler | 0071 |
| 144 | Higher mark Spawners generate warriors more quickly, higher mark Armories allow warriors to reach higher mark levels and to hybridize, and higher mark… | 更高等级的生成器产出勇士更快；更高等级的军械库可让勇士达到更高等级并进行混合；更高等级的兽栏则强化其征服者。\n\n | Arcen.AIW2.External.ScourgeUpgradeInfrastructure::TooltipHandler | 003F |
| 145 | Hull and shield HP the line repaired on allies. | 该舰船为盟友修复的船体与护盾值。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 012F |
| 146 | Human Empire | 人类帝国 | Arcen.AIW2.External.Window_LoadQuickStartMenu/bQuickStart::GetShowsPla… | 001F |
| 147 | Hurts Malware | 伤害恶意软件 | Arcen.AIW2.External.MalwareNexusText::GetLabelForBreachUnlockType | 0034 |
| 148 | Hybrid | 混合体 | Arcen.AIW2.External.Window_ResourceBar::AppendScourgeVassalOverview | 04B0 |
| 149 | Ichor is used for building structures and upgrades.\n\nClick here to see your pilgrim state and history. | 伊科尔用于建造建筑与升级。\n\n点击此处查看朝圣者状态与历史。 | Arcen.AIW2.External.Window_ResourceBar/tFactionResource3::HandleMouseo… | 000B |
| 150 | If we can claim the third and final Ziggurat, the Apkallu may find a way to stop the Malware. | 若能夺回第三座也是最后一座金字形神塔，阿普卡鲁或许能找到阻止恶意软件的方法。 | Arcen.AIW2.External.UncoverInvasion::TooltipHandler | 000D |
| 151 | If you capture a planet next to an AI warp gate, expect a large wave. | 若在 AI 跃迁门旁占领行星，需提防大规模波次进攻。 | Arcen.AIW2.External.WaveStockpile::TooltipHandler | 0073 |
| 152 | Increasing the mark of a station also increases its energy production. | 提升站点等级也会提高其能量产出。 | Arcen.AIW2.External.NeedEnergy::TooltipHandler | 0096 |
| 153 | Insufficient hacking points to transform! | 入侵点不足，无法变形！ | Arcen.AIW2.External.Window_ScienceFlagshipUpgradesPopout::TryTransform | 011E |
| 154 | It is important to spend some science early for the Necromancer. It's a good idea to have at least 2 upgrades in the following:\n | 早期为死灵师投入一些科技很重要。建议至少在以下项目中完成 2 次升级：\n | Arcen.AIW2.External.EarlyUpgrades::TooltipHandler | 0001 |
| 155 | Killing these will grant a significant bounty of science and hacking points.\n\nThese are critical targets; destroying Constructors will limit the Tem… | 击杀这些单位可获得大量科技与入侵点奖励。\n\n它们是关键目标；摧毁建造者将限制圣殿骑士的扩张能力。\n | Arcen.AIW2.External.TemplarAppender::AddToDescriptionBuffer | 02D2 |
| 156 | Lapis is used for building structures and upgrades.\n\nClick here to see an overview of your structures. | 拉庇斯用于建造建筑与升级。\n\n点击此处查看建筑概览。 | Arcen.AIW2.External.Window_ResourceBar/tNecromancerEsssence::HandleMou… | 0082 |
| 157 | Lens:  | 筛选器：  | Arcen.AIW2.External.Window_FleetMetricsPopout/bLens::HandleMouseover | 0019 |
| 158 | Let the Dark Zenith choose the role of each new Epistyle, keeping a balanced mix. This is the default. | 让暗黑天顶为每座新额枋选择角色，保持均衡搭配。此为默认。 | Arcen.AIW2.External.Window_DZEconomySidebarPopout/bNextRole::HandleMou… | 0045 |
| 159 | Lifesteal; health stolen by doing damage to enemies. | 生命窃取：对敌人造成伤害时偷取的生命。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 013B |
| 160 | Live ships not shown for all fleets here. | 此处未显示所有舰队的存活舰船。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::HandleMouseover | 00FC |
| 161 | Live ships not shown for an earlier battle. | 较早一场战斗未显示存活舰船。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::HandleMouseover | 013F |
| 162 | Live ships not shown for Recent. | 最近一场战斗未显示存活舰船。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::HandleMouseover | 011D |
| 163 | Metal cost of the line's lost ships. | 该舰船损失舰船的金属成本。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00FF |
| 164 | Metal gained when this line's ships died and were metabolized. | 该舰船线舰船阵亡并被代谢后获得的金属。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 014D |
| 165 | Mining more planets will generate more income. Be careful; each Mine is vulnerable while it travels.\n\n | 开采更多行星将带来更多收入。注意：每座矿在运输途中都很脆弱。\n\n | Arcen.AIW2.External.ArmadaMining::TooltipHandler | 0055 |
| 166 | Naphtha is used for building structures and upgrades.\n\nClick here to see the history of your breaches. | 纳夫塔用于建造建筑与升级。\n\n点击此处查看突破历史。 | Arcen.AIW2.External.Window_ResourceBar/tFactionResource2::HandleMouseo… | 000B |
| 167 | Next fleet with Fleet Metrics data, in the Fleets sidebar's order. | 按舰队侧边栏顺序，下一个有舰队指标数据的舰队。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bNextFleet::HandleMouseo… | 000B |
| 168 | No enemy types recorded in this battle yet. | 本场战斗尚未记录任何敌方类型。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tEnemyEmpty::GetTextToSh… | 0001 |
| 169 | No fireteams yet. Scourge units fight in small groups called fireteams.\n | 暂无火力队。天灾单位以称为火力队的小编队作战。\n | Arcen.AIW2.External.Window_ResourceBar::AppendScourgeVassalOverview | 0229 |
| 170 | No flagships currently have an available transform or mark-level upgrade. | 目前没有旗舰可进行变形或等级升级。 | Arcen.AIW2.External.Window_ScienceFlagshipUpgradesPopout/tNoUpgrades::… | 0001 |
| 171 | No pilgrims are out right now.\n | 目前没有外出的朝圣者。\n | Arcen.AIW2.External.Window_ResourceBar/tFactionResource3::AppendPilgri… | 0156 |
| 172 | No pilgrims have reached a Ziggurat yet.\n | 还没有朝圣者抵达金字形神塔。\n | Arcen.AIW2.External.Window_ResourceBar/tFactionResource3::AppendPilgri… | 002A |
| 173 | No strongholds yet.\n | 暂无据点。\n | Arcen.AIW2.External.Window_ResourceBar::GetApkalluOverview | 017B |
| 174 | No structures yet.\n | 暂无建筑。\n | Arcen.AIW2.External.Window_ResourceBar::AppendScourgeVassalOverview | 039A |
| 175 | No Temen yet.\n | 暂无特门。\n | Arcen.AIW2.External.Window_ResourceBar::GetApkalluOverview | 0204 |
| 176 | No Ziggurats yet.\n | 暂无金字形神塔。\n | Arcen.AIW2.External.Window_ResourceBar::GetApkalluOverview | 00F5 |
| 177 | None visible. | 无可见目标。 | Arcen.AIW2.External.Window_ThreatPopout/tNoVisibleThreat::GetTextToSho… | 0001 |
| 178 | Nothing actionable right now. | 当前没有可操作项。 | Arcen.AIW2.External.Window_ScienceFlagshipUpgradesPopout/tHeaderSummar… | 000D |
| 179 | Nothing is ready to upgrade. | 没有可升级的就绪项。 | Arcen.AIW2.External.Window_ScourgeCommandPopout/bUpgradeAll::HandleMou… | 0044 |
| 180 | Off for All fleets here. | 对此处所有舰队关闭。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::HandleMouseover | 021D |
| 181 | Only this fleet's ships. | 仅本舰队舰船。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetScopeDescription | 0009 |
| 182 | Opens the DZ Economy panel for controlling Epistyles and managing your construction and upgrades. | 打开暗黑天顶经济面板，用于调配额枋并管理建造与升级。 | Arcen.AIW2.External.FleetCategoryPurposeExtensionMethods::GetDescripti… | 006E |
| 183 | Opens the DZ Logistics panel to let you view your Terminii and Transports. | 打开暗黑天顶物流面板，查看你的终端与运输船。 | Arcen.AIW2.External.FleetCategoryPurposeExtensionMethods::GetDescripti… | 0074 |
| 184 | Opens the DZ Tech Tree, showing the upgrade options and letting you choose your next upgrades. | 打开暗黑天顶科技树，展示升级选项并供你选择后续升级。 | Arcen.AIW2.External.FleetCategoryPurposeExtensionMethods::GetDescripti… | 007A |
| 185 | Opens the Flagship Upgrades panel: allows you to easily manage your flagship upgrades and form transformations. | 打开旗舰升级面板：方便管理旗舰升级与形态变形。 | Arcen.AIW2.External.FleetCategoryPurposeExtensionMethods::GetDescripti… | 0086 |
| 186 | Orichalcum | 奥利哈钢 | Arcen.AIW2.External.DysonDrilling::TooltipHandler | 0001 |
| 187 | Orichalcum available:  | 可用奥利哈钢：  | Arcen.AIW2.External.ReaperChrsyalis::TooltipHandler | 00B4 |
| 188 | Orichalcum is used for flagship and stronghold related upgrades. Click here to see information about your current income. | 奥利哈钢用于旗舰与据点相关升级。点击此处查看当前收入信息。 | Arcen.AIW2.External.Window_ResourceBar/tNecromancerEsssence::HandleMou… | 001D |
| 189 | Orichalcum remaining:  | 剩余奥利哈钢：  | Arcen.AIW2.External.CuendillarAsteroid::TooltipHandler | 0066 |
| 190 | Pilgrims on the road now.\n\n | 朝圣者已在途中。\n\n | Arcen.AIW2.External.Window_ResourceBar/tFactionResource3::AppendPilgri… | 0001 |
| 191 | Player territory is currently {0}% Infected.\n\n | 玩家领土目前已被感染 {0}%。\n\n | Arcen.AIW2.External.WildHivesNotifier::MouseoverHandler | 0024 |
| 192 | Players haven't finished joining; the game is on hold until they do. | 玩家们尚未加入；游戏将暂停等待其加入。 | Arcen.AIW2.External.Window_HostWaitingOnJoiners/tHeaderText::GetTextTo… | 0015 |
| 193 | Potential damage to the fleet prevented due to this line's crowd control, estimated from the enemies' listed DPS. | 因该舰船线控场而为舰队避免的潜在伤害，按敌人列示秒伤估算。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00B7 |
| 194 | Previous fleet with Fleet Metrics data, in the Fleets sidebar's order. | 按舰队侧边栏顺序，上一个有舰队指标数据的舰队。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bPrevFleet::HandleMouseo… | 000B |
| 195 | Produces a powerful Vanquisher that can defend planets up to 4 hops away from its Bestiary. | 产出强力征服者，可防护距其兽栏最多 4 跳的行星。 | Arcen.AIW2.External.Window_ScourgeCommandPopout/bGoToStructure::Handle… | 024E |
| 196 | Reclaiming a Ziggurat will help anchor the Apkallu in our galaxy and unlock their strength. | 夺回金字形神塔有助于将阿普卡鲁锚定在我们的银河中，并解锁其力量。 | Arcen.AIW2.External.AnchorTheApkallu::TooltipHandler | 007A |
| 197 | Reclaiming a Ziggurat will unlock higher-tier resources and better Breach options.\n\n | 夺回金字形神塔将解锁更高级资源与更好的突破选项。\n\n | Arcen.AIW2.External.ReclaimDepths::TooltipHandler | 000D |
| 198 | Remember that killing the AI Command Station on a planet will make hacking the rifts cheaper in hacking points.\n\n | 记住：摧毁某行星上的 AI 指挥站后，入侵该行星裂隙所需的入侵点会降低。\n\n | Arcen.AIW2.External.HackRifts::TooltipHandler | 0026 |
| 199 | Rifts | 裂隙 | Arcen.AIW2.External.HackRifts::TooltipHandler | 000B |
| 200 | Scope:  | 范围：  | Arcen.AIW2.External.Window_FleetMetricsPopout/bScope::HandleMouseover | 0012 |
| 201 | Scourge Warriors can evolve, hybridize or mark up when they visit. | 天灾勇士造访时可进化、混合或提升等级。 | Arcen.AIW2.External.Window_ScourgeCommandPopout/bGoToStructure::Handle… | 023C |
| 202 | Seconds of crowd-control effect the line applied, added up across every enemy squad. | 该舰船线施加的控场效果时长，按每个敌方小队累加。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0117 |
| 203 | Sent to other empires:  | 送往其他阵营：  | Arcen.AIW2.External.ArcenExternalUIUtilities::GetEnergyTooltip | 0233 |
| 204 | Share of the damage this line took that its shields absorbed. | 该舰船线所受伤害中由护盾吸收的占比。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00F3 |
| 205 | Share of this line's damage dealt that hit mobile ships. | 该舰船线造成的伤害中命中机动舰船的占比。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00ED |
| 206 | Share of this line's time on the battle planet spent shooting. | 该舰船线在战斗行星上开火时间的占比。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00C9 |
| 207 | Ships | 舰船 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnLabel | 0099 |
| 208 | Ships alive now, and ships lost this battle. | 当前存活舰船数与本场战斗损失舰船数。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0099 |
| 209 | Ships of this line that were destroyed and not revived. | 此舰船线被摧毁且未复活的舰船。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00C3 |
| 210 | Ships of this line that were regenerated or revived after dying.  They aren't counted in Losses. | 该舰船线阵亡后再生或复活的舰船。不计入损失。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0105 |
| 211 | Ships the line brought back after they died. | 该舰船在单位阵亡后将其复活的数量。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0141 |
| 212 | Show a table for hostile ships fighting this fleet | 显示与本舰队交战的敌方舰船表格。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabDescription | 0046 |
| 213 | Shows insights into your fleet's last few battles, trying to identify ship archetypes | 展示舰队最近几场战斗的分析，识别舰船原型。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabDescription | 0052 |
| 214 | Spawners are built using Cordomite. If your Spawners are destroyed, you'll need to invest time and Cordomite into marking them up again.\n\n | 生成器用科博米特建造。若生成器被摧毁，你需要重新投入时间和科博米特为其提升等级。\n\n | Arcen.AIW2.External.ScourgeSpawners::TooltipHandler | 0028 |
| 215 | Spawns Warriors; metal income increases at higher mark levels. Enough Mark 7 Spawners will allow you to produce Subjugators. | 产出勇士；等级越高金属收入越多。拥有足够的 7 级生成器后即可生产征服者。 | Arcen.AIW2.External.Window_ScourgeCommandPopout/bGoToStructure::Handle… | 022A |
| 216 | Stabilizing...\n | 稳定中……\n | Arcen.AIW2.External.MalwareFissureNotifier::MouseoverHandler | 0167 |
| 217 | Still warping in.\n | 仍在曲速入场中。\n | Arcen.AIW2.External.Window_ScourgeCommandPopout/bGoToStructure::Handle… | 0075 |
| 218 | Support | 支援单位 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetTabLabel | 0040 |
| 219 | Tab:  | 标签页：  | Arcen.AIW2.External.Window_FleetMetricsPopout/bTab::HandleMouseover | 001D |
| 220 | Temen Structures: | 特门建筑： | Arcen.AIW2.External.ApkalluResourceIncome::TooltipHandler | 00E0 |
| 221 | Test Chamber | 测试室 | Arcen.AIW2.External.Window_SaveGameMenu::OnOpen | 0022 |
| 222 | The AI will destroy your Flowers if it can.\n\n | AI 会在力所能及的情况下摧毁你的花株。\n\n | Arcen.AIW2.External.ScourgeCorbomite::TooltipHandler | 0064 |
| 223 | The Apkallu have a number of ways to get resources:\n\n | 阿普卡鲁有多种获取资源的途径：\n\n | Arcen.AIW2.External.ApkalluResourceIncome::TooltipHandler | 004D |
| 224 | The Apkallu need resources to rebuild their strength in this galaxy.\n\n | 阿普卡鲁需要资源来在这片银河中重建实力。\n\n | Arcen.AIW2.External.ResourcesOfDeep::TooltipHandler | 0001 |
| 225 | The Apkallu were travelling through the Apsu when the Malware ambushed them. Help them survive and recover their people.\n\n | 阿普卡鲁穿越阿普苏时遭到恶意软件伏击。帮助他们存活并夺回族人。\n\n | Arcen.AIW2.External.AnchorTheApkallu::TooltipHandler | 000B |
| 226 | The available races are: Burlust, Evuck, Thoraxian, Peltian, Neinzul, Spire, Zenith. | 可选种族：布尔鲁斯特、伊武克、托拉克西安、佩尔蒂安、奈因祖尔、尖塔、天顶。 | Arcen.AIW2.External.ScourgeUnlockRaces::TooltipHandler | 00B3 |
| 227 | The battle being recorded now. | 正在记录的本场战斗。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bBattle::HandleMouseover | 004F |
| 228 | The Dark Zenith manage themselves on autopilot, but the Fleets sidebar can allow you to direct their priorities.\n\n | 暗黑天顶自动运转，但你可通过舰队侧边栏指引其优先级。\n\n | Arcen.AIW2.External.DZFleetMenu::TooltipHandler | 002B |
| 229 | The Dyson coalition is made up of four races, each contributing different ships and resources.\n\n | 戴森联盟由四个种族组成，各自提供不同的舰船与资源。\n\n | Arcen.AIW2.External.DysonRaceSpecializations::TooltipHandler | 0001 |
| 230 | The enemy ship type.  Enemy types aren't merged with their variants. | 敌方舰船类型。敌方类型不与其变体合并。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetEnemyColumnDescripti… | 0018 |
| 231 | The first upgrade to a race unlocks Armories and Fortresses, and the second allows Hybrid forms.\n\n | 对某一种族的首次升级解锁军械库与要塞，第二次升级则解锁混合形态。\n\n | Arcen.AIW2.External.ScourgeUnlockRaces::TooltipHandler | 00A7 |
| 232 | The fleet's previous battle. | 舰队上一场战斗。 | Arcen.AIW2.External.Window_FleetMetricsPopout/bBattle::HandleMouseover | 0065 |
| 233 | The fleet's ships this enemy type destroyed.  Ships that were revived afterwards still count. | 该敌方类型摧毁的舰队舰船。事后复活的舰船仍计入。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetEnemyColumnDescripti… | 002A |
| 234 | The Intel Menu and Galaxy Map will help you find good targets. | 情报菜单与星系地图可帮助你寻找优质目标。 | Arcen.AIW2.External.EarlyExpansion::TooltipHandler | 00CE |
| 235 | The kinds of crowd control the line applied. | 该舰船线施加的控场种类。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 011D |
| 236 | The line's effectiveness score: damage, durability, kills, crowd control and support, each as a weighted share of the fleet's total. | 该舰船线的效能得分：伤害、耐久、击杀、控场与支援，各自按加权占比计入舰队总计。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 00A5 |
| 237 | The Malware ambush scattered the Apkallu fleet and seized their Ziggurats.\n\n | 恶意软件伏击冲散了阿普卡鲁舰队，并夺走了他们的金字形神塔。\n\n | Arcen.AIW2.External.RallyScatteredFleet::TooltipHandler | 0001 |
| 238 | The Malware has infested this Guard Post, claiming it for itself. Malware Guard Posts will slowly produce Daemons. | 恶意软件已感染这座守卫哨站并将其占为己有。恶意软件守卫哨站会缓慢产出守护进程。 | Arcen.AIW2.External.MalwareDescriptionAppender::AppendForMalwareOwnedG… | 0023 |
| 239 | The next new Epistyle will be an <color=#a1a1ff>Infrastructure Epistyle</color>: it builds Terminii, defenses and other economic structures, plus some… | 下一座新额枋将是<color=#a1a1ff>基础设施额枋</color>：建造终端、防御工事与其他经济建筑，外加部分实用建筑。 | Arcen.AIW2.External.Window_DZEconomySidebarPopout/bNextRole::HandleMou… | 0035 |
| 240 | The next new Epistyle will be an <color=#a1ffa1>Upgrade Epistyle</color>: it researches ship variants, tiers and permanent income, plus some Utility s… | 下一座新额枋将是<color=#a1ffa1>升级额枋</color>：研究舰船变体、层级与永久收入，外加部分实用建筑。 | Arcen.AIW2.External.Window_DZEconomySidebarPopout/bNextRole::HandleMou… | 003D |
| 241 | The next new Epistyle will be an <color=#ffa1a1>Offense Epistyle</color>: it builds warships, plus some Utility structures. | 下一座新额枋将是<color=#ffa1a1>攻击额枋</color>：建造战舰，外加部分实用建筑。 | Arcen.AIW2.External.Window_DZEconomySidebarPopout/bNextRole::HandleMou… | 002D |
| 242 | The Nexus can be used by the Malware to invade from the Apsu, but the Apkallu can use it in turn to Dive back into the Apsu to aid their allies. | 恶意软件可借枢纽从阿普苏入侵；阿普卡鲁也可反过来借它潜回阿普苏援助盟友。 | Arcen.AIW2.External.MalwareNexusNotifier::MouseoverHandler | 040E |
| 243 | The powerful Nanocaust has invaded the galaxy. Their weapons will flood their targets with Nanobots that will take over the targets. Find the hive and… | 强大的纳米虫群已入侵银河。其武器会用纳米机器人淹没目标并将其占领。找到蜂巢并摧毁它们！ | Arcen.AIW2.External.FightNanocaustInvasion::TooltipHandler | 0001 |
| 244 | The Reapers are a deadly threat that can conquer the galaxy rapidly; do not let them get a foothold! | 收割者是致命威胁，能迅速席卷银河；绝不能让它们站稳脚跟！ | Arcen.AIW2.External.DysonReapers::TooltipHandler | 0037 |
| 245 | The score's nonzero terms; they add up to the Score column. | 得分中非零的各项；它们合计即为得分列。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0153 |
| 246 | The ship line: a ship type, with its variants and the units it spawns merged in. | 舰船线：一种舰船类型，含其变体及其生成的单位。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0093 |
| 247 | The total Strength of enemies killed. | 击杀敌人的总强度。 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetColumnDescription | 0135 |
| 248 | The trade-offs:\n | 取舍：\n | Arcen.AIW2.External.GateRaiding::TooltipHandler | 008C |
| 249 | There are Corrupted Apkallu Ziggurats in the galaxy, but none are visible.\n\n | 银河中存在被腐化的阿普卡鲁金字形神塔，但目前一座都不可见。\n\n | Arcen.AIW2.External.FindZiggurat::TooltipHandler | 0001 |
| 250 | There are currently {0} Clanlings in our territory. | 目前我方领土内有 {0} 名氏族成员。 | Arcen.AIW2.External.MigrantFleetsNotifier::MouseoverHandler | 0368 |
| 251 | There are ravagers on the map! They will ravage planets to deny you their orichalcum, and produce swarms of ships in the process.\n | 地图上出现了蹂躏者！它们会蹂躏行星以夺取奥利哈钢，并在过程中产出成群舰船。\n | Arcen.AIW2.External.PublicRavagerNotifier::MouseoverHandler | 001E |
| 252 | There are some strange radiation readings, let's keep our eyes open. | 检测到一些奇怪的辐射读数，保持警惕。 | Arcen.AIW2.External.AnchorTheApkallu::TooltipHandler | 005C |
| 253 | These are enormous structures out of phase with our reality. There is no way for you to interact with them right now. | 这些是与我们现实错位的巨型建筑。目前你无法与之互动。 | Arcen.AIW2.External.MysteriousZiggurats::TooltipHandler | 0001 |
| 254 | They automatically engage threats without player direction.\n\n | 它们无需玩家指令即可自动迎击威胁。\n\n | Arcen.AIW2.External.ArmadaRangers::TooltipHandler | 001C |
| 255 | This connection hasn't sent its name, expansions and mods yet. | 该连接尚未发送其名称、扩展与模组信息。 | Arcen.AIW2.External.Window_HostWaitingOnJoiners/bDropBase::HandleMouse… | 0024 |
| 256 | This line dealt no damage. | 该舰船线未造成伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::HandleMouseover | 0341 |
| 257 | This line had no listed DPS on the battle planet. | 该舰船线在战斗行星上没有列示秒伤。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::HandleMouseover | 02E8 |
| 258 | This line took no damage. | 该舰船线未承受伤害。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::HandleMouseover | 0397 |
| 259 | This line wasn't on the battle planet during combat. | 此战中该舰船线不在战斗行星上。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tCell::HandleMouseover | 028F |
| 260 | This ship is dispatched to attack the Templar's enemies.  | 该舰船被派去攻击圣殿骑士的敌人。  | Arcen.AIW2.External.TemplarAppender::AddToDescriptionBuffer | 0303 |
| 261 | To fully conclude the current war we need to at the very least limit their influence in our galaxy to the core worlds they claim (and defend with unre… | 要彻底结束当前战争，至少需将他们在我们银河中的影响力压缩到其占据（并不懈防守）的核心世界。 | Arcen.AIW2.External.LiberatePlanets_ExcludeHomeTerritory::TooltipHandl… | 002C |
| 262 | To fully conclude the current war we need to destroy absolutely all of them. Military and not. | 要彻底结束当前战争，必须将其全部摧毁，无论军事单位还是其他。 | Arcen.AIW2.External.ExterminateAll::TooltipHandler | 0033 |
| 263 | To fully conclude the current war we need to destroy all their military, both their attack ships and planetary defenses. | 要彻底结束当前战争，需摧毁其全部军事力量，包括攻击舰船与行星防御。 | Arcen.AIW2.External.ExterminateCombattants::TooltipHandler | 0033 |
| 264 | To fully conclude the current war we need to destroy all their mobile combattants so they can no longer threaten our worlds. | 要彻底结束当前战争，需摧毁其所有机动战斗单位，使其无法再威胁我们的世界。 | Arcen.AIW2.External.ExterminateMobileCombattants::TooltipHandler | 0033 |
| 265 | To fully conclude the current war we need to destroy all their planetary controllers. | 要彻底结束当前战争，需摧毁其所有行星控制者。 | Arcen.AIW2.External.LiberatePlanets::TooltipHandler | 002C |
| 266 | Top targets:  | 首要目标：  | Arcen.AIW2.External.Window_FleetMetricsPopout::AppendTopTargets | 0036 |
| 267 | Transports inbound:  | 入站运输船：  | Arcen.AIW2.External.DarkZenithDescriptionAppender::AddInboundTransport… | 006C |
| 268 | Turn unofficial player mods on or off. | 开启或关闭非官方玩家模组。 | Arcen.AIW2.External.Window_MainMenu/bOpenModsSettings::HandleMouseover | 000B |
| 269 | Tyderian | 泰德 | Arcen.AIW2.External.ArmadaFightTyderian::TooltipHandler | 002B |
| 270 | Tyderian is used for building structures and upgrades. Click here to see information about your Mines. | 泰德用于建造建筑与升级。点击此处查看你的矿场信息。 | Arcen.AIW2.External.Window_ResourceBar/tNecromancerEsssence::HandleMou… | 0065 |
| 271 | Unlock variants with an Upgrade Epistyle. | 通过升级额枋解锁变体。 | Arcen.AIW2.External.DZShipVariants::TooltipHandler | 0109 |
| 272 | Unlocking a race is done via the tech tree, and enables:\n | 通过科技树解锁一个种族，可开启：\n | Arcen.AIW2.External.ScourgeUnlockRaces::TooltipHandler | 0047 |
| 273 | Upgrade every ready structure you can afford, in this order: Spawners, then Armories, Bestiaries and Fortresses, highest mark first in each.\n\n | 按此顺序升级所有负担得起且就绪的建筑：先生成器，再军械库、兽栏与要塞，每类内等级从高到低。\n\n | Arcen.AIW2.External.Window_ScourgeCommandPopout/bUpgradeAll::HandleMou… | 000F |
| 274 | Upgrading a race in the tech window to mark 1 will unlock armories and fortresses for that race, and mark 2 allows hybridization.\n\n | 在科技窗口将某一种族升到 1 级会解锁该种族的军械库与要塞，升到 2 级则允许混合。\n\n | Arcen.AIW2.External.ScourgeArmories::TooltipHandler | 0034 |
| 275 | Waiting for the last upgrade. | 等待最后一项升级。 | Arcen.AIW2.External.Window_ScourgeCommandPopout/bUpgradeAll::HandleMou… | 0026 |
| 276 | Warp Gate | 跃迁门 | Arcen.AIW2.External.GateRaiding::TooltipHandler | 001A |
| 277 | When a Warrior reaches an Armory, it can mark up if the Armory is at a higher mark level than the warrior.\n\n | 勇士抵达军械库时，若军械库等级高于勇士，即可提升等级。\n\n | Arcen.AIW2.External.ScourgeArmories::TooltipHandler | 001C |
| 278 | Will you aid the Apkallu and fight back against the Malware? | 你是否愿意援助阿普卡鲁，反击恶意软件？ | Arcen.AIW2.External.BuildDestabilizer::TooltipHandler | 002D |
| 279 | With two Ziggurats recovered, the Apkallu have gained some insight into the Malware. They are suppressing the AI's security subroutines, allowing them… | 夺回两座金字形神塔后，阿普卡鲁对恶意软件有了一定了解。它们正在压制 AI 的安全子程序，使其得以腐蚀并改造 AI。\n\n | Arcen.AIW2.External.UncoverInvasion::TooltipHandler | 0001 |
| 280 | Without Full Territory.  | 无完整领土。  | Arcen.AIW2.External.ArchitraveIncomeModifier::ToString | 0053 |
| 281 | You can also destroy a warp gate by Hacking it. | 你也可以通过入侵来摧毁跃迁门。 | Arcen.AIW2.External.GateRaiding::TooltipHandler | 00C4 |
| 282 | You can also Hack a vein for a larger reward (but sometimes this will trigger a battle!):\n | 你也可以入侵矿脉获取更丰厚奖励（但有时会触发一场战斗！）：\n | Arcen.AIW2.External.ArmadaFightTyderian::TooltipHandler | 0046 |
| 283 | You can change the form of this Flagship by spending Lapis. New forms can be unlocked from Malware Fissure Breaches. | 你可消耗拉庇斯改变这艘旗舰的形态。新形态可通过突破恶意软件裂隙解锁。 | Arcen.AIW2.External.ApkalluMobileFleetBaseInfo::Arcen.AIW2.External.IF… | 0001 |
| 284 | You can dismantle Strongholds via the hacking menu to recover some resources and respec your composition. | 你可通过入侵菜单拆除据点，回收部分资源并重整配装。 | Arcen.AIW2.External.DysonRaceSpecializations::TooltipHandler | 00F6 |
| 285 | You can look at the galaxy map or the Intel screen to find good targets. | 你可以查看星系地图或情报界面来寻找优质目标。 | Arcen.AIW2.External.NeedFlagships::TooltipHandler | 0026 |
| 286 | You can upgrade your Apkallu flagships with Lapis to make them more powerful. | 你可用拉庇斯升级阿普卡鲁旗舰，使其更强大。 | Arcen.AIW2.External.UpgradeFlagship::TooltipHandler | 0001 |
| 287 | You have reached the cap of epistyles per-planet for this planet. This may include constructors en route to the planet to build an epistyle. | 本行星已达到每行星额枋数量上限。这可能包括正在前往该行星建造额枋的建造者。 | Arcen.AIW2.External.Window_DZEconomySidebarPopout::ShowEpistylePlanetT… | 004F |
| 288 | You must explore further to find them. | 你必须进一步探索才能找到它们。 | Arcen.AIW2.External.FindZiggurat::TooltipHandler | 000D |
| 289 | You should find and reclaim it! | 你应当找到并夺回它！ | Arcen.AIW2.External.ReclaimDepths::TooltipHandler | 0019 |
| 290 | You should make sure to heavily defend such planets since they are more likely to be attacked. | 这类行星更易遭到攻击，务必严加防守。 | Arcen.AIW2.External.DefendFromWaves::TooltipHandler | 003F |
| 291 | You upgrade your structures with hacking. | 你通过入侵来升级建筑。 | Arcen.AIW2.External.ScourgeSpawners::TooltipHandler | 0059 |
| 292 | \n\nThey are out there somewhere, but you don't know where or even how many there are.  | \n\n它们就在某处，但你不知道具体位置，甚至不知道有多少。  | Arcen.AIW2.External.KingObjectivesGenerator::AppendFindOverlordText | 0026 |
| 293 | \nShips lost to enemy type:\n | \n按敌方类型统计损失舰船：\n | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendEnemyMetricsCompact | 03EB |
| 294 | <color=#66ff66>Firing:</color> how much of the battle it spent shooting.\n | <color=#66ff66>开火：</color>它在战斗中开火的时长占比。\n | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendNoMetricsYetExplanatio… | 0019 |
| 295 | <color=#aa88ff>Pinned:</color> share of the fleet's damage that landed on enemies this line was holding in place.\n | <color=#aa88ff>牵制：</color>舰队伤害中命中被该舰船线牵制住的敌人的占比。\n | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendNoMetricsYetExplanatio… | 0049 |
| 296 | <color=#cc99ff>CC impact:</color> damage the fleet avoided because this line shut down enemy weapons. Estimated from the enemies' listed DPS.\n | <color=#cc99ff>控场效果：</color>因该舰船线瘫痪敌方武器而为舰队避免的伤害。按敌人列示秒伤估算。\n | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendNoMetricsYetExplanatio… | 003D |
| 297 | <size=80%>How to read a line:\n | <size=80%>如何解读一条舰船线：\n | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendNoMetricsYetExplanatio… | 000D |
| 298 | A Lamassu takes its shape from a Body structure in its Ziggurat's sockets. | 拉玛苏从其金字形神塔插槽中的躯体结构取得形态。 | Arcen.AIW2.External.ApkalluMobileFleetBaseInfo::Arcen.AIW2.External.IF… | 0008 |
| 299 | CC impact: | 控场效果： | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 07BE |
| 300 | Dmg enabled: | 伤害生效： | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 098D |
| 301 | Essence by Destruction  | 通过摧毁获取精华  | Arcen.AIW2.External.ResourceObjectivesGenerator::GenerateAcquireEssenc… | 008F |
| 302 | HaP by Destruction  | 通过摧毁获取入侵点数  | Arcen.AIW2.External.ResourceObjectivesGenerator::GenerateAcquireHackin… | 007F |
| 303 | Healing done:  | 治疗量：  | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 0AAC |
| 304 | Hold fire: | 停火： | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendCombatPresenceLine | 009C |
| 305 | Hunter Fleet | 猎手舰队 | Arcen.AIW2.External.InstigatorEffectData::GetHoverText | 00DB |
| 306 | Lifesteal:  | 生命窃取：  | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 0BB4 |
| 307 | Losses:  | 损失：  | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 0F1F |
| 308 | Nanocausted:  | 纳米化：  | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 0CB7 |
| 309 | Necromanced:  | 死灵化：  | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 0C7C |
| 310 | No enemy engagement data for this battle yet.\n | 本场战斗尚无敌方交战数据。\n | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendEnemyMetricsCompact | 0587 |
| 311 | No flagship forms available. Breach Malware Fissures to unlock forms. | 无可用旗舰形态。突破恶意软件裂隙以解锁形态。 | Arcen.AIW2.External.ApkalluMobileFleetBaseInfo::Arcen.AIW2.External.IF… | 000E |
| 312 | Science by Destruction  | 通过摧毁获取科技  | Arcen.AIW2.External.ResourceObjectivesGenerator::GenerateAcquireScienc… | 007F |
| 313 | Shield Bypass:  | 穿盾：  | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 0641 |
| 314 | Spawned lost:  | 生成后损失：  | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 101A |
| 315 | Templar Rift | 圣殿骑士裂隙 | Arcen.AIW2.External.EntityText::ShowContents | 00B1 |
| 316 | Warden Fleet | 守卫舰队 | Arcen.AIW2.External.InstigatorEffectData::GetHoverText | 00ED |
| 317 | Zombified:  | 亡灵化：  | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendMetricsLine | 0C41 |
| 318 | Exo/Raid Engine: Spawns waves and exo strikes | 星系外/突袭引擎：生成波次与星系外打击 | Arcen.AIW2.External.EntityAttrText::Write | 176F |
| 319 | Exo-Raid Engine: | 星系外-突袭引擎： | Arcen.AIW2.External.EntityAttrText::Write | 1780 |
| 320 | Exo Engine: | 星系外引擎： | Arcen.AIW2.External.EntityAttrText::Write | 17B1 |
| 321 | Raid Engine: | 突袭引擎： | Arcen.AIW2.External.EntityAttrText::Write | 17D0 |
| 322 | Recon | 侦察 | Arcen.AIW2.External.EntityAttrText::Write | 1B93 |
| 323 | : Watches all planets within  | : 监视  | Arcen.AIW2.External.EntityAttrText::Write | 1B9F |
| 324 |  original speed. |  原始速度。 | Arcen.AIW2.External.EntityAttrText::Write | 1E9A |
| 325 | Electrotoxic | 电毒 | Arcen.AIW2.External.EntityAttrText::Write | 208C |
| 326 | Hardened | 硬化 | Arcen.AIW2.External.EntityAttrText::Write | 2237 |
| 327 | Attritioner | 消耗器 | Arcen.AIW2.External.EntityAttrText::Write | 2453 |
| 328 | Harmonic | 和谐 | Arcen.AIW2.External.EntityAttrText::Write | 26C5 |
| 329 | If none remain in the  | 若在  | Arcen.AIW2.External.EntityAttrText::Write | 3286 |
| 330 | Galaxy  | 银河  | Arcen.AIW2.External.EntityAttrText::Write | 3290 |
| 331 | If the last  | 若最后  | Arcen.AIW2.External.EntityAttrText::Write | 32DE |
| 332 | are destroyed  | 被摧毁时，  | Arcen.AIW2.External.EntityAttrText::Write | 330A |
| 333 | Hackable | 可入侵 | Arcen.AIW2.External.EntityAttrText::Write | 36DC |
| 334 | 1 of  | 1/ | Arcen.AIW2.External.EntityAttrText::Write | 3818 |
| 335 | Phase-Warp | 相位跃迁 | Arcen.AIW2.External.EntityAttrText::Write | 422D |
| 336 |  after creation. |  生成之后。 | Arcen.AIW2.External.EntityAttrText::Write | 43D6 |
| 337 | When controlled by a  | 当由  | Arcen.AIW2.External.EntityAttrText::Write | 4B37 |
| 338 | Incoming Damage Expected:  | 预计来袭伤害：  | Arcen.AIW2.External.EntityAttrText::Write | 5BA8 |
| 339 |  (Death Is Expected) |  （预期死亡） | Arcen.AIW2.External.EntityAttrText::Write | 5BC7 |
| 340 | Incoming Shots:  | 来袭射击：  | Arcen.AIW2.External.EntityAttrText::Write | 5C11 |
| 341 | Apostate Bodyguard(s) | 背教者护卫（多艘） | Arcen.AIW2.External.Extensions::AddTypeGrantingInvul | 005A |
| 342 | : Deals  | : 造成  | Arcen.AIW2.External.SystemText::Write | 2AFB |
| 343 | Cloaking | 隐形 | Arcen.AIW2.External.SystemText::Write | 306C |
| 344 |  This is the centerpiece of  |  本舰为  | Arcen.AIW2.External.FleetText::Write | 06AF |
| 345 | Part of an Exostrike against  | 隶属于星系外打击，进攻  | Arcen.AIW2.External.EntityTextWriter::Write | 2202 |
| 346 |  Lasts Until Dist:</color>  |  持续至距离：</color>  | Arcen.AIW2.External.EntityTextWriter::Write | 2442 |
| 347 | Construct Fleet | 舰队建造 | Arcen.AIW2.External.EntityTextWriter::WriteSupportMetalFlows | 00D5 |
| 348 | Construction | 协助建造 | Arcen.AIW2.External.EntityTextWriter::WriteSupportMetalFlows | 017F |
| 349 | Factory Construction | 协助工厂建造 | Arcen.AIW2.External.EntityTextWriter::WriteSupportMetalFlows | 0235 |
| 350 | Claim Neutrals | 认领中立单位 | Arcen.AIW2.External.EntityTextWriter::WriteSupportMetalFlows | 02EA |
| 351 | Rebuild Remains | 重建残骸 | Arcen.AIW2.External.EntityTextWriter::WriteSupportMetalFlows | 039F |
| 352 |  for the first 5 seconds after going through a wormhole or spawning   |  在通过虫洞或生成后的最初 5 秒内   | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_GetTextForEntity | 5051 |
| 353 |  hops.   |  跳。   | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_GetTextForEntity | 547E |
| 354 |  hop.   |  跳。   | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_GetTextForEntity | 548C |
| 355 | The number of turrets and other defensive options added by  | 由 所增加的炮塔及其他防御设施数量  | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_GetTextForEntity | 55D3 |
| 356 | This ship will leave the threatfleet and join the Hunters after  | 本舰将在  | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_GetTextForEntity | 8509 |
| 357 | Decollision Detour To:  | 去碰撞绕行目标：  | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_GetTextForEntity | A5B0 |
| 358 | Drags an enemy into the Apsu for  | 将敌人拉入阿普苏，持续  | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_WriteSystemInfo | 073B |
| 359 | s when it strikes the hull of a target with no personal shields left that uses less than  | 秒；击中已无个人护盾、能量消耗低于 的目标船体时  | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_WriteSystemInfo | 0751 |
| 360 | s when it strikes a target that uses less than  | 秒；击中能量消耗低于 的目标时  | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_WriteSystemInfo | 0840 |
| 361 |  out of  |  /  | Arcen.AIW2.External.FullscreenResolutionDropdownFiller::GetCurrentValu… | 0086 |
| 362 |  required |  所需 | Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo::_GetTextFor… | 5CAD |
| 363 |  present |  在场 | Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo::_GetTextFor… | 5CDC |
| 364 |  AIP</color>.   |  AIP</color>。   | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_GetTextForEntity | 6DB8 |
| 365 |  against  |  对抗  | Arcen.AIW2.External.AISubFactionCoreDataRoot::DoSingleBudgetLoopIterat… | 00E9 |
| 366 | : players | : 玩家 | Arcen.AIW2.External.Window_InGameHoverEntityInfo::_GetTextForEntity | 8366 |
| 367 |  away from this ship |  距离本舰 | Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo::WriteDamage… | 09B5 |
| 368 | : We will see current data unless the AI reconquers this planet.  | ：除非 AI 重新占领这颗行星，否则我们将看到最新数据。  | Arcen.AIW2.External.Window_InGameHoverPlanetInfo/bPanel::GetTextToRend… | 060E |
| 369 | \nCapturing cost:  | \n占领成本：  | Arcen.AIW2.External.Window_InGameHoverPlanetInfo/bPanel::GetTextToRend… | 07AC |
| 370 |  AIP</b>. |  AIP</b>。 | Arcen.AIW2.External.Window_InGameHoverPlanetInfo/bPanel::GetTextToRend… | 07DB |
| 371 | %.</size> | %。</size> | Arcen.AIW2.External.Window_InGameHoverPlanetInfo/bPanel::GetTextToRend… | 087A |
| 372 |  From Adjacency To Player World) |  与玩家世界相邻加成) | Arcen.AIW2.External.Window_InGameHoverPlanetInfo/bPanel::GetTextToRend… | 1293 |
| 373 | \nHumans Last Owned This Planet:  | \n人类最后占领此行星：  | Arcen.AIW2.External.Window_InGameHoverPlanetInfo/bPanel::GetTextToRend… | 1904 |
| 374 |  seconds) |  秒) | Arcen.AIW2.External.EntitySimLogicImplementation_BaseInfo::ReevaluateU… | 09DB |
| 375 | \n<b>Top consumers:</b>\n | \n<b>主要消耗者：</b>\n | Arcen.AIW2.External.ArcenExternalUIUtilities::GetEnergyTooltip | 003E |
| 376 | \nGoing below  | \n能量低于  | Arcen.AIW2.External.ArcenExternalUIUtilities::GetEnergyTooltip | 02AE |
| 377 |  seconds to come back online. |  秒后才能重新上线。 | Arcen.AIW2.External.ArcenExternalUIUtilities::GetEnergyTooltip | 0303 |
| 378 | \n\n<size=80%><color=#999999>Left click: Show detailed breakdown\nRight click: Show text breakdown</color></size> | \n\n<size=80%><color=#999999>左键：显示详细分类\n右键：显示文字明细</color></size> | Arcen.AIW2.External.ArcenExternalUIUtilities::GetEnergyTooltip | 0315 |
| 379 | /sec</color> in times of need)</b> | /秒</color>，应急时）</b> | Arcen.AIW2.External.Window_ResourceBar/tMetal::HandleMouseover | 01C5 |
| 380 | <color=#999999>This fleet hasn't fought a battle on its current planet yet. Moving the flagship to a different planet starts a new battle there and re… | <color=#999999>本舰队尚未在当前星球上打过仗。把旗舰移动到其他星球后，会在那里开启新的战斗并重置这些数据。</color>\n | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendNoMetricsYetExplanatio… | 0061 |
| 381 | \n<color=#999999>You can see a detailed version in the Fleets sidebar.</color>\n | \n<color=#999999>你可以在「舰队」侧栏里查看详细版本。</color>\n | Arcen.AIW2.External.FleetMetricsBaseInfo::AppendNoMetricsYetExplanatio… | 006D |
| 382 | </color> for fleet metrics.</color>\n | </color> 查看舰队指标。</color>\n | Arcen.AIW2.External.Window_InGameSidebarFleets/btnFleet::HandleMouseov… | 0124 |
| 383 | </color> for enemy ship metrics.</color>\n | </color> 查看敌方舰船指标。</color>\n | Arcen.AIW2.External.Window_InGameSidebarFleets/btnFleet::HandleMouseov… | 0153 |
| 384 | </color> for full verbose fleet metrics.</color>\n | </color> 查看完整详细的舰队指标。</color>\n | Arcen.AIW2.External.Window_InGameSidebarFleets/btnFleet::HandleMouseov… | 018F |
| 385 | \nTotal strength increase of all  | \n所有 | Arcen.AIW2.External.Window_FleetManagementSidebarPopout/bFleetScienceL… | 02BA |
| 386 | \nTotal strength decrease of all  | \n所有 | Arcen.AIW2.External.Window_FleetManagementSidebarPopout/bFleetScienceL… | 02C1 |
| 387 | <size=125%>Threat in the galaxy:  | <size=125%>银河内威胁： | Arcen.AIW2.External.Window_ThreatPopout/tHeaderSummary::GetTextToShowF… | 0007 |
| 388 | <size=90%><color=#888888>Not Threat:</color>   | <size=90%><color=#888888>非威胁：</color>   | Arcen.AIW2.External.Window_ThreatPopout/tHeaderSummary::GetTextToShowF… | 0063 |
| 389 | <b>Visible, by Planet</b> | <b>按星球查看可见威胁</b> | Arcen.AIW2.External.Window_ThreatPopout/tSectionHeader::GetTextToShowF… | 0001 |
| 390 |   <size=85%>(click a planet to go there)</size> |   <size=85%>（点击星球即可前往）</size> | Arcen.AIW2.External.Window_ThreatPopout/tSectionHeader::GetTextToShowF… | 0010 |
| 391 | <i>Not visible</i> | <i>不可见</i> | Arcen.AIW2.External.Window_ThreatPopout/tRowLabel::GetTextToShowFromVo… | 0032 |
| 392 | <i>By tapping into AI communications channels, and combining that with what our sensors can pick up, here's what the intelligence department thinks th… | <i>通过监听 AI 的通信信道，并结合我方传感器能探测到的信息，情报部门对 AI 的能力做出了如下判断。</i> | Arcen.AIW2.External.Window_ThreatPopout/tIntelLore::GetTextToShowFromV… | 0001 |
| 393 | ● steady | ● 稳定 | Arcen.AIW2.External.ThreatUISnapshot::AddTrend | 006A |
| 394 | <b>Threat</b> | <b>威胁</b> | Arcen.AIW2.External.Window_ThreatPopout/tHeaderText::GetTextToShowFrom… | 0001 |
| 395 | King Unit | 王者单位 | Arcen.AIW2.External.FleetCategoryPurposeExtensionMethods::GetShortDisp… | 0056 |
| 396 | <color=#ffd700>King Unit:</color>  | <color=#ffd700>王者单位：</color>  | Arcen.AIW2.External.Window_TechRefunds::PopulateFreeFormControls | 0215 |
| 397 | Scope: | 范围： | Arcen.AIW2.External.Window_FleetMetricsPopout/tScopeLabel::GetTextToSh… | 0001 |
| 398 | Battle: | 战斗： | Arcen.AIW2.External.Window_FleetMetricsPopout/tBattleLabel::GetTextToS… | 0001 |
| 399 | Battle  | 战斗  | Arcen.AIW2.External.Window_FleetMetricsPopout/tSummary::HandleMouseove… | 00A4 |
| 400 | This fleet | 本舰队 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetScopeLabel | 0009 |
| 401 | All fleets here | 此处所有舰队 | Arcen.AIW2.External.Window_FleetMetricsPopout::GetScopeLabel | 000F |
| 402 | the fleet's previous battle | 该舰队的上一场战斗 | Arcen.AIW2.External.Window_FleetMetricsPopout/tSummary::HandleMouseove… | 00D0 |
| 403 | an earlier battle of the fleet's | 该舰队更早的一场战斗 | Arcen.AIW2.External.Window_FleetMetricsPopout/tSummary::HandleMouseove… | 00C9 |
| 404 | Metal income would go from  | 金属收入将从  | Arcen.AIW2.External.ShipListerUtils::WriteTotalResourceDeltaForTechUpg… | 007C |
| 405 | Energy production would go from  | 能量产出将从  | Arcen.AIW2.External.ShipListerUtils::WriteTotalResourceDeltaForTechUpg… | 00FD |
| 406 |  per second. |  /秒。 | Arcen.AIW2.External.ShipListerUtils::WriteTotalResourceDeltaForTechUpg… | 00BE |
| 407 | A fleet's battle lasts from when its flagship arrived on a new planet (or from its first combat after more than a minute without any combat or repairi… | 一场战斗从旗舰抵达新星球开始计算（或从它停火、停修超过一分钟后的首次交火开始）。\n\n承受指舰队实际吃下的伤害。规避指它的控制效果压制掉的伤害，按敌方标称 DPS 估算；百分比是它在「承受＋规避」中的占比。 | Arcen.AIW2.External.Window_FleetMetricsPopout/tSummary::HandleMouseove… | 00EE |

### 深处理 AIWarExternalDeepProcessingCode（DLLBin + IL 补丁）

本次新增/改写译文 **98** 条（来源：manual_zh.AIWarExternalDeepProcessingCode.tsv）。

| # | 原文 | 译文 | 类型::方法 | IL 偏移 |
|---|---|---|---|---|
| 1 |  spawning on   |  在   | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewUnitFromDepot | 00C3 |
| 2 | . In  | 。再过  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe | 02A1 |
| 3 |  and traveling to a depot on <color=#dd44dd> | ，正前往位于 <color=#dd44dd> | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 014B |
| 4 |  and traveling to a depot somewhere in the galaxy | ，正前往银河系某处的站点 | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 01B7 |
| 5 |  and will travel between  | ，将往返于  | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::CreateSpireRelicTrai… | 0155 |
| 6 |  from the galactic warp network, making it Nomadic. |  脱离星系跃迁网络，变为游牧状态。 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 0383 |
| 7 |  has built the following to complete a Mission:  |  已建造以下单位以完成任务：  | Arcen.AIW2.External.ScourgeFactionDeepInfo::HandleBuilderActions_OnMai… | 013E |
| 8 |  has dealt with  |  已处置  | Arcen.AIW2.External.FireteamUtility::SortTargets | 01ED |
| 9 |  has spawned on  |  已生成于  | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::CreateSpireRelicTrai… | 0122 |
| 10 |  has succumbed to the Fimbulwinter. |  已屈服于芬布尔之冬。 | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::HandleFimbulwinter | 026A |
| 11 |  seconds a Miner will appear on the planet |  秒后，一座天顶矿工将在此星球出现 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe | 023F |
| 12 |  seconds the Miner eat the planet |  秒后，天顶矿工将吞噬此星球 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessar… | 0249 |
| 13 |  seconds the Miner will eat the planet |  秒后，天顶矿工将吞噬此星球 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessar… | 02C0 |
| 14 |  spawning somewhere in the galaxy and travelling to a depot on  |  在银河系某处生成，正前往位于  | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 01FD |
| 15 |  spawning somewhere in the galaxy and travelling to a depot somewhere in the galaxy |  在银河系某处生成，正前往银河系某处的站点 | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrain | 0228 |
| 16 |  various destinations until going to the AI Homeworld. |  等多个目的地，直至抵达 AI 母星。 | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::CreateSpireRelicTrai… | 0170 |
| 17 | , destroying most of the available resources. | ，摧毁了此处大部分可用资源。 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 0224 |
| 18 | </color> forces on  | </color> 势力，位于  | Arcen.AIW2.External.ElderlingsFactionDeepInfo::JoinAlliesIfNecessary | 0239 |
| 19 | </color> invasion on  | </color> 入侵，位于  | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::JoinFriendlyPlanet | 007A |
| 20 | >Astro Train Depot</color> spawning on   | >星际列车站点</color> 在生成 | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrainDepot | 0053 |
| 21 | >Astro Train Depot</color> spawning somewhere in the galaxy | >星际列车站点</color> 在银河系某处生成 | Arcen.AIW2.External.AstroTrainsFactionDeepInfo::SpawnNewTrainDepot | 008C |
| 22 | A new city can't be built on  | 无法在  | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::ConvertRelicIntoCity | 009F |
| 23 | Allied Scourge</color> Nemesis is spawning in the galaxy! | 盟友天灾</color> 复仇女神正在银河系中生成！ | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::HandleNemesisSpawnin… | 018A |
| 24 | Allied Scourge</color> Subjugator has spawned in the galaxy! | 盟友天灾</color> 征服者已在银河系中出现！ | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::HandleSubjugatorSpaw… | 02F0 |
| 25 | Architrave</color> has conquered  | 拱心石</color> 已占领  | Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::ProduceSpawners | 0343 |
| 26 | CPA Bunker</color> spawning on  | CPA 地堡</color> 在生成 | Arcen.AIW2.External.AISentinelsFactionDeepInfo::SpawnCPABunkersIfNeces… | 00F1 |
| 27 | CPA Bunker</color> spawning somewhere in the galaxy | CPA 地堡</color> 在银河系某处生成 | Arcen.AIW2.External.AISentinelsFactionDeepInfo::SpawnCPABunkersIfNeces… | 0120 |
| 28 | Chromatic Horror</color> on  | 多彩恐惧</color> 位于  | Arcen.AIW2.External.ChromaticHorrorFactionDeepInfo::DoOnFirstSightingO… | 0034 |
| 29 | Commander, we've sighted a  | 指挥官，我们发现了一处  | Arcen.AIW2.External.ChromaticHorrorFactionDeepInfo::DoOnFirstSightingO… | 0029 |
| 30 | Commander, we've spotted the Nanocaust | 指挥官，我们已发现纳米浩劫 | Arcen.AIW2.External.NanocaustFactionDeepInfo::DoOnFirstSightingOfFacti… | 0033 |
| 31 | Dark Spire Locus</color> spawning on  | 黑暗尖塔位点</color> 在生成 | Arcen.AIW2.External.DarkSpireFactionDeepInfo::TryToSpawnNewLocus | 04A6 |
| 32 | Dark Spire Locus</color> spawning somewhere in the galaxy | 黑暗尖塔位点</color> 在银河系某处生成 | Arcen.AIW2.External.DarkSpireFactionDeepInfo::TryToSpawnNewLocus | 04D6 |
| 33 | Dark Zenith</color> have joined the  | 黑暗泽尼斯</color> 已加入  | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::JoinAlliesIfNecessa… | 011D |
| 34 | Dyson Antagonizer spawning on   | 戴森激怒者在生成 | Arcen.AIW2.External.SphereFactionDeepInfo::SpawnAntagonizer | 0109 |
| 35 | Dyson Antagonizer spawning somewhere in the galaxy | 戴森激怒者在银河系某处生成 | Arcen.AIW2.External.SphereFactionDeepInfo::SpawnAntagonizer | 012D |
| 36 | Elderlings</color> have appeared on  | 长者</color> 已出现在  | Arcen.AIW2.External.ElderlingsFactionDeepInfo::JoinAlliesIfNecessary | 0268 |
| 37 | Elderlings</color> have joined the  | 长者</color> 已加入  | Arcen.AIW2.External.ElderlingsFactionDeepInfo::JoinAlliesIfNecessary | 021D |
| 38 | Instigator Base scanning is increasing AIP by  | 教唆者基地扫描使 AIP 增加  | Arcen.AIW2.External.InstigatorFactionDeepInfo::DoInstigatorEffect_AsPa… | 0333 |
| 39 | Instigator Base</color> spawning on  | 教唆者基地</color> 在生成 | Arcen.AIW2.External.InstigatorFactionDeepInfo::SpawnInstigatorBase_Ret… | 00C9 |
| 40 | Instigator Base</color> spawning somewhere in the galaxy | 教唆者基地</color> 在银河系某处生成 | Arcen.AIW2.External.InstigatorFactionDeepInfo::SpawnInstigatorBase_Ret… | 00F8 |
| 41 | Macrophage</color> Telium spawned on  | 巨噬细胞</color> 泰利姆已在生成 | Arcen.AIW2.External.MacrophageFactionDeepInfoBase::SpawnTeliumOnPlanet | 00C3 |
| 42 | My leige, your vassal  | 我的君主，你的附庸  | Arcen.AIW2.External.FireteamUtility::RemoveCompletedMissions | 0286 |
| 43 | Sappers</color> have joined the  | 工兵</color> 已加入  | Arcen.AIW2.External.SappersFactionDeepInfo::JoinAlliesIfNecessary | 0207 |
| 44 | Scourge</color> Nemesis is spawning in the galaxy! | 天灾</color> 复仇女神正在银河系中生成！ | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::HandleNemesisSpawnin… | 01AE |
| 45 | Scourge</color> Subjugator has spawned in the galaxy! | 天灾</color> 征服者已在银河系中出现！ | Arcen.AIW2.External.ScourgeVassalFactionDeepInfo::HandleSubjugatorSpaw… | 0323 |
| 46 | Templar</color> are launching a hacking response wave with <color=#ff0000> | 圣殿骑士</color> 正发动黑客反击波，派遣 <color=#ff0000> | Arcen.AIW2.External.TemplarFactionDeepInfo::ReactToHackingStep_AsPartO… | 01A0 |
| 47 | Templar</color> are now defending a newly opened rift on  | 圣殿骑士</color> 正在防守一处新开启的裂隙，位于  | Arcen.AIW2.External.TemplarFactionDeepInfo::SpawnRift | 0203 |
| 48 | The AI and Reapers are allying against you | AI 与收割者正结盟对抗你 | Arcen.AIW2.External.DysonSidekickFactionDeepInfo::HandleSpheres | 0256 |
| 49 | Wormhole Invasion detected on  | 侦测到虫洞入侵，位于  | Arcen.AIW2.External.AISentinelsFactionDeepInfo::TryToSpendBudget_Wormh… | 022A |
| 50 | Zenith Architrave</color> has conquered  | 天顶拱心石</color> 已占领  | Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::ProduceSpawners | 069B |
| 51 | Zenith Architrave</color> has resumed its truce with you. | 天顶拱心石</color> 已恢复与你的休战。 | Arcen.AIW2.External.ZenithArchitraveFactionDeepInfo::HandleJournalEntr… | 0242 |
| 52 | Zenith Miner</color> Golem has appeared on  | 天顶矿工</color> 魔像已出现在  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessar… | 0298 |
| 53 | Zenith Miner</color> Golem has appeared somewhere in the galaxy. In  | 天顶矿工</color> 魔像已在银河系某处出现。再过  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnMinersIfNecessar… | 0232 |
| 54 | Zenith Miner</color> has eaten  | 天顶矿工</color> 已吞噬  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 00E7 |
| 55 | Zenith Miner</color> has permanently slowed all ships on   | 天顶矿工</color> 已永久减速星球上的所有舰船 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 018F |
| 56 | Zenith Miner</color> has permanently sped up all ships on   | 天顶矿工</color> 已永久加速星球上的所有舰船 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 02F1 |
| 57 | Zenith Miner</color> has ravaged   | 天顶矿工</color> 蹂躏了  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 0213 |
| 58 | Zenith Miner</color> has unmoored  | 天顶矿工</color> 已使脱离 | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::DoMinerEffects | 0372 |
| 59 | Zenith Miner</color> probe has appeared on  | 天顶矿工</color> 探测器已出现在  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe | 028F |
| 60 | Zenith Miner</color> probe has appeared somewhere in the galaxy. In  | 天顶矿工</color> 探测器已在银河系某处出现。再过  | Arcen.AIW2.External.ZenithMinersFactionDeepInfo::SpawnProbe | 0228 |
| 61 | a nearby planet | 一颗附近的星球 | Arcen.AIW2.External.SpireSidekickFactionDeepInfo::CreateSpireRelicTrai… | 0148 |
| 62 | Lesser Pilgrim:  | 次级朝圣者：  | Arcen.AIW2.External.ApkalluFactionDeepInfo::HandlePilgrimsSim | 02D9 |
| 63 |  are attacking friendly planet  |  正在攻击友方星球  | Arcen.AIW2.External.MarauderFactionDeepInfo::GenerateLogMessageForPlay… | 0130 |
| 64 |  attacking  |  正在攻击  | Arcen.AIW2.External.MarauderFactionDeepInfo::GenerateLogMessageForPlay… | 01CC |
| 65 |  attacking neutral planet  |  正在攻击中立星球  | Arcen.AIW2.External.MarauderFactionDeepInfo::GenerateLogMessageForPlay… | 0283 |
| 66 | Dark Zenith Empire Overview | 暗天顶帝国概览 | Arcen.AIW2.External.DarkZenithFactionDeepInfoRoot::ShowEmpireOverviewP… | 0041 |
| 67 | Commander, we've made first contact with a giant  | 指挥官，我们首次接触到一只巨型  | Arcen.AIW2.External.DevourerFactionDeepInfo::DoOnFirstSightingOfFactio… | 0029 |
| 68 | Devourer Golem</color> on  | 吞噬者魔像</color> 位于  | Arcen.AIW2.External.DevourerFactionDeepInfo::DoOnFirstSightingOfFactio… | 0034 |
| 69 | Insufficient  | 缺少  | Arcen.AIW2.External.GameCommand_BuildStronghold::Execute | 019D |
| 70 | ; you need  | ；你需要  | Arcen.AIW2.External.GameCommand_BuildStronghold::Execute | 01AF |
| 71 | Insufficient Lapis; you need  | 拉庇斯不足；你需要 | Arcen.AIW2.External.GameCommand_TransformApkalluFlagship::Execute | 0276 |
| 72 | Not enough Cordomite for  | 科博米特不足，无法进行  | Arcen.AIW2.External.GameCommand_TransformScourgeStructure::DoScourgeCo… | 01B7 |
| 73 |  upgrade |  次升级 | Arcen.AIW2.External.GameCommand_TransformScourgeStructure::DoScourgeCo… | 01C9 |
| 74 | The planet is controlled by an enemy -- you can't place the  | 该星球由敌人控制——你无法在此放置  | Arcen.AIW2.External.GameCommand_BuildDuru::Execute | 012C |
| 75 |  here! |  ！ | Arcen.AIW2.External.GameCommand_BuildDuru::Execute | 0137 |
| 76 | You are at the galaxy cap for  | 已达  | Arcen.AIW2.External.GameCommand_BuildNecropolis::Execute | 0247 |
| 77 | You can't Drill a planet with a Stronghold or Sphere. | 你不能在拥有要塞或球体的星球上钻探。 | Arcen.AIW2.External.GameCommand_BuildDrill::Execute | 017B |
| 78 | You cannot already have a fortress on  | 你在此处已经有一座要塞，位于  | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 0222 |
| 79 | You cannot already have a spawner on  | 你在此处已经有一座繁殖场，位于  | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 059E |
| 80 | You cannot already have an armory on  | 你在此处已经有一座军械库，位于  | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 05CC |
| 81 | You cannot already have a bestiary on  | 你在此处已经有一座兽栏，位于  | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 05FB |
| 82 | You do not have enough Cordomite. | 你的科博米特不足。 | Arcen.AIW2.External.GameCommand_BuildScourgeStructure::Execute | 0631 |
| 83 | You must have a <color=#a1ffa1>Zenith Stronghold</color> to build a Planetary Drill. You also can't Drill a planet with a Stronghold or Sphere. | 你必须拥有一座<color=#a1ffa1>天顶要塞</color>才能建造行星钻机。你也不能在拥有要塞或球体的星球上钻探。 | Arcen.AIW2.External.GameCommand_BuildDrill::Execute | 0164 |
| 84 | A Nadir Base has spawned in the galaxy | 一座天底基地已在银河系中生成。 | Arcen.AIW2.External.NadirManager::TickDarkZenithSidekickDirector | 0282 |
| 85 | A new Orichalcum Planetoid is appearing on  | 一颗新的奥利哈钢小行星正在  | Arcen.AIW2.External.ReapersFactionDeepInfo::HandlePlanetoids | 00EA |
| 86 | The AI is now drilling the Orichalcum Planetoid on  | AI 正在钻探  | Arcen.AIW2.External.ReapersFactionDeepInfo::SpawnAIPlanetoidDrills | 0127 |
| 87 | The Anti-Dark Spire Coalition has succeeded in blowing up a Vengeance Generator on  | 反黑暗尖塔联盟已成功炸毁了位于  | Arcen.AIW2.External.SplinteringSpireFactionDeepInfo::DarkSpireInteract… | 021C |
| 88 | . Derelict Dark Spire shards have broken off onto neighboring systems. The Dark Spire are responding harshly. | 。废弃的黑暗尖塔碎片已散落到邻近星系。黑暗尖塔正在做出严厉回应。 | Arcen.AIW2.External.SplinteringSpireFactionDeepInfo::DarkSpireInteract… | 022C |
| 89 | The Chrysalis on  | 位于  | Arcen.AIW2.External.ReapersFactionDeepInfo::HandleChrysalises | 01E9 |
| 90 |  has destabilized due to lack of orichalcum, and collapses. |  的茧因缺乏奥利哈钢而失稳，已崩溃。 | Arcen.AIW2.External.ReapersFactionDeepInfo::HandleChrysalises | 01FA |
| 91 |  has hatched! |  的茧已孵化！ | Arcen.AIW2.External.ReapersFactionDeepInfo::HandleChrysalises | 0246 |
| 92 | The general mark level of <color=# | <color=# | Arcen.AIW2.External.AISentinelsFactionDeepInfo::CheckForIncreasingGene… | 00F2 |
| 93 | The Malware</color> are fighting back in the Apsu! They have sent reinforcements to resist your Dive on  | 恶意软件</color> 正在阿普苏反扑！它们已派遣增援，在  | Arcen.AIW2.External.MalwareFactionDeepInfo::HandleBreachWaves | 0121 |
| 94 | The Renegade Spire</color> have invaded  | 叛军尖塔</color> 已入侵  | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::HandleInvasionInProg… | 009D |
| 95 |  and raised a new Fracture there. | ，并在那里竖起一道新裂隙。 | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::HandleInvasionInProg… | 00A8 |
| 96 | The Renegade Spire</color> have raised a Shard Reliquary on  | 叛军尖塔</color> 已在  | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::HandleReliquarySim | 017C |
| 97 | . Fractures will produce ships more quickly while it lives. Human Empires can hack it to steal a Renegade ship line. |  竖起一座碎片圣物。在它存续期间，裂隙生产舰船的速度更快。人类帝国可入侵它以夺取一条叛军舰船线。 | Arcen.AIW2.External.RenegadeSpireFactionDeepInfo::HandleReliquarySim | 0187 |
| 98 | The Templar</color> have established a foothold on  | 圣殿骑士</color> 已在  | Arcen.AIW2.External.TemplarFactionDeepInfo::JoinAlliesIfNecessary | 012A |

### 外部可视化 AIWarExternalVisualizationCode（DLLBin + IL 补丁）

本次新增/改写译文 **11** 条（来源：manual_zh.AIWarExternalVisualizationCode.tsv）。

| # | 原文 | 译文 | 类型::方法 | IL 偏移 |
|---|---|---|---|---|
| 1 |  are immobile |  个单位无法移动 | Arcen.AIW2.ExternalVisualization.PlanetViewSelector::HandleMouseEvent_… | 08F7 |
| 2 |  are station-keepers |  个驻防单位 | Arcen.AIW2.ExternalVisualization.PlanetViewSelector::HandleMouseEvent_… | 092E |
| 3 |  are loading into a transport |  个正在登上运输舰 | Arcen.AIW2.ExternalVisualization.PlanetViewSelector::HandleMouseEvent_… | 0965 |
| 4 | Builders present here cannot do the work because:  | 此处的建造单位无法执行建造，原因： | Arcen.AIW2.ExternalVisualization.PlanetViewSelector::HandleMouseEvent_… | 0280 |
| 5 | No builders available here, or all of the builders are crippled or nonfunctional for some other reason! | 此处没有可用的建造单位，或所有建造单位均已瘫痪、因其他原因无法工作！ | Arcen.AIW2.ExternalVisualization.PlanetViewSelector::HandleMouseEvent_… | 0149 |
| 6 | \nRemaining Orichalcum:  | \n剩余奥利哈钢： | Arcen.AIW2.ExternalVisualization.GalaxyMapDisplayMode_CuendillarAmount… | 000B |
| 7 |  was settled out of desperation.  We now have an entire galaxy in which humans can grow and learn in peace.\n\n |  是出于绝望才定居的。如今人类已拥有一整个可以和平成长与求知的银河。\n\n | Arcen.AIW2.ExternalVisualization.BattlefieldVisualSingleton::RunUpdate | 068A |
| 8 |  becomes a pilgrimage location for future Spire, Zenith, Templar and Neinzul to visit and remember the struggle that forged your coalition into iron.\… |  将成为未来尖塔族、赞尼西族、圣殿骑士与尼因祖尔族前来朝圣、铭记铸就你联盟之斗争的地方。\n\n你的  | Arcen.AIW2.ExternalVisualization.BattlefieldVisualSingleton::RunUpdate | 06D7 |
| 9 |  is transformed into a vast essence harvesting facility, powering your empire.\n\nYour  |  被改造成一座巨型精华采集设施，为你的帝国供给能量。\n\n你的  | Arcen.AIW2.ExternalVisualization.BattlefieldVisualSingleton::RunUpdate | 0717 |
| 10 |  is the new home of your flourishing people; Terran and Skarrith united in peace.\n\nYour  |  是你繁荣人民的新家园；人类与基尔拉提人和平团结在一起。\n\n你的  | Arcen.AIW2.ExternalVisualization.BattlefieldVisualSingleton::RunUpdate | 0757 |
| 11 |  fleet was instrumental in your victory. |  舰队对你的胜利起到了关键作用。 | Arcen.AIW2.ExternalVisualization.BattlefieldVisualSingleton::RunUpdate | 07D6 |

## 四、确认不翻（按类别）

1. **编译期/运行时标识**：`Type.GetType` 的完全限定类型名与程序集片段、`AccessTools.Method` 目标、`nameof`、枚举与字段名（`albedo`、`armor`、`difficulty`……）、InternalName / XML 键 / 存档与元字段名、日志源名（`OptionDisplay`）。
2. **调试与追踪通道**：`ArcenDebugLog`、`LOG.Err`、`tracingBuffer.Add`、`LogSingleLine`、网络序列化管道（SendMessage/Serialize/Write*/Read*）、`DumpWindowInfo`、正则与格式串（`{0}` 日志模板）。
3. **拼接碎片的非文案部分**：纯连接词、单位/计数字面量、颜色码与富文本标签本身。
4. **名称池与专名默认值**：`The Lamassu` 这类 `GetName() ?? 默认值` 兜底串、随机名池条目（已由 XML 侧专名表维护）。
5. **安全闸强制保留**：`tools\ilpatch\dll_key_strings.txt` + `xml_key_strings.txt` 命中的比较键（本轮补入 `NO`/`YES`/`yes`——`Text::IsTag` 的 nullToMatch 比较键、Pluralize.NET 不规则词典键），以及 `OK`/`Ok`（可能被当作状态值比较，保留英文待证）。

## 五、存疑未定（3,494 条，均未落译文）

- **ArcenAIW2Core 35 条**：S2 类连接词/成分词 13 条（` and `、` from ` 之类，翻后语序会断）、S3 兜底资源名 2 条、其余为骨架曾缺失的短称号碎片（` Cmd`、` Drones`、` Hacking` 等，已在 `full.json` 骨架中恢复并确认无需新译）。
- **ArcenUniversal 4 条**：`OK`/`Ok` 两个比较值位。
- **AIWarExternalCode 3,020 条**：UI 桶 1,571（句子/碎片 1,375、无空格单词 180、失败异常串 16）、MAYBE 723、DEBUG 647、IDENT 19、SKIP 60。主因是依赖相邻 `ldstr` 的拼接碎片（缺整句骨架证据）、无空格单词无法证明是显示名还是查找键、以及无既定 TM 的阵营专名（Eanna / Kalu / Apostate / Alkahest 等）。**其中单位 tooltip 链路另有 57 条已在本轮修复（见第十节）。**
- **AIWarExternalDeepProcessingCode 429 条**：规划/寻路/播种方法里的英文碎片与驼峰标识，源码分叉与当前 IL 都定位不到明确 sink。
- **AIWarExternalVisualizationCode 6 条**：5 条结局旁白分支专名、1 条派遣提示语序。

## 六、术语与口径统一

- `OptionDisplayPatch` 源码值改为与主 TM 一致：`Hacks→入侵行动`、`Failed Hacks→失败的入侵行动`、`Science→科技`、`Hacking→入侵`、`Allies→盟友`、`Hacking points spent against this faction: →已对该派系投入的入侵点数：`。`Warden` 未动（TM 内并存"守卫舰队/守望者火力基地"，口径不唯一）。
- Zenitih 派专名按音译落地并与 TM 对齐：`Scourge→天灾/天灾军团`、`Renegade→叛军`、`Allied Scourge→盟友天灾`、`Lapis→拉庇斯`、`Ichor→伊科尔`、`Naphtha→纳夫塔`、`Eanna→埃安纳`、`Temen→特门`、`Ziggurat→金字形神塔`、`Pilgrim→朝圣者`、`Apkallu→阿普卡鲁`、`depot→站点`。

## 七、编译、部署与验证

| 产物 | 规模 | SHA256 前 12 位 | 部署副本 |
|---|---|---|---|
| PatchedAssemblies\ArcenAIW2Core.dll | 1,961,984 B | A549D3886D04 | SAME |
| PatchedAssemblies\ArcenUniversal.dll | 1,207,808 B | FDDC2A6C5134 | SAME |
| PatchedAssemblies\ArcenAIW2Visualization.dll | 176,640 B | C33B8CEAB33B | SAME |
| DLLBin\AIWarExternalCode.dll | 4,199,424 B | 4D7391FCFC0B | SAME |
| DLLBin\AIWarExternalDeepProcessingCode.dll | 2,028,544 B | 5CCF0AE8E88E | SAME |
| DLLBin\AIWarExternalVisualizationCode.dll | 310,272 B | EA61077C621F | SAME |
| DLLBin\OptionDisplayPatch.dll | 35,840 B | A15318FBC240 | SAME（`ModdableLogicDLLs` 与 `BepInEx\plugins\ChineseTranslation` 两处均一致） |

- `verify_patch.py`：Core 794 applied / Universal 162 / Visualization 13，均 0 pending、0 missing。
- IL 补丁 `dropped=0`（Core 原始 ldstr 11,914 / Universal 5,741 / Visualization 616 / ExternalCode 39,301 / DeepProcessing 13,493 / ExternalVisualization 1,251）。
- 部署：`deploy.ps1 -Force -IncludeExternalDlls`，809 个 XML 校验失败 0；备份 `_backup\game_20261203_203143.zip`（单位 tooltip 显示层轮）。
- 历史残留清理：`GameData\ModdableLogicDLLs\OptionDisplayPatch.dll` 原为 9,216 B 旧构建（5A8EE901F86B），`e504826` 后为 29,696 B（7EC4445E476C），`7551721` 后又落回旧值；本轮已重新部署同步为 31,232 B / E98D990C28DD。

## 八、遗留与后续

1. **待启动游戏实测**：退出游戏后立刻执行 `python tools\check_run.py` 查 `PlayerData\ArcenDebugLog.txt`（每次启动截断，关键字 `Could not find 'X'`、`XmlException`、`Exception`）。
2. **`GameData\ModdableLogicDLLs\ArcenAIW2Visualization.dll`**（165,376 B / 2026-07-18）是 `deploy.ps1` 一直在往里复制的旧版未汉化副本；当前游戏 `Managed` 为 177,664 B（1BCF51B44427），实际渲染走 `PatchedAssemblies` + AssemblyRedirector，故未见异常，属既有行为，本轮未改动。
3. **3,494 条存疑**：需要的是"拼接骨架证据"而非猜译，建议按 DLL 单独开工单，配合运行时截图/日志定位 sink 后再补。
4. 阵营专名（Eanna / Kalu / Apostate / Alkahest / Ichor 等）TM 未覆盖，本轮按音译先落地，若要官方口径需另行拍板。

## 九、增量记录（commit 7551721，2026-12-03）

### 1. 快速开始卡片残留 `Human Empire` —— 存档快照类漏翻

- **现象**：快速开始（QuickStart）卡片显示"简单 · Human Empire"。
- **排查**：XML 侧 `GameData\Configuration\PlayerTypeData\BaseGame_PlayerTypes.xml` 的 `display_name` / `lobby_prefix` / `uncontrolled_name` 已是中文，但卡片文本取的是 QuickStart `.save` 内的 `playerType` 旧英文快照；`.save` 是压缩二进制（3,442 B，非文本），XML 覆盖不到，IL 字面量审计也扫不到——它不在 `ldstr` 池里，属"数据快照不是文案"。
- **处理**：`OptionDisplayPatch` 增加显示层 transpiler：在 `Arcen.AIW2.External.Window_LoadQuickStartMenu+bQuickStart::GetTextToShowFromVolatile` 中对 `difficulty` / `playerType` 字段读取后插入 `TranslateQuickStartMeta`（`Human Empire→人类帝国`、`Spectator→旁观者`）。
- **验证**：游戏内实测卡片显示"简单 · 人类帝国"；`BepInEx\LogOutput.log` 有 `[Info :OptionDisplay] 快速开始派系名补丁已挂载`，无 Exception / Unrequested 记录。
- **覆盖面**：`PlayerTypeData` 下仅 `HumanEmpire`、`Spectator` 两种玩家类型，均已覆盖；日后 DLC / 模组新增 `player_type` 时需在 `TranslateQuickStartMeta` 补词条，否则新类型仍显英文。

### 2. 生成器属性白名单漏项

`tools\localize_xml.py` 的 `SAFE_ATTRS` 补入 `lobby_prefix`、`uncontrolled_name`（`uncontrolled_name` 此前被当成标识属性跳过，`lobby_prefix` 未列入安全集），`build_output` 与 `GameData` 的 `BaseGame_PlayerTypes.xml` 已按新白名单重新生成中文。

### 3. 本次复核结论

- `7551721` 后 `GameData\ModdableLogicDLLs\OptionDisplayPatch.dll` 停留在 `e504826` 的 29,696 B 旧构建（`BepInEx\plugins\ChineseTranslation` 是新的 31,232 B，故游戏内表现正确），已重新部署同步，现三处一致（E98D990C28DD）。
- 静态复核无回归：核心三 DLL `verify_patch.py` 794 / 162 / 13 全 applied、0 pending 0 missing；外部三份译文 317 / 98 / 11 校验 0 错误 0 冲突；`option_display_zh.tsv` 两处部署一致（371C1BA9C8FB）。
- 字面量层结论不变：判定 32,003 / 已修 439 / 确认不翻 27,922 / 存疑 3,494；本次新增的 1 处显示层补丁不在该口径内，单独记在本节。
- 运行日志：今日 10:13 唯一 Exception 是 `SteamApi_Init failed with NoSteamClient`（离线启动，与译文无关）；`check_run.py` 报的 4 条致命全部落在 11/2 的 5.850 旧记录（该脚本按整篇日志扫描，不按启动分段）。

### 4. 新发现：XML `display_name` 层仍有英文残留（未在本次修复）

`tools\scan_xml_english_names.py` 扫 `build_output`：纯英文 `display_name` / `short_name` / `uncontrolled_name` / `lobby_prefix` 共 **559 次 / 423 种**。

| 层 | 出现 | 不同 |
|---|---:|---:|
| base GameData | 130 | 111 |
| XMLMods/Generator | 142 | 80 |
| XMLMods/DysonSidekick | 113 | 84 |
| XMLMods/Reclaimers | 32 | 30 |
| XMLMods/Poi | 31 | 24 |
| Expansions/3_The_Neinzul_Abyss | 28 | 16 |
| Expansions/1_The_Spire_Rises | 18 | 10 |

- 基础游戏里是真名：`Antimatter Jaws`、`Borrow Line`、`Dismantle Dyson Antagonizer`、`Alerted Raider Eye`、`Camera Navigate Forward`、`Asteroid Belt`、`Density Map`、`Core`/`Disrupt`/`Economic`/`Exotic`（科技分类）等，都是会进悬浮提示/侧栏的名字。
- 根因：这些串不在 `zh_tm.tsv`（423 种里约 160 种虽有 TM 条目，但命中的是别的上下文，例：`Spacetime Lens` 的 TM 条目是 `system:display_name`，扩展里同名 `<system>` 未按文件级映射替换）。
- 建议分三批补：基础游戏 111 种 → DLC 26 种 → 常用模组（Generator / DysonSidekick / Reclaimers / Poi 等），补齐后重跑 `python tools\localize_xml.py build` 再部署。本轮未动，以免半成品混进正式包。

## 十、增量记录：单位悬浮提示（tooltip）拼接句，2026-12-03

### 1. 现象与链路定位

- **现象**：游戏内实看单位，悬浮提示里仍有英文（`This unit ...` 一类说明、`Recon`/`Hackable` 等属性小标题）。
- **文案形态**：tooltip 由 `buffer.Add(前缀).Add(数值,"颜色").Add(后缀)` 流水线拼出，前缀/数字/后缀各是独立 `ldstr`，**整句在 IL 里根本不存在**，所以既不能靠扫 DLL 找整句，也不能只翻单词。
- **链路归属**：单位说明集中在 `AIWarExternalCode`（`EntityText.Attr/Systems/Writer/Fleets/Extensions/Stats/ShipClass` + `Window_InGameHoverEntityInfo`）；`AIWarExternalDeepProcessingCode` 里只有 1 条 `This unit…`、1 条 `This ship…`，没有 tooltip 文案，故本轮未动其译文。
- **注意**：`captured_en.tsv`（290 行运行时采集）只覆盖 `GalaxyMapPlanet.SetPlanetNameTextInternal`（星球名）和 `ArcenUIWrapperedTMProText.OnUpdate`（数值/力量条），**采不到单位 tooltip**，不能当单位清单使用。

### 2. 流程

`_tooltip_scan.py`（按方法名 `EntityText|HoverEntityInfo|HoverPlanetInfo|ShipClass` 从上下文转储抽链路 → 5,598 条 / 173 方法）→ `_tooltip_live_scan.py`（从现役源码 `CodeExternal` 按 `.Add("…")` 抽串，对照现役 DLL 判是否仍英文 → 2,912 条 / 243 条仍英文）→ `_tooltip_uniq.py`（去重 → 140 条）→ `_tooltip_split.py`（切 4 片并行判定）→ `_tooltip_merge.py`（合并 + 安全闸复核）。

### 3. 已修（57 条，`manual_zh.AIWarExternalCode.tsv` 317 → 374）

| 片 | 文件 | 已译 | 代表条目 |
|---|---|---:|---|
| P1 | EntityText.Attr / Systems / Extensions / Fleets / TextStyles | 30 | `Cloaking→隐形`、`Recon→侦察`、`Hackable→可入侵`、`Hardened→硬化`、`Attritioner→消耗器`、`Harmonic→和谐`、`Electrotoxic→电毒`、`Phase-Warp→相位跃迁`、`Hackable`、`1 of →1/`、` after creation.→生成之后。`、`: Watches all planets within →: 监视 `、`Incoming Damage Expected: →预计来袭伤害：` |
| P2 | EntityText.Writer | 7 | `Construct Fleet→舰队建造`、`Construction→协助建造`、`Factory Construction→协助工厂建造`、`Claim Neutrals→认领中立单位`、`Rebuild Remains→重建残骸`、`Part of an Exostrike against →隶属于星系外打击，进攻 `、` Lasts Until Dist:</color> →持续至距离：</color> ` |
| P3 | Window_InGameHoverEntityInfo | 11 | `hops.→跳。`、` hop.→跳。`、` for the first 5 seconds after going through a wormhole or spawning →在通过虫洞或生成后的最初 5 秒内`、`The number of turrets and other defensive options added by →由…所增加的炮塔及其他防御设施数量`、`This ship will leave the threatfleet and join the Hunters after →本舰将在…`、`Drags an enemy into the Apsu for →将敌人拉入阿普苏，持续 `、`s when it strikes …→秒；击中…` |
| P4 | Prototype + Planet | 14 | ` out of → / `、` required→ 所需`、` present→ 在场`、` against → 对抗 `、`: players→: 玩家`、` away from this ship→ 距离本舰`、`Capturing cost: →占领成本：`、`Humans Last Owned This Planet: →人类最后占领此行星：`、` From Adjacency To Player World)→ 与玩家世界相邻加成)`、` seconds)→ 秒)`、`AIP` 行句点改中文句号 |

### 4. 不翻与剔除

- **分片判定不翻 105 条**（P1 16 / P2 19 / P3 51 / P4 29）：调试门控与诊断串（`[null flow]`、`FLEET-`、坐标/绕行距离、`UNHANDLED_REASON '`）、纯排版碎片（`x</color>.`、`gx`、`tX`）、内部标识（`foundProtectorButCouldNotHitDueToFiniteHitCountAOE`）、阵营/属性键（`Player`、`Neutral`、`armor`、`albedo`、`None`）。
- **合并阶段再剔除 5 条**：`Regenerate`（`CentralSettingsGameCommands` 内 `case "Regenerate"` 是命令派发键，另有 `RelatedString = "Regenerate"`）、`Enabled` / `Disabled`（Ext 内分别有 1 处、17 处与数据值相等比较）、`damage`（`EntityText.Systems.cs:2212` `name.Equals("damage")` 与数据键同名）、` Lasts Until Dist:</color> `（tp2/tp3 重复，取 tp2 版本）。
- **新增显示专用白名单** `tools\ilpatch\display_only_allow.txt`：`Cloaking`/`Recon`/`Hackable`/`Hardened`/`Attritioner`/`Harmonic`/`Electrotoxic` 与 XML 属性值同名而被 `key_strings.txt` 拦下，但逐处核查在 Ext 内只作显示（百科过滤器的 `switch` 比较对象是 XML 的 `FilterStyle.InternalName`，与被补 DLL 无关）。`patch_external_dlls.py` 与 `verify_audit_entries.py` 均已支持该白名单（并在日志里显式计数）。

### 5. 存疑（未落译，下一轮处理）

1. **同名数据键仍需显示层**：`Enabled`/`Disabled`/`Regenerate`/`damage` 四条英文仍会显示；全局替换会破坏比较/派发，需在 `EntityText.Attr`/`EntityText.Systems` 的 `buffer.Add` 处做方法级 transpiler。
2. **跨碎片语序**：`If none remain in the Galaxy`、`the last N … are destroyed`、`1 of N ship lines`、`X out of Y present`、`The number of turrets … added by`、`N seconds` 等中文语序与英文相反或需数字挪位；现按片段对接可读（`由 … 所增加的炮塔及其他防御设施数量`、`3 / 5 在场`），但 `1 of N` 只能成 `1/ N`，若要更顺需显示层整句。
3. **编译排除段**：`EntityText.Writer.cs` 2822–2987 位于 `#if false … #endif`，`Normal`/`Warden`/`Praetorian`/`Hunter`/`Wave`/`Wormhole Invasion` 等威胁列标签不在 DLL 内，本轮不译；威胁列标签由 `OptionDisplayPatch` 的 `ThreatUISnapshot::ColumnLabel` 覆盖。
4. **译名统一**：`Hunters` 既有译法为「猎手」，本轮后缀避开派系名以免与已译后缀冲突；`Cloaking` 统一取「隐形」。

### 6. 验证（静态，未开游戏）

- `verify_audit_entries.py --asm AIWarExternalCode`：374 条 / 错误 0 / 警告 0 / 占位符不一致 0 / 译法冲突 0。
- `patch_external_dlls.py`：Ext `replaced=9850 skipped=29451 dropped=0`，含中文 ldstr 5,628 / 18,840；安全闸 3 条比较键保留英文（对应上节 `damage`/`Enabled`/`Disabled`）。
- `_tooltip_static_check.py`：57 / 57 条英文原文已从打补丁后的 DLL 中消失、中文均能命中。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；`DLLBin` 与 `GameData\ModdableLogicDLLs` 两处 `AIWarExternalCode.dll` 一致（4,199,424 B / 4D7391FCFC0B），Deep / Viz 未变动（5CCF0AE8E88E / EA61077C621F）。
- 未启动游戏：按用户要求不自动开游戏，待用户实测截图后再补运行时确认。

### 7. 本轮续做：显示层补齐 4 个同名数据键 + 跨碎片语序（2026-12-03 晚）

**做法**：在 `OptionDisplayPatch` 里加"规则化 ldstr 转写器"（`LitRule`：原文 / 译文 / 第几次出现 / 前一个 ldstr 必须是什么），**只挂在具体显示方法上**，因此 `case "Regenerate"`、`name.Equals("damage")`、`Enabled`/`Disabled` 的 1 + 17 处数据比较全部原样保留。

| 方法 | 改写内容 | 说明 |
|---|---|---|
| `EntityAttrText::Write` | `Regenerate→再生`；`若在 →若银河中无一幸存，则 `、`银河 →（删）`；`若最后 →若银河中最后 `、` 在全→ 个`、`被摧毁时， →被摧毁，`；`1/ →共 `、` 单位线路→ 条舰船线中的 1 条` | 4 处语序全部整句化 |
| `Window_PrototypeInGameHoverEntityInfo::WriteSystemInfo` | `Enabled→已启用`、`Disabled→已禁用`、`damage→伤害`；`（处于 →，处于 `、` 因为不在 →，不在 `；`</color> 个目标，附带→</color> 个目标各受 ` | 原型悬浮（百科）系统行 |
| `Window_InGameHoverEntityInfo::_WriteSystemInfo` | `damage→伤害`；`</color> 个目标，附带→</color> 个目标各受 ` | 游戏内悬浮系统行 |
| `Window_PrototypeInGameHoverEntityInfo::_GetTextForEntity` | ` 所需`/` is`/` are` → 空串 | 无敌护盾计数句去掉英文系动词 |
| `SystemText::Write` | `Enabled/Disabled`、`（处于 / 因为不在` 同规则 | **实际为空操作**：release DLL 里该方法不含这些字面量（见下） |

**改后读法**（按 IL 顺序拼出的预期文本）：
- `若银河中无一幸存，则 +5 AIP.`
- `若银河中最后 3 个被摧毁，+5 AIP.`
- `共 3 条舰船线中的 1 条`
- `仅有 2 / 5 守护单位在场`（`所需的 5 / 5 守护单位在场`）
- `已启用，处于 电浆 物质态` / `已禁用，不在 电浆 物质态`
- `…3 个目标各受 50%伤害 平均分摊，每束最大伤害 120`

**源码与 DLL 的不一致（重要）**：`EntityText.Systems.cs:483/487` 的 `Enabled/Disabled` 位于 `#if` 编译排除块（同段还有 `debugStage`、`#endregion`），release DLL 的 `SystemText::Write` 里查不到这两个字面量，所以游戏内悬浮实际显示点只有 `Window_PrototypeInGameHoverEntityInfo::WriteSystemInfo`；游戏内 hover 的 `_WriteSystemInfo` 只有 `damage` 与 AOE 目标句。

**静态验证**：
- `tools\_rule_sim.py` 用 ctx 的 IL 顺序 + 当前字典模拟规则：`EntityAttrText::Write` 命中 9 条、`Prototype::WriteSystemInfo` 6 条、`InGameHover::_WriteSystemInfo` 2 条、`_GetTextForEntity` 3 条、`SystemText::Write` 0 条（空操作），无一条打偏。
- `OptionDisplayPatch.dll` 字面量抽查：`若银河中无一幸存，则 `、`若银河中最后 `、` 条舰船线中的 1 条`、`</color> 个目标各受 `、`，处于 `、`，不在 `、`再生` 均在。
- `OptionDisplayPatch.dll` 35,840 B / A15318FBC240，`DLLBin`、`GameData\ModdableLogicDLLs`、`BepInEx\plugins\ChineseTranslation` 三处一致。
- 未启动游戏（按用户要求），本轮结论为静态 + 离线模拟，最终以游戏内截图为准。

**仍未覆盖（存疑，留待下一轮或运行时确认）**：
1. `Window_ModalFleetMemberModularEditing/btnTextWithIcon::HandleMouseover` 里的 `Enabled`/`Disabled`（模块编辑按钮的**按钮文本**，不是 tooltip），未改。
2. `Window_FleetMetricsPopout::GetColumnLabel` 返回 `"Enabled"`（舰队指标**列名**），该返回值可能参与列匹配，未改。
3. `GameCommand_UnitSetCommands::Execute` 的 `Enabled/Disabled hold fire mode`（聊天栏提示），未改。
4. 无敌护盾句里 `protectorStringMax` 由数据提供，若其为英文单复数（如 `Guardian(s)`），仍会显英文——属 XML/数据层。
5. `If the last N in the Galaxy` 句里的 `N` 由 `AddNumber` 输出，若数值带千分位或图标，读作"最后 1,024 个"仍通顺，但无法在拼句阶段验证。
6. `1 of N ship lines` 仅在 `Squad.IsFakeEntity` 分支出现；`available`（numChoices==0）走另一条 `available` 字面量，未在本轮口径内。

### 8. 第三轮：舰队指标 / 舰队管理 / 威胁面板英文收口（2026-12-03 深夜）

**依据**：用户 7 张实机截图（舰队战史空态、侧栏热键 tooltip、防御升级 tooltip、科技升级 tooltip、舰队管理面板、趋势行、威胁面板整窗）。逐图核对当前 DLL 的实际字面量后确认，剩余英文分三类来源：整句/碎片字面量（补字典即可）、运行时拼接（只能方法级改写）、数据/属性提供的显示名（只能改显示层读取口）。

**A. 字典新增（`manual_zh.AIWarExternalCode.tsv`，374 → 393 行，本批写入 14 条；另有 5 条目标此前已在字典中）**

| 方法 | 原文 → 译文 |
|---|---|
| `FleetMetricsBaseInfo::AppendNoMetricsYetExplanation` | `<color=#999999>This fleet hasn't fought a battle on its current planet yet. … resets this data.</color>
` → `…本舰队尚未在当前星球上打过仗。把旗舰移动到其他星球后，会在那里开启新的战斗并重置这些数据。</color>
`；`
<color=#999999>You can see a detailed version in the Fleets sidebar.</color>
` → `…你可以在「舰队」侧栏里查看详细版本。…` |
| `Window_InGameSidebarFleets/btnFleet::HandleMouseover`、`Window_InGameSidebarShips/btnFleet::WriteFleetHealth` | `</color> for fleet metrics.</color>
` → `</color> 查看舰队指标。</color>
`；`</color> for enemy ship metrics.</color>
` → `</color> 查看敌方舰船指标。</color>
`；`</color> for full verbose fleet metrics.</color>
` → `</color> 查看完整详细的舰队指标。</color>
` |
| `Window_FleetManagementSidebarPopout/bFleetScienceLevel::FillFleetUpgradeTooltipInfo`、`Window_InGameSidebarScience/btnScienceTech::WriteTechTooltip` | `
Total strength increase of all ` / `
Total strength decrease of all ` → `
所有`（后接已译的「防御设施/飞船 的总强度变化约为 …」） |
| `Window_ThreatPopout/tHeaderSummary::GetTextToShowFromVolatile` | `<size=125%>Threat in the galaxy: ` → `<size=125%>银河内威胁：`；`<size=90%><color=#888888>Not Threat:</color>  ` → `<size=90%><color=#888888>非威胁：</color>  ` |
| `tSectionHeader::GetTextToShowFromVolatile` | `<b>Visible, by Planet</b>` → `<b>按星球查看可见威胁</b>`；`  <size=85%>(click a planet to go there)</size>` → `  <size=85%>（点击星球即可前往）</size>` |
| `tRowLabel` / `tNoVisibleThreat` / `tIntelLore` | `<i>Not visible</i>` → `<i>不可见</i>`；`None visible.` → `没有可见威胁。`；情报说明长句 → 中文长句（保留 `<i>` 斜体标签） |
| `ThreatUISnapshot::AddTrend`、`EnergyUISnapshot::AddTrend` | `● steady` → `● 稳定` |

**B. 显示层补丁（`OptionDisplayPatch`）**

| 改动 | 原因与做法 |
|---|---|
| `PatchThreatColumn()` 同时挂 `ColumnLabel` + `ColumnShortLabel` | 威胁表头两套返回：长标签走 `ColumnLabel`（`Free Threat/Hunter/Warden/Praetorian/Against other Factions`），短标签走 `ColumnShortLabel`（`Threat/Vs Others`）。此前只挂前者，`Threat`、`Vs Others` 因此一直英文。现两处共用 `ThreatColumnPostfix`，字典 `ThreatColumnMap` 已含全部 7 条。 |
| `TrendTranspiler`（挂 `ThreatUISnapshot::AddTrend`、`EnergyUISnapshot::AddTrend`） | ` over ` → `，持续 `、` min` → ` 分钟`；两段与分钟数是运行时拼接，非整句字面量，只能方法级改写。改后读作 `● 稳定，持续 2 分钟`。 |
| `NoneToWuTranspiler`（挂 `Window_FleetManagementSidebarPopout+DropdownOptionFleetKeybindIndexData::GetOptionNameFromVolatile`、`+tFleetKeybindHeader::TooltipForFleetKeybind`） | 舰队管理面板「快捷键」下拉项与悬浮说明的 `None` → `无`；`None` 同名字面量在 Ext 内还出现在调试/下拉选项中，故只改这两个显示方法。 |
| `ResourceNamePostfix`（挂 `FixedTextFormatingStats::get_Name`） | 科技升级句「下次升级将花费 1500 Science」与「等级来自 Science: 0」里的 `Science` 来自 `TextTerm.Science → ArcenExternalUIUtilities.Science`，即 `FixedTextFormatingStats` 的 `Name`（`"Science"` 字面量在 `.cctor`）。只改写读取显示名的属性，`Science → 科技`、`AIPReduction → AIP 削减`；`Style` 查不到同名 TextStyle 时自动回落到构造里显式给的 hex/sprite，颜色与图标不变，也不影响任何以字符串比较的地方（那些比较的是调用方自己的字面量，不是该属性）。 |

**C. 验证（静态，未开游戏）**

- `patch_external_dlls.py`：Ext `replaced=9881 skipped=29420 dropped=0`，含中文 ldstr 5,646 / 18,839；安全闸 3 条比较键保留英文（`damage`/`Enabled`/`Disabled` 等）。
- 打补丁后 DLL 抽查（`ilpatch inspect`）：`This fleet hasn't fought`、`How to read a line`、`CC impact`、`for fleet metrics`、`Threat in the galaxy`、`None visible`、`By tapping into AI`、`Total strength increase` 全部 0 命中；`本舰队尚未`、`怎样看一条舰船线`（该条此前已在字典）等中文命中。
- 插件字面量抽查：`，持续 `、`分钟`、`AIP 削减`、`● 稳定`、`无` 均在 `OptionDisplayPatch.dll` 内。
- 产物：`AIWarExternalCode.dll` 4,199,424 B / **42383DCD46CC**（`DLLBin` 与 `GameData\ModdableLogicDLLs` 两处一致）；`OptionDisplayPatch.dll` **38,400 B / 04CC374B720B**（`DLLBin`、`GameData\ModdableLogicDLLs`、`BepInEx\plugins\ChineseTranslation` 三处一致）；Deep / Viz 未重打。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；备份 `_backup\game_20261203_211604.zip`。未启动游戏（按用户要求）。

**D. 仍存疑（本轮未解决或无法静态确证）**

1. **威胁面板标题 `Threat`**：`Window_ThreatPopout.cs` 内没有任何标题字面量，标题来自窗口注册/数据侧，本轮未定位到唯一来源；可能随 `ColumnShortLabel` 一并变化（弹窗标题常复用按钮文本），需游戏内复验。
2. **跨碎片无法安全覆盖**：`Threat in the galaxy: <数值>`、`Not Threat: <数值>` 的数值段由 `AddNumber` 输出，前缀已改，但若某分支把数字带到单位后缀仍是英文（如 `0.94 Threat`）不在本轮口径；`X out of Y present`、`1 of N ship lines` 的数字位置已在上一轮处理，仍属"拼接可读但非整句"。
3. **资源名不止 Science**：`ArcenExternalUIUtilities` 里还有 `Metal`/`Energy`/`Strength`/`Hacking`/`AIP`/`Threat`/`Argon` 等同构显示名，本轮只改 `Science` 与 `AIPReduction`（截图所见）；其余按同一机制可扩，但会牵动更多界面，未一次性放开。
4. **舰队指标表其它英文未在截图范围**：`Ships lost to enemy type:`、`No enemy engagement data…`、`Open the fleet's management window…`、CC 种类 `paralysis`/`engine stun`/`reload slow`/`tractor`/`phase`/`knockback`/`weaken aura`、`Hold fire:`/`Firing:`/`%idle`/`%hold-fire`/`%disabled` 等仍是英文，需用户再截图确认优先级。
5. **上一轮遗留未动**：`Window_ModalFleetMemberModularEditing/btnTextWithIcon::HandleMouseover` 的按钮 `Enabled/Disabled`、`Window_FleetMetricsPopout::GetColumnLabel` 的 `Enabled`、`GameCommand_UnitSetCommands::Execute` 的聊天提示、无敌护盾句数据侧 `protectorStringMax`；XML 层 423 个 `display_name` 按用户要求不动。

### 9. 第四轮：舰队战力面板 / 舰队类型 / 资源差值 / Science 根因（2026-12-03 夜）

**依据**：用户三张实机截图（舰队管理 `King Unit` 与 `等级来自 Science`、舰队战力面板整条、防御升级 tooltip 的 Metal/Energy 差值句）。

**A. `Science` 的根因（本轮重点，不是"补丁已挂载"就算完）**

- 显示链：`Window_FleetManagementSidebarPopout/bFleetScienceLevel::GetTextToShowFromVolatile` 取 `Instance._fleetToManage.GetResourceNameNeededForNextLevelUp()`，再 `buffer.Add( " 等级来自 " ).Add( resourceName )`；科技侧栏 `Window_InGameSidebarScience` 同样取 `TechUpgrade.GetResourceNameNeededForNextLevelUp( faction )`。
- 这两个方法都不在 Ext，而在**核心 DLL**：`Arcen.AIW2.Core.Fleet::GetResourceNameNeededForNextLevelUp` 与 `Arcen.AIW2.Core.TechUpgrade::GetResourceNameNeededForNextLevelUp`，各自只有一条 `ldstr "Science"`（`audit/_dump/ArcenAIW2Core.ctx.tsv` 可定位）。
- 上一轮挂的 `FixedTextFormatingStats::get_Name` postfix 挂载成功但**不在这条链路上**——它只覆盖 `TextTerm` 名转 `ArcenExternalUIUtilities` 的那条路径，所以实机仍是 `Science`。这是"补丁已挂载 ≠ 已覆盖"的典型例子，已记入本节。
- `Science` 同时出现在 `tools/ilpatch/dll_key_strings.txt`（比较键闸，2 行：`Science`/`science`），所以**不能**直接改核心 DLL 字面量，也不能进 Ext 字典（会被安全闸拦下）。做法：`OptionDisplayPatch` 在运行时对这两个核心方法挂 `ScienceToTechTranspiler`，只把该方法内的 `ldstr "Science"` 改成 `科技`，其它位置与比较键原样不动。

**B. 字典新增（`manual_zh.AIWarExternalCode.tsv`，393 → 407 行）**

| 方法 | 原文 → 译文 |
|---|---|
| `FleetCategoryPurposeExtensionMethods::GetShortDisplayName` / `GetFullDisplayName` | `King Unit` → `王者单位`（另一条 `<color=#ffd700>King Unit:</color> ` → `<color=#ffd700>王者单位：</color> `） |
| `Window_FleetMetricsPopout::GetScopeLabel` | `This fleet` → `本舰队`、`All fleets here` → `此处所有舰队` |
| `tScopeLabel::GetTextToShowFromVolatile` | `Scope:` → `范围：`（`bScope::HandleMouseover` 的 `Scope: ` 此前已在字典） |
| `tBattleLabel` / `bBattle::HandleMouseover` / `tSummary::HandleMouseover` | `Battle:` → `战斗：`、`Battle ` → `战斗 ` |
| `tSummary::HandleMouseover` | `All fleets here: ` → `此处所有舰队：`；`the fleet's previous battle` / `an earlier battle of the fleet's` 分别译出；悬浮说明两句合并成一条 ldstr（见下）整条译出 |
| `ShipListerUtils::WriteTotalResourceDeltaForTechUpgradeOrDowngrade` | `Metal income would go from ` → `金属收入将从 `、`Energy production would go from ` → `能量产出将从 `、` per second.` → ` /秒。` |

**一个必须记住的编译事实**：`tSummary::HandleMouseover` 源码里两句解释是 `"…repairing).\n\n" + "Taken is …"` 相邻常量，C# 编译器会把它们**合并成一条 ldstr**。按两句分别写字典会全部落空（`verify_audit_entries.py` 报"原文不在 DLL ldstr 池"），必须按合并后的整条建键。本轮先按两句写、机检报错后改为整条，一次修好。

**C. 显示层补丁（`OptionDisplayPatch`，全部方法级，不改数据键）**

| 方法 | 改写 |
|---|---|
| `Window_FleetMetricsPopout+tSummary::GetTextToShowFromVolatile` | `Battle→战斗`、` Recent→（最近）`、三处 `, →，`、` battle/battles→ 场战斗`、` fleet/fleets→ 个舰队`、`   Dealt →   造成 `、`   Taken →   承受 `、`   Avoided →   规避 `、`\nKills →\n击杀 `、`   Losses →   损失 `、` (→（`、`%)→%）,`)→）`、句末 `.→。` |
| `Window_FleetMetricsPopout+tHeaderText::GetTextToShowFromVolatile` | `Click →点击 `、` to toggle open and closed→ 开关此面板` |
| `Window_FleetMetricsPopout::GetBattleSlotLabel` | `Now→当前`（槽位编号 `-N` 保留） |
| `ShipListerUtils::WriteTotalResourceDeltaForTechUpgradeOrDowngrade` | 方法内 ` 至 → 提升到 `、单独的 `.→。`（不全局翻标点） |
| `Arcen.AIW2.Core.Fleet` / `Arcen.AIW2.Core.TechUpgrade::GetResourceNameNeededForNextLevelUp` | `Science→科技`（运行时 Harmony，核心 DLL 本体不动） |

改后预期读法：`战斗（最近），3 场战斗，0:04。   造成 0   承受 0   规避 ~0\n击杀 0   损失 0`；`舰队类型：王者单位`；`整个舰队 等级来自 科技: 0 (500 升级)`；`金属收入将从 4,730 提升到 6,470 /秒。`

**D. 验证（静态，未开游戏）**

- 字典机检：`verify_audit_entries.py --asm AIWarExternalCode` → 407 条 / 错误 0 / 警告 0 / 占位符 0。
- 补丁后逐条精确核对（`dump-ldstr` + JSON 精确相等，非子串）：`King Unit`、`Scope:`、`Scope: `、`Battle:`、`Battle `、`This fleet`、`All fleets here`、`All fleets here: `、` per second.`、`Metal income would go from `、`Energy production would go from `、`the fleet's previous battle`、`an earlier battle of the fleet's` 全部 0 残留；`Click `、` to toggle open and closed`、`Now` 仍在 DLL 内，属预期（由插件运行时改写）。
- 摘要片段可用性核对：`Battle`/` Recent`/`, `/` battle`/` battles`/` fleet`/` fleets`/`   Dealt `/`   Taken `/`   Avoided `/`\nKills `/`   Losses `/`.`/` (`/`%)`/`)` 均仍在池内，规则不会打空。
- `patch_external_dlls.py`：Ext `replaced=9897 skipped=29404 dropped=0`，含中文 ldstr 5,660 / 18,839；安全闸 3 条比较键保留英文。
- 产物：`AIWarExternalCode.dll` 4,197,376 B / **F1547179D293**（`DLLBin` 与 `GameData\ModdableLogicDLLs` 一致）；`OptionDisplayPatch.dll` **41,472 B / A74FAD5DAAF9**（`DLLBin`、`GameData\ModdableLogicDLLs`、`BepInEx\plugins\ChineseTranslation` 三处一致）；核心 DLL 未重打（`Science` 靠运行时改写）。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；备份 `_backup\game_20261203_214709.zip`。

**E. 仍存疑**

1. **战力面板表格本体仍未收口**：`bColumnHeader`/`bLineName`/`bEnemyName` 的列名与悬浮说明（`\n\nLens `、`Sorts by the score.`、`Left Click` 系列提示）、`bLens`、`bRecent`、`Recent` 标签、Enemies 页等仍是英文——本轮按截图只收了抬头/范围/战斗/摘要行，表格与悬浮提示需要下一轮（配截图定优先级）。
2. **`GetBattleSlotLabel` 的 `-N`**：历史战斗槽位显示为 `战斗 -3`，负号保留（属编号不是文案）；若要更顺可改 `最近第 3 场`，需另写规则并确认不与按键提示冲突。
3. **`Science` 依赖运行时 Harmony**：核心方法若在插件挂载前已被 JIT 且调用点未回填，极端情况下仍可能显示英文；只能靠游戏内复验（本轮按要求不开游戏）。若出现，可改用核心 DLL 侧"白名单放行 + 方法级"两段式。
4. **`King Unit` 之外的舰队类别名**：`FleetCategoryPurposeExtensionMethods` 里其它类别（截图未覆盖）仍是英文，同一处可扩。
5. 上一节（第三轮）留下的存疑项依旧有效。



## 十一、科技列表显示名去分类前缀（2026-12-03）

**现象**：科技侧栏每行第一行是 `武器： 伏击武器` 这类带分类前缀的显示名，右侧强度数值用 `<pos=65%>` 固定定位；中文名变长后，`武器： 火炮武器` 会压到 `$1.60` 上，`$1.41 $10.6` 也会挤到 `核心武器` 末尾。第二行 `等级 0/4` 与 `费用` 之间也没有空隙。

**处理**：
- `GameData\Configuration\TechUpgrade\CMP_Techs.xml` 与 `build_output\...\CMP_Techs.xml`：25 条 `display_name` 去掉 `武器：/船体：/民用：/指挥：/防御：` 前缀，保留原分类颜色，名称本身仍按原色显示；不改 `name`、`short_name`、数值、图标、tags。
- `zh_tm.tsv` 同步 25 条 `item:display_name`，避免后续 `build_output` 重新生成时回退。
- `Cost: <size=70%>` → `" <size=70%>"`：去掉“费用：”二字，只保留前导空格和资源图标/数值；`等级 0/4` 后直接显示图标。
- `OptionDisplayPatch` 的 `ScienceGroupMap` 增加 `Economy & Defense` / `Economy and Defense` → `经济与防御`，修截图底部仍露的 `[-] Economy & Defense` 分组标题。

**预期读法**：第一行变为 `伏击武器` / `火炮武器` / `轻型船体` 等，颜色保留；第二行变为 `等级 0/2 [图标]4,000`，不再出现“费用”二字，也不压到右侧强度数值；分组标题变为 `[-] 经济与防御`。

**验证**：
- `verify_audit_entries.py --asm AIWarExternalCode` → 407 条 / 错误 0 / 警告 0 / 占位符 0。
- 游戏内 `CMP_Techs.xml` 抽查：25 条分类前缀 0 残留；`伏击武器`、`火炮武器`、`轻型船体`、`经济型` 均为带颜色的纯名称。
- `AIWarExternalCode.dll` 4,197,376 B / **3197A0BF82C2**（`DLLBin` 与 `GameData\ModdableLogicDLLs` 一致）；`dump-ldstr` 中为 `" <size=70%>"`，`费用：` 0 命中。
- `OptionDisplayPatch.dll` **41,472 B / 942649CFCF05**（`DLLBin`、`GameData\ModdableLogicDLLs`、`BepInEx\plugins\ChineseTranslation` 三处一致）；`dump-ldstr` 中 `Economy & Defense` 与 `经济与防御` 均在。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；备份 `_backup\game_20261203_221305.zip`。未启动游戏。
## 十二、科技分组悬浮提示与旗舰标签（2026-12-03）

**现象**：科技侧栏分组头悬浮提示仍英文——`Click to hide or show the Flagships.`；另一组显示 `Click to hide or show the 舰体.`，句子框架仍是英文。

**根因**：`Window_InGameSidebarScience/btnScienceTech::HandleMouseover` 用两条 `Click to hide or show the ` 前缀加分组标签运行时拼接；`Flagships` 等分组标签未进 `ScienceGroupMap`，所以后缀露英文；句号是单独 ldstr `"."`。

**处理**：
- `OptionDisplayPatch.ScienceGroupMap` 增加 `Flagships → 旗舰`、`Fleets/Flagships → 舰队/旗舰`、`Battlestations → 战斗空间站`、`Fleets/Battlestations → 舰队/战斗空间站`、`Cities → 城市`、`Fleets/Cities → 舰队/城市`。
- 新增 `PatchScienceGroupTooltip`，在 `btnScienceTech::HandleMouseover` 上挂 `ScienceGroupTooltipTranspiler`：
  - `Click to hide or show the ` → `点击隐藏或显示 `（两处）。
  - 句号 `.` → `。`（限定出现次数 1、前一条 ldstr 为前缀）。
  - ` techs. Flagship upgrades are always shown.` → ` 项科技。旗舰升级始终显示。`

**预期读法**：`点击隐藏或显示 旗舰。` / `点击隐藏或显示 舰体。`；带 `techs` 的长句读作 `点击隐藏或显示 旗舰 项科技。旗舰升级始终显示。`

**验证**：
- `OptionDisplayPatch.dll` **42,496 B / 31B3BAF3A5B3**（`DLLBin`、`GameData\ModdableLogicDLLs`、`BepInEx\plugins\ChineseTranslation` 三处一致）。
- `dump-ldstr` 已含 `点击隐藏或显示 `、` 项科技。旗舰升级始终显示。`、`旗舰`、`舰队/旗舰`、`战斗空间站`、`城市`。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；备份 `_backup\game_20261203_221954.zip`。未启动游戏。
## 十三、牵引范围短提示 albedo/engine 露英文（2026-12-03）

**现象**：单位悬浮提示显示 `仅瞄准 albedo 小于 0.40 和 engine 小于 18.00 gx.`，不是汉化回退，而是 `WriteTractorRangeInfo` 的短模式（`WriteFull=false`）原本走 `albedo/engine/mass` 字面量，完整模式才走 `反照率/引擎功率/质量`。

**处理**：`OptionDisplayPatch` 新增 `PatchTractorRangeInfo`，对 `Window_InGameHoverEntityInfo::WriteTractorRangeInfo` 与 `Window_PrototypeInGameHoverEntityInfo::WriteTractorRangeInfo`（3 参重载）挂 `TractorRangeTranspiler`：
- `albedo → 反照率`
- `engine → 引擎功率`
- `mass → 质量`
- 句末 `.  → 。  `（仅该显示方法）

**预期读法**：`仅瞄准 反照率 小于 0.40 和 引擎功率 小于 18.00 gx。`

**验证**：
- `OptionDisplayPatch.dll` **43,008 B / C9B13D2799B0**（`DLLBin`、`GameData\ModdableLogicDLLs`、`BepInEx\plugins\ChineseTranslation` 三处一致）。
- `dump-ldstr` 已含 `albedo`、`反照率`、`engine`、`引擎功率`、`mass`、`质量`、`。  `，说明规则已编译。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；备份 `_backup\game_20261203_222505.zip`。未启动游戏。
## 十四、6.012 Reaper Corruption 重打（2026-12-04）

**背景**：Steam 于 12-03 20:01 标记更新（`27076104 → 27129303`，约 10.4 MB），12-04 22:02 落盘。三份 `GameData\ModdableLogicDLLs\AIWarExternal*.dll` 与全部 XML 被换回原版；`BepInEx\plugins\ChineseTranslation` 不在 depot 内，保留。新版本 `6012_ReaperCorruption`（December 3rd, 2026）。

**XML**：`localize_xml.py build` 出 629 文件、替换 23,255 处。首轮 7 处未命中，均为 6.012 新增玩家类型前缀（`Spire Empire `、`Dyson Empire `、`Dyson Sidekick `、`Player Ark Sidekick `、`Scourge Empire `、`Uncontrolled Ark Sidekick `、`DZ Sidekick `，原文带尾随空格），补进 `zh_tm.tsv` 后缺口 0，`translation_gaps.tsv` 仅表头。

**外部 DLL**：`patch_external_dlls.py --refresh-base` 取新基线后重打（`replaced=9897`），英文字面量池 18,843 → 19,074。
- `AIWarExternalCode.dll` 4,199,424 B / **4DC188DB6D92**（基线 `D2CBAAF29B5F…`）
- `AIWarExternalDeepProcessingCode.dll` 2,033,152 B / **B5FD4C5AC435**（基线 `F95969B77E6D…`）
- `AIWarExternalVisualizationCode.dll` 310,272 B / **7A96DE5B46C9**（基线 `FBAA631BC47E…`）
- `verify_audit_entries.py`：407 / 98 / 11 条，错误 0。
- `DLLBin` 与游戏 `ModdableLogicDLLs` 三份哈希一致。

**核心 DLL**：`ArcenAIW2Core`（1,996,288 B / `C2ECF999E2E8C833`）、`ArcenUniversal`（1,221,632 B / `2B4D7782E326A3C0`）、`ArcenAIW2Visualization`（177,664 B / `4C8D026B21595312`）虽被更新，但 `dump-ldstr` 字面量集合与 6.011 完全一致（7,043 / 3,341 / 540），只改代码未改串。按新原版重打：
- `ArcenUniversal` 重抽 `full.json`/`extract.json` 并 `merge_all.py --force` 重建（162 条，无回归），另两份沿用原 `merged.json`；`ilpatch patch` 就地打补丁。
- `verify_patch.py`：**794 / 162 / 13** applied，三份均 0 missing。
- 产物：`ArcenAIW2Core.dll` 1,961,984 B / **F76C8DF2905E42FF**；`ArcenUniversal.dll` 1,207,808 B / **0F54DDF4B6115393**；`ArcenAIW2Visualization.dll` 176,640 B / **898E0F2D5F810608**。仓库 `PatchedAssemblies` 与游戏侧一致。

**部署**：`deploy.ps1 -Force -IncludeExternalDlls`（23:15:18 落盘，809 XML 校验 0 失败），备份 `_backup\game_20261204_231549.zip`。核心 DLL 于 23:17 单独覆盖到游戏 `PatchedAssemblies`。未启动游戏。

**遗留**：按 ctx 原文字面量直接比对（udit/_dump/AIWarExternalCode.ctx.tsv 新档 vs .prev6011 旧档，再排除字典已有译文），6.012 新增且未译的显示路径字符串约 **399 条**，集中在 TooltipHandler（80）、MouseoverHandler（72）、HandleMouseover（66）、ContentGetter（40）等，含少量单词标签（ABSORB、Dark Spire）。此前 642 / 348 两数均不可用：AIWarExternalCode.cand.tsv 是旧版残留，字面量带一层转义且与 6.012 池不一致。

## 十五、6.012 新增显示串补译（2026-12-04 深夜 ~ 12-05 凌晨）

**口径修正**：十四节末尾的「约 399 条」是粗估。本轮按 `audit\_dump\AIWarExternalCode.ctx.tsv` 与 `.prev6011` 的原文字面量逐条比对（排除既有译文、安全闸、含中文串），6.012 新增未译串 **705 条**（唯一字面量）；再按方法名筛出显示路径 **321 条**，调试/仿真/日志方法整体剔除 384 条。

**流程**：`tools\_new_6012_list.py`（总表）→ `tools\_new_6012_split.py`（按主题切 5 片到 `audit\_dump\p6012\p1..p5.tsv`）→ 五路并行判定与翻译（规则见 `audit\_dump\p6012\README_TASK.md`）→ `tools\_p6012_fix.py`（复核后修正 8 处语序/术语）→ `tools\_p6012_check.py`（0 问题）→ `tools\_p6012_merge.py --apply` → `patch_external_dlls.py` → `tools\_p6012_verify.py`。

| 片 | 主题 | 候选 | 已译 | 保留英文 |
|---|---|---:|---:|---:|
| P1 | Malware / Reaper / Chrysalis / Fissure | 19 | 16 | 3 |
| P2 | Dark Zenith / Zenith Architrave / Epistyle / Fimbulwinter / Lamassu | 64 | 44 | 20 |
| P3 | Spire / Scourge / Dyson / Templar / Armada / Apkallu / Necromancer | 90 | 85 | 5 |
| P4 | Window_* 界面（舰队指标、悬浮、经济/生产、快捷开始、存档菜单） | 67 | 37 | 30 |
| P5 | 通用显示路径（各派 TooltipHandler 前后缀、入侵选项、目标文本、存档失败提示） | 81 | 60 | 21 |
| **合计** | | **321** | **242** | **79** |

**保留 79 条分类**：富文本/排版标签壳 39（`</color>\n`、`<pos=20>`、`<size=55%><smallcaps>` 之类）、调试/异常/追踪日志 31、兜底占位与单位后缀 6（`UNKNOWN FACTION. Is bug`、`s`/`s.`、`Fire`、`Sphere`）。逐条理由见 `audit\_dump\p6012\keep_p1..p5.tsv`。

**术语新增**（音译并与 TM 对齐）：Esangil 埃桑吉尔、Magur 马古尔、Conduit 导管、Chthonos 克托诺斯、Alkahest 阿尔卡赫斯特、Jormugandr 约尔蒙冈德、Nadir 纳迪尔、Zenith Architrave 天顶额枋。既有 Temen/特门、Ziggurat/金字形神塔、Epistyle/额枋、Malware/恶意软件、Breach/突破、Orichalcum/奥利哈钢 等继续沿用。

**产物**：`AIWarExternalCode.dll` 4,182,528 B / **9F87DA6D91F0**（基线 `D2CBAAF29B5F…`，上一版 4DC188DB6D92）。`manual_zh.AIWarExternalCode.tsv` 407 → **649** 条。

**验证**：
- `patch_external_dlls.py`：`original=39301 replaced=10161 skipped=29140 dropped=0`；含中文 ldstr 5,900 / 18,842；安全闸 3 条比较键保留英文。
- `verify_audit_entries.py --asm AIWarExternalCode`：649 条 / 错误 0 / 警告 0 / 占位符 0 / 冲突 0。
- `tools\_p6012_verify.py`：242 / 242 条英文原文已从 `DLLBin` 与游戏侧 DLL 消失，译文全部命中。
- `deploy.ps1 -Force -IncludeExternalDlls`（12-04 23:53 落盘），备份 `_backup\game_20261204_235316.zip`；`DLLBin` 与 `GameData\ModdableLogicDLLs` 九份 DLL 哈希全部 SAME。未启动游戏。

**遗留**：Hunter / Warden / Marauder / Zenith Architrave 的 `Get*StateForDisplay` 状态面板仍夹有 6.011 存量英文（如 ` Marauder Fireteams for  <`），不属「6.012 新增」口径；若要收口，另开一轮按 `Get*StateForDisplay` 方法族整段处理。

## 十六、派系状态面板收口（Hunter / Warden / Marauder / 天顶额枋，2026-12-05）

**范围**：`AIHunterFactionBaseInfo::GetHunterFleetStateForDisplay`、`AIWardenFactionBaseInfo::GetWardenFleetStateForDisplay`、`MarauderFactionBaseInfo::GetMarauderStateForDisplay`、`ZenithArchitraveFactionBaseInfo::GetZenithArchitraveStateForDisplay` 四个方法内的存量英文（第十五节遗留）。做法仍以 `dnlib` 按 IL 偏移还原整句（`tools\_dump_state.ps1`），不逐条硬翻。

**两层处理**：
1. **字典覆盖层**（`manual_zh.AIWarExternalCode.tsv`，42 条）：只收全局唯一、或全局语义一致的字面量。含 9 条**旧译修正**——` has ` 误作「列火车」、` Marauder Fireteams for  <` 误作「> 的 」、`Zenith Architrave` 误作「天顶拱顶石」、`No fireteams`「没有火队」、`Not in fireteam mode`「未处于火队模式」、Warden 总强度整句英文、`:>` 半角冒号、`\nState of ` 多余尾空格等。
2. **方法级规则**（`OptionDisplayPatch`，4 个转写器 / 6 条 `LitRule`）：` seconds.\n` 是跨 13 个方法共用的后缀，字典旧值「 秒后入侵。」会串到先驱生成、领地扩张等句子；改为「 秒后。」后，在 Marauder / 天顶额枋方法内按「前一个字面量」定向补动词（入侵 / 生成 / 扩张领地），另把 ` seconds\n` 补成「秒后攻击我」、Hunter/Warden 结尾句号改中文句号。

**结果**：四个面板除颜色值（`a1ffa1` 等）与内部键（`CivilWarEnabled`、`...-strengthPerPlanet`）外，全部为中文；`>:` 改全角、`).` 改「）。」。

**验证**：
- `tools\_p6012_check.py` / `tools\_p6012_verify.py`：42 / 42 条英文原文已从游戏侧 DLL 消失、译文命中；第十五节 242 条复检仍 0 问题。
- `verify_audit_entries.py --asm AIWarExternalCode`：690 条 / 错误 0 / 警告 0 / 占位符 0 / 冲突 0。
- `patch_external_dlls.py`：`replaced=10211 skipped=29090 dropped=0`；含中文 ldstr 5,933 / 18,842。

**产物**：`AIWarExternalCode.dll` 4,181,504 B / **451BD69A822F**；`OptionDisplayPatch.dll` **E5D96B4294E7**（DLLBin、GameData\ModdableLogicDLLs、BepInEx\plugins\ChineseTranslation 三处一致）。

**部署**：`deploy.ps1 -Force -IncludeExternalDlls`（17:43 落盘，9 份 DLL + 插件），备份 `_backup\game_20261205_174348.zip`。游戏未运行。

## 十七、「总计 / Total」片段一族收口（2026-12-05）

**范围**：`Get*StateForDisplay` 之外、Hunter/Warden 那类「总计：N 目标星球 X」旧句里夹的半角括号与英文单位，并顺带把同类 `Total:` / `总计` 片段整体扫一遍。先按 IL 偏移还原整句（`tools\_scan_lits.ps1` 按 `Total|总计` 扫当前 DLL 命中 109 处，`tools\_dump_methods.ps1` 再逐方法转储），据此区分「字典可收」与「必须落在方法规则」。

**真问题与落点**：
1. **字典覆盖层 21 条**（`manual_zh.AIWarExternalCode.tsv`）：` Target Planet ` → 「，目标星球 」（Hunter/Warden 总计行语序为「总计：<强度> 目标星球 <名>」，补逗号）；`Null Target Planet\n\n` → 「无目标星球\n\n」；哨站 ` (Mark ` → 「（等级 」、`one of ` → 「共 」、` ship types, such as ` → 「 种舰船，例如 」、` AIP)</color>` → 「 AI 进度）</color>」；朝圣者 ` runs, `/` run, `/`average `/` Temen):  `/`returned empty`；天灾 `Total Scourge Strength in `、` fireteams: <color=#ff0000>`；暗黑天顶 `Total DZ Strength: <color=#ff0000>`；入侵 ` Total Estimate: `；`\nHere is how you got your Essence: \n` → 「\n以下是你获取精华的方式：\n」（顺手清掉句内残留 Essence）；以及 5 种 `</color>.` 句末半角句号变体（`. ` / `.\n` / `.\n ` / `.\n\n` / `.</b>`）。
2. **方法级规则（`OptionDisplayPatch`，5 个转写器 + 6 个挂钩）**：`Window_EnergyPopout::GetColumnLabel`（列头 Unit/Units/Count/Each/Hidden/Own/From planet owner/Share/Total 九个共用短串，只在列头方法内替换）；`Window_InGameSidebarOutguard::GetExpectedSummonStrength`（`（等级 ` 后的 `)` 改全角、`   <color=#888888>(+` 改全角括号）；`tFactionResource3::AppendPilgrimHistory`（` (` → 「（」）；`tNecromancerEsssence::GetNecromancerAcquisitionHistory`（2 参重载，`\n总计 ` 后的 `: ` → 「：」）；`tThreat::ThreatWindow_FillText`（` (+` → 「（+」、`<1` 后的 `)` → 「）」、「.\n」→「。\n」）。Hunter 的句末句号沿用第十六节 `HunterStateTranspiler` 现有 `.\n` 规则，未重复挂钩。

**两处判据纠偏**（写进流程，供后续复用）：
- `\n以下是你获取 Essence 的方式：\n` 并不是 DLL 里的英文原文，而是早前字典把 `\nHere is how you got your Essence: \n` 译成的中文值；拿中文串当键永远打不上补丁。凡「改译已中文化串」必须先反查字典值定位英文键。
- ` Target Planet ` 与 ` attack waves on planet ` 都指向「 目标星球 」；`ilpatch` 一次映射不链式，中文→中文的二次覆盖对原始 ldstr 无效，必须在英文键上直接写最终译文。同时删掉 tsv 中两条已失效的中文键行（` 目标星球 `、`\n以下是你获取 Essence 的方式：\n`）。

**保留英文（正当项）**：颜色值（`a1ffa1`/`ff0000`/`ff0909`/`ffce78`）、内部键（`HumanMarauders`、`ZenithArchitrave`、`DarkZenithSvikari` 等派系键、`Debug_Tooltip`、`ForApkallu`）、调试串（`threat entity {0} on {1} …`）、数字格式 `#,##0`。

**验证**：
- `patch_external_dlls.py`（无 `--refresh-base`）：`original=39301 replaced=10251 skipped=29050 dropped=0`；含中文 ldstr 5,945 / 18,841。
- `verify_audit_entries.py --asm AIWarExternalCode`：711 条 / 错误 0 / 警告 0 / 占位符 0 / 冲突 0。注：该脚本读 `audit\_dump\AIWarExternalCode.json`，本轮误用译文产物刷新导致 691 条假报「原文不在池」，已改用基线 `DLLBin\_base\AIWarExternalCode.dll` 重抽（19,074 条）。
- `tools\_p6012_verify.py DLLBin\AIWarExternalCode.dll audit\_dump\p6012\zh_total.tsv`：21 / 21 条英文原文消失、译文命中，问题 0。
- IL 复核：Hunter 总计行现为「总计：<强度>，目标星球 <名>」，`空目标星球` 已归零；哨站 `（等级 `、朝圣者 `（…特门）：` 均已成形。

**产物**：`AIWarExternalCode.dll` 4,181,504 B / **29BB4276E1BD**；`OptionDisplayPatch.dll` **6A88D7C4F6F9**（DLLBin、GameData\ModdableLogicDLLs、BepInEx\plugins\ChineseTranslation 三处一致）。

**部署**：`deploy.ps1 -Force -IncludeExternalDlls`（17:52 落盘），备份 `_backup\game_20261205_175317.zip`。游戏未运行（`Get-Process AIWar2` 无输出）。

## 十八、6.015 Unity 6 引擎升级整轮重打（2026-12-12）

**版本变更**：6013_DamageMultipliers → 6014_UnityUpgrade → 6015_WormholeNameFix，Steam build 27329168，12-12 14:01 落盘。Unity 2021.3.45f2 → **6000.3.30f1（Unity 6.3）**，仍是 Mono（`MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll`），无 IL2CPP。新原版基线：Core 2,012,160 / `B4CF6AE88728899B`，Universal 1,240,576 / `1D1D9B86464558F4`，Visualization 193,536 / `DA8A8588831CB2F5`；外部三份 4,568,576 / `06F1897CC3688921`、2,059,264 / `FCD9870035D2BA45`、320,000 / `7AE8B17C85AF0572`。

**BepInEx 侧**：升级 **5.4.23.6 + Doorstop 4.6**（官方 win_x64 包），`doorstop_config.ini` 保留 `dll_search_path_override = PatchedAssemblies`。注意：升级后游戏目录一度又变回 5.4.23.2 + 4.3（`BepInEx.dll` 文件版本 5.4.23.2、winhttp 4.3），必须核对文件版本而不是只看日志行；项目内 `BepInEx\core`、`winhttp.dll`、`.doorstop_version` 同步升级，否则 `deploy.ps1` 会把旧框架铺回游戏。

**本轮定位的三个真问题**：
1. **旧核心 DLL 被 deploy 铺回**：`deploy.ps1` 从仓库 `PatchedAssemblies\` 部署核心 DLL，而仓库里还是 6.012 的产物；游戏里表现为 `MissingMethodException: Arcen.Universal.ArcenFramerateTracker.LapSection(int,long)`、随即 `level0 is corrupted` 崩溃。正确做法是把新原版打好的补丁写进**仓库** `PatchedAssemblies\` 再部署，不能只改游戏侧目录。
2. **`Placement Mode Gimbal` 是对象名**：`ArcenAIW2Visualization` 里这条字面量被当显示文本译成「放置模式万向节」，Unity 6 下启动即崩（同样报 `level0 corrupted`，本质是对象查找失败）。已加入 `tools\ilpatch\dll_key_strings.txt` 安全闸，译文回退英文；逐个 DLL 替换定位，Universal/Core 单独替换均正常。
3. **状态面板方法由 static 变 instance**：6.015 把 `GetHunterFleetStateForDisplay` / `GetWardenFleetStateForDisplay` / `GetMarauderStateForDisplay` / `GetZenithArchitraveStateForDisplay` / `tThreat::ThreatWindow_FillText` 改成实例方法，`PatchTooltipMethod` 只按 `Static` 反射导致 5 个挂钩「方法未找到」。`BindingFlags` 补 `Instance` 后 47 个挂钩全部命中、0 未找到。

**XML**：`localize_xml.py build` → 632 个文件 / 23,330 处替换 / 结构自检 0 失败；缺口从 72 条（71 条唯一）补到 **0**（`AdditionalBalancedBeacons` 平衡信标全档描述、`DysonSidekick` 日志、`KDL_Input_Central` 伤害倍率说明等，共写入 119 行词条）。

**外部 DLL**（`patch_external_dlls.py --refresh-base` 一次）：`AIWarExternalCode` 39,346 条 ldstr / 替换 10,122；`AIWarExternalDeepProcessingCode` 13,524 / 364；`AIWarExternalVisualizationCode` 1,242 / 122；含中文 5,867 / 204 / 110。`verify_audit_entries` 711 / 98 / 11 条，错误 0。字面量池按新基线重抽（19,159 / 7,515 / 845）。

**核心 DLL**（新原版 dump-ldstr → extract → `merge_all.py --force` → `ilpatch patch`）：Core 7,142 条骨架 / 译 794、Universal 3,377 / 162、Visualization 552 / 12；`verify_patch.py` 三份 **0 missing**。骨架较上版 Core +99 条（新版本新增字面量，本轮未译，留待下一轮）。

**修复后冒烟**：`BepInEx\LogOutput.log` 里 `AssemblyRedirector` 三份核心 DLL 全部替换成功；7 个插件全部加载；`OptionDisplayPatch` 映射 125 条、**47 个补丁挂钩全部挂载、0 个「方法未找到」**；`AITypeDisplayPatch`、`WorldTMPFontPatch`、`I18NFont4UnityGame`、`ArcenUIAssetRedirect` 正常。主菜单截图确认全中文、版本 `v 6.015`，随后正常退出（`Get-Process AIWar2` 无运行实例）。

**产物（游戏侧现行版本）**：

| DLL | 字节 | SHA-256 前 16 |
|---|---|---|
| `PatchedAssemblies\ArcenAIW2Core.dll` | 1,977,856 | `A88EFCDF38D95462` |
| `PatchedAssemblies\ArcenUniversal.dll` | 1,226,752 | `7EEB2659992475C3` |
| `PatchedAssemblies\ArcenAIW2Visualization.dll` | 192,512 | `8C57F2F517EC4333` |
| `GameData\ModdableLogicDLLs\AIWarExternalCode.dll` | 4,192,768 | `4459F3D0E8E3CF02` |
| `GameData\ModdableLogicDLLs\AIWarExternalDeepProcessingCode.dll` | 2,039,296 | `B9F1B43261465BCA` |
| `GameData\ModdableLogicDLLs\AIWarExternalVisualizationCode.dll` | 309,248 | `B2395E6FD750A9F1` |
| `BepInEx\plugins\ChineseTranslation\OptionDisplayPatch.dll` | 46,592 | `1B3EA5D78CF8F300` |

**备份**：`_backup\game_20261212_153503.zip`（部署前，3,268 文件 / 169.0 MB → 54.7 MB）。仓库 `PatchedAssemblies\*.bak`、`DLLBin\*.bak`、上轮 6.012 产物、`DLLBin` 里遗留的 7 月 `ArcenAIW2Visualization.dll`（会被 deploy 误铺进 `GameData\ModdableLogicDLLs`）均已清理，只保留现役版本。游戏目录 `BepInEx\core` 另有 9 个 `*.stale`（旧 5.4.23.2 副本，被已退出进程残留的映射段占用，重启后可删，文件名不参与加载）。

**遗留**：①~~主菜单底部日期仍为 `December 11th, 2026`（日期格式串，待定是否改中文格式）~~ → 已于第十九节改中文格式；②6.015 新增字面量（Core 骨架 +99 等）尚未翻译，需按 6.012 的口径单独补一轮；③`OptionDisplayPatch` 的 5 个状态面板转写器已随实例方法修复生效，但 Unity 6 下 `tThreat` 面板的 ` (+` / `<1` 锚点规则需进游戏看一次实测。

## 十九、主菜单版本日期改中文格式（2026-12-12）

**链路**：主菜单底部一行由 `Arcen.AIW2.External.Window_MainMenu+tVersion::GetTextToShowFromVolatile` 拼出：`"v " + 版本号 + ", 最后更新 " + GameVersionTable.Instance.CurrentVersion.ReleaseDateText`。日期不是 `DateTime` 格式化，而是 XML 数据——`GameData\Configuration\GameVersion\KDL_GameVersions.xml` 每个 `<game_version>` 的 `release_date_text` 属性，原版写的是英文长日期（`December 11th, 2026`）。全代码只有这一处引用 `ReleaseDateText`，不参与任何 `==`/存档/版本比较，纯显示。

**改法**：`tools\localize_xml.py build` 时对 `release_date_text` 做确定性转换，不占 TM、不新增 895 条日期词条：匹配 `Month D(st|nd|rd|th), YYYY`（含 `Feb`/`Mar` 等缩写月份）→ `YYYY年M月D日`；不匹配的占位值（`????`、`Unreleased`、空串、`Never, This IS Fake`）原样保留。上游以后新增版本只需更新 XML，日期自动中文化，不会回到英文。

**重建**：源必须是纯英文原版——用 6.015 首轮部署前备份 `_backup\game_20261212_151120.zip`（抽样 200 个 XML，CJK 0）而非已中文化的游戏目录：
`python tools\localize_xml.py build --from-zip _backup\game_20261212_151120.zip` → 633 文件 / 替换 23,330 处 / 日期转中文 **888** 处 / 缺口 0 / 结构自检 0 失败。与上一版 `build_output` 逐文件 SHA-256 比对：**仅新增 `GameData\Configuration\GameVersion\KDL_GameVersions.xml`，其余 632 个文件字节完全一致**。

**部署**：`deploy.ps1 -Force`（部署前自动备份 `_backup\game_20261212_160716.zip`，58,109,351 B），633 个 XML 铺入 `GameData\Configuration`。部署后核对：
- 游戏侧 `KDL_GameVersions.xml`：`release_date_text` 中文日期 888 条、英文日期残留 0 条；当前版本行 `6015_WormholeNameFix … release_date_text="2026年12月11日"`。
- 外部三份 DLL、`OptionDisplayPatch.dll`、`PatchedAssemblies` 三份核心 DLL 与仓库哈希全部 SAME（本轮未改 DLL）。
- 未启动游戏：纯显示数据，`localize_xml.py` 已对全部输出做 XML 解析自检（0 失败）；主菜单实际渲染待下次进游戏顺带确认。

## 二十、图标/数字粘连收口：原生拉丁字体 + CJK 回退（2026-12-12）

**现象**：6.015（Unity 6）下工具提示里的英文/数字挤在一起（`1,0Ø` 两个 0 叠成一个、`ATTACK BONUS` 粘连），部分文本正常、部分异常。

**根因**：汉化强制所有 TMP 文本使用 2021 版 Unity 烘的 `mi_sans SDF`。Unity 6 的 TMP 对旧版动态字体资产的拉丁 advance 解析偏窄，字形画得比占位宽；中文全角字形自带边距，所以只有拉丁/数字出问题。`TMP_FontAsset.CreateFontAsset` 在 Unity 6 下必然抛 `UnityException: Failed to create texture because of invalid parameters`（旧 TMP 用 Alpha8 建图集），运行时重建字体不可行。

**最终做法**（`FontMetricsFix.dll` + `DLLSource\FontMetricsFix`）：
1. 不再让正文走 `mi_sans`：拉丁字母/数字改用游戏原生 SDF 字体（`LiberationSans SDF`，缺则 `TitilliumWeb-Regular SDF`），中文缺字通过 `fallbackFontAssetTable` / `TMP_Settings.fallbackFontAssets` 回退到 `mi_sans SDF`。
2. 把 `WorldTMPFontPatch.cachedTMPFont` 反射替换为原生字体，阻止其把文本强制改回 `mi_sans`。
3. 每秒扫描所有活动 `TMP_Text`，仍挂在 `mi_sans` 上的（插件加载前已生成的）改回原生字体，持续 120 秒，覆盖晚创建的 UI。
4. `AssetBundle.LoadFromFile` 按内容去重：复用 `GetAllLoadedAssetBundles()` 里已加载的 `mi_sans` 包，避免第二次加载返回 null。

**验证**：用户实机运行、进图游玩确认全部显示正常，无粘连、无报错、中文正常。这是 6.015 下效果最好的一版。

## 二十一、6.016 GeneralFixes 更新整轮重打（2026-12-18）

**版本变更**：6015_WormholeNameFix → **6016_GeneralFixes**（原版 release_date_text `December 14th, 2026`，构建时自动转 `2026年12月14日`）；Steam build 27393630，12-15 10:26 落盘，更新写入 775 个文件。

**6.016 原版改动（对照 6.015 原版备份 zip）**：XML 仅 5 个文件有内容变化——`KDL_Ships_FleetShips.xml` 与 `XMLMods\DysonSidekick\GameEntity\DS_Drones.xml` 增 `drone_not_from_design_template="true"`；`KDL_Ships_LargeScary.xml` 增 `visuals_scale_multiplier="75"`；`KDL_GameVersions.xml` 增 6016 条目；`TextVarMaps_Vanilla.xml` 模板 `backspace`→`title`、`indent=3.6em`、`space=-0.2em`（非显示属性，不走 TM）。**无新增玩家可见文本**。

**6.016 原版基线哈希（SHA-256 前 16）**：

| DLL / 资源 | 字节 | SHA-256 前 16 |
|---|---|---|
| `AIWar2_Data\Managed\ArcenAIW2Core.dll` | 2,012,672 | `D688EA28550BBFB1` |
| `AIWar2_Data\Managed\ArcenUniversal.dll` | 1,241,600 | `6DC01BBB20D5AFE2` |
| `AIWar2_Data\Managed\ArcenAIW2Visualization.dll` | 193,536 | `0F2913D885EC96B9` |
| `GameData\ModdableLogicDLLs\AIWarExternalCode.dll` | 4,570,112 | `F40F02F77C3608D0` |
| `GameData\ModdableLogicDLLs\AIWarExternalDeepProcessingCode.dll` | 2,060,288 | `56758177763EF7BD` |
| `GameData\ModdableLogicDLLs\AIWarExternalVisualizationCode.dll` | 320,000 | `223BEB03F1FCF76F` |
| `AssetBundles_Win\arcenui` | 221,889,056 | `846035130CA988F9`（12-12 14:01，6.016 未变） |

**残留中文文件的处理**：Steam 更新只覆盖了 627/633 个已部署 XML；剩下 6 个 6.015 部署的中文文件（`XMLMods\DysonSidekick\TechUpgrade\SpireSidekick_Techs.xml`、`XMLMods\MacrophageHistiocytes\...\MacrophageHistiocytes.xml`、`XMLMods\Poi\DeathEffectType\Poi_DeathEffects.xml`、`XMLMods\Reclaimers\ShipClassData\CLAIM_ShipClass.xml`、`Expansions\2_Zenith_Onslaught\...\Z_Fleets.xml`、`Expansions\3_The_Neinzul_Abyss\...\NA_ObjectiveCategories.xml`，时间戳仍是 12-12 16:06）Steam 未动（6.016 没改这些文件）。先按 6.015 原版备份 `_backup\game_20261212_151120.zip` 把这 6 个恢复为英文，再 `localize_xml.py build` → **633 文件 / 替换 23,330 处 / 未命中 0 / 保留英文 983 / 新增选项显示名 3 / 日期转中文 889 / 自检 0 失败**。

**工具链修复**：
- `tools/check_update.ps1` 移到 `tools/` 后 `$translationDir=$PSScriptRoot` / `$gameDir=Split-Path $PSScriptRoot -Parent` 差了一级，`KDL_GameVersions.xml` 找不到直接报错。已改为 `$translationDir=Split-Path $PSScriptRoot -Parent`、`$gameDir=Split-Path $translationDir -Parent`。
- 快照要用 **Windows PowerShell 5.1**（`powershell.exe`）跑：pwsh 7 下 `JavaScriptSerializer` 报 `System.Web.UI.WebResourceAttribute` 加载失败，arcenui 字符串数会记成 0。快照 `game_version` 5.825 → **6.16**（XML 189 文件 / 368 串、DLL 源码 824 文件、核心 DLL 3、arcenui 266 串）。`.cs` 字面量统计的 `[linq.Enumerable]::Sum` 报错仍在（只影响打印，不影响快照）。
- `tools/ilpatch/verify_patch.py` 原来硬编码 `bin/Release/net8.0/ilpatch.exe`（目录为空），加回退到 `bin/ilpatch.exe`。

**外部 DLL**：`python tools\patch_external_dlls.py --refresh-base` 一次通过，`patch-code` 全部命中（Ext 8 field / 17 literal，Deep 2 field / 5 literal）。产物：`9BB15347BBD1DC52`（4,183,552 B，含中文 6,178）、`E04B610DCBBFCF9F`（2,040,832 B，204）、`0E8445958A85AAAE`（309,248 B，111）；`external_base.json` 已更新。

**核心 DLL**：新原版 → `dump-ldstr`/`extract` → `merge_all.py --force` → `ilpatch patch` → `verify_patch.py`：Core `E20754088D4E2193`（1,978,368 B，794/794 applied）、Universal `48438675470216EB`（1,228,288 B，162/162）、Visualization `6CA4BFB4F63F2E19`（192,512 B，12/12），三份 **0 pending / 0 missing**。注意：ilpatch 写目标遇到占用会落旁路 `<asm>.new.dll`，必须手工覆盖（本轮三份都走了旁路，已覆盖）。

**部署**：`deploy.ps1 -Force`；自动备份 `_backup\game_20261218_214247.zip`（3,268 文件 / 169.6 MB → 55.3 MB）；XML 校验 809 个 0 失败；Version OK baseline 6.16 = game 6.16；Config 174 + 扩展 128 + XMLMods 331 个 XML、QuickStarts2 95+4 tooltip、TotalConversions 3 文件、8 个 DLL；部署后仓库与游戏侧 8 份 DLL 哈希全部一致；游戏目录中文文件 740 个。arcenui 汉化包（11-02 构建）未重打。**本轮未启动游戏**，主菜单/进图渲染待实机确认。仓库 `DLLBin\*.bak`、`PatchedAssemblies\*.bak` 已清理。


