# -*- coding: utf-8 -*-
"""生成总审计清单 audit/audit_dll_ui.md（由字典/译文文件 + 字面量上下文自动汇总）。

用法: python tools/make_audit_report.py
"""
import io, json, os, collections

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
IP = os.path.join(PROJECT, 'tools', 'ilpatch')
DUMP = os.path.join(PROJECT, 'audit', '_dump')
OUT = os.path.join(PROJECT, 'audit', 'audit_dll_ui.md')

CORE = 'ArcenAIW2Core'
UNIV = 'ArcenUniversal'
VIZ = 'ArcenAIW2Visualization'
EXT = 'AIWarExternalCode'
DEEP = 'AIWarExternalDeepProcessingCode'
VIZEXT = 'AIWarExternalVisualizationCode'


def load_ctx(asm):
    p = os.path.join(DUMP, asm + '.ctx.tsv')
    d = collections.defaultdict(list)
    if not os.path.exists(p):
        return d
    for i, ln in enumerate(io.open(p, encoding='utf-8')):
        if i == 0:
            continue
        parts = ln.rstrip('\n').split('\t')
        if len(parts) < 4:
            continue
        _, method, off, lit = parts[0], parts[1], parts[2], '\t'.join(parts[3:])
        real = lit.replace('\\n', '\n').replace('\\t', '\t').replace('\\\\', '\\')
        d[real].append((method, off))
    return d


def diff_merged(asm):
    new = json.load(io.open(os.path.join(IP, asm + '.merged.json'), encoding='utf-8'))
    old = json.load(io.open(os.path.join(IP, asm + '.merged.json.before_audit'), encoding='utf-8'))
    out = []
    for k, v in new.items():
        if v and (k not in old or old.get(k) != v):
            out.append((k, v))
    return out


def load_tsv(asm):
    p = os.path.join(IP, 'manual_zh.%s.tsv' % asm)
    out = []
    if not os.path.exists(p):
        return out
    for ln in io.open(p, encoding='utf-8-sig'):
        ln = ln.rstrip('\n')
        if not ln or ln.startswith('#') or '\t' not in ln:
            continue
        en, zh = ln.split('\t', 1)
        en = en.replace('\\n', '\n').replace('\\t', '\t')
        zh = zh.replace('\\n', '\n').replace('\\t', '\t')
        if en and zh:
            out.append((en, zh))
    return out


def cell(s, n=110):
    s = s.replace('|', '\\|').replace('\n', '\\n').replace('\t', '\\t')
    return s if len(s) <= n else s[:n] + '…'


def locate(ctx, lit):
    hits = ctx.get(lit)
    if not hits:
        return '—', '—'
    method, off = hits[0]
    return method, off


SECTIONS = [
    (CORE, '核心逻辑 ArcenAIW2Core（PatchedAssemblies）', diff_merged),
    (UNIV, '通用层 ArcenUniversal（PatchedAssemblies）', diff_merged),
    (VIZ, '渲染层 ArcenAIW2Visualization（PatchedAssemblies）', diff_merged),
    (EXT, '外部代码 AIWarExternalCode（DLLBin + IL 补丁）', load_tsv),
    (DEEP, '深处理 AIWarExternalDeepProcessingCode（DLLBin + IL 补丁）', load_tsv),
    (VIZEXT, '外部可视化 AIWarExternalVisualizationCode（DLLBin + IL 补丁）', load_tsv),
]

body = []
counts = []
body.append(u"""
## 三、已修明细（逐条）

下表每行即一次字面量替换：`原文` 是未替换前的 ldstr，`译文` 是打进 DLL 的新 ldstr，`类型::方法` 与 `IL 偏移` 是该字面量在程序集中的位置（同一原文出现在多处时取第一处）。
""")
for asm, title, loader in SECTIONS:
    items = loader(asm)
    ctx = load_ctx(asm)
    counts.append((asm, len(items)))
    body.append('\n### %s\n' % title)
    body.append('本次新增/改写译文 **%d** 条（来源：%s）。\n' % (
        len(items), 'merged.json 与 before_audit 差异' if loader is diff_merged else 'manual_zh.%s.tsv' % asm))
    body.append('| # | 原文 | 译文 | 类型::方法 | IL 偏移 |')
    body.append('|---|---|---|---|---|')
    for i, (en, zh) in enumerate(items, 1):
        m, o = locate(ctx, en)
        body.append('| %d | %s | %s | %s | %s |' % (i, cell(en, 150), cell(zh, 150), cell(m, 70), o))

head = r"""# AI War 2 汉化 · DLL 隐藏英文字段审计清单

审计对象：`D:\\Steam\\steamapps\\common\\AI War 2\\AIWar2_ChineseTranslation`（审计基线 `28bd798`；增量见第九节（`7551721`）与第十节（单位 tooltip 轮））。
口径：只处理**会长到玩家眼前**的 IL 字面量与 BepInEx 显示补丁文本；XML 键、序列化键、控制绑定、调试日志、名称查表键一律不碰。
方法：每帧一条 `ldstr` 上下文（`tools\\dump_literals_ctx.ps1`，dnlib 导出 asm/类型::方法/IL偏移/字面量）→ 按方法名与字面量形状分桶（`tools\\audit_dll_literals.py`：UI / MAYBE / DEBUG / IDENT / SKIP）→ 六路并行人工判定 → `tools\\verify_audit_entries.py` 四道机检（原文在 DLL ldstr 池、未命中安全闸、占位符数量一致、跨文件译法不冲突）。

## 一、汇总

| DLL | 判定条数 | 本次新增/改写译文 | 源码已译·回查核对 | 确认不翻 | 存疑未定 |
|---|---:|---:|---:|---:|---:|
| ArcenAIW2Core | 6,239 | %d | — | 6,194 | 35 |
| ArcenUniversal | 3,184 | %d | — | 3,177 | 4 |
| ArcenAIW2Visualization | 527 | %d | — | 527 | 0 |
| AIWarExternalCode | 13,582 | %d | — | 10,245 | 3,020 |
| AIWarExternalDeepProcessingCode | 7,382 | %d | — | 6,855 | 429 |
| AIWarExternalVisualizationCode | 756 | %d | — | 739 | 6 |
| OptionDisplayPatch | 211 | 0（另有 1 处显示层补丁，见第九节） | 148 | 63 | 0 |
| AITypeDisplayPatch | 17 | 0 | — | 17 | 0 |
| GalaxySettingDisplayPatch | 4 | 0 | — | 4 | 0 |
| WorldTMPFontPatch | 94 | 0 | — | 94 | 0 |
| ArcenUIAssetRedirect | 7 | 0 | — | 7 | 0 |
| **合计** | **32,003** | **%d** | **148** | **27,922** | **3,494** |

`本次新增/改写译文` 全部已落进对应 DLL（`verify_audit_entries.py` 错误 0、警告 0、占位符不一致 0、译法冲突 0）。

## 二、分桶口径与骨架扩容

- **UI 桶**：方法名命中 `Display|Tooltip|GetText|GetName|DisplayName|Title|Label|Button|Header|Sidebar|Popup|Window|Menu|Options|Description|GetDetails|AppendStateForInterface|StateForDisplay|Notification|ChatLog|HUD|Refresh|SetText|Legend` —— 直接进玩家视野的候选。
- **MAYBE 桶**：中性方法名里但"像人话"的字面量，需逐条看方法体确认是否写入 TMP.text / tooltip / 聊天缓冲。
- **DEBUG / IDENT / SKIP 桶**：调试与追踪、驼峰标识与查找键、上下文不足；默认不翻，只在能证明写入路径时改判。
- **安全闸**：`tools\ilpatch\dll_key_strings.txt`（含本轮补入的 `NO`/`YES`/`yes`）、`xml_key_strings.txt`（2,530 条 XML 键）、`never_translate.txt` —— 命中即强制保留英文。
- **骨架扩容（本轮关键修复）**：旧 `ilpatch extract` 带 `LooksTranslatable` 过滤（Trim 后短于 3 字符、或无空格无标点即剔除），导致 ` Cmd`、` Fleet`、` Drones`、` Hacking`、` Move`、` Attack`、` Unnamed` 这类"像代码、其实是舰队称号/订单标签"的碎片永远进不了骨架，2026-07-16 已译过的 ` Cmd→ 中枢` 因此被静默清空。本轮用 `dump-ldstr` 生成 `<asm>.full.json`（Core 7,043 / Universal 3,341 / Visualization 540 条全量字面量），把骨架改为 `extract ∪ full`，并在注入分片时从上一版 `merged.json` 承接已有译文，安全闸与回归检查保留。
""" % (counts[0][1], counts[1][1], counts[2][1], counts[3][1], counts[4][1], counts[5][1], sum(c[1] for c in counts))

tail = u"""

## 四、确认不翻（按类别）

1. **编译期/运行时标识**：`Type.GetType` 的完全限定类型名与程序集片段、`AccessTools.Method` 目标、`nameof`、枚举与字段名（`albedo`、`armor`、`difficulty`……）、InternalName / XML 键 / 存档与元字段名、日志源名（`OptionDisplay`）。
2. **调试与追踪通道**：`ArcenDebugLog`、`LOG.Err`、`tracingBuffer.Add`、`LogSingleLine`、网络序列化管道（SendMessage/Serialize/Write*/Read*）、`DumpWindowInfo`、正则与格式串（`{0}` 日志模板）。
3. **拼接碎片的非文案部分**：纯连接词、单位/计数字面量、颜色码与富文本标签本身。
4. **名称池与专名默认值**：`The Lamassu` 这类 `GetName() ?? 默认值` 兜底串、随机名池条目（已由 XML 侧专名表维护）。
5. **安全闸强制保留**：`tools\\ilpatch\\dll_key_strings.txt` + `xml_key_strings.txt` 命中的比较键（本轮补入 `NO`/`YES`/`yes`——`Text::IsTag` 的 nullToMatch 比较键、Pluralize.NET 不规则词典键），以及 `OK`/`Ok`（可能被当作状态值比较，保留英文待证）。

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
| PatchedAssemblies\\ArcenAIW2Core.dll | 1,961,984 B | A549D3886D04 | SAME |
| PatchedAssemblies\\ArcenUniversal.dll | 1,207,808 B | FDDC2A6C5134 | SAME |
| PatchedAssemblies\\ArcenAIW2Visualization.dll | 176,640 B | C33B8CEAB33B | SAME |
| DLLBin\\AIWarExternalCode.dll | 4,199,424 B | 4D7391FCFC0B | SAME |
| DLLBin\\AIWarExternalDeepProcessingCode.dll | 2,028,544 B | 5CCF0AE8E88E | SAME |
| DLLBin\\AIWarExternalVisualizationCode.dll | 310,272 B | EA61077C621F | SAME |
| DLLBin\\OptionDisplayPatch.dll | 35,840 B | A15318FBC240 | SAME（`ModdableLogicDLLs` 与 `BepInEx\\plugins\\ChineseTranslation` 两处均一致） |

- `verify_patch.py`：Core 794 applied / Universal 162 / Visualization 13，均 0 pending、0 missing。
- IL 补丁 `dropped=0`（Core 原始 ldstr 11,914 / Universal 5,741 / Visualization 616 / ExternalCode 39,301 / DeepProcessing 13,493 / ExternalVisualization 1,251）。
- 部署：`deploy.ps1 -Force -IncludeExternalDlls`，809 个 XML 校验失败 0；备份 `_backup\\game_20261203_203143.zip`（单位 tooltip 显示层轮）。
- 历史残留清理：`GameData\\ModdableLogicDLLs\\OptionDisplayPatch.dll` 原为 9,216 B 旧构建（5A8EE901F86B），`e504826` 后为 29,696 B（7EC4445E476C），`7551721` 后又落回旧值；本轮已重新部署同步为 31,232 B / E98D990C28DD。

## 八、遗留与后续

1. **待启动游戏实测**：退出游戏后立刻执行 `python tools\\check_run.py` 查 `PlayerData\\ArcenDebugLog.txt`（每次启动截断，关键字 `Could not find 'X'`、`XmlException`、`Exception`）。
2. **`GameData\\ModdableLogicDLLs\\ArcenAIW2Visualization.dll`**（165,376 B / 2026-07-18）是 `deploy.ps1` 一直在往里复制的旧版未汉化副本；当前游戏 `Managed` 为 177,664 B（1BCF51B44427），实际渲染走 `PatchedAssemblies` + AssemblyRedirector，故未见异常，属既有行为，本轮未改动。
3. **3,494 条存疑**：需要的是"拼接骨架证据"而非猜译，建议按 DLL 单独开工单，配合运行时截图/日志定位 sink 后再补。
4. 阵营专名（Eanna / Kalu / Apostate / Alkahest / Ichor 等）TM 未覆盖，本轮按音译先落地，若要官方口径需另行拍板。

## 九、增量记录（commit 7551721，2026-12-03）

### 1. 快速开始卡片残留 `Human Empire` —— 存档快照类漏翻

- **现象**：快速开始（QuickStart）卡片显示"简单 · Human Empire"。
- **排查**：XML 侧 `GameData\\Configuration\\PlayerTypeData\\BaseGame_PlayerTypes.xml` 的 `display_name` / `lobby_prefix` / `uncontrolled_name` 已是中文，但卡片文本取的是 QuickStart `.save` 内的 `playerType` 旧英文快照；`.save` 是压缩二进制（3,442 B，非文本），XML 覆盖不到，IL 字面量审计也扫不到——它不在 `ldstr` 池里，属"数据快照不是文案"。
- **处理**：`OptionDisplayPatch` 增加显示层 transpiler：在 `Arcen.AIW2.External.Window_LoadQuickStartMenu+bQuickStart::GetTextToShowFromVolatile` 中对 `difficulty` / `playerType` 字段读取后插入 `TranslateQuickStartMeta`（`Human Empire→人类帝国`、`Spectator→旁观者`）。
- **验证**：游戏内实测卡片显示"简单 · 人类帝国"；`BepInEx\\LogOutput.log` 有 `[Info :OptionDisplay] 快速开始派系名补丁已挂载`，无 Exception / Unrequested 记录。
- **覆盖面**：`PlayerTypeData` 下仅 `HumanEmpire`、`Spectator` 两种玩家类型，均已覆盖；日后 DLC / 模组新增 `player_type` 时需在 `TranslateQuickStartMeta` 补词条，否则新类型仍显英文。

### 2. 生成器属性白名单漏项

`tools\\localize_xml.py` 的 `SAFE_ATTRS` 补入 `lobby_prefix`、`uncontrolled_name`（`uncontrolled_name` 此前被当成标识属性跳过，`lobby_prefix` 未列入安全集），`build_output` 与 `GameData` 的 `BaseGame_PlayerTypes.xml` 已按新白名单重新生成中文。

### 3. 本次复核结论

- `7551721` 后 `GameData\\ModdableLogicDLLs\\OptionDisplayPatch.dll` 停留在 `e504826` 的 29,696 B 旧构建（`BepInEx\\plugins\\ChineseTranslation` 是新的 31,232 B，故游戏内表现正确），已重新部署同步，现三处一致（E98D990C28DD）。
- 静态复核无回归：核心三 DLL `verify_patch.py` 794 / 162 / 13 全 applied、0 pending 0 missing；外部三份译文 317 / 98 / 11 校验 0 错误 0 冲突；`option_display_zh.tsv` 两处部署一致（371C1BA9C8FB）。
- 字面量层结论不变：判定 32,003 / 已修 439 / 确认不翻 27,922 / 存疑 3,494；本次新增的 1 处显示层补丁不在该口径内，单独记在本节。
- 运行日志：今日 10:13 唯一 Exception 是 `SteamApi_Init failed with NoSteamClient`（离线启动，与译文无关）；`check_run.py` 报的 4 条致命全部落在 11/2 的 5.850 旧记录（该脚本按整篇日志扫描，不按启动分段）。

### 4. 新发现：XML `display_name` 层仍有英文残留（未在本次修复）

`tools\\scan_xml_english_names.py` 扫 `build_output`：纯英文 `display_name` / `short_name` / `uncontrolled_name` / `lobby_prefix` 共 **559 次 / 423 种**。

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
- 建议分三批补：基础游戏 111 种 → DLC 26 种 → 常用模组（Generator / DysonSidekick / Reclaimers / Poi 等），补齐后重跑 `python tools\\localize_xml.py build` 再部署。本轮未动，以免半成品混进正式包。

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
- **新增显示专用白名单** `tools\\ilpatch\\display_only_allow.txt`：`Cloaking`/`Recon`/`Hackable`/`Hardened`/`Attritioner`/`Harmonic`/`Electrotoxic` 与 XML 属性值同名而被 `key_strings.txt` 拦下，但逐处核查在 Ext 内只作显示（百科过滤器的 `switch` 比较对象是 XML 的 `FilterStyle.InternalName`，与被补 DLL 无关）。`patch_external_dlls.py` 与 `verify_audit_entries.py` 均已支持该白名单（并在日志里显式计数）。

### 5. 存疑（未落译，下一轮处理）

1. **同名数据键仍需显示层**：`Enabled`/`Disabled`/`Regenerate`/`damage` 四条英文仍会显示；全局替换会破坏比较/派发，需在 `EntityText.Attr`/`EntityText.Systems` 的 `buffer.Add` 处做方法级 transpiler。
2. **跨碎片语序**：`If none remain in the Galaxy`、`the last N … are destroyed`、`1 of N ship lines`、`X out of Y present`、`The number of turrets … added by`、`N seconds` 等中文语序与英文相反或需数字挪位；现按片段对接可读（`由 … 所增加的炮塔及其他防御设施数量`、`3 / 5 在场`），但 `1 of N` 只能成 `1/ N`，若要更顺需显示层整句。
3. **编译排除段**：`EntityText.Writer.cs` 2822–2987 位于 `#if false … #endif`，`Normal`/`Warden`/`Praetorian`/`Hunter`/`Wave`/`Wormhole Invasion` 等威胁列标签不在 DLL 内，本轮不译；威胁列标签由 `OptionDisplayPatch` 的 `ThreatUISnapshot::ColumnLabel` 覆盖。
4. **译名统一**：`Hunters` 既有译法为「猎手」，本轮后缀避开派系名以免与已译后缀冲突；`Cloaking` 统一取「隐形」。

### 6. 验证（静态，未开游戏）

- `verify_audit_entries.py --asm AIWarExternalCode`：374 条 / 错误 0 / 警告 0 / 占位符不一致 0 / 译法冲突 0。
- `patch_external_dlls.py`：Ext `replaced=9850 skipped=29451 dropped=0`，含中文 ldstr 5,628 / 18,840；安全闸 3 条比较键保留英文（对应上节 `damage`/`Enabled`/`Disabled`）。
- `_tooltip_static_check.py`：57 / 57 条英文原文已从打补丁后的 DLL 中消失、中文均能命中。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；`DLLBin` 与 `GameData\\ModdableLogicDLLs` 两处 `AIWarExternalCode.dll` 一致（4,199,424 B / 4D7391FCFC0B），Deep / Viz 未变动（5CCF0AE8E88E / EA61077C621F）。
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
- `tools\\_rule_sim.py` 用 ctx 的 IL 顺序 + 当前字典模拟规则：`EntityAttrText::Write` 命中 9 条、`Prototype::WriteSystemInfo` 6 条、`InGameHover::_WriteSystemInfo` 2 条、`_GetTextForEntity` 3 条、`SystemText::Write` 0 条（空操作），无一条打偏。
- `OptionDisplayPatch.dll` 字面量抽查：`若银河中无一幸存，则 `、`若银河中最后 `、` 条舰船线中的 1 条`、`</color> 个目标各受 `、`，处于 `、`，不在 `、`再生` 均在。
- `OptionDisplayPatch.dll` 35,840 B / A15318FBC240，`DLLBin`、`GameData\\ModdableLogicDLLs`、`BepInEx\\plugins\\ChineseTranslation` 三处一致。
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
| `FleetMetricsBaseInfo::AppendNoMetricsYetExplanation` | `<color=#999999>This fleet hasn't fought a battle on its current planet yet. … resets this data.</color>\n` → `…本舰队尚未在当前星球上打过仗。把旗舰移动到其他星球后，会在那里开启新的战斗并重置这些数据。</color>\n`；`\n<color=#999999>You can see a detailed version in the Fleets sidebar.</color>\n` → `…你可以在「舰队」侧栏里查看详细版本。…` |
| `Window_InGameSidebarFleets/btnFleet::HandleMouseover`、`Window_InGameSidebarShips/btnFleet::WriteFleetHealth` | `</color> for fleet metrics.</color>\n` → `</color> 查看舰队指标。</color>\n`；`</color> for enemy ship metrics.</color>\n` → `</color> 查看敌方舰船指标。</color>\n`；`</color> for full verbose fleet metrics.</color>\n` → `</color> 查看完整详细的舰队指标。</color>\n` |
| `Window_FleetManagementSidebarPopout/bFleetScienceLevel::FillFleetUpgradeTooltipInfo`、`Window_InGameSidebarScience/btnScienceTech::WriteTechTooltip` | `\nTotal strength increase of all ` / `\nTotal strength decrease of all ` → `\n所有`（后接已译的「防御设施/飞船 的总强度变化约为 …」） |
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
- 产物：`AIWarExternalCode.dll` 4,199,424 B / **42383DCD46CC**（`DLLBin` 与 `GameData\\ModdableLogicDLLs` 两处一致）；`OptionDisplayPatch.dll` **38,400 B / 04CC374B720B**（`DLLBin`、`GameData\\ModdableLogicDLLs`、`BepInEx\\plugins\\ChineseTranslation` 三处一致）；Deep / Viz 未重打。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；备份 `_backup\\game_20261203_211604.zip`。未启动游戏（按用户要求）。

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

**一个必须记住的编译事实**：`tSummary::HandleMouseover` 源码里两句解释是 `"…repairing).\\n\\n" + "Taken is …"` 相邻常量，C# 编译器会把它们**合并成一条 ldstr**。按两句分别写字典会全部落空（`verify_audit_entries.py` 报"原文不在 DLL ldstr 池"），必须按合并后的整条建键。本轮先按两句写、机检报错后改为整条，一次修好。

**C. 显示层补丁（`OptionDisplayPatch`，全部方法级，不改数据键）**

| 方法 | 改写 |
|---|---|
| `Window_FleetMetricsPopout+tSummary::GetTextToShowFromVolatile` | `Battle→战斗`、` Recent→（最近）`、三处 `, →，`、` battle/battles→ 场战斗`、` fleet/fleets→ 个舰队`、`   Dealt →   造成 `、`   Taken →   承受 `、`   Avoided →   规避 `、`\\nKills →\\n击杀 `、`   Losses →   损失 `、` (→（`、`%)→%）,`)→）`、句末 `.→。` |
| `Window_FleetMetricsPopout+tHeaderText::GetTextToShowFromVolatile` | `Click →点击 `、` to toggle open and closed→ 开关此面板` |
| `Window_FleetMetricsPopout::GetBattleSlotLabel` | `Now→当前`（槽位编号 `-N` 保留） |
| `ShipListerUtils::WriteTotalResourceDeltaForTechUpgradeOrDowngrade` | 方法内 ` 至 → 提升到 `、单独的 `.→。`（不全局翻标点） |
| `Arcen.AIW2.Core.Fleet` / `Arcen.AIW2.Core.TechUpgrade::GetResourceNameNeededForNextLevelUp` | `Science→科技`（运行时 Harmony，核心 DLL 本体不动） |

改后预期读法：`战斗（最近），3 场战斗，0:04。   造成 0   承受 0   规避 ~0\\n击杀 0   损失 0`；`舰队类型：王者单位`；`整个舰队 等级来自 科技: 0 (500 升级)`；`金属收入将从 4,730 提升到 6,470 /秒。`

**D. 验证（静态，未开游戏）**

- 字典机检：`verify_audit_entries.py --asm AIWarExternalCode` → 407 条 / 错误 0 / 警告 0 / 占位符 0。
- 补丁后逐条精确核对（`dump-ldstr` + JSON 精确相等，非子串）：`King Unit`、`Scope:`、`Scope: `、`Battle:`、`Battle `、`This fleet`、`All fleets here`、`All fleets here: `、` per second.`、`Metal income would go from `、`Energy production would go from `、`the fleet's previous battle`、`an earlier battle of the fleet's` 全部 0 残留；`Click `、` to toggle open and closed`、`Now` 仍在 DLL 内，属预期（由插件运行时改写）。
- 摘要片段可用性核对：`Battle`/` Recent`/`, `/` battle`/` battles`/` fleet`/` fleets`/`   Dealt `/`   Taken `/`   Avoided `/`\\nKills `/`   Losses `/`.`/` (`/`%)`/`)` 均仍在池内，规则不会打空。
- `patch_external_dlls.py`：Ext `replaced=9897 skipped=29404 dropped=0`，含中文 ldstr 5,660 / 18,839；安全闸 3 条比较键保留英文。
- 产物：`AIWarExternalCode.dll` 4,197,376 B / **F1547179D293**（`DLLBin` 与 `GameData\\ModdableLogicDLLs` 一致）；`OptionDisplayPatch.dll` **41,472 B / A74FAD5DAAF9**（`DLLBin`、`GameData\\ModdableLogicDLLs`、`BepInEx\\plugins\\ChineseTranslation` 三处一致）；核心 DLL 未重打（`Science` 靠运行时改写）。
- `deploy.ps1 -Force -IncludeExternalDlls`：809 XML 校验 0 失败；备份 `_backup\\game_20261203_214709.zip`。

**E. 仍存疑**

1. **战力面板表格本体仍未收口**：`bColumnHeader`/`bLineName`/`bEnemyName` 的列名与悬浮说明（`\\n\\nLens `、`Sorts by the score.`、`Left Click` 系列提示）、`bLens`、`bRecent`、`Recent` 标签、Enemies 页等仍是英文——本轮按截图只收了抬头/范围/战斗/摘要行，表格与悬浮提示需要下一轮（配截图定优先级）。
2. **`GetBattleSlotLabel` 的 `-N`**：历史战斗槽位显示为 `战斗 -3`，负号保留（属编号不是文案）；若要更顺可改 `最近第 3 场`，需另写规则并确认不与按键提示冲突。
3. **`Science` 依赖运行时 Harmony**：核心方法若在插件挂载前已被 JIT 且调用点未回填，极端情况下仍可能显示英文；只能靠游戏内复验（本轮按要求不开游戏）。若出现，可改用核心 DLL 侧"白名单放行 + 方法级"两段式。
4. **`King Unit` 之外的舰队类别名**：`FleetCategoryPurposeExtensionMethods` 里其它类别（截图未覆盖）仍是英文，同一处可扩。
5. 上一节（第三轮）留下的存疑项依旧有效。


"""

doc = (head + '\n'.join(body) + tail).replace('\\\\', '\\')
io.open(OUT, 'w', encoding='utf-8', newline='\n').write(doc)
print('written', OUT, os.path.getsize(OUT), 'bytes')
for asm, n in counts:
    print(' ', asm, n)
