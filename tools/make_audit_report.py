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

审计对象：`D:\\Steam\\steamapps\\common\\AI War 2\\AIWar2_ChineseTranslation`（当前文档对应 commit `7551721`；审计基线 `28bd798`，增量已见第九节）。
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
- **AIWarExternalCode 3,020 条**：UI 桶 1,571（句子/碎片 1,375、无空格单词 180、失败异常串 16）、MAYBE 723、DEBUG 647、IDENT 19、SKIP 60。主因是依赖相邻 `ldstr` 的拼接碎片（缺整句骨架证据）、无空格单词无法证明是显示名还是查找键、以及无既定 TM 的阵营专名（Eanna / Kalu / Apostate / Alkahest 等）。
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
| DLLBin\\AIWarExternalCode.dll | 4,200,960 B | D8A5CDACEE4F | SAME |
| DLLBin\\AIWarExternalDeepProcessingCode.dll | 2,028,544 B | 5CCF0AE8E88E | SAME |
| DLLBin\\AIWarExternalVisualizationCode.dll | 310,272 B | EA61077C621F | SAME |
| DLLBin\\OptionDisplayPatch.dll | 31,232 B | E98D990C28DD | SAME（`ModdableLogicDLLs` 与 `BepInEx\\plugins\\ChineseTranslation` 两处均一致） |

- `verify_patch.py`：Core 794 applied / Universal 162 / Visualization 13，均 0 pending、0 missing。
- IL 补丁 `dropped=0`（Core 原始 ldstr 11,914 / Universal 5,741 / Visualization 616 / ExternalCode 39,301 / DeepProcessing 13,493 / ExternalVisualization 1,251）。
- 部署：`deploy.ps1 -Force -IncludeExternalDlls`，809 个 XML 校验失败 0；备份 `_backup\\game_20261203_104536.zip`。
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
"""

doc = (head + '\n'.join(body) + tail).replace('\\\\', '\\')
io.open(OUT, 'w', encoding='utf-8', newline='\n').write(doc)
print('written', OUT, os.path.getsize(OUT), 'bytes')
for asm, n in counts:
    print(' ', asm, n)
