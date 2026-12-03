# 审计报告 — OptionDisplayPatch.dll

- 仓库根：`D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation`
- 审计 DLL：`DLLBin\OptionDisplayPatch.dll`（BepInEx 显示补丁，29696 字节，SHA256 前 12 位 `ef69ee32a5ec`）
- 审计依据：`audit\workers\PROTOCOL.md`、`AGENTS.md`（翻译规则、事故记录）；输入 `audit\_dump\OptionDisplayPatch.cand.tsv` / `.ctx.tsv` / `.json`
- 源码：`DLLSource\OptionDisplayPatch\src\OptionDisplayPatch.cs`（738 行）
- 运行时译文表：`DLLBin\option_display_zh.tsv`（125 条，UTF-8 无 BOM，无重复键；部署副本 `BepInEx\plugins\ChineseTranslation\option_display_zh.tsv` 哈希一致）

## 一、结论摘要

| 桶 | 候选条数 | 已修 | 确认不翻 | 存疑 |
|---|---:|---:|---:|---:|
| UI | 172 | 148 | 24 | 0 |
| IDENT | 37 | 0 | 37 | 0 |
| SKIP | 2 | 0 | 2 | 0 |
| **合计** | **211** | **148** | **63** | **0** |

### 结论要点

1. **本轮未新增 `option_display_zh.tsv` 条目、未改动 `.cs` 字典**：UI 桶 172 条中，148 条玩家可见文案在源码静态字典/Transpiler/拼接前缀中已带中文值，且全部回查到当前编译 DLL 的 #US 堆（脚本校验 156 对键值、139 条中文值 0 缺失）；24 条为反射类型名/方法名/字段名/日志源名/Transpiler 匹配字面量，按安全闸确认不翻。
2. **选项显示名走 tsv**：`Postfix` 仅按 `ArbitaryArcenOption.InternalName` 查 `Names` 字典（数据来自 `option_display_zh.tsv`）；本 DLL 的字面量里没有可追加的新选项 InternalName。日志（LogOutput.log）显示已成功应用 `Enabled/Disabled/Friendly To Players/Hostile to Player/Minor Faction Allied` 等选项名，均已在 tsv 中。
3. **代码字典键必须保持英文**：各 `*Map` 的英文键是对游戏返回显示名做精确匹配的查表键，不可翻译；中文值已在编译产物中。
4. **待编译清单：空**。源码与当前 DLL 已同步（DLL 时间戳 2026/12/3 08:47:22，与 `DLLSource\OptionDisplayPatch\bin\Release` 一致）；本轮未改 `.cs`，无需重新编译。
5. **残留副本结论见第四节**：`GameData\ModdableLogicDLLs\OptionDisplayPatch.dll` 为旧构建残留，按现有加载链路不会被游戏实例化激活，建议下次部署同步覆盖；本轮未删除该文件。

## 二、UI 桶逐条审计表（172/172）

| 原文 | 译文 | DLL | 类型.方法 | 源码行号/IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| ` Allied Fleets` | ` 盟友舰队` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L627 | 已修 | 舰船侧栏分组选项（前导空格保留）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| ` Ship Damage` | ` 舰船伤害` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L634 | 已修 | 舰船侧栏表头（前导空格保留）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| ` Ship Metal Loss` | ` 舰船金属损失` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L635 | 已修 | 舰船侧栏表头（前导空格保留）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `, AIWarExternalCode` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::PatchSettingsToggle;OptionDisplayPatch.OptionDisplayPlugin::PatchMetalButtons` | L280/L427 | 确认不翻 | Type.GetType 程序集限定名片段，与类型名拼接定位程序集；翻译后类型定位失败 |
| `<color=#666666>Disabled` | `<color=#666666>禁用` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<SettingsToggleTranspiler>d__19::MoveNext` | L319 | 已修 | 设置菜单置灰开关文本；富文本标签原样保留；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `<color=#666666>Disabled</color>` | `<color=#666666>禁用</color>` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<SettingsToggleTranspiler>d__19::MoveNext` | L322 | 已修 | 设置菜单置灰开关文本；富文本标签原样保留；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Above Ships` | `舰船列表上方` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L623 | 已修 | 舰船侧栏表头位置选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Absorbed` | `承受` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L531 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Adaptive` | `自适应` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L184 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Against other Factions` | `对其他派系` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L341 | 已修 | 威胁列标签（ColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `AI response level for ` | `AI 反应等级：` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::HackingPostfix` | L696 | 已修 | 黑客等级文本拼接前缀（tHacking.GetHackingLevelText），Replace 替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `AIPReasonPostfix` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L115 | 确认不翻 | Harmony 补丁方法名（nameof 传给 AccessTools），非界面文本 |
| `albedo` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<AlbedoTranspiler>d__17::MoveNext` | L270 | 确认不翻 | 安全闸：Transpiler 按字面量匹配目标方法 IL 中的字段/属性名；翻掉替换不命中（never_translate.txt 已列） |
| `AlbedoTranspiler` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L132 | 确认不翻 | Harmony Transpiler 方法名（nameof），非界面文本 |
| `Allies` | `友军` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L540 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Any` | `任意` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L187 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Arcen.AIW2.External.Window_MetalEconomyPopout+bHoldFireToggle` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::PatchMetalButtons` | L423 | 确认不翻 | Type.GetType 类型全名（嵌套按钮类型），反射定位用 |
| `Arcen.AIW2.External.Window_MetalEconomyPopout+bPlanetHoldToggle` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::PatchMetalButtons` | L422 | 确认不翻 | Type.GetType 类型全名（嵌套按钮类型），反射定位用 |
| `Arcen.AIW2.External.Window_MetalEconomyPopout+tRecipientAmount` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::PatchMetalButtons` | L424 | 确认不翻 | Type.GetType 类型全名（嵌套文本类型），反射定位用 |
| `Arcen.AIW2.External.Window_SettingsMenu+bExpansionToggle` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L143 | 确认不翻 | Type.GetType 类型全名，反射定位用 |
| `Arcen.AIW2.External.Window_SettingsMenu+bXmlModToggle` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L142 | 确认不翻 | Type.GetType 类型全名，反射定位用 |
| `Arcen.AIW2.External.Window_SettingsMenu+tExpansionNotInstalled` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L145 | 确认不翻 | Type.GetType 类型全名，反射定位用 |
| `Arcen.AIW2.External.Window_SettingsMenu+tExpansionToggleDisabledDuringGame` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L144 | 确认不翻 | Type.GetType 类型全名，反射定位用 |
| `Argon Fuel` | `氩燃料` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<PlanetResourceTranspiler>d__31::MoveNext` | L501 | 已修 | 星球悬浮信息资源名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `armor` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<AlbedoTranspiler>d__17::MoveNext` | L272 | 确认不翻 | 安全闸：Transpiler 按字面量匹配字段/属性名；翻掉替换不命中（never_translate.txt 已列） |
| `Auto Increase` | `自动增加` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L255 | 已修 | 资源栏 AIP 悬浮提示原因标签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Avd other` | `规避其他` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L547 | 已修 | 舰队战力列名（缩写表头）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Avoided` | `规避` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L532 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Below Ships` | `舰船列表下方` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L624 | 已修 | 舰船侧栏表头位置选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Bonus` | `加成` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L537 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Brutal` | `残暴` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L179 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Building Drones` | `建造无人机` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L377 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `By fleet` | `按舰队` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L221 | 已修 | 能量弹出面板页签（Window_EnergyPopout.GetTabLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `By planet` | `按星球` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L222 | 已修 | 能量弹出面板页签（Window_EnergyPopout.GetTabLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `By unit type` | `按单位类型` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L220 | 已修 | 能量弹出面板页签（Window_EnergyPopout.GetTabLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Captures` | `占领` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L247 | 已修 | 资源栏 AIP 悬浮提示原因标签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `CC kinds` | `控制类型` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L550 | 已修 | 舰队战力列名（CC=控制缩写）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Claiming` | `占领` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L370 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Claims` | `宣称` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L250 | 已修 | 资源栏 AIP 悬浮提示原因标签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `ColumnLabel` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::PatchThreatColumn` | L354 | 确认不翻 | AccessTools.Method 目标方法名，反射定位用 |
| `Command` | `指挥` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L451 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Command Stations` | `指挥站` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L457 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Control` | `控制` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L568 | 已修 | 舰队战力页签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Count` | `数量` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L230 | 已修 | 能量弹出面板列名（GetColumnLabel）；本表列为显示名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Create` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::Awake` | L31 | 确认不翻 | AccessTools.Method 目标方法名（ArbitaryArcenOption.Create），反射定位用 |
| `Damage` | `伤害` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L566 | 已修 | 舰队战力页签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Debuff s` | `减益秒` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L549 | 已修 | 舰队战力列名（缩写表头）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Debug` | `调试` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L256 | 已修 | AIP 原因分类标签（仅调试类 AIP 场景出现）；非 BepInEx 日志文本；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Defense` | `防御` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L446 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `difficulty` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::SavePostfix;OptionDisplayPatch.OptionDisplayPlugin::MetaPostfix` | L205 | 确认不翻 | 存档字段名（GetField 反射取值/写回），序列化键，不翻 |
| `Difficulty` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::MetaPostfix` | L681 | 确认不翻 | 元字段名字符串比较（MetaPostfix 分支判定），不翻 |
| `Direct Construction` | `直接建造` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L376 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Disabled` | `禁用` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<SettingsToggleTranspiler>d__19::MoveNext` | L316 | 已修 | 设置菜单开关按钮状态文本；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Dmg` | `伤害` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L530 | 已修 | 舰队战力列名（缩写表头）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Don't Show` | `不显示` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L633 | 已修 | 舰船侧栏显示方式选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Drawn` | `吸引` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L543 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Drilling` | `钻探` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L251 | 已修 | 资源栏 AIP 悬浮提示原因标签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Durability` | `耐久` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L567 | 已修 | 舰队战力页签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Each` | `单个` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L231 | 已修 | 能量弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Easier` | `简单` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L173 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Easy` | `简单` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L174 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Economy` | `经济` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L445 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Enabled` | `促成/启用` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor;OptionDisplayPatch.OptionDisplayPlugin/<SettingsToggleTranspiler>d__19::MoveNext` | L551/L313 | 已修 | 舰队战力列名（FleetColumnMap L551，促成）；设置开关 SettingsToggleTranspiler（L313，启用）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Enb other` | `促成其他` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L552 | 已修 | 舰队战力列名（缩写表头）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Enemies` | `敌人` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L571 | 已修 | 舰队战力页签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Energy` | `能量` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<PlanetResourceTranspiler>d__31::MoveNext` | L500 | 已修 | 星球悬浮信息资源名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Engineer Construction Assistance` | `工程师建造协助` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L368 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Engineer Factory Assistance` | `工程师工厂协助` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L369 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Escalation` | `升级` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L253 | 已修 | 资源栏 AIP 悬浮提示原因标签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Extreme` | `极端` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L182 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Fac & Move` | `阵营与移动` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L620 | 已修 | 舰船侧栏分组选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Faction` | `阵营` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L619 | 已修 | 舰船侧栏分组选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Factory Ship Production` | `工厂舰船生产` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L371 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Failed Hacks` | `失败的黑客行动` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L249 | 已修 | 资源栏 AIP 悬浮提示原因标签；非日志，是 AIP 原因分类名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Firing` | `开火占比` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L535 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Fleet` | `舰队` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L233 | 已修 | 能量弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Fleet Concentration` | `舰队集结` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L254 | 已修 | 资源栏 AIP 悬浮提示原因标签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Fleets/Command Stations` | `舰队/指挥站` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L456 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Free Threat` | `游离威胁` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L337 | 已修 | 威胁列标签（ColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `From planet owner` | `来自星球所有者` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L237 | 已修 | 能量弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Full` | `全难度` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L188 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Group Ships By ` | `舰船分组依据 ` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L618 | 已修 | 舰船侧栏表头（尾部空格为拼接保留）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Hacking` | `黑客` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<PlanetResourceTranspiler>d__31::MoveNext` | L499 | 已修 | 星球悬浮信息资源名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Hacking points spent against this faction: ` | `已对该派系投入的黑客点数：` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::HackingPostfix` | L697 | 已修 | 黑客点数文本拼接前缀，Replace 替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `HackingPostfix` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L84 | 确认不翻 | Harmony 补丁方法名（nameof），非界面文本 |
| `Hacks` | `黑客行动` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L248 | 已修 | 资源栏 AIP 悬浮提示原因标签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Hard` | `困难` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L178 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Healing` | `治疗` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L553 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Held` | `保持` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<MetalButtonTranspiler>d__26::MoveNext` | L411 | 已修 | 金属经济弹出面板按钮状态文本；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Hidden` | `隐藏` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L232 | 已修 | 能量弹出面板列名（GetColumnLabel）；本表列为显示名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Hide` | `隐藏` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L629 | 已修 | 舰船侧栏显示开关选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `High` | `高` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L181 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Hulls` | `舰体` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L444 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Hunter` | `猎手` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L338 | 已修 | 威胁列标签（ColumnLabel）；选项名单译法见 option_display_zh.tsv（猎人）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Icons` | `图标` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L631 | 已修 | 舰船侧栏显示方式选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Indifferent` | `漠然` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L176 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Kill str` | `击杀战力` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L546 | 已修 | 舰队战力列名（缩写表头）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Kills` | `击杀` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L246/L533 | 已修 | AIP 原因标签（AIPReasonMap L246）；另见舰队战系列表 FleetColumnMap（L533）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Lifesteal` | `吸血` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L554 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Line` | `舰船线` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L526 | 已修 | 舰队战力弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Listed %` | `标称 %` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L536 | 已修 | 舰队战力列名（保留 % 占位）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Local Fleets ` | `本地舰队 ` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L622 | 已修 | 舰船侧栏分组选项（尾部空格保留）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Logistics` | `后勤` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L447 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Losses` | `损失` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L534 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `masterAIType` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::SavePostfix;OptionDisplayPatch.OptionDisplayPlugin::MetaPostfix` | L206 | 确认不翻 | 存档字段名（GetField 反射取值/写回），序列化键，不翻 |
| `MasterAIType` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::MetaPostfix` | L681 | 确认不翻 | 元字段名字符串比较（MetaPostfix 分支判定），不翻 |
| `Matchups` | `对位` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L572 | 已修 | 舰队战力页签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Metabol.` | `代谢` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L557 | 已修 | 舰队战力列名（缩写表头）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Metal` | `金属` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor;OptionDisplayPatch.OptionDisplayPlugin/<PlanetResourceTranspiler>d__31::MoveNext` | L544/L497 | 已修 | 舰队战力列名（FleetColumnMap L544）；另见星球资源 PlanetResourceTranspiler（L497）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `MetaPostfix` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L74 | 确认不翻 | Harmony 补丁方法名（nameof），非界面文本 |
| `Moderate` | `中等` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L177 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `No Vision Here` | `此处无视野` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L616 | 已修 | 舰船侧栏表头/空视野提示（txtHeader.GetTextToShowFromVolatile）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Not Installed` | `未安装` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<SettingsToggleTranspiler>d__19::MoveNext` | L325 | 已修 | 设置菜单扩展未安装按钮文本；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Not Shown` | `不显示` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L625 | 已修 | 舰船侧栏表头位置选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Old Scans Show Nothing` | `旧扫描无内容` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L617 | 已修 | 舰船侧栏表头/旧扫描提示；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `OptionDisplay` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::Awake` | L27 | 确认不翻 | BepInEx ManualLogSource 日志源名称，仅出现在日志前缀，不进界面 |
| `Other` | `其他` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L257/L452 | 已修 | AIP 原因标签（AIPReasonMap L257）；另见科技分组 ScienceGroupMap（L452）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Overkill` | `过量伤害` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L539 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Overview` | `总览` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L565 | 已修 | 舰队战力弹出面板页签（GetTabLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Own` | `自有` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L236 | 已修 | 能量弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Pause` | `暂停` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<MetalButtonTranspiler>d__26::MoveNext` | L410 | 已修 | 金属经济弹出面板按钮状态文本；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Pinned` | `钉住` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L548 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Planet` | `星球` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L235 | 已修 | 能量弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Postfix` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::Awake` | L42 | 确认不翻 | Harmony 补丁方法名（nameof），非界面文本 |
| `Praetorian` | `禁卫军` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L340 | 已修 | 威胁列标签（ColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Production` | `生产` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L223/L449 | 已修 | 能量弹出面板页签（EnergyTabMap L223）；另见科技分组 ScienceGroupMap（L449）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Radon Fuel` | `氡燃料` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<PlanetResourceTranspiler>d__31::MoveNext` | L502 | 已修 | 星球悬浮信息资源名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Random` | `随机` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L185 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Rebuilding Remains` | `重建残骸` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L372 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Reduced` | `减免` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L538 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Relationship` | `关系` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L621 | 已修 | 舰船侧栏分组选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Repairing Engines` | `维修引擎` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L373 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Repairing Hulls` | `维修船体` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L374 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Repairing Shields` | `维修护盾` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L375 | 已修 | 金属经济弹出面板用途名（PurposeFriendlyName）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Resume` | `继续` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<MetalButtonTranspiler>d__26::MoveNext` | L409 | 已修 | 金属经济弹出面板按钮状态文本；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Revived` | `复活` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L545 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Revives` | `复活次数` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L555 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Risk Analyzers` | `风险分析器` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L252 | 已修 | 资源栏 AIP 悬浮提示原因标签；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Roles` | `定位` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L559/L570 | 已修 | 舰队战力列名（FleetColumnMap L559）；另见舰队页签 FleetTabMap（L570）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `SavePostfix` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L62 | 确认不翻 | Harmony 补丁方法名（nameof），非界面文本 |
| `Science` | `科学` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor;OptionDisplayPatch.OptionDisplayPlugin/<PlanetResourceTranspiler>d__31::MoveNext` | L448/L498 | 已修 | 科技侧栏分组标题（ScienceGroupMap L448）；另见星球资源 PlanetResourceTranspiler（L498）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Score` | `评分` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L529 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Score terms` | `评分项` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L558 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Secret` | `秘密` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L186 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `setStuff` | `—` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::TryPatchMisc` | L58 | 确认不翻 | AccessTools.Method 目标方法名（存档写回方法），反射定位用 |
| `Share` | `占比` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L238 | 已修 | 能量弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Shield %` | `护盾 %` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L542 | 已修 | 舰队战力列名（保留 % 占位）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Ships` | `舰船` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L453/L527 | 已修 | 科技侧栏分组标题（ScienceGroupMap L453）；另见舰队列 FleetColumnMap（L527）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Ships Shown As ` | `舰船显示方式 ` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L630 | 已修 | 舰船侧栏表头（尾部空格保留）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Show` | `显示` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L628 | 已修 | 舰船侧栏显示开关选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Slothful` | `怠惰` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L175 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Starting` | `起始` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L245 | 已修 | 资源栏 AIP 悬浮提示原因标签（tAIP.GetAIPReasonLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Stolen` | `转化` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L556 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Stop` | `停止` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<MetalButtonTranspiler>d__26::MoveNext` | L408 | 已修 | 金属经济弹出面板按钮状态文本；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Str` | `战力` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L528 | 已修 | 舰队战力列名（缩写表头）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Structures` | `建筑` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L454 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `SuperCat` | `极难` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L180 | 已修 | AI 难度内部代号；DisplayMap 沿用现有译法，CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Support` | `支援` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L450/L569 | 已修 | 科技侧栏分组标题（ScienceGroupMap L450）；另见舰队页签 FleetTabMap（L569）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Tech` | `科技` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L455 | 已修 | 科技侧栏分组标题；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Terrifying` | `恐怖` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L183 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Text` | `文字` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L632 | 已修 | 舰船侧栏显示方式选项；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Threat` | `威胁` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L336 | 已修 | 威胁列标签（ThreatUISnapshot.ColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Total` | `总计` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L239 | 已修 | 能量弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Unit` | `单位` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L229 | 已修 | 能量弹出面板列名（GetColumnLabel）；本表列为显示名，非序列化键；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Units` | `单位数` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L234 | 已修 | 能量弹出面板列名（GetColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Very Easy` | `非常简单` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L172 | 已修 | 难度/AI 类型显示词；CleanDisplay 正则替换，出现在存档难度、元字段、黑客等级等文本中；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Vs Others` | `对其他派系` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L342 | 已修 | 威胁列标签（ColumnLabel）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Vs ships` | `对舰船` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L541 | 已修 | 舰队战力列名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Warden` | `守卫者` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L339 | 已修 | 威胁列标签（ColumnLabel）；选项名单译法见 tsv（守望者）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Watched Fleets ` | `关注舰队 ` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L626 | 已修 | 舰船侧栏分组选项（尾部空格保留）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Weapons` | `武器` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin::.cctor` | L443 | 已修 | 科技侧栏分组标题（btnScienceTech.AssignAsGroupHeader）；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |
| `Xenon Fuel` | `氙燃料` | OptionDisplayPatch | `OptionDisplayPatch.OptionDisplayPlugin/<PlanetResourceTranspiler>d__31::MoveNext` | L503 | 已修 | 星球悬浮信息资源名；源码字典/转译器已含中文值，当前 DLL 已编译回查通过（156 对键值全部在 DLL #US 堆命中）。 |

## 三、存疑清单

本轮 UI 桶无「无法判定显示位置」的存疑条目。以下为**现有中文译法与主仓库 TM 口径不一致**的复核项，均已编译进 DLL，本轮未改代码，提请主控/人工确认是否统一：

| 插件位置 | 英文键 | 插件现有译法 | 主仓库 TM 口径 | 说明 |
|---|---|---|---|---|
| L248 / L249 / L499 | Hacks / Failed Hacks / Hacking | 黑客行动 / 失败的黑客行动 / 黑客 | `zh_tm.tsv`：Hacking→入侵（resource_type / line_type） | 资源/行类型主译法为「入侵」，插件侧为「黑客」，需统一口径 |
| L448 / L498 | Science | 科学 | `zh_tm.tsv`：Science→科技（resource_type）；`runtime_zh.tsv`：Science→科学点 | 资源名主译法为「科技」 |
| L338 | Hunter | 猎手 | `option_display_zh.tsv`：Hunter→猎人 | 威胁列与选项名单词译法不一致 |
| L339 | Warden | 守卫者 | `option_display_zh.tsv`：Warden→守望者 | 威胁列与选项名单词译法不一致 |
| L540 | Allies | 友军 | `zh_tm.tsv`：Allies→盟友（setting_category） | 舰队列与类别名译法不一致 |
| L450 / L569 | Support | 支援 | `zh_tm.tsv`：Support→支援单位（thematic_group） | 简称差异，可保留 |

另：`SuperCat`（L180）为 AI 难度内部代号，源码沿用译法「极难」；`Debug`（L256）为 AIP 原因分类标签，仅调试类场景出现，可见度低。

## 四、部署副本与残留 DLL 核查

### 4.1 三份副本哈希比对

| 路径 | 大小(字节) | SHA256 前 12 位 | 时间戳 | 结论 |
|---|---:|---|---|---|
| `DLLBin\OptionDisplayPatch.dll`（仓库基线） | 29696 | `ef69ee32a5ec` | 2026/12/3 08:47:22 | 源码编译产物，审计基准 |
| `BepInEx\plugins\ChineseTranslation\OptionDisplayPatch.dll`（部署副本） | 29696 | `ef69ee32a5ec` | 2026/12/3 08:47:22 | 与 DLLBin **SAME**，主控结论复核一致 |
| `GameData\ModdableLogicDLLs\OptionDisplayPatch.dll`（可疑残留） | 9216 | `5a8ee901f86b` | 2026/12/3 00:41:08 | 旧构建残留，与当前产物 **DIFF** |

### 4.2 残留身份认定

- 残留内仍含同一插件 GUID `aiwar2.chinesetranslation.optiondisplay`、同名类 `OptionDisplayPlugin : BaseUnityPlugin`、版本 `1.0.0`，引用 `BepInEx` / `HarmonyLib`，确为本插件**早期构建**，不是其他组件。
- ldstr 规模对比：残留 48 条（中文 19 条），当前 386 条（中文 175 条）；残留缺 AIP 原因/威胁列/金属用途/科技分组/舰队列与页签/舰船侧栏/星球资源等大部分字典，正则也为旧版 `\b(Very Easy|Easy|Slothful|...)\b`。

### 4.3 是否会被当作 moddable 逻辑 DLL 加载

- **游戏侧 moddable 程序集链路**（证据：`AIWar2_Data\Managed\ArcenUniversal.dll` 字符串）：`FindFileWhereItExists_OrNullIfNotFound_ModdableLogicDLLs` 按文件名在 `GameData\ModdableLogicDLLs\` 定位程序集，`Assembly.LoadFrom` 加载后 `GetTypes` 扫描；外部类型经 `ArcenCachedExternalTypeInstance.CreateInstance` 按 XML/外部代码引用的全名按需实例化（`InstantiatedTraditionalExternalTypes` / `InstantiatedDirectTypes` 缓存）。
- **本插件不会被游戏实例化**：`OptionDisplayPlugin` 继承 `BaseUnityPlugin`，不实现游戏外部代码接口；仓库 XML/配置中无任何按全名引用 `OptionDisplayPatch.OptionDisplayPlugin` 的记录。插件逻辑只由 BepInEx chainloader 扫描 `BepInEx\plugins` 目录激活——`BepInEx\LogOutput.log` 第 26–27 行记录 `Loading [Option Display Patch 1.0.0]` 与 `映射 125 条`，补丁挂载记录见同日志 35–51 行。
- **为何残留会出现在该目录**：`deploy.ps1` L477–506 会把 `DLLBin\*.dll` 批量复制到 `GameData\ModdableLogicDLLs\`；其余 4 个 BepInEx 插件（AITypeDisplayPatch / ArcenUIAssetRedirect / GalaxySettingDisplayPatch / WorldTMPFontPatch）在该目录与 plugins 目录哈希 **SAME**，说明插件副本落在此目录是部署脚本既有行为，并非本插件独有。残留未刷新的原因：08:47 重新编译后仅执行了 L550–552 的 plugins 目录复制，DLLBin→ModdableLogicDLLs 批量步骤未再运行。
- **残余不确定性**：本轮未在运行时 dump AppDomain 已加载程序集清单，无法 100% 排除游戏启动时遍历目录 `LoadFrom` 旧副本；若旧副本先于 BepInEx 被加载，理论上存在同身份（同名同版本 1.0.0）类型绑定到旧程序集的风险。现有日志未见本插件相关的 `Could not find` / 异常（最新会话 8:47:30 的 11 条 `Could not find a faction` 为阵营随机名单告警，与本插件无关）。

### 4.4 建议（本轮不删除文件）

1. 下次运行 `deploy.ps1` 时，批量 DLL 部署步骤会用 `DLLBin\OptionDisplayPatch.dll` 覆盖该残留；或手动将 `DLLBin\OptionDisplayPatch.dll` 复制覆盖到 `GameData\ModdableLogicDLLs\OptionDisplayPatch.dll`。
2. 长期建议：`deploy.ps1` 的 DLLBin→ModdableLogicDLLs 批量步骤可排除 BepInEx 插件程序集（插件只应进 `BepInEx\plugins`），避免旧构建残留在 moddable 目录；卸载脚本可顺带清理该目录下的插件副本。
3. 若需彻底排除加载风险，可在游戏启动后检查 BepInEx/Unity 日志中本插件程序集的加载来源程序集路径。

## 五、IDENT / SKIP 桶抽检

- **IDENT 37 条**：逐条核对源码，全部为插件 GUID（L39）、`Type.GetType` 程序集限定类型名（L49/57/66/79/88/108/125/142–145/353/388/422–424/473/511/589/654）、`AccessTools.Method` 目标方法名、`nameof` 补丁方法名、存档/元字段名、译文表文件名（L704）与正则（L166），按协议确认不翻。
- **SKIP 2 条**：` -> `（L734 日志拼接箭头）、`#`（L714 译文表注释行标记），无字母/纯符号，不翻。

## 六、本轮改动清单

| 类别 | 文件 | 改动 |
|---|---|---|
| 译文表 | `DLLBin\option_display_zh.tsv` | 无追加（无新增选项 InternalName 可映射） |
| 源码字典 | `DLLSource\OptionDisplayPatch\src\OptionDisplayPatch.cs` | 未改动 |
| 待主控编译 | — | 无（源码与 DLL 已同步） |
