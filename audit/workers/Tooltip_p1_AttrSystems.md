# 单位提示译 1 — Attr/Systems 分片审计报告

- 输入：`audit/_dump/p1_entitytext_attr_systems.tsv`，共 46 条
- 现役源码：`CodeExternal/AIWarExternalCode/src/...`
- 现役 DLL：`DLLBin/AIWarExternalCode.dll`（IL 补丁产物，基于游戏 6.011）
- 译文文件：`tools/ilpatch/manual_zh.AIWarExternalCode.tp1.tsv`（30 条）
- 范围：仅处理单位悬浮提示链路中本分片的英文残留；未改 .cs、未改 DLL、未跑 patch/deploy/build、未提交 git。

## 摘要

| 已译 | 确认不翻 | 存疑 | 合计 |
|------|----------|------|------|
| 30 | 16 | 0 | 46 |

## 已译表

| 原文 | 译文 | source 行号 | 依据（拼句方式 / 断句理由） |
|------|------|-------------|------------------------------|
| `Exo/Raid Engine: Spawns waves and exo strikes` | 星系外/突袭引擎：生成波次与星系外打击 | EntityText.Attr.cs:828 | PeriodicSpawn 分支整句直出，标签与说明同句。先例字典 `EXO / RAID ENGINE: Spawns waves and exo strikes` → 星系外/突袭引擎；Exo-Strike 译「星系外打击」，Wave 译「波次」。 |
| `Exo-Raid Engine:` | 星系外-突袭引擎： | EntityText.Attr.cs:829 | Attr_Label 标签前缀，后接 `: Triggers a Wave AND Exo-Strike`（不在本分片）。 |
| `Exo Engine:` | 星系外引擎： | EntityText.Attr.cs:834 | 同上，标签前缀。 |
| `Raid Engine:` | 突袭引擎： | EntityText.Attr.cs:838 | 同上；先例 Gate Raiding → 虫洞突袭。 |
| `Recon` | 侦察 | EntityText.Attr.cs:913 | Attr_Label；先例 RECON → 侦察。 |
| `: Watches all planets within ` | : 监视  | EntityText.Attr.cs:913 | 前缀，后接跳跃数 hopCount；先例 `RECON: Watches all planets within` → 侦察: 监视。保留尾随空格。 |
| ` original speed.` |  原始速度。 | EntityText.Attr.cs:990 | 后缀，前接当前航速数值；对应 `compared to <speed> original speed.` 句尾。保留前导空格。 |
| `Electrotoxic` | 电毒 | EntityText.Attr.cs:1048 | Attr_Label；先例 ELECTROTOXIC → 电毒。 |
| `Hardened` | 硬化 | EntityText.Attr.cs:1090 | Attr_Label2 子标签；先例 HARDENED / Hardened: → 硬化。 |
| `Attritioner` | 消耗器 | EntityText.Attr.cs:1162 | Attr_Label；先例 ATTRITIONER → 消耗器。 |
| `Harmonic` | 和谐 | EntityText.Attr.cs:1243 | Attr_Label；先例 HARMONIC（每舰伤害加成上下文）→ 和谐。 |
| `If none remain in the ` | 若在  | EntityText.Attr.cs:1611 | 前缀，后接 Galaxy 词与 AIP 数值；语序见末节「需要语序调整」第 1 条。 |
| `Galaxy ` | 银河  | EntityText.Attr.cs:1612 | 强调样式词；先例 `Galaxy is currently...` → 银河目前。保留尾随空格。 |
| `If the last ` | 若最后  | EntityText.Attr.cs:1621 | 前缀，后接剩余数量 num_rem；语序见末节第 2 条。 |
| `are destroyed ` | 被摧毁时，  | EntityText.Attr.cs:1623 | 中缀，夹在 Galaxy 词与 AIP 数值之间；保留尾随空格。 |
| `Hackable` | 可入侵 | EntityText.Attr.cs:1739 | Attr_Label；hack 既定译法 → 入侵。 |
| `1 of ` | 1/ | EntityText.Attr.cs:1778 | 前缀，后接可选舰船线数量；语序见末节第 3 条。 |
| `Phase-Warp` | 相位跃迁 | EntityText.Attr.cs:2087 | Attr_Label；Warp 既定译法 → 跃迁（跃迁门）。 |
| ` after creation.` |  生成之后。 | EntityText.Attr.cs:2140 | 后缀，前接免伤时长；语序见末节第 4 条。 |
| `When controlled by a ` | 当由  | EntityText.Attr.cs:2335 | 前缀，后接派系类型词（`Player`，见不翻表）；后缀 ` dies to remains that can be rebuilt.` 不在本分片。 |
| `Incoming Damage Expected: ` | 预计来袭伤害：  | EntityText.Attr.cs:2951 | WarnText 状态行标签，后接伤害值。按任务口径列入可见文案；该行由 Debug_Tooltip 开关控制，保留原前/尾随空格。 |
| ` (Death Is Expected)` |  （预期死亡） | EntityText.Attr.cs:2955 | 2951 同行的补充后缀；先例 `(Death Is Expected)` → （预期死亡）。保留前导空格。 |
| `Incoming Shots: ` | 来袭射击：  | EntityText.Attr.cs:2968 | WarnText 状态行标签；先例 `Incoming Shots:` → 来袭射击：。 |
| `Regenerate` | 恢复 | EntityText.Attr.cs:3061 | 与 Repaired 并列的状态词；先例 regen → 恢复生命值，标签用词取「恢复」。 |
| `Apostate Bodyguard(s)` | 背教者护卫（多艘） | EntityText.Attr.cs:3570 | 外部无敌单位类型名；先例 Apostate → 背教者；`(s)` 复数标记译为「（多艘）」。 |
| `Enabled` | 已启用 | EntityText.Systems.cs:483 | 系统启用状态词；先例 `(Enabled)` → （已启用）。 |
| `Disabled` | 已禁用 | EntityText.Systems.cs:487 | 系统禁用状态词；先例 `(Disabled)` → （已禁用）。 |
| `: Deals ` | : 造成  | EntityText.Systems.cs:1558 | Bonus 标签后前缀，后接处决者（Executioner）加成数值。 |
| `Cloaking` | 隐形 | EntityText.Systems.cs:1797 | 系统标签；先例 cloaking → 隐形 / 隐形点。 |
| ` This is the centerpiece of ` |  本舰为  | EntityText.Fleets.cs:1284 | Fleet Leader 行前缀，后接舰队名；centerpiece 先例 → 旗舰 / 核心舰。保留前导空格。 |

## 确认不翻表

| 原文 | 原因 |
|------|------|
| `Player` | 列入 `never_translate.txt` 的阵营归属键；同名字面量在分支比较 / 查表中使用，ldstr 全局共享，翻译会破坏逻辑（事故记录同类）。虽此处为显示拼接，仍不翻。 |
| `Neutral` | 同上，`never_translate.txt` 敌对 / 友好关系字符串，不翻。 |
| `[null flow]` | 位于已注释（`/* */`）的金属流调试列表代码内，空流占位标记。 |
| ` instead of planet being viewed.</color>  ` | `Config.ShowDebugInfo` 下的诊断报错行（当前星球归属校验），非普通玩家文案；含 `</color>` 颜色闭合标签与尾随双空格，原样保留。 |
| `Decollision Detour To: ` | 位于已注释的避障绕行调试代码块（`/* */`）内。 |
| `UNHANDLED_REASON '` | 拒绝原因 switch 的兜底调试串，规则明确不翻。 |
| ` (dist ` | `Debug_Tooltip` 开关下的距离调试中缀，规则明确不翻。 |
| `x</color>.` | 纯排版后缀：乘号 `x` + `</color>` 颜色闭合 + 句号，无可译文字。 |
| ` gx</color>` | 引擎功率单位代号后缀 + 颜色闭合标签；`gx` 为技术代号，保留。 |
| ` gx</color>.` | 同上，带句点。 |
| ` tX</color>.` | 质量单位代号后缀 + 颜色闭合标签；`tX` 为技术代号，保留。 |
| `null` | 内部空值兜底字面量（目标实体为空时的兜底显示），规则明确不翻。 |
| `None` | 位于已注释代码行内（`//buffer.Add( "None" );`）。 |
| ` (GP)` | 舰船图标状态缩写（Guard Post，哨站），与 `(L)`/`(T)`/`(D)` 同类，规则明确不翻。 |
| `{pad}` | `Debug_Tooltip_TextRegions` 调试区域开关下的占位符，内部标记。 |
| ` (OOR)` | 仅在 `Debug_WeaponTargetInfo` 目标信息行内出现的 Out Of Range 缩写标记；调试开关控制，默认普通玩家不可见，与 `(GP)` 同类保留。 |

## 存疑

无。

## 需要语序调整 / 显示层干预

1. **`If none remain in the ` + `Galaxy ` + AIP**（Attr.cs:1611-1613）：英文语序「remain in the Galaxy」，中文应为「银河中已无幸存单位」。分片把前缀、Galaxy 词、数值拆成独立 ldstr，单段译文无法把「银河」挪到句首；当前折中译为「若在 银河 …」。若要自然语序，需在源码层把整句合并翻译，或由显示层重组片段。
2. **`If the last ` + 数量 + `Galaxy ` + `are destroyed ` + AIP**（Attr.cs:1621-1624）：同上，英文「the last N in the Galaxy are destroyed」，中文「银河中最后 N 艘被摧毁」。当前片段译文为「若最后 N 银河被摧毁时，…」，语序偏硬，建议源码层整句处理。
3. **`1 of ` + 数量 + ` ship lines`**（Attr.cs:1778-1779）：英文「1 of N ship lines」= N 条舰船线中选 1 条。后缀 ` ship lines` 属另一分片；本分片前缀只能译为分数形式「1/」（本条译文无中文，属分数符号例外）。建议负责 ` ship lines` 的分片把后缀译为「 条单位线中选 1 条」；若要更顺的「从 N 条单位线中选 1 条」，需源码层合并整句。
4. **` after creation.`**（Attr.cs:2140）：英文「Immune for <dur> after creation」，中文习惯「生成后 <dur> 内免疫」；后缀单独译为「生成之后。」，与前接时长拼接时语序与英文一致，不影响理解。
5. **`When controlled by a ` + Player + 后缀**（Attr.cs:2335）：`Player` 本身在不翻表（键名），后缀 ` dies to remains that can be rebuilt.` 不在本分片；本前缀译为「当由 」，拼接效果为「当由 Player 控制时，…」。

## 校验记录

- 46 条原文均经 `ilpatch inspect "DLLBin\AIWarExternalCode.dll" "<片段>"` 确认当前 DLL 仍含英文（结果计数 ≥1）；另对全量 ldstr 转储做逐字节精确匹配，46 条全部 exact 命中。
- 译文 30 条：UTF-8 无 BOM、LF 换行、每行恰好一个 Tab；本分片已译条目不含 `{0}`/`%s`/`%d` 占位符，颜色 / 尺寸标签数量与原文一致；除 `1 of ` → `1/`（分数符号例外，已在末节第 3 条说明）外，译文均含中文。
- 与既有 `manual_zh*.tsv` 字典比对：无重复键；术语对齐既定译法（hack→入侵、cloak→隐形、shield→护盾、centerpiece→旗舰 / 核心舰、Ziggurat→金字形神塔、Pilgrim→朝圣者等）。
