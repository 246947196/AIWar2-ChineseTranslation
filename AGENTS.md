# AI War 2 汉化项目上下文

详细规范见 `AIWar2_CHINESE_TRANSLATION_SPEC.md`。

## 核心架构

XML 文件整体替换 + DLL 源码编译替换 + AssetBundle 拦截重定向

## 工作流程 (日常翻译)

1. 编辑 `GameData/Configuration/` 中 XML、`DLLSource/` 中 C# 源码、`arcenui_translations.json`、或 `XMLMods/` 下的文件
2. 运行 `python patch_arcenui.py extract` 更新翻译模板
3. 编辑 `arcenui_translations.json` 填入翻译
4. 运行 `build.ps1` 编译 DLL + 自动 patch arcenui bundle
5. 运行 `deploy.ps1` 部署（含版本检查：基线版本必须匹配游戏版本）
6. 启动游戏验证
7. 提交 Git

## 游戏更新检测

工具：`check_update.ps1` — 替代旧的 `check_translation.ps1`

| 命令 | 用途 |
|------|------|
| `check_update.ps1 -snapshot` | 建立基线快照（必须在英文状态下运行） |
| `check_update.ps1 -snapshot -force` | 强制覆盖已有快照 |
| `check_update.ps1` | 检测游戏更新，生成报告到 `translation_update_report_*.txt` |

**分层对比策略：**

| 层 | 对比方式 | 说明 |
|---|---------|------|
| XML | 文件哈希 + 字符串级 | `display_name`/`description` 等稳定属性名作 ID |
| C# 源码 (`CodeExternal/`) | **仅文件哈希** | 有 `DLLSource/` 翻译副本，文件变后用 diff 工具对比 |
| 核心 DLL | 文件哈希 | IL 汉化需重新 `ilpatch` |
| arcenui | 文件哈希 + 字符串级 | 英文原文作 key |

**游戏更新后流程：**
1. Steam 更新游戏（文件恢复为英文）
2. `check_update.ps1` → 生成变更报告
3. `check_update.ps1 -snapshot -force` → 更新基线
4. 按报告翻译修改（C# 源码用 diff 工具对比 `CodeExternal/` 与 `DLLSource/`）
5. `build.ps1` + `deploy.ps1`
6. 提交 git

## arcenui AssetBundle 汉化

arcenui bundle 中的 UI 文本存储在 Unity 预制体的 `m_text` 字段中。

- `patch_arcenui.py` — 主工具（info / extract / patch）
- `arcenui_translations.json` — 翻译对照表（英→中）
- 原理：用 UnityPy 加载 bundle → 替换所有 MonoBehaviours 的 `m_text` → 输出到 `BepInEx/plugins/ChineseTranslation/AssetBundles_Win/arcenui`
- `ArcenUIAssetRedirect.dll` (BepInEx 插件) 拦截游戏加载，重定向到汉化版 bundle
- 翻译范围：目前 150 个 UI 字符串已翻译（按钮标签、窗口标题、背景故事等），120 个占位/数字/人名已标记不翻译

## 主菜单按钮文本来源

主菜单按钮文本来自两个来源：

1. **AssetBundle（prefab m_text）**：`patch_arcenui.py` 提取并替换，适用于无 `GetTextToShowFromVolatile` 覆盖的按钮
2. **C# 代码**：`WindowTogglingButtonController` 构造函数参数（`TextWhenClosed`）和 `GetTextToShowFromVolatile` 覆盖方法

2026-07-07 修复了以下 C# 按钮标签（在 `Window_MainMenu.cs` 中）：
- `bSettings`："Settings" → "设置"
- `bControls`："Settings" → "控制"
- `bViewCredits`："Staff Credits" → "开发人员致谢"
- `bViewCreditsKickstarter`："Kickstarter Credits" → "众筹致谢"
- `bViewBackgroundStory`："Background Story" → "背景故事"

## 控制菜单分类翻译

Control Bindings 菜单左侧分类按钮显示的是 `InputAction` XML 文件中 `category` 属性值。

2026-07-07 翻译了 `GameData/Configuration/InputAction/` 下所有 XML 文件的 category 值：

| 英文 | 中文 | 涉及文件 |
|------|------|----------|
| Critical | 关键 | Central.xml, UIAliases.xml |
| Common | 通用 | Central.xml, UIAliases.xml, UtilityActions.xml |
| Selection | 选择 | Central.xml, UIAliases.xml |
| Tooltips/Details | 提示信息/详情 | Central.xml |
| Camera | 视角 | Camera.xml |
| Sidebar | 侧边栏 | UIAliases.xml |
| Ship Controls | 舰船控制 | UIAliases.xml |
| Other UI | 其他界面 | UIAliases.xml |
| Fleet Groups | 舰队组 | ControlGroups.xml |
| Overlays | 覆盖层 | UtilityActions.xml |
| Multiplayer | 多人 | UIAliases.xml |
| Utility | 实用工具 | UtilityActions.xml |

注意：`Hidden` 和 `Unused` 保留英文，因为 `Window_ControlBindingsMenu.cs` 的 C# 代码按精确字符串 `"Unused"`/`"Hidden"` 过滤隐藏条目。

## DLL 项目一览

| 项目 | 源码 | 编译 | 翻译 |
|------|------|------|------|
| AIWarExternalCode | DLLSource/AIWarExternalCode/src/ | ✅ | ✅ 完成（~2000+ 条字符串，含 2 个大文件全量补译） |
| AIWarExternalDeepProcessingCode | DLLSource/AIWarExternalDeepProcessingCode/src/ | ✅ | ✅ 完成 |
| AIWarExternalVisualizationCode | DLLSource/AIWarExternalVisualizationCode/src/ | ✅ | ✅ 完成 |
| ArcenUIAssetRedirect（BepInEx 插件） | DLLSource/ArcenUIAssetRedirect/src/ | ✅ | ✅ 完成 |
| WorldTMPFontPatch（BepInEx 插件） | DLLSource/WorldTMPFontPatch/src/ | ✅ | ✅ 完成 |
| ArcenUniversal（IL 汉化） | —（无源码，见 SPEC 8.15） | — | ✅ 已部署（151 条 ldstr） |
| ArcenAIW2Core（IL 汉化） | —（无源码，见 SPEC 8.15） | — | ✅ 已部署（889 条 ldstr） |
| ArcenAIW2Visualization（IL 汉化） | —（无源码，见 SPEC 8.15） | — | ✅ 已完成 |

## deploy.ps1 行为说明

- **版本检查**：用正则 `(?s)<game_version\s[^>]*?minor_version="(\d+)"[^>]*?>` 从 `KDL_GameVersions.xml` 提取最新版本号（支持跨行属性、兼容无 `major_version` 的旧条目）
- **`$ErrorActionPreference = "Stop"`**：任何源文件缺失时立即终止，不静默继续
- **字体部署**：`sarasa_gothic` 目录使用 `-Recurse` 递归复制，确保字体文件完整
- **DLL 部署**：自动 `New-Item` 创建 `GameData/ModdableLogicDLLs/` 目标目录
- **`.new.dll` 残留清理**（2026-07-18 修复）：`Get-ChildItem` 加 `-Recurse` 递归扫描 `AIWar2_Data/Managed/`、`PatchedAssemblies/`、汉化项目 `PatchedAssemblies/` 三个目录及其子目录（含 `patched/` 子目录）。ilpatch 运行时若 DLL 被游戏锁定会生成 `.new.dll` fallback，这些文件会"静默覆盖"真正的 patch DLL 导致翻译回退，必须递归清理干净

## 编译

```powershell
.\build.ps1
```

编译器：Roslyn 4.12.0（`C:\Users\Administrator\AppData\Local\Temp\roslyn412\tasks\net472\csc.exe`）
MSBuild：`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe`
目标框架：
- 外部代码项目：.NET Framework 4.7.1
- BepInEx 插件 (ArcenUIAssetRedirect, WorldTMPFontPatch)：.NET Framework 4.7.2
引用：`..\..\..\ReliableDLLStorage\`（插件额外引用 `..\..\..\BepInEx\core\` 和 `..\..\..\ReliableDLLStorage\Unity.TextMeshPro.dll`）

> 核心 DLL（ArcenUniversal / ArcenAIW2Core / ArcenAIW2Visualization）不走编译路线，改用 `ilpatch`（dnlib）做 IL 字面量替换，详见 SPEC 8.15。

## World TMP Font Patch 插件

**新建于 2026-07-11**，独立 BepInEx 插件，用于修复世界空间 `TextMeshPro` 组件的字体替换问题，**2026-07-11 追加** `TextMeshProUGUI.InternalUpdate` 后备 patch 修复加载界面方框（首次启动时序问题）。

### 背景

`I18NFont4UnityGame` 插件只 patch 了 `TMPro.TextMeshProUGUI`（画布 UI 文字）。银河地图行星名、实体标签等使用 `TMPro.TextMeshPro`（世界空间 3D 文字），两者是不同的 Unity 组件，I18NFont4UnityGame 未覆盖。

### 原理

- Harmony postfix patch `TMPro.TextMeshPro.OnEnable` + `InternalUpdate`
- 后备 patch `TMPro.TextMeshProUGUI.InternalUpdate`（补 I18NFont4UnityGame 首次启动时序缺口）
- 自动读取 `xiaoye97.I18NFont4UnityGame.cfg` 中的 `FontName` 配置，复用同一字体 AssetBundle
- 从 Bundle 中加载 `TMP_FontAsset`（按 `{FontName} SDF` 名称匹配），懒加载注入（首次调用 `GetFont()` 时加载字体）
- 部署位置：`BepInEx/plugins/ChineseTranslation/WorldTMPFontPatch.dll`

### 源码

```
DLLSource/WorldTMPFontPatch/
├── src/
│   ├── WorldTMPFontPatchPlugin.cs
│   └── PatchCharMapping.cs        ← 转义编码序列化修复（2026-07-18）
└── WorldTMPFontPatch.csproj
```

### 字体类型对比

| 组件类型 | 用途 | 处理插件 |
|---------|------|---------|
| `TextMeshProUGUI` | 画布 UI 文字（菜单、面板、提示框） | I18NFont4UnityGame + WorldTMPFontPatch（后备） |
| `TextMeshPro` | 世界空间 3D 文字（行星名、实体标签） | WorldTMPFontPatch |

### 已知问题：聊天/消息日志中文方框（无法修复）

**2026-07-13 记录**。聊天日志（ChatLog）的中文字符显示为 `_` / `__`，而非正确的中文。其他 UI 中文显示为 `□`（方框）。

**根因**：游戏使用了高度修改的 TextMeshPro，其 `FontEngine` 在运行时无法加载字体数据，且标准 SDF 图集格式与修改版 TMP 渲染管线不兼容。

**修改版 TMP 现状**：
- 原位于 `AIW2ModdingAndGUI/Assets/com.unity.textmeshpro@2.0.1/` 的修改版 TMP 源码**已丢失**（目录为空）
- `AIWar2_Data/Managed/Unity.TextMeshPro.dll` 比标准版小 16KB（372KB vs 389KB），`ReliableDLLStorage/` 有备份 DLL 但无源码
- 修改内容涉及自定义精灵支持和富文本标签变更（见 `ReliableDLLStorage/Unity.TextMeshPro Info.txt`）

**2026-07-13 尝试的方案**（使用 `AIW2ModdingAndGUI` 项目生成）：

| 方案 | 结果 |
|------|------|
| 嵌入游戏修改版 `Unity.TextMeshPro.dll` 生成 SDFAA Dynamic 字体 | 渲染全空白 |
| MSDFA（多通道 SDF，20,997 字形）| 渲染全空白 |
| RASTER 位图模式（非 SDF）| 渲染全空白 |
| RASTER + `Unlit/Texture` 着色器（绕过 TMP shader）| 渲染全空白 |
| BepInEx 插件：用 GDI+（System.Drawing）从 mi_sans.ttf 直接渲染字形，创建 TMP_FontAsset 绕过 FontEngine | 无效 |
| 标准 Unity TMP 生成的 AssetBundle | 格式与游戏修改版 TMP 不兼容，渲染全空白 |
| UnityPy 注入标准字体图集到 bundle | 8192x8192 图集格式不兼容，渲染全空白 |

之前尝试过的方案：

| 方案 | 结果 |
|------|------|
| I18NFont4UnityGame 自带 `mi_sans` bundle | TMP_FontAsset 图集为空（0 字形） |
| `TMP_FontAsset.CreateFontAsset(Font)` | 运行时 `FontEngine.LoadFontFace()` 失败 |
| 系统字体 `Microsoft YaHei` 等 | 同上，FontEngine 无法加载 |

**结论**：无源码无法修复 TMP 渲染层。但**聊天消息内容损坏**（中文变 `_`）的问题根源不在 TMP 渲染，而在**反序列化层**。

---

### 聊天中文 `_` 问题（序列化损坏，已根治）

**2026-07-18 最终方案**。聊天窗口（ChatLog）中文显示为 `_` 的完整链路已定位并**根治**。

#### 根因链路（2026-07-18 dnlib IL 分析确认）

```
输入框中文 → AddString_Condensed → InternalAdd → AddRaw → WriteBits_Char(c, fullUnicode:false)
  → GetCharIndexFromMapping(c)  ← 中文 U+4E00+ 超出 CharMapping 表范围（max U+2205）
  → 返回兜底索引 4 → 按 7bit 写入索引 4
  → ReadString_Condensed 读出索引 4 → SupportedCharList[4] == '_'
```

**关键发现**：数据在**写入存档那一刻就已损坏**，读端无法恢复。索引 4 是单向兜底，原文信息丢失。位宽硬编码 7bit，格式无自描述标记。

**勘误（2026-07-14 修正）：** `ReadString_Condensed`、`FillString_Condensed`、`ReadChar_Condensed` 在 `ArcenDeserializationBufferModern` 上均为**普通 IL 方法**（各有 700B/11B/149B IL 体），**不是 InternalCall**，Harmony 可直接 Patch。

#### 双轨方案：转义编码（序列化根治）+ Legacy Text 覆盖层（渲染兜底）

**序列化层**（`PatchCharMapping.cs`，2026-07-18 新增）：
- `AddString_Condensed` Prefix：写入前将表外字符编码为 `~uXXXX`
- `ReadString_Condensed` Postfix：读出后解码还原

**渲染层**（`WorldTMPFontPatchPlugin.cs`，2026-07-14 原有，保留作为 TMP 渲染兜底）：

| 组件 | 位置 | 作用 |
|------|------|------|
| **捕获** | `ArcenSerializationBuffer.AddString_Condensed` Prefix | 捕获所有 `FieldNameForErrors=="RelatedString"` 且含非 ASCII 的原文，存入线程安全列表 |
| **渲染恢复** | `TMP_Text.set_text` Postfix | 解析 ChatLog 文本，逐条 `IsContentMatch()` 匹配后替换 overlay text |
| **字体覆盖层** | `TextMeshProUGUI.OnEnable` Postfix | 在 ChatLog TMP 下创建子 `Text`（Legacy），`Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 14)` 渲染中文 |

**关键实现细节**（当前插件 `WorldTMPFontPatchPlugin.cs`）:

1. **`IsContentMatch` 匹配逻辑**：长度相等 + 非 `_` 位置一一对应 + 任意 `_` 位置原文为非 ASCII（不要求 exact char match——实测 `——` → `??`）
2. **不消耗列表**：从末尾搜索最新匹配，每次 render 重新搜，无 `consumedCount` 偏移
3. **捕获过滤**：`!hasNonAscii`，不依赖 `<color>` 或 `：` 格式假设
4. **ChatLog 时间格式**：`<u>Xs</u>`（纯秒数如 `1s`、`13s`），不是 `HH:MM`。正则用 `[^<]+` 匹配
5. **Overlay**：TMP 子级（跟着 ScrollRect 滚动），`raycastTarget=false`，字号 `TMP.fontSize * 0.65`，左缩进 0，`lineSpacing=0.9664`
6. **Overlay 锚点约定（2026-07-18 修复垂直漂移）**：`anchorMin/anchorMax = (0.5, 1)` —— **水平 x=0.5 保持居中（与原版一致），垂直 y=1 顶部对齐**。垂直漂移根因是锚点 y 用了居中 (0.5,0.5)，overlay 中心跟着滚动父 rect 的中心动，新消息自动滚到底部时父中心漂移一个屏幕高度。改 y=1 让 overlay 顶部对齐 TMP 的 UpperLeft 文本起点即修。⚠️ 只改 y，**切勿把 x 也改成 0**（会变成左对齐，破坏水平居中位置）。`EnsureOverlay` 的 `sizeDelta = parentRect*2` 刷新**必须保留**（BasicText 高度随内容变、on-demand 创建路径无初始 sizeDelta，删掉会塌成 100×100）
6. **Harmony 兼容**：只用 `Harmony.CreateAndPatchAll(typeof(WorldTMPFontPatchPlugin))`，不引用被 AssemblyRedirector 替换的程序集（ArcenAIW2Core）。引用 `ArcenUniversal.dll` 仅用于 `ArcenSerializationBuffer`——该类型不受 redirector 影响

**补丁列表**：`WorldTMPFontPatchPlugin.cs` 共 5 个 Harmony 补丁，覆盖 ChatLog 和 BasicText 两个 TMP 组件。`PatchCharMapping.cs` 额外提供 2 个序列化层补丁：

| 方法 | 类型 | 作用 |
|------|------|------|
| `ArcenSerializationBuffer.AddString_Condensed` | Prefix | 捕获序列化原文（`RelatedString` 含非 ASCII） |
| `ArcenSerializationBuffer.AddString_Condensed` | Prefix (Priority.Low) | **转义编码**表外字符（PatchCharMapping） |
| `ArcenDeserializationBufferModern.ReadString_Condensed` | Postfix | **解码**还原 `~uXXXX`（PatchCharMapping） |
| `Text.OnEnable` | Postfix | 替换所有 Legacy Text 字体为 Microsoft YaHei |
| `TextMeshProUGUI.OnEnable` | Postfix | 创建 ChatLog + BasicText 中文覆盖层 |
| `TMP_Text.set_text` | Postfix | 恢复中文文本到覆盖层（按组件名分发两种正则） |
| `TextMeshProUGUI.InternalUpdate` | Postfix | 后备字体替换（补 I18NFont4UnityGame 时序缺口） |

**调试日志**：`BepInEx/ChatLogRestore.txt`，每次启动覆写。记录 CAPTURE、FULL_TEXT、MATCH_OK/FAILED、FINAL_LEGACY_TEXT 和 overlay rect 位置。

**实测效果**：所有消息类型（JOURNAL/TIP/PLAYER_CHAT/WARDEN）均能正确恢复中文。内容匹配幂等，滚动条正常，鼠标不拦截。

#### ChatLog 覆盖层垂直漂移修复记录（2026-07-18）

**现象**：聊天框有新消息时，中文覆盖层垂直方向漂移，每次偏移量不同，约 50% 概率回到正确位置，偏移量约等于往下滚一个屏幕的距离。刚开局正常。

**排查**：`WorldTMPFontPatch` 插件本身**无每帧刷新位置的代码**（无 `Update`/`LateUpdate`/`Coroutine`）。`TextMeshProUGUI.InternalUpdate` 每帧跑但 ChatLog/BasicText 因 `NeedsChineseOverlay` 直接 return。覆盖层是 TMP 子对象，其屏幕位置由 Unity Transform 层级自动跟随父节点（ScrollRect 滚动 Content）决定——"每帧漂"是 Transform 跟随，非插件代码。

**根因**：overlay 锚点原为居中 `(0.5, 0.5)`。ChatLog 是 ScrollRect 下的 TMP，新消息触发自动滚到底部时，父 TMP 的 `rectTransform` 中心在滚动动画过程中移动一个屏幕高度，居中锚点让 overlay 中心跟着父中心漂。

**修复（已验证，效果更好但仍不完美）**：锚点 `(0.5, 0.5)` → `(0.5, 1)`：水平 x 保持 0.5 居中（不动），垂直 y 改 1 顶部对齐。

**两次失败尝试（教训）**：
1. 第一版把锚点改成 `(0, 1)`（x=0 左上）——垂直修好，但**破坏了水平居中位置**（ChatLog 文字被钉到左边）。
2. 第二版在改锚点同时**删掉 `EnsureOverlay` 里 `sizeDelta = parentRect*2` 的刷新**——BasicText（右上角瞬时消息）的 on-demand 创建路径无初始 sizeDelta，删掉后塌成默认 `100×100`，文字裁切/塌陷，破坏显示。

**最终版**：锚点 `(0.5, 1)` + 保留 `EnsureOverlay` 的 `sizeDelta` 刷新。验证：ChatLog 垂直不漂、水平居中恢复；BasicText 不再塌陷。

**仍不完美（已知）**：像素化（Legacy Text + CanvasScaler 固有限制，见下）；覆盖层与 TMP 的字符宽度差异导致的链接点击偏移（见下）仍在。垂直漂移为"基本修复"，极端滚动时序下仍可能偶有轻微偏差。

#### 已知限制：Overlay 文字像素化

Legacy Text（位图渲染）放在有 CanvasScaler 的 Canvas 下时，Canvas 缩放会拉伸位图导致文字模糊/像素化。TMP（SDF 渲染）无此问题，但修改版 TMP 无法渲染中文。

**尝试过的方案**：
- 字号乘 0.65/0.8/1.0 均无效（像素化与字号大小无关）
- `Font.CreateDynamicFontFromOSFont` vs `new Font(path)` TTF 直接加载 → `new Font()` 在某些 Unity 版本不可用，导致崩溃
- 独立 Canvas 无 CanvasScaler（ScreenSpaceOverlay, sortingOrder+10）→ 渲染于屏幕原生分辨率，理论上文字最清晰，但多次实现均出现异常（不显示文字、Canvas 定位失效等问题）

**结论**：像素化属于 Legacy Text + CanvasScaler 的固有限制，目前不可彻底解决。TMP 可渲染中文前只能接受此折衷。

**可行方向（如果将来要修）**：用 `Graphics.DrawMesh` 或 `CommandBuffer` 绕过 Canvas 系统直接渲染文字到屏幕，但复杂度极高。

#### 已知限制：聊天链接点击区域偏移

ChatLog 条目中包含 `<link=N>` 标签用于可点击交互（如点击跳转日志条目）。overlay Legacy Text 不支持链接点击，所以点击事件由隐藏的 TMP 处理。但由于 overlay 中文文本（全角宽）和 TMP 文本（`_`，半角窄）的字符宽度不同，`<link>` 的 hitbox 位置按 TMP 的 `_` 宽度计算，与用户看到的中文位置存在偏移。用户需要点击中文稍左侧的位置才能触发链接。

**尝试过的方案**：
- overlay `raycastTarget=true` + 自实现链接点击 → Legacy Text 无原生支持，需完整的事件路由，复杂度高
- 源码修改 `GetTextToShowFromVolatile` 把正确中文传给 TMP（期望 TMP 缺字 fallback `□` 是全角，宽度匹配）→ TMP 对缺失字形实际显示 `_`（半角）而非 `□`，宽度不匹配问题未解决

**结论**：点击偏移属于可接受范围（聊天框链接点击不频繁），不做进一步修复。

#### 右上角瞬时消息框（BasicText）中文恢复（2026-07-15 修复）

**问题**：右上角动态消息框（`Window_OngoingMessageDisplay`）中走序列化管道的内容（`GameCommand.RelatedString`）中文显示为 `_`。

**调查发现**：
- 消息框有三类文字：`OnUpdate()` 硬编码中文（不走序列化，正常）、教程 XML（不走序列化，正常）、瞬时日志 `LocalMomentaryDisplayLog`（走序列化，损坏）
- 现有捕获层（`OnAddStringCondensed` Prefix）已经在抓所有 `RelatedString` 中文原文——只差恢复层
- 消息框的 TMP 组件名为 **`BasicText`**（不是 AssetBundle 中的 prefab 名 `BasicTextUnderlay`，Unity 实例化后真实名字是 `BasicText`）
- 瞬时日志的富文本格式是 `<link=N>content</link>`，与 ChatLog 的 `<link=N><u>HH:MM</u> content</link>` 不同

**修复**（`WorldTMPFontPatchPlugin.cs`）：
1. 新增 `NeedsChineseOverlay()` 辅助方法，同时匹配 `ChatLog` 和 `BasicText`
2. 覆盖层创建从 OnEnable 改为 `set_text` 时机按需创建（`EnsureOverlay()`），不依赖时序
3. `OnTMPTextSetText` 按组件名分发两种恢复器：
   - ChatLog → `RestoreChatLogText()`（正则 `<link=\d+><u>[^<]+</u>\s+(?<content>.*?)</link>`）
   - BasicText → `RestoreOngoingText()`（正则 `<link=\d+>(?<content>.*?)</link>`）
4. 两种恢复器共用同一套 `TryRestoreContent` + `IsContentMatch` 匹配引擎

**实测效果**：瞬时日志中文正确恢复（如星系视图中点击无法分配起始行星的提示）。Overlay 与 ChatLog 共享同样的像素化限制。

**踩坑记录**：
- 初版用 `StartsWith("BasicTextUnderlay")` 匹配，永远匹配不到——prefab 名和运行时 GameObject 名不同
- 为排查名字匹配问题，临时加了兜底路径（任何含 `_` 的组件都拦截），虽确认了 `BasicText` 名字，但也误伤了 `SubjectSummaryText`、`Cost Text` 等组件，已移除
- 编译缓存问题：`strings` 命令在 Git Bash 对 DLL 二进制不生效，需用 `grep -a` 验证 DLL 内容

#### 尝试过但失败的全部方案

| 方案 | 失败原因 |
|------|---------|
| 替换 `TMP_FontAsset` 为 mi_sans SDF | 图集为空（0 字形），显示 `_` |
| `TMP_FontAsset.CreateFontAsset()` 运行时创建 | `FontEngine.LoadFontFace()` 失败 |
| 系统字体（微软雅黑等）作为 TMP source font | FontEngine 无法加载 |
| `TryAddCharacters` 注入字形 | FontEngine 失败，返回 false |
| `Text.OnEnable` 替换所有 Legacy Text 字体 | I18NFont4UnityGame.FontPatch 冲突 NRE |
| 子对象 LegacyText 覆盖层（AddComponent<Text>） | I18NFont4UnityGame 的 Text.OnEnable 补丁 NRE |
| try-catch 包裹 AddComponent | Unity 在 AddComponent 内部吞异常，try-catch 接不到 |
| 同级对象 LegacyText（非子对象） | 定位问题，渲染时不在正确位置 |
| 禁用 TMP + 子 Text | TMP 禁用后游戏对 ReferenceText 的引用崩溃 |
| TMP alpha=0 + 子 Text | 位置对了但 TMP 透明渲染仍遮挡 |
| 子 Text 尺寸锚点拉伸 | 尺寸正确但 I18NFont4UnityGame NRE 阻止创建 |
| 反射绕过 AddComponent | 无法绕过 Unity 生命周期 |
| 序列化 CharMapping 加 CJK | WRITE 端有效（中文通过），READ 端原本是普通 IL 方法可 Patch，但数据在写入时已损坏，Patch 读端不解决根因 |
| `InternalAddString_CondensedToMatch` 捕获队列 | 队列被旧 set_text 过早消费，时序错乱 |
| `TMP_InputField.get_text` / `set_text` 捕获 | 捕获到战役名称等非聊天输入，且每按键触发多次 |
| `TextMeshProUGUI.OnEnable` 全局覆盖层 | 所有 UI 文字变双重叠，界面混乱 |
| Harmony Prefix return false 跳过 Text.OnEnable | 跳过原始方法导致 Text 组件初始化不完整 |
| Harmony Patch ReadString_Condensed | 原以为是 InternalCall 未尝试，实际是普通 IL 方法，理论上可 Patch |
| 顺序队列 + set_text 替换（旧方案） | consumedCount 永不重置，render 偏移；regex 只匹配 `<color>` 包裹的 `_`，遗漏其余 |

#### 核心难点

1. **修改版 TMP FontEngine 源码丢失** — C++ 原生层 FontEngine.LoadFontFace() 永远失败，无法创建运行时 TMP 字体
2. ~~反序列化是 C++ InternalCall~~ **已修正：反序列化方法是普通 IL 方法** — `ReadString_Condensed` / `FillString_Condensed` / `ReadChar_Condensed` 在 `ArcenDeserializationBufferModern` 上均有 IL 体，Harmony 可直接 Patch。但写入端 CharMapping 压缩数据时已将非 ASCII 字符损坏，仅 Patch 读端无法恢复已损数据
3. **I18NFont4UnityGame 冲突** — 该插件 patch `Text.OnEnable` 且内部 NRE，导致所有尝试 AddComponent<Text>() 的操作都崩溃
4. **输入框中文** — 输入框本身能显示中文（原因不明，可能 I18NFont4UnityGame 处理了 TMP_InputField），但提交后序列化损坏

#### 序列化层修复尝试

**目标**：从根源修复 `ReadString_Condensed` / `AddString_Condensed`，让中文字符能正确通过序列化管道，不依赖捕获+覆盖层。

**失败方案汇总：**

| 方案 | 做法 | 失败原因 |
|------|------|---------|
| 扩展 `SupportedCharList`（全量 21000 CJK） | 反射替换 `SupportedCharList`，调用 `InitializeStringHandling()` 重建 `CharMapping`+`CharUETypeData` | `GetUltraEfficientStyleThatFits(21000)` 返回的 BaseBits 风格与实际位宽不匹配，读写两端编码不一致 → 乱码 |
| 扩展 `SupportedCharList`（300 常用字） | 同上，仅加 300 字 | 索引 0-127（7位）工作正常；索引 128 起因 `BaseBits` 算法卡在 2^7 边界 → 溢出为 `?` |
| 扩展 `SupportedCharList`（257 字推过 256 边界） | 同上，加 148 字到总 257 | 过 128 边界后依然锁死，`GetUltraEfficientStyleThatFits` 的 BaseBits 选择算法根本不能处理变长的 Unicode 范围 |
| FullUnicode 旁路（标记位法） | 写端 1-bit 标记 + `WriteBits_InnerHelper16(c,16)` 原始 16-bit；读端 Transpiler 检查标记位 | 标记位消耗了位流，旧存档压缩数据首比特若为 1 则误入 FullUnicode 路径 → 崩溃；不兼容向后 |
| FullUnicode 全量替换（无标记位） | Prefix 强制 `WriteFullUnicode=true`，Prefix 全量替换 `ReadString_Condensed` | 旧存档所有字符串用压缩格式，新读端按原始 16-bit 解析 → 长度/字符完全错位 → 严重破坏存档兼容性（canary 校验失败） |
| 捕获+恢复修复 | 剥离富文本标签后再 `IsContentMatch`；移除 `Contains("_")` 门控 | 捕获系统本身不触发（ChatLog 格式与正则不匹配），恢复永远走不到 |

**根因**：`GetUltraEfficientStyleThatFits(int max)` 的 BaseBits 算法存在 2^n 边界锁死问题。超过 2^7=128 后无论加多少字符，BaseBits 不跟随增长到 8，导致索引 ≥128 的字符编码溢出为 0→`?`。该算法是为 ASCII 范围（109 字符，7 位）设计的，无法安全扩展到 Unicode 范围。

**结论**：不破坏旧存档的前提下，无法通过修改 CharMapping/位宽来支持中文。改用**转义编码**方案（见下方），对所有 condensed 字符串做表内无损编码，100% 兼容旧存档格式。

##### 成功方案：转义编码（Escape Codec）

**2026-07-18 实现**。在 `PatchCharMapping.cs` 中实现。

**原理**：不更改位格式，在表内字符集做无损编码（类似 UTF-7/quoted-printable）：

| 原文 | 编码后 | 说明 |
|------|--------|------|
| `~` | `~~` | 转义符自转义 |
| 任意表外字符（如 `中`） | `~u4E2D` | `~u` + 4 位十六进制 |

编码后字符全部在 109 字符表内 → 位流与旧格式 100% 一致。旧存档读取行为不变。

**Harmony 补丁**（`PatchCharMapping.cs`）：

| 方法 | 补丁类型 | 作用 |
|------|---------|------|
| `ArcenSerializationBuffer.AddString_Condensed` | Prefix (`Priority.Low`) | 写入前将表外字符编码为 `~uXXXX` |
| `ArcenDeserializationBufferModern.ReadString_Condensed` | Postfix | 读出后将 `~uXXXX` 解码回原文 |

**效果**：
- 对所有 condensed 字符串生效：行星名、聊天、行星备注、存档名等
- 旧存档中 2026-07-18 前已损坏的名字（已是 `_`）无法恢复
- Multiplayer 需要所有客户端都装汉化
- 行星名现在存读档后保持中文（配合 WorldTMPFontPatch 字体替换显示正常）

**与捕获覆盖层的关系**：编码方案修复了序列化管道（根源修复），但**聊天 TMP 渲染层**仍受修改版 TMP FontEngine 限制，`ChatLog`/`BasicText` 的中文覆盖层（capture → overlay）作为渲染兜底仍需保留。

##### 额外修复：战役名/存档名存读双端编解码（2026-07-18）

**问题**：`ConvertToCondensedFormat` 走内部 CharMapping 将非 ASCII 压成 `_`，导致战役文件夹名和存档文件名均为 `_`。

**第一次尝试（失败）**：只在 `SaveGameData.Load()` 中解码存档名。失败原因：`ConvertToCondensedFormat` **不走 `AddString_Condensed`**（PatchCharMapping 补丁点），磁盘文件名已永久损坏为 `_`，读端解码无意义。

**最终修复**：`EncodeForCondensedFormat` + `DecodeCondensedSaveName` 实现双向编解码。编码在 `ConvertToCondensedFormat` 前调用，保证磁盘文件名为 `~uXXXX`（109 字符表内合法 Windows 文件名）。解码在三个展示边界调用。

**`EncodeForCondensedFormat` 逻辑**：`~` → `~~`，表外字符（中文等）→ `~uXXXX`。

**写入端**（战役名 + 存档名均在 `ConvertToCondensedFormat` 前编码）：

| 位置 | 变量 |
|------|------|
| `SaveLoadMethods.SaveWorldToDisk()` L897, L901 | `world.CampaignName`, `SaveName` |
| `GameSaver.DoSave()` L28, L40 | `campaignName`, `SaveName` |

**读取端**：

| 位置 | 变量 | 作用 |
|------|------|------|
| `SaveGameData.Load()` L315 | `saveName` | 存档列表展示 |
| `ParseCampaignFolders()` L411+ | `group.DisplayName` | 战役列表按钮 |
| `SaveLoadMethods.cs` L1108 | `World.Instance.CampaignName` | 加载后 World 状态 |
| `Window_InGameEscapeMenu.cs` L365 | `World.Instance.CampaignName` | 逃脱菜单展示 |
| `Window_SaveGameMenu.cs` L275 | `World.Instance.CampaignName` | 保存菜单标题 |
| `GetCampaign()` L212+ | 编码名/解码名双重匹配 | 避免 `GetCampaign` 因 DisplayName 已解码而找不到组 |

**关键函数**在 `SaveGameData.cs:258-305`：`EncodeForCondensedFormat()` + `DecodeCondensedSaveName()`。

**`GetCampaign` 双重匹配**（`SaveLoadMethods.GetCampaign` L212）：搜索组时同时匹配 `c.DisplayName == name`（传入的编码名）和 `c.DisplayName == decodedName`（解码后的中文），确保 `Window_SaveGameMenu.OnOpen` 等在 `World.Instance.CampaignName` 为任意状态时都能找到正确组。

##### 存档目录名嵌套乱码 BUG：Encode 二次编码（2026-07-18）

**现象**：中文战役名（如「人类崛起」）的存档目录出现 `~u4EBA...`、`~~u4EBA...`、`~~~~u4EBA...` 三种嵌套乱码目录，游戏无法读取。

**根因**：写入端 `SaveWorldToDisk()` L899 与 `GameSaver.DoSave()` L28 对战役名/存档名**连续调用两次编码**：
1. `EncodeForCondensedFormat()` → `人类崛起` → `~u4EBA~u7C7B~u5D1B~u8D77`（正确文件名）
2. 紧接着 `ConvertToCondensedFormat()` → 内部走 `AddString_Condensed` 序列化管道，被 `PatchCharMapping.AddStringCondensed_EncodePrefix` **再次编码**，把已编码串里的 `~` 转义成 `~~`（`~u4EBA` → `~~u4EBA`）。不同保存代码路径对同一字符串多次经 `ConvertToCondensedFormat`，叠加出 `~~~~u` 三层嵌套。

> 注：此前"第一次尝试（失败）"记录称 `ConvertToCondensedFormat` 不走 `AddString_Condensed`，**实测相反**——它走，故必然二次编码。

**修复**：`PatchCharMapping.cs` 的 `CondensedStringEscape.Encode` 改为**幂等**。遍历遇 `~` 时先判断是否已是合法编码序列（`~~` 或 `~uXXXX`）：若是则整段原样输出，不再重复转义。

```csharp
if (c == EscapeChar)
{
    if (i + 1 < s.Length && s[i + 1] == EscapeChar) { /* '~~' 原样 */ ...; i++; continue; }
    if (i + 5 < s.Length && s[i + 1] == 'u' && IsHex4(s[i+2..i+5])) { /* '~uXXXX' 原样 */ ...; i += 5; continue; }
    sb.Append(EscapeChar).Append(EscapeChar); // 裸 '~' 才转义
}
```

**验证**：`人类崛起` 经两次 `ConvertToCondensedFormat`，修复前得 `~~u4EBA...`，修复后两次结果一致（`~u4EBA...`）且 decode 回 `人类崛起`；旧损坏名 `~~u4EBA...`/`~~~~u4EBA...` 再编码不再恶化。读端 `Decode` 原本即幂等，无需改动。已 `build.ps1` + `deploy.ps1` 部署（游戏版本 5.825）。

**教训**：任何「先手动编码、再走 `AddString_Condensed` 序列化」的写入路径，都依赖 `Encode` 幂等，否则必产生嵌套乱码。新增此类路径时须确认编码函数可重入。

##### 自动存档 .savemet 路径不匹配（2026-07-18）

**现象**：中文战役名（如「人类崛起」）自动存档时抛 `System.IO.DirectoryNotFoundException`，`.savemet` 写入失败，堆栈为 `SaveWorldToDisk` → `SaveMetaData` → `File.WriteAllLines`。运行期 `World.CampaignName` 维持**解码态（中文）**。

**根因**：`SaveWorldToDisk()`（L901-903）用**编码名** `~u4EBA~u7C7B~u5D1B~u8D77` 创建存档目录，但其末尾调用的 `SaveMetaData()` 经 `Create_ForWorld()`（L196）从 `world.CampaignName`/`saveName` 重新拼路径——这两个值仍是**未编码的中文**，于是 `.savemet` 被指向不存在的 `Save/人类崛起/` 目录而崩溃。写入端（目录已建好）与读端（`Create_ForWorld` 重建路径）对战役名/存档名的编码态不一致。

**修复**：`SaveGameData.Create_ForWorld()` 内部对 `campaignName` 和 `saveName` 同样走 `EncodeForCondensedFormat(ArcenStrings.MakeValidFilename(name, false))`，使 `.savemet` 路径与 `SaveWorldToDisk` 已创建的编码目录一致；并补防御性 `Directory.CreateDirectory`。

```csharp
campaignName = SaveGameData.EncodeForCondensedFormat( ArcenStrings.MakeValidFilename( campaignName, false ) );
saveName     = SaveGameData.EncodeForCondensedFormat( ArcenStrings.MakeValidFilename( saveName, false ) );
```

> 注意：写入端 `SaveWorldToDisk`/`GameSaver.DoSave` 已改为**只编码局部变量、绝不写回 `world.CampaignName`**（L898 注释），故 `Create_ForWorld` 读到的永远是解码态中文，必须在自身内编码，不能在调用方编码后传入（否则与 `LoadOrCreateMetaFile` L1210 等已持真实磁盘路径的 `Save` 对象冲突，导致二次编码）。

**验证**：重启游戏后，`人类崛起` 战役可正常自动存档，`.savemet` 写入 `~u4EBA...` 目录无误。已编译部署 `AIWarExternalCode.dll`（版本 5.825）。

**教训**：任何从 `world.CampaignName`/`World.Instance.CampaignName` 重建磁盘路径的代码（不限于 `SaveWorldToDisk`），都必须用编码名，与「运行期 CampaignName 为解码态」的约定保持一致，否则路径对不上。

### 部署

`deploy.ps1` 自动部署到 `BepInEx/plugins/ChineseTranslation/`。

## QuickStarts2 战役名称翻译

快速开始战役名称存在 `GameData/QuickStarts2/` 的 `.tooltip` 文件中，通过 `#showas:中文名` 指令显示中文名称。

**翻译方式**：编辑 `AIWar2_ChineseTranslation/GameData/QuickStarts2/` 下对应的 `.tooltip` 文件，修改或添加 `#showas:` 行。

**部署**：`deploy.ps1` 会自动复制这些文件覆盖游戏目录。

## QuickStarts2 重复战役排查记录 (2026-07-10)

**问题**：死灵法师 QuickStarts 出现重复战役。

**根因**：`PopulateQuickstartGroups()` 从 `GameData/QuickStarts2/` 和 `Expansions/<exp>/QuickStarts2/` 两处加载。死灵法师 QuickStarts 同时存在于：
- `GameData/QuickStarts2/4-Necromancer Intro/`（基础目录）
- `Expansions/3_The_Neinzul_Abyss/QuickStarts2/4-Necromancer Intro/`（扩展目录）

两目录有相同的 `_folder.tooltip`（`#showas:死灵法师入门`），被加入同一分组，导致同一组有两份目录、战役翻倍。

**修复**：删除了重复的 `GameData/QuickStarts2/4-Necromancer Intro/`（扩展已提供相同内容）。

## 中文行星名 (ChinesePlanetNames)

项目增加了一套写实恒星风行行星名，作为独立 XMLMod 部署。

### 文件结构

```
XMLMods/ChinesePlanetNames/
├── ModDetails.txt              ← Mod 元数据（默认启用）
├── ModDescription.txt          ← Mod 描述文本
├── PlanetNameType/
│   └── PlanetNameType.xml      ← 注册「中文行星」命名风格
└── PlanetNames/
    └── ChinesePlanets/
        └── Names.txt           ← 372 个真实恒星名（写实恒星风，无二十八宿）
```

### 使用方式

1. 用 `deploy.ps1` 部署到游戏目录
2. 进游戏 → Mod 菜单确认 "AI War 2 汉化项目: 中文行星名" 已启用
3. 开新局 → 大厅「地图」选项卡 → 「行星命名风格」下拉选择「中文行星」

### 数据来源

全部名称来自中国传统星官体系（三垣、星官附属星及恒星专名），每条对应一颗真实恒星或星官。共 372 个不重复名称。

### 翻译方式

编辑 `XMLMods/ChinesePlanetNames/PlanetNames/ChinesePlanets/Names.txt`，一条一行。编辑后运行 `deploy.ps1` 部署。

### 不纳入基线快照

行星名 `.txt` 文件不属于游戏源文件（类似 `.tooltip`），`check_update.ps1` 不追踪。游戏更新不会影响这些文件。

## 最近补译记录 (2026-07-10 第2批)

2026-07-10 补译了 9 个 C# 文件，修复 AIWarExternalCode 遗漏的 ~30 条英文字符串：

| 文件 | 遗漏内容 |
|------|---------|
| Window_InGameHoverEntityInfo.cs | "Resource Multipliers After Time..." 区块 12 处字符串未翻译（含 CLARIFICATION x3、Cannot be claimed x1） |
| Window_PrototypeInGameHoverEntityInfo.cs | "Cannot be claimed" x1 |
| EntityText.Attr.cs | "Cannot be claimed" x1 |
| AIPChange.cs | "At ... AIP changed" x1 |
| PublicCrashingNomadPlanetNotifier.cs | 撞击倒计时、行星移动提示 x2 |
| PublicAIReservesNotifier.cs | AI 预备队虫洞提示 x1 |
| PublicDZInvasionNotifier.cs | Dark Zenith 入侵提示 x1 |
| PublicImperialSpireNotifier.cs | 帝国尖塔到达提示 x1 |
| PublicArchitraveExpansionNotifier.cs | 天顶拱门扩张模式描述 x6 |

## 大文件并行翻译记录 (2026-07-11)

本次对两个最大的 UI 文件进行了全量补译，采用**子代理并行翻译**策略：

| 文件 | 行数 | 翻译方式 | 结果 |
|------|------|---------|------|
| Window_PrototypeInGameHoverEntityInfo.cs | 10,672 行 | 22 个子代理 × ~500 行/代理 | ✅ 全部完成 |
| Window_InGameHoverEntityInfo.cs | 9,184 行 | 19 个子代理 × ~500 行/代理 | ✅ 全部完成 |

### 翻译内容
- 武器系统标签（COIL-BEAM→线圈光束、ARMOR-PIERCING→穿甲、INSTA-KILL→秒杀 等 ~50 个标签）
- 状态/行为标签（Paused/Ready/Stand Down 等）
- DamageModifier 区块（DEFENSIVE BONUS→防御加成、ATTACK PENALTY→攻击惩罚 等）
- 完整描述段落（牵引光束/重力场/反隐形/AOE 等系统说明）
- 资源/统计标签

### 已知剩余问题
1. `" of "`（L373）：涉及英文语序，需改代码结构才能正确翻译
2. WorldTMPFontPatch.csproj：`BindingFlags` 编译错误（已有问题，需修复 csproj 引用）

## 最近补译记录 (2026-07-10 第3批)

2026-07-10 补译了 Window_ResourceBar.cs 中残留的 ~60 条英文字符串（含 build + deploy）：

| 区块 | 遗漏内容 |
|------|---------|
| tPlanetName | 右键途径说明 2 处 |
| tEncyclopedia | 百科工具提示全文 |
| tEnergy | 电压不足(Brownout)说明、消耗/生产/流入流出详情标签 8 处 |
| tFuelBase | 燃料名称 3 种、窗口标题、永久消耗说明、生产标签 8 处 |
| tHacking | AI 响应等级名称 x8、响应说明、入侵点统计、黑客计时 2 处 |
| tHacking (DZ) | 暗天顶经济提示全文 |
| tAIP | 当前等级/最高等级标签 |
| tNecromancerEsssence | 总计/Essence/科技来源标题 3 处 |
| tAttackSafe | 攻击按钮操作说明、性能统计/阵营/舰船容量窗口标题 |
| tGeneralTextMessage | 暂停/胜利/失败标签 |
| GetApkalluBreachHistory | 反击历史/伤害标题 |
| GetArmadaOverview | 活跃矿井/冷却/深度标题及标签 |
| GetApkalluOverview | 朝圣者/金属/访问标签及 Malware 状态 |
| GetFactionAllianceDetails / GetNPCShipCapDetails | 派系/结盟/敌对标签 |
| GetDysonSidekickIncome | 戴森球解锁条件提示 |
| 窗口标题 | Current Metal Flows、Dark Zenith Sidekick Income、Scourge State、Apkallu Overview、Armada Mining Overview、Necromancer Resource Acquisition、History of Hacks、History of Tech Unlocks、Current Energy Production and Consumption 共 9 处 |

## 构建注意事项 (2026-07-11 发现)

1. **清理编译缓存**：`build.ps1` 使用 MSBuild `Build` 目标（增量编译），有时不会检测源文件变更。修改翻译后务必先执行 `Remove-Item -Recurse -Force "DLLSource\AIWarExternalCode\obj\Release"` 再 `build.ps1`，否则旧 DLL 会被部署。
2. **禁止 C# 单引号字符串**：AGENTS.md 原规则 `禁止中文引号 ""，用 '' 替代` 有误——C# 中单引号 `'` 是字符字面量，不能包含多字符字符串。正确的做法是：**将中文引号 `""` 替换为 `"..."`（C# 双引号字符串），内部如需引用则用 `「」`**。
3. **之前翻译的多处文件**使用了单引号包裹中文，导致增量编译被缓存掩盖。清理后全量编译时会暴露这些语法错误，本次已修复全部 62 处。

【教训】翻译大型 UI 文件（如 Window_InGameHoverEntityInfo.cs 8390 行、Window_ResourceBar.cs 3413 行）时，必须遍历所有区块确保无遗漏。

修改 part 文件后需运行 merge 生成 merged.json：
```powershell
python tools/ilpatch/merge_all.py ArcenAIW2Core
# 如遇回归检查（pre-existing 格式不匹配的 key 导致退出），加 --force 恢复
python tools/ilpatch/merge_all.py ArcenAIW2Core --force
```

## IL 补丁验证

**ilpatch 条目丢失检测**（2026-07-18 新增）：ilpatch 写回 DLL 后会重新计算 ldstr 条目数，如果比原始条目数少则报警 `[patch] WARNING: dnlib writer dropped N ldstr entries!`。这是 dnlib 元数据写入器的已知 bug，会影响少量字符串的翻译生效。

Patch 后运行验证（覆盖全部 3 个核心 DLL）：
```powershell
python tools/ilpatch/verify_patch.py PatchedAssemblies\ArcenAIW2Core.dll tools\ilpatch\ArcenAIW2Core.merged.json
python tools/ilpatch/verify_patch.py PatchedAssemblies\ArcenUniversal.dll tools\ilpatch\ArcenUniversal.merged.json
python tools/ilpatch/verify_patch.py PatchedAssemblies\ArcenAIW2Visualization.dll tools\ilpatch\ArcenAIW2Visualization.merged.json
```

`deploy.ps1` 会自动运行上述 3 个验证，任一失败即报警。

验证原理：`ilpatch dump-ldstr <dll> <out.json>` 直读 #US 堆全部 ldstr 为 JSON 数组。`verify_patch.py` 加载后逐一检查 key/value 是否存在，0 盲区。

修改源码编译的 DLL 后必须运行 `build.ps1` 重新编译，`deploy` 部署（或手动复制 DLLBin/*.dll 到 GameData/ModdableLogicDLLs/）。修改 XML 后必须重新 `deploy` 或手动复制到对应目录。

patch 前必须从 `AIWar2_Data\Managed\` 复制原始 DLL（禁止在已 patch 的 DLL 上重复运行 `ilpatch patch`）。

## 翻译规则

1. **Edit 工具**逐字符串替换，禁止 Write 覆写整个文件
2. 只改 `"..."` 内文本，不碰引号外代码
3. 保留 `{变量}` 和 `<color>` 标签
4. 每翻译完一个**外部代码** DLL 编译验证，0 错误继续（核心 DLL 走 IL 汉化，不编译，用 `ilpatch inspect` 回读验证）
5. 禁止中文引号 `""` 出现在 XML 属性值或 C# 字符串中，用 `『』` 替代（`""` 在 XML 属性内会被误解析为属性分隔符，导致 XML 解析错误；`''` 在 C# 中不合法）
6. Debug 日志、内部标识符不翻译
7. 核心 DLL（IL 汉化）：用 `tools/ilpatch` 按 JSON 字典替换 `ldstr` 字面量，不碰任何代码结构（详见 SPEC 8.15）
8. **JSON 字典编码**：合并/重写 ilpatch 字典必须用**无 BOM 的 UTF-8**（PowerShell `Set-Content -Encoding UTF8` 会加 BOM，导致 ilpatch/Python 解析失败）。优先用 Python `open(path,'w',encoding='utf-8')` 或 .NET `UTF8Encoding(false)`
9. **大 DLL 并行翻译**：候选 >1000 条时按行切分为 `*.partN.json` 分片交多代理并行；合并时切忌直接拼接分片文件（子代理易破坏 JSON 结构），应重新 `extract` 干净骨架后用正则提取各分片 value 注入（详见 SPEC 8.15.9）

## 日志类 chat_text 补译记录 (2026-07-16)

2026-07-16 补全了 JournalEntries（日志类）中遗留的英文 `chat_text` 条目。经扫描，翻译 mod 下日志类 `chat_text` 共 588 条，其中 565 条已译，23 条为英文；排除 6 条 `CMP_Journal_TestDirectCodeEntries.xml` 测试占位条目（验证 `{FactionName}` 等占位符用，非真实文案，按惯例不译），实际有效未译 17 条，全部补译：

| 文件 | 补译条目数 | 内容 |
|------|----------|------|
| AstroTrains_Journal.xml | 1 | 星际列车防御进一步升级 |
| CMP_Journal_BaseGameDirectCodeEntries.xml | 4 | AI 被击败（3 种结局）、AI 内战已开始 |
| DarkSpire_Journal.xml | 4 | 暗塔已侦测到、暗塔已进入征服模式（×3） |
| Extragalactic_War_Journal.xml | 2 | 河外战争单位已释放、AI 霸主已相位转移正在逃离 |
| Lore_Journal.xml | 4 | 猎手舰队/人工智能预备队/守卫舰队/禁卫军 已侦测到 |
| Nanocaust_Journal.xml | 2 | 纳米浩劫入侵开始（友好/敌对 ×2） |

**结论**：日志类 `chat_text` 翻译全部完成（588 条，仅余 6 条测试占位条目未翻）。

**扫描方法**：PowerShell 遍历 `AIWar2_ChineseTranslation` 下含 `chat_text=` 的 XML，正则提取 `chat_text="..."`，判定含 `[A-Za-z]` 且不含 CJK 的为未译。

## 最近补译记录 (2026-07-16 第5批)

2026-07-16 补译了 C# 源码中 6 个文件的 ~18 条英文字符串，同时修正 IL patch：

| 文件 | 补译内容 |
|------|---------|
| `tools/ilpatch/ArcenAIW2Core.merged.json` | IL patch: Science→科技, Energy→能量（各 1 处 ldstr） |
| `ArcenExternalUIUtilities.cs` | 资源显示名全译（Metal→金属, Energy→能量, Science→科技, Hacking→入侵, Argon→氩, Radon→氡, Xenon→氙, Essence→精华, Cuendillar→库恩达, Strength→战力, Threat→威胁） |
| `Window_ModalSwapFleetMembers.cs` | Fleet→舰队, Swap Away→换入, Empty Slots→空槽位, Elite→精英, Ship Lines→舰线 |
| `Window_TechRefunds.cs` | Ok→确定, (Cost:→（花费： |
| `Window_InGameSidebarHacking.cs` | " on "→" - "（旗舰位置连接符）|
| `Window_DZLogisticsSidebarPopout.cs` | DZ Logistics→暗天顶后勤, Tier 1-4 阶分类, none queued→无队列, building→建造中, queued→已队列, inbound→运输中 |
| `Window_DZEconomySidebarPopout.cs` | none→无, nothing→无需求, ⬇ none here→⬇ 此处无, ⬇ Deposit ×→⬇ 存入 ×, Cost:→成本：, IDLE→空闲, Lock/Unlock→锁定/已锁定, Priority→普通/优先 |
| `Window_HackChoicesSidebarPopout.cs` | Bastion:→堡垒：, Overlord:→母星：, Hack:→入侵：（与已译的 NomadCrash 兄弟类一致）, Mark→等级 |
| `WaveUtils.cs` | CPA→跨星攻击, SOON→即将 |
| `Window_ModalFleetMemberModularEditing.cs` | Edit Loadout For:→编辑配置：, " on "→" - ", Mk→Mk（保留缩写）|
| `Window_ResourceBar.cs` | Argon Fuel→氩燃料, Radon Fuel→氡燃料, Xenon Fuel→氙燃料 |

### 已知剩余未翻译
1. `Window_PrototypeInGameHoverEntityInfo.cs:373` — `" of "` 涉及英文语序，需改代码结构才能正确翻译
2. WorldTMPFontPatch.csproj — `BindingFlags` 编译错误（需修复 csproj 引用）

## 最近翻译修订记录 (2026-07-16 第6批)

2026-07-16 修訂了一批艦隊/機動平台名稱翻譯，使其更貼近英文原意：

| 文件 | 舊值 | 新值 |
|------|------|------|
| `CMP_StartingFleetDesigns.xml` | 默认舰队 | **主力舰队** |
| `CMP_StartingSupportFleetDesigns.xml` | 战斗支援舰队 | **工兵支援舰队** |
| `CMP_StartingBattlestationDesigns.xml` | 多样防御站 | **复合防御阵列** |
| `ArnaudB_StartingBattlestationDesigns.xml` (Spire Rises) | 过度防御 | **火力碾压** |
| `ArnaudB_StartingBattlestationDesigns.xml` (Spire Rises) | 剥除防御 | **破甲打击** |
| `ZO_Battlestations.xml` (Zenith Onslaught) | 逆转防御 | **绝地崩雷网** |
| `tools/ilpatch/ArcenAIW2Core.merged.json` | ` Cmd` (未译) | **` 中枢`**（行星名+Cmd→如"天牢 中枢"） |

### 上批遗留機動平台名前綴修訂（同批次）

| 舊值 | 新值 |
|------|------|
| X型战斗站（display_name_prefix） | 去掉前綴，僅顯示"機動平台" |
| 引力型机动平台 | 重力型机动平台 |
| 捕获型机动平台 | 诱捕型机动平台 |

## 最近修訂記錄 (2026-07-16 第7批)

2026-07-16 修改行星名 MOD 标題：

| 文件 | 舊值 | 新值 |
|------|------|------|
| `XMLMods/ChinesePlanetNames/ModDescription.txt` | AI War 2 汉化项目：中文行星名 | **中文行星名** |
| `XMLMods/ChinesePlanetNames/ModDetails.txt` | AI War 2 汉化项目：中文行星名 | **中文行星名** |

## 最近修复记录 (2026-07-18)

### DarkZenith 终端崩溃 — C# DisplayName 匹配因汉化 XML display_name 变为中文而失败

**现象**：Dark Zenith 金属终端 HandleTerminiiAndEpistyles 抛异常崩溃，错误 "doesn't have a list. Resource Metal"。

**根因**：C# 代码（`DarkZenithResourceConversionTable.cs`）在筛选转换项时使用 `row.DisplayName` 做精确字符串匹配（如 `== "Build Harvester"`）。汉化将 XML 中 `display_name` 属性全部改为中文后，所有匹配失败，`ConversionList` 为空，最终导致 `HasList=true` 但列表为空的崩溃。

**原始 XML 注释曾有警告**：
```xml
<!-- Note that the C# uses both the display name and the internal name,
     so be wary about changing them for pre-existing units -->
```

**受影响的 C# 方法**：

| 方法 | 匹配内容 |
|------|---------|
| `AddMetalHarvesterBuildablesToList` | "Build Harvester"、"Build Epistyle"、"Build Transport" |
| `AddBaseBuildablesToList` | "Build Metal Terminus"、"Build White Terminus"、"Build Blue Terminus"、"Build Epistyle"、"Build Transport" |
| `AddConversionToListByName` | "Make Izumite"、"Make Thaumite"、"Make Alkahest"、"Make Skrith"、"Make Chelonium" |

**修复方案**：将所有 `row.DisplayName` 比较改为使用 `row.InternalName`（对应 XML `name` 属性，不受翻译影响）：

1. `AddMetalHarvesterBuildablesToList` / `AddBaseBuildablesToList`：`==` 精确匹配 → `InternalName.StartsWith()` / `==` 组合匹配
2. `AddConversionToListByName` → 重写为 `AddResourceConversionToList`，改用 `DZResource` 枚举参数 + `InternalName` 匹配
3. 5 处调用处同步更新

**教训**：**禁止翻译 `display_name` 属性**。C# 代码可能依赖 `DisplayName` 做逻辑匹配（不仅是 UI 显示）。修改 XML 前必须 grep C# 源码确认 `DisplayName` 的使用方式。更安全的做法是：若需匹配，用 `name`（InternalName）而非 `display_name`（DisplayName）。

### 加载界面条目回退英文问题（根因：IL patch 未部署）

**现象**：修改某些文件后，加载界面（loading screen）的条目回退为英文。

**根因链路**：
1. `deploy.ps1` 第154行存在多余的 `}`（PowerShell 括号匹配错误），导致整个脚本解析失败
2. 脚本失败 → IL patch DLL 未部署到 `PatchedAssemblies/`
3. `AssemblyRedirector` 加载不到 patch DLL → 回退原版英文 DLL
4. 加载界面文本（来自 `ArcenUniversal.dll` / `ArcenAIW2Core.dll` 的 ldstr）显示英文

**修复**：修正 deploy.ps1 语法错误，IL patch 重新部署，166 条翻译生效。

### 待改进项落实

本次会话落实了以下待改进项：

| 项目 | 修复内容 | 文件 |
|------|---------|------|
| `.new.dll` 残留清理 | `Get-ChildItem` 加 `-Recurse`，递归扫描 3 个目录及其子目录（含 `patched/`），避免子目录 `.new.dll` 漏清导致翻译回退 | `deploy.ps1` 第34行 |
| IL patch 过时条目 | 移除 5 个在当前 DLL 中已不存在的 missing 条目（游戏更新移除了这些文本），验证结果 8 applied, 0 pending, 0 missing | `tools/ilpatch/ArcenAIW2Visualization.merged.json` |
| 模组元数据翻译 | `<u>Xodians</u>` → `<u>克赛迪安</u>`（与 `SpecialFaction.xml` 中 `display_name` 一致） | `XMLMods/Xodians/ModDetails.txt` |
| 扩展翻译合并脚本重构 | 新增 `overlay_children()` 递归函数，支持 `map_option > choice_value` 等多层嵌套的翻译覆盖；匹配策略改为 (tag,name) → (tag,id) → tag 位置回退 | `merge_expansion_translations.py` |
| 地图类型描述翻译 | 蜂窝布局"死愿模式及以上不可用"翻译；EOTA 地图类型文案优化（"最小为N个行星"→"最小行星数为N个"）+ 格式统一 | `KDL_MapTypes.xml`、`EOTA_MapTypes.xml` |

### 教训

- **deploy.ps1 语法错误是静默杀手**：PowerShell 解析失败时不一定报明显错误，可能导致整个部署链路中断而翻译回退。修改 deploy.ps1 后必须验证括号匹配（`$openings = (Get-Content deploy.ps1 -Raw) -split '' | ? { $_ -eq '{' }; $closings = ...`）并实际运行一次确认无误
- **`.new.dll` 必须递归清理**：ilpatch 的 fallback 文件可能出现在 `patched/` 子目录，非递归扫描会漏掉，导致旧 patch 覆盖新 patch
- **IL patch 字典需跟随游戏更新**：游戏更新移除某些文本后，字典中对应条目变为 missing，verify_patch.py 会报警。定期清理过时条目保持字典与 DLL 同步

## 修复记录 (2026-11-01) — XML 破损治理与结构漂移体检

### 现象

31 个 `XMLMods` 文件无法被 .NET `XmlDocument` 解析（游戏原件全部正常），
游戏日志 `PlayerData/ArcenDebugLog.txt` 里刷屏：

```
LoadAllFoundXmlFilesIntoMemory debugStage 4000: System.Xml.XmlException:
'<' , hexadecimal value 0x3C, is an invalid attribute character.
```

解析失败 = 该文件被整份跳过，模组里的实体/日志/派系全部丢失，表现为
"文本回退英文、单位消失"，且只在日志里留一行，肉眼不可见。

### 根因分布

| 类型 | 数量 | 说明 |
|------|------|------|
| 属性值里写了半角双引号 `"` | 22 | 原文用单引号（`the 'Warden Fleet'`），译文改成了 `"守卫舰队"` |
| 属性值里裸写 `<color=...>` | 6 | 原件是 `&lt;color=#ffd965&gt;`，译文直接写成了标签 |
| 重复属性 + 丢字段 | 1 | `CityShips/GameEntity.xml` 的 `W2/W4` 武器被改掉了 5 个战斗属性 |
| 属性名打成 `==` | 1 | `MSD_Drones.xml` 的 `display_name==` |

### 修法

新增 `tools/xml_guard.py`，三个子命令：

| 命令 | 用途 |
|------|------|
| `validate` | 校验全部 XML 能否解析，失败返回码 1（可挂 CI / 部署前哨） |
| `fix --dry-run` / `--apply` | 自动修复：属性值内裸 `<` `>` → `&lt;` `&gt;`，裸 `"` → `&quot;`。只碰**解析失败**的文件，合法文件一个字不动 |
| `diff` | 对照游戏原件按「祖先链+name」比对属性集与元素集，查翻译过程中丢失的字段/元素 |

结果：`validate` 从 29 个失败 → 0 个；`diff` 报出 50 个文件仍有结构差异，需随翻译更新补齐（见下）。

`deploy.ps1` 增加 **XML 校验前哨**：校验不通过直接中止部署，避免坏文件铺进游戏。

### 新增翻译规则（补充 §翻译规则）

- 属性值内**禁止**出现裸 `<` `>` 和半角 `"`；需要引号写 `&quot;`，需要富文本写 `&lt;color=#xxxxxx&gt;文本&lt;/color&gt;`
- 中文引号不要为了"看起来对"而改成半角：原文是单引号就保留单引号语义，或用 `「」`

### 待处理的结构漂移（diff 结果，按影响排序）

| 文件 | 差异 | 影响 |
|------|------|------|
| `GameData/Configuration/GameEntity/KDL_Ships_Golems.xml` | 丢 74 个元素、3 处属性 | 5.84x 新增的魔像单位整体缺失 |
| `XMLMods/SKCivilianIndustry/GameEntity/SK_CivilianIndustry.xml` | 丢 30 处 `max_count_per_npc_faction_before_stack` | 民用舰数量上限失效 |
| `GameData/Configuration/EntityLineType/KDL_EntityLineTypes.xml` | 丢 25 处 `pulse_*` / `flicker_*` / `jagged_*` | 引力井连线动画特效丢失 |
| `GameData/Configuration/GameEntity/Marauders.xml` | 丢 5 个元素、3 处属性 | 掠夺者新单位缺失 |
| `XMLMods/Generator/MapType/Gen_MapTypes.xml` | 丢 12 / 多 12 个元素 | 地图选项结构错位 |

处置原则：这些是**整文件覆盖**的固有代价，不能靠手改修；应由「翻译记忆 + 生成器」按当前游戏 XML 重新生成（见 SPEC 待办）。

## 翻译记忆（TM）与 XML 生成（2026-11-01 起）

### 为什么改

旧做法是把整份 XML 复制一份再手改成中文，等于把游戏数据**分叉**在复制那天。
2026-07-18 的分叉放到 5.850 上，会覆盖 13 处游戏数值（例：`Tachyon` 线型
`x_scale_multiplier` 游戏 0.6、分叉 1；`MarauderFusionBomber` 的
`multiplier_to_all_costs` 游戏 3、分叉 4），并**丢掉 35 个新魔像实体**
（游戏 60 个 entity，分叉只有 25 个）。这不是"翻译没做完"，是**部署即回退**。

> 勘误（2026-11-01）：早先按 `(tag, name)` 配对报出"2,515 处数值差异"，
> 那是 `W1`/`W2` 这类重名武器跨单位撞车造成的假阳性。改用「祖先链+name」
> 配对后真实数字是 13 处；结构性丢失（35 个实体、74 个子元素）依然成立。

### 现在的结构

| 文件 | 角色 |
|------|------|
| `zh_tm.tsv` | **唯一真源**。一行 = 英文原文 + 中文 + 上下文（`tag:attr`） |
| `tools/localize_xml.py` | `extract` 抽 TM / `build` 生成 / `stats` 看覆盖率 |
| `build_output/` | 生成物，**不入库**。按当前游戏 XML 现生成，只含被改动的文件 |
| `translation_gaps.tsv` | 生成物，未命中的玩家可见英文（待补清单），不入库 |

### 日常流程

```
python tools\localize_xml.py build     # 按当前游戏版本生成 build_output（约 4 秒）
.\deploy.ps1                           # 自动优先使用 build_output
```

游戏更新后**不需要**做三方合并：直接 `build` 一遍，数值/新字段/新单位自动跟
上游走；改写过英文的句子会掉进 `translation_gaps.tsv`，按清单补 `zh_tm.tsv` 即可。

### 关键设计

1. **按英文原文匹配**，不按元素路径 —— 元素改名、换文件、被复制都不会丢译文
2. **只替换文本属性**：`SAFE_ATTRS` 里的直接替换；`category`/`text`/`value` 这类
   可能与技术标识撞车的属性，仅当 TM 记录过同一 `tag:attr` 上下文时才替换
3. **字节级外科手术**：不重新序列化 XML，属性顺序、缩进、注释、数值全部原样保留
4. 同一英文多译法（当前 919 组）：优先同上下文，其次取 TM 里出现最多的译法

### 自检口径

`build` 自检：属性 231,458 个，文本替换 22,946 处，**非文本属性改动 0 处**，
624 个输出文件全部可解析。

### 坑：属性值里的字面换行（2026-11-01）

游戏 XML 的多段描述在属性值里用的是**字面 LF**，不是 `&#10;`。任何符合规范的
XML 解析器（含 ElementTree）都会把属性值里的换行正规化成空格，于是：

- 用 ElementTree 抽取的 TM 键 = 换行变空格
- 用文本扫描生成时读到的值 = 保留换行
- 两边永远对不上 → **多行描述全部漏翻**（当时占缺口 1,774 条中的 1,000+）

修正：抽取与生成都改走 `iter_attrs()` 文本扫描（保留换行），元素配对用
「祖先链+name」路径。改完缺口从 1,774 降到 714，替换数 21,864 → 22,946。

### 已清理的废文件（2026-11-01）

| 文件 | 原因 |
|------|------|
| `temp_check.json` | 7 月遗留的临时比对数据，无任何脚本引用 |
| `tools/check_translation.ps1` | 已被 `check_update.ps1` 取代 |
| `XMLMods/Translate-XMLMods.ps1`、`-v2.ps1` | 一次性脚本、绝对路径写死，已被 `localize_xml.py` 取代 |
| 5 个 `.pdb`、`WorldTMPFontPatch.dll.bak_234841`、`ArcenAIW2Core.dll.bak2`、`hack_start_patch.json`、`verify_dump.json` | 构建产物/临时备份 |
| 125 个 `.save`/`.savemet` | 游戏自动生成的快速开局存档，与游戏目录内同名文件逐字节相同（md5 全等） |

## 核心 DLL 重打补丁（2026-11-01 对 5.850 执行）

### 流程（每次游戏更新后照做）

```powershell
# 1. 从原版拷一份再打，绝不能直接打 AIWar2_Data\Managed 里的原件
copy "..\AIWar2_Data\Managed\ArcenAIW2Core.dll" "PatchedAssemblies\ArcenAIW2Core.dll"

# 2. IL 字面量替换（原地写回，首次会生成 .bak）
.\tools\ilpatch\bin\ilpatch.exe patch "PatchedAssemblies\ArcenAIW2Core.dll" "tools\ilpatch\ArcenAIW2Core.merged.json"

# 3. 验证：pending/missing 必须都是 0
python tools\ilpatch\verify_patch.py "PatchedAssemblies\ArcenAIW2Core.dll" "tools\ilpatch\ArcenAIW2Core.merged.json"
```

`ilpatch` 若报 `target locked; wrote side-by-side`，是 Windows 索引/杀软瞬时占用，
把 `xxx.new.dll` 改名覆盖回 `xxx.dll` 即可（deploy.ps1 也会清理 `.new.dll`）。

### 本次结果（5.850）

| DLL | 应用条目 | pending | missing | ldstr 丢弃 |
|-----|---------|---------|---------|-----------|
| ArcenAIW2Core | 790 | 0 | 0 | 0 |
| ArcenUniversal | 166 | 0 | 0 | 0 |
| ArcenAIW2Visualization | 8 | 0 | 0 | 0 |

清理了 3 条过期条目（游戏把 `Error: tried to read non-existent setting '` 改写成
`Error: tried to ` + ` non-existent setting '` 两段拼接；`TypeWriter.TypeId` 是自映射占位）。

### 坑：merge_all.py 会静默清空字典

`merge_all.py` 用 `<DLL>.extract.json` 当骨架注入 part 分片译文。骨架一旦过期
（不是从当前 DLL 抽的），注入就是 0 条，而脚本照样写盘 —— `merged.json` 变成
2,469 条空值，**785 条中文全丢**。本次已复现并回滚。

已加安全闸：分片有译文但注入 0 条时直接中止，并提示重新 `ilpatch extract` 生成骨架。
正确顺序是：**先用当前 DLL 重抽骨架，再 merge**。

```powershell
.\tools\ilpatch\bin\ilpatch.exe extract "..\AIWar2_Data\Managed\ArcenAIW2Core.dll" "tools\ilpatch\ArcenAIW2Core.extract.json"
python tools\ilpatch\merge_all.py ArcenAIW2Core
```

### DLL 侧剩余待译

`translation_gaps_dll.tsv`（不入库）列出「可译但未译」的 ldstr：Core 1,726 /
Universal 1,418 / Visualization 113，共 3,257 条。注意 `LooksTranslatable`
口径很宽，里面大量是日志与内部标识符，真正玩家可见的需要按运行时采集来筛，
不能直接当工作量。

## 部署与回滚（2026-11-01）

### 备份

`tools/game_backup.ps1` 在覆盖游戏任何文件之前备份**游戏原装**部分：

| 备份范围 | 说明 |
|---------|------|
| `GameData\Configuration`、`GameData\ModdableLogicDLLs`、`GameData\QuickStarts2` | 配置与外部代码 DLL |
| `XMLMods`、`TotalConversions` | 模组与总转换 |
| `Expansions\*\GameData` | 三个 DLC |

不备份 `BepInEx`、`PatchedAssemblies`——两者都是汉化产物，卸载直接删即可。

实测：3,346 个文件 / 172.9 MB → 压缩 56.2 MB，耗时 5 秒，落在 `_backup/game_<时间戳>.zip`。

```
.\tools\game_backup.ps1                      # 手动备份
.\tools\game_backup.ps1 -List                # 列出备份
.\tools\game_backup.ps1 -Restore _backup\game_xxx.zip   # 回滚
```

`deploy.ps1` 会自动先跑备份，备份失败立即中止（不做无备份的覆盖）。

### 部署

```powershell
python tools\localize_xml.py build    # 现生成 XML
.\deploy.ps1                          # 备份 → XML 校验 → 部署
```

`deploy.ps1` 参数：`-GameDir` 指定游戏目录、`-Force` 跳过版本确认、
`-IncludeExternalDlls` 强制部署外部代码 DLL。

**外部代码 DLL 默认跳过**：`DLLBin\AIWarExternal*.dll` 是 7 月源码分叉编译的，
装上去等于把代码逻辑退回 7 月。正确解法是把译文抽成 IL 补丁打到当前 DLL 上。

### 2026-11-01 部署实测（5.850）

| 项目 | 数量 |
|------|------|
| GameData 配置 XML | 167 |
| 扩展（DLC）配置 XML | 128 |
| XMLMods | 321 |
| QuickStarts2 tooltip（本体 + DLC） | 95 + 4 |
| TotalConversions | 3 |
| arcenui 重打 | 243 条替换 / 214 跳过 / 1 条未译（`Mods`） |
| 实体名中文化率 | **94.1%**（2,133 / 2,267，游戏自 dump 的 GameEntityReferenceData.csv 实测） |

未中文化的 134 个实体是测试实体（`Hit Test Fighter ...`）与 5.84x 新增魔像光束
单位，与 `translation_gaps.tsv` 对得上。本次运行日志 0 条 error/exception。

## 发布包（给玩家用的一键安装）

```powershell
python tools\localize_xml.py build    # 先生成 XML
.\tools\make_release.ps1              # 产出 dist\AIWar2_Chinese_v<版本>_<日期>.zip
.\tools\make_release.ps1 -NoBundle    # 不含 arcenui（包体小很多，菜单按钮保持英文）
```

包结构：

| 内容 | 说明 |
|------|------|
| `安装.ps1` | 自动找游戏目录 → 备份 → 覆盖；找不到时支持 `-GameDir` |
| `卸载.ps1` | `-Backup <zip>` 完整还原；不带参数只删插件与补丁 DLL |
| `说明.txt` | 安装/卸载/排错 |
| `_payload\` | 与游戏目录同构：XML（GameData/Expansions/XMLMods）、PatchedAssemblies、BepInEx、arcenui |

打包实现要点：**直接流式写入 zip，不落暂存目录**。早先的暂存方案会在 `dist\_stage`
生成 600 多个临时文件，清理时被环境的安全删除闸门拦下，且多次拷贝拖慢一倍。

实测（5.850 含 UI 包）：657 个文件，zip 59 MB，打包 2.7 秒。其中 arcenui
211.5 MB 压缩到 35.2 MB（bundle 里主要是文本，压缩率很高）。

安装器已在沙盒验证：路径映射正确（`_payload\BepInEx\patchers\AssemblyRedirector.dll`
→ 游戏目录对应位置），无非交互终端报错。

注意：`Pause` 之类的暂停必须写成
`try { if ([Environment]::UserInteractive -and $Host.Name -eq 'ConsoleHost') { Read-Host } } catch { }`
—— 只判 `UserInteractive` 不够，管道/自动化场景下 `Read-Host` 仍会抛异常。


## XML 补译（2026-11-01 第二轮）

缺口从 714 行降到 56 行，新增约 380 条译文进 `zh_tm.tsv`：

| 批次 | 内容 | 条数 |
|------|------|------|
| 1-2 | AI 嘲讽语音字幕（SFXItem，顾问播报时的字幕） | 221 |
| 3 | 派系单位名、设置项、短 UI 文本 | 100 |
| 4 | 设置/派系描述、DZ 经济与收割者长文 | 32 |

### 两个必须记住的坑

1) **部署过之后不能再直接 `build`**
`build` 默认读游戏目录，而部署已经把中文铺进去了，于是"原文"变成中文，
命中率骤降到个位数（实测只出 9 个文件）。现在 `build` 会抽样检测并直接中止，
提示改用备份当源：
`python tools\localize_xml.py build --from-zip _backup\game_xxx.zip`

2) **同一段文本会因换行差异分裂成两个键**
教程正文在不同副本里，`\n` 有时是真换行、有时是字面量两个字符（`\r\n` 同理），
导致 TM 里同一个键存了两份、却都对不上当前源。已在 `load_tm` 与查表处加
CRLF 归一。

**最终解法（2026-11-01）**：缺口 TSV 里换行被 `_cell()` 转义成字面量 `\n`，
早期手工补译直接拿转义后的串当键，于是同一句在 TM 里存了「真换行」「字面量」
两份、谁也匹配不上谁。现在 `load_tm` 会为每个键再登记一个「把反斜杠还原成真换行」
的别名，两种写法都能命中；写译文的脚本也必须先 `_uncell` 还原再当键。

### 缺口忽略清单

`translation_ignore.txt`（正则，一行一条）用来把开发者测试件排除在缺口之外：
`Cheat-only` 测试装置、`Hit Test` 靶机、`Test Beam/Chain Lightning` 调试武器、
`Ohmu Height/Ohmu Ltng` 光束可视化摆件、`[DEBUG]` 条目、以及 Kilrathi 等
外星专有舰名（保留原文）。这批共 45 条，翻译它们没有意义。

## 外部代码 DLL：不再源码分叉，改 IL 补丁（2026-11-01）

### 问题

`DLLBin/AIWarExternal*.dll` 原本是 `DLLSource/`（7 月源码分叉）编译出来的。装到
5.850 上等于把游戏的代码逻辑退回 7 月 —— 和整份 XML 分叉是同一个病。

### 现在

只把**字符串**搬到当前版本的 DLL 上（IL 字面量替换，和核心 DLL 同一套工具）：

| 文件 | 作用 |
|------|------|
| `tools/harvest_cs_tm.py` | 把 DLLSource 的中文按**行 diff** 对齐到游戏当前源码，抽出 (英文, 中文) 对 |
| `tools/ilpatch/<asm>.external.json` | 抽出的字典（每程序集一份） |
| `tools/patch_external_dlls.py` | 从基线 DLL 复制 → ilpatch → 写回 `DLLBin/`，并记录基线哈希 |
| `tools/ilpatch/external_base.json` | 基线哈希，供 deploy.ps1 判断补丁是否还匹配当前游戏 |
| `DLLBin/_base/` | 未打补丁的当前版本 DLL（不入库，可重新生成） |

抽取口径：只取「游戏侧不含中文、汉化侧含中文、长度比例合理」的对；同一英文多译时
优先「单字面量改动块」（置信度最高），共 5,958 条。

### 结果（5.850）

| DLL | 替换 ldstr | 含中文 ldstr |
|-----|-----------|-------------|
| AIWarExternalCode | 9,898 | 5,360 |
| AIWarExternalDeepProcessingCode | 304 | 132 |
| AIWarExternalVisualizationCode | 116 | 98 |

三份 `dropped=0`（dnlib 未丢条目），实机启动 45 秒无异常。

### 游戏更新后

```
python tools\patch_external_dlls.py --refresh-base   # 重新取基线并重打
```

`deploy.ps1` 会比对 `external_base.json` 里的基线哈希：与游戏当前 DLL 不一致时
自动跳过外部 DLL 并提示重打，不会把旧补丁铺进新版本。

## 事故记录：翻译把查找键翻掉了（2026-11-01 深夜）

### 现象

外部代码 DLL 打上补丁后进游戏，日志里刷了 **86 条** `Could not find '名称'`。
我第一轮验收只看 `error|exception` 关键词，漏了它 —— 这条不带这些字样。

### 根因

字典里有一条 `"Name" -> "名称"`。但 `Name` 在 C# 里是**表列的查找键**（代码
`TryGetColumn("Name")` 之类），不是显示文本。字面量被替换后查表必然失败。

这是「按原文精确匹配」这套机制的固有风险：只有跑起来才知道哪些字符串是键。

### 处理

1. 新增 `tools/ilpatch/never_translate.txt`：列出**永不翻译**的字面量（当前只有
   `Name`）。`harvest_cs_tm.py` 抽取时会跳过它们。
2. 重新抽字典（5,704 → 5,703 条）、重打补丁、重部署。23:31 那次运行 46 行日志、
   `Could not find '...'` 归零、0 条 error/exception。
3. 新增 `tools/check_run.py`：按规则扫日志，`Could not find 'X'` 判为**致命**
   （因为它几乎必然意味着译文吃掉了查找键）。以后每次进游戏验收都跑它。

### 教训

- **验收不能只 grep error/exception**。这个游戏的报错还有 `Could not find 'X'`、
  `XmlException` 这类"功能性失败"，字面上不带 error。
- 游戏**每次启动都会截断** `PlayerData/ArcenDebugLog.txt`，所以验证必须在退出后
  立刻做；隔一次启动证据就没了（这次就差点没法复盘）。
- 以后再遇到 `Could not find '中文'`，把那个中文对应的英文加进 `never_translate.txt`，
  重跑 `harvest_cs_tm.py --write` + `patch_external_dlls.py` 即可。

### 补充：属性名也被翻了（2026-11-01 23:47 用户截图）

界面弹出 `遇到错误！Could not find '类型'`，OuterXml 显示
`<condition type="PlayerHasDoneAnyOnPlanetCameraPanning" />`。

根因：字典里 `type -> 类型`。代码按**属性名** "type" 查 XML 属性，字面量被替换后
就查不到（文件本身没被改，OuterXml 里属性名仍是 type）。

自动化防护：`harvest_cs_tm.py` 现在从 `_backup/00_ORIGINAL*.zip` 里抽出全部 XML
属性名（3,202 个），与字典键求交集并强制跳过 —— 与属性名同名的字面量一律不翻。
命中的是 `type / albedo / armor / max` 四条。

验证：部署后的 `AIWarExternalCode.dll` 里 `type` 仍在、`类型` 已消失；
运行日志 0 条 `Could not find '...'`、0 条 `System.Exception`。

教训：**验证必须进到游戏里**（主菜单加载不出来这些错误）。上次我只跑到主菜单
就宣布"归零"，用户一进游戏就弹错。以后验收 = 启动 → 进一次战役/教程 → 退出 →
`python tools\check_run.py`。

---

## 2026-11-02 全天：长句批量翻译 + 悬浮窗事故回滚

### 本轮真正完成的

- `AIWarExternalCode` 里「≥6 个英文词、且像人话」的句子全部翻完（1,673 → 598 → 91 条真句子）。
  过滤链：词数 → 排除技术串（IL/Harmony/TID/`{0}`）→ 排除日志开头（Bug/Cannot/Could not/…）
  → 排除「不对玩家说话」的串。工具：`tools/dump_ui_batch.py`，逐批出料 +
  `tools/batches/apply_batch.py` 写覆盖层。
- 结局旁白 10 段（`AIWarExternalVisualizationCode`，含 Apkallu 线）。
- `DeepProcessingCode` 界面文本 4 条。
- 碎片模板 19 条：`Stored:` / `   Inflow:` / `Civil Authority Balance:` / `(Repayment:` /
  `Direct Construction` / `<b>Metal Spending On ` / `</color> Warp Gate on ` / `Active <color=#`
  / ` attack waves on planet ` / ` from wormhole ` / `Wormhole between planets ` 等。
  这类是「中文名塞进英文模板」，每个碎片都不到 6 词，词数口径永远抓不到。
- IL 替换：Ext 9,575 / Deep 239 / Viz 118；`manual_zh.tsv` 239 → 283 条。
- 修 `deploy.ps1`：外部 DLL 一直被跳过（哈希只认原始基线，第一次部署后永不匹配）。
  现在只要游戏内文件 ∈ {基线, 上次产物} 就允许部署。

### 事故：把悬浮窗拖进覆盖层（本次最大教训）

现象（用户三次截图递进）：
1. 悬停单位，整块提示露出 `<pos=50><color=#...>` 原始标签
2. 改完标签后颜色全丢
3. 再改后字号忽大忽小、图标丢失、文字重叠、别的框颜色也变了

根因链：
- 起因是要翻译「提示：click a planet on the galaxy map…」→ 引入 `RuntimeZh`（渲染时替换）
- `RuntimeZh` 命中后调 `EnsureOverlay()`，把 `SubjectSummaryText` 拖进老式 `UI.Text`
- 而 `NeedsChineseOverlay()` 原本只覆盖 `ChatLog` / `BasicText` ——
  **悬浮窗本来走 TMP 原生渲染，图标/字号/颜色都是好的**
- 老式 Text 不支持 `<sprite>`（图标）、`<size=108%>`（百分比）、`<pos>`，
  于是一个个剥掉/换算 → 信息丢失、字号错乱
- 为补救又加 `NormalizeTags` / `ConvertSizeTags` / `FinalGuard` / `FitToTmp`，
  规则互相反馈（换算基准被自动校准改小 → 108% 算成 9 → 标签非法 → 整段当纯文本）
- 越修越偏，最后连不相干的框都被波及

处理：`DLLSource/WorldTMPFontPatch` 整体回退到 `55e3c4c`，插件 30KB → 24KB。
提交 `c49a5ad`。`RuntimeZh.cs` 留在仓库但不参与编译（机制见 `d53032c`）。

**教训（下次别犯）**
- 悬浮窗（`SubjectSummaryText` 等）**不要碰**。TMP 自己会把图标、字号、颜色排好。
- 覆盖层只服务 `ChatLog` / `BasicText`；任何新需求都不该扩大这个名单。
- 只解决中文显示，不动渲染管道。
- 症状驱动修补是无底洞：出现第二个症状就该回滚重来，而不是加第三条规则。

### 未解决：银河地图的提示条

`提示：click a planet on the galaxy map to select your homeworld.`

已排除（都试过，都没命中）：
- 不在 XML / 六个已补丁 DLL / `arcenui` / `resources.assets` / `level0` / `Assembly-CSharp`
  （ASCII 与 UTF-16 都搜过）
- 不走 `TMP_Text.set_text`（采集 173 条里没有它）
- 不走 `TMP_Text.SetText(string, bool)`（挂上钩子后仍无）
- 不走 `UI.Text.set_text`（62 条 UI.Text 记录里也没有）
- 采集器会跳过含中文的串，所以「提示：」来自 DLL 翻译，后半段英文是另一处拼接

**下次接手先定位，不要动手**：
- 给 `TMP_InputField.set_text` / `TMP_Text.SetText(string)` / `SetCharArray` /
  `textInfo` / ArcenUI 自绘路径各挂只记录不改的探针
- 或反射遍历场景内所有 `Text` / `TMP_Text`，打印 `name + text`，直接找出承载这句话的组件
- 定位到组件后再决定：DLL 补译，还是组件专属处理

### 当前状态

- 可玩、无报错；XML 26,618 条完整
- DLL：Ext 9,575 / Deep 239 / Viz 118 处替换
- 插件 24KB：覆盖层仅 ChatLog/BasicText + 聊天框 pivot 修复 + 运行时采集
- 远端 `main` = `55e3c4c`（之后的回滚提交 `c49a5ad` 尚未推送）

### 下次接手顺序

1. 先读本节「事故」与「未解决」两条
2. `git log --oneline -5` 确认落点
3. 动插件之前先问一句：这处界面本来是好的吗？

## 2026-12-12：6.015 外部 DLL 代码补丁（Dark Zenith 终端崩溃 + 阵营徽标）

### 现象（游戏内 12-12 19:55）

1. 开局进图即弹「遇到错误！」：
   `Hit exception in InitializeResourceConversionsIfNecessary debugCode 900 —
    Failed to initialize conversion list for 黑暗天顶八铁（金属）终端 #2157 on 天辐 Metal`，
   紧接着 `HandleTerminiiAndEpistyles code 310 — … doesn't have a list. Resource Metal`。
2. 派系列表徽标仍是英文：`Friendly`、`Dark Alliance`（同一行的 `强度`、`AI联盟`、`红队/蓝队/绿队` 都是中文）。

### 根因

- 7-18 那次的修复是**改源码**（`DLLSource/DarkZenithResourceConversionTable.cs` 把
  `row.DisplayName` 比较换成 `InternalName`）。但 11-01 起外部 DLL 已改为
  「当前版本原版 DLL + IL 字面量译文」，**源码补丁根本不在部署产物里**，7-18 的修复等于丢了。
- 原版这三处用 `DisplayName`（= XML `display_name`，已汉化）做**逻辑比较**：
  `AddConversionToListByName`、`AddBaseBuildablesToList`、`AddMetalHarvesterBuildablesToList`。
  比较全部落空 → `ConversionList` 为空 → 上面那条崩溃。`InitializeResourceConversionsIfNecessary`
  的异常是 `DoNotShow` 吞掉的，所以日志里先静默、后崩。
- 金属终端走 `AddMetalHarvesterBuildablesToList`，这是最早炸的一条，所以 `debugCode=900`。

### 修法：ilpatch 新增 `patch-code`（方法作用域代码补丁）

ldstr 补丁只能换字符串，换不了「读哪个字段」。给 `tools/ilpatch` 加了一个模式：

```
ilpatch patch-code <dll> <spec.json> [--dry]
```

spec（`tools/ilpatch/<asm>.ilcode.json`）两类动作，都按「类型+方法」作用域：

| 动作 | 含义 |
|------|------|
| `displayToInternal` | 把该方法体内所有 `ldfld ArcenDynamicTableRow::DisplayName` 换成 `::InternalName`，**并把紧跟着的等值比较改写成前缀匹配**（`ldstr/ldarg …; call op_Equality` → `callvirt StartsWith`）；`expect` 核对条数，条数不符直接报错（游戏改代码时必须重新审）。`match:"equal"` 可只换字段、保留等值 |
| `ldstr` | 把方法体内第 N 次出现的某个 ldstr 换成另一串；`occurrence` 从 1 数起，0=全部 |

本次落地：

| 程序集 | 方法 | 改动 |
|--------|------|------|
| AIWarExternalCode | `AddConversionToListByName` | 1 处 DisplayName→InternalName |
| AIWarExternalCode | `AddBaseBuildablesToList` | 4 处 |
| AIWarExternalCode | `AddMetalHarvesterBuildablesToList` | 3 处 |
| AIWarExternalCode | `ExternalFactionBaseInfoRoot.WriteFactionSlotStatus` | `Friendly`→`友方`、`Dark Alliance`(第 2 次)→`黑暗联盟`、`Hostile`→`敌对` |
| AIWarExternalCode | `InterfaceHelper.WriteFactionsToBuffer` | 同一套徽标（`Friendly` 1 处、`Dark Alliance` 2 处、`Hostile To All` 2 处） |
| AIWarExternalDeepProcessingCode | `InitializeResourceConversionsIfNecessary` | 实参 `Make Izumite/Thaumite/Alkahest/Skrith/Chelonium` → 记录名 `Make Red/Green/White/Black/Blue` |
| AIWarExternalDeepProcessingCode | `HandleTerminiiAndEpistyles` | 2 处 DisplayName→InternalName（`Build Transport`/`Build Epistyle` 的判断） |

`patch_external_dlls.py` 在 ilpatch 之后自动跑 `patch-code`（spec 存在才跑），每次从基线重来，天然幂等。

### 第二版：只换字段不够，必须同时改成前缀匹配（20:41 现场纠正）

第一版只把 `ldfld DisplayName` 换成 `InternalName`，比较仍是 `==`。部署后 20:41 重开进图，
`debugCode 900` 和 `code 310` 仍然成对刷。原因是转换表**按阵营分成 5 个文件**：

| 文件 | 记录名 |
|------|--------|
| `DarkZenithResourceConversion.xml` | `Build Harvester` / `Make Red` / …（无后缀，全旗标 false） |
| `..._AIAllied.xml` | `Build Harvester (aiallied)` / `Make Red (aiallied)` / … `ForAIAllied="true"` |
| `..._HumanAllied.xml` | `… (human)` |
| `..._MinorFactionAllied.xml` | `… (minorfaction)` |
| `..._Player.xml` | `… (player)` |

英文 `display_name` 五份**一模一样**（中文译文也一模一样：建造采矿船 / 制造伊祖米特 …），
所以原版拿 `DisplayName` 做等值比较，能一次命中所有变体；换成 `InternalName ==` 后只命中
无后缀的通用表，AIAllied / Player 等派系依旧 0 条 → 还是崩。

正确等价改写是 **`InternalName.StartsWith(键)`**：
`ldfld DisplayName; ldstr 键; call String::op_Equality` → `ldfld InternalName; ldstr 键; callvirt String::StartsWith`。
`patch-code` 现在就是这么做的（`match` 默认 `prefix`；配对不上就整条失败，不半改）。

### 数据侧验证（不依赖实机）

把五份 XML 的 430 条记录连旗标一起解析，按 `AddMetalHarvesterBuildablesToList` /
`AddConversionToListByName` 的过滤条件，对全部 5 种阵营旗标组合（无 / human / minorfaction /
aiallied / player）各跑一遍前缀匹配：

- 每种组合下 `Build Harvester`、`Build Epistyle`、`Build Transport`、`Build White Terminus`、
  `Build Blue Terminus`、`Make Red/Green/White/Black/Blue` **各恰好命中 1 条**
- 430 条记录里 344 条带旗标，旗标组合互斥，不会重复命中

即任何阵营状态下 `ConversionList` 都不可能为空，这条崩溃链从数据层面被堵死。

### 旧存档会不会自己好

会。`InitializeResourceConversionsIfNecessary` 的提前返回条件是
`ConversionList.Count != 0 || ConversionBag.InternalListSize != 0`；坏档里表是空的、`HasList` 是 true，
所以下一次 tick 会重新跑初始化，用新逻辑填满，之后不再抛。
20:41 那次报错发生在 `完整地图生成完成` 之后 3 秒，是**新开局地图生成**时新建的终端 #2157，
与读档无关。

### 为什么不直接翻 display_name

`display_name` 是玩家看到的文本，必须中文；`name`（InternalName）是查找键，必须英文。
**凡是 C# 拿 display_name 做比较的地方，只能在代码层改成 InternalName，不能靠字典。**

### 徽标为什么不能进字典

`Friendly` / `Dark Alliance` / `Hostile` 这几个字面量在同一个方法里**既当比较键又当显示文本**
（`Allegiance == "Dark Alliance"` 和 `buffer.Add("Dark Alliance", "666666")` 共用一个 #US 条目）。
进字典=把比较键翻掉，`Dark Alliance` 会掉进 else 分支直接打印原始数据，症状和没翻一模一样。
只有 `patch-code` 的按序号替换能只改显示那一条指令。

### 另一处：Eidolons

`KDL_VanillaEntries.xml` 的「替代生成逻辑」描述句尾 `全是Eidolons` → `全是幻象`
（译法与 `Dark Spire Eidolon`=黑暗尖塔幻象 一致）。改在 `zh_tm.tsv`（唯一真源）＋同步
`build_output/` 与项目 `GameData/` 副本，deploy 已重新铺过。

### 校验方式

- `patch-code` 自带 `expect` 条数核对 + 写盘回读复核（改完重新 Load，数一遍还剩几条 DisplayName）
- 部署后对游戏目录 DLL 反汇编抽查：三个方法 `DisplayName=0`，徽标指令为中文、比较指令仍英文
- 部署脚本 XML 校验 809 个文件 0 失败
- 新开一局实机验证通过（20:52:30 完整地图生成，seed 15795116、22 阵营，与 20:41 那次报错局
  同一套大厅设置和种子；30 秒内 `HandleTerminiiAndEpistyles` / `code 900` 一条都没刷）

### 踩过的坑（写给自己）

- 第一版只换字段不换比较（`InternalName ==`），部署后仍然每 tick 报——变体表带后缀，等值命中不了。
- 20:46 那次重建因为 `DLLBin\AIWarExternalVisualizationCode.dll` 被临时占用，ilpatch 写了
  `.new.dll` 而 python 搬移失败，脚本中断：结果外部 DLL 的哈希记录没更新，可视化层被打回
  原版 `7AE8B17C`。已重新重建并确认三件套为 `03F8B840 / 62A2E7BE / B2395E6F`。
  **教训：`patch_external_dlls.py` 用管道跑时，管道退出码不是 python 的退出码——
  要单独看 `$LASTEXITCODE`，并检查 `DLLBin` 里有没有 `.new.dll` 残留。**
- `GetConversionFromListByNameIfPossible` 本来就同时比 `DisplayName.Contains` 和
  `InternalName.Contains`，天然吃前缀，不用改。


## 6.015 第三轮：UI 字面量系统性补齐 + 字体重建真正上线（2026-12-12 21:3x）

### 1) UI 文本半英文的根因
6.015 把旧版「`<color=…>攻击加成</color>: 上述武器…`」这种**前缀+正文整串**拆成了
「裸标签 + 短片段」逐段拼接（`DamageModifierText::GetLabel` 返回裸 `ATTACK BONUS`，
条件/单位变成 `If target `、`armor`、`mm`、`x</color> damage to target` 这类碎片）。
字典是按 7-18 中文源码对齐抽出来的，源码里根本没有裸标签，于是整片 UI 抓不到译文。

### 2) 做法（不再按截图补单条）
1. dnlib 全量 `dump-ldstr` 三份基线 DLL → `%TEMP%\lit_<asm>.csv`
2. 按「UI 类型白名单 + 同方法内既已译又未译」筛出候选 638 条（External 594 / Viz 44）
3. 三片并行翻译，合入前逐条校验：原文确在候选集、首尾空白数量一致、
   富文本标签序列一致、`{N}/%s/%d` 占位符一致 → 实收 332 条
4. 写入 `tools\ilpatch\manual_zh.<asm>.tsv`（覆盖层，重抽字典不会被冲掉）
5. 被安全闸挡住、只能靠指令级替换的：`armor/mass/hull/shields/engine/albedo`
   在 `dll_key_strings.txt` 里是 XML 属性键，**字典改不了也不能改**（同一个 ldstr 还要查表），
   因此在 `tools\ilpatch\AIWarExternalCode.ilcode.json` 的 `ldstr` 里按方法只替换显示那条：
   `DamageModifierText::GetConditionShort`（armor/mass）、
   `EntityTextWriter::AppendVar_Ship_Header`（hull×3/shields×2/armor/mass/engine/albedo）
6. 单位：`mm`→毫米、` GW`→吉瓦

哈希：External `D31A9D32` / Deep `62A2E7BE` / Viz `EE085D38`（Viz 由 `7AE8B17C` 基线重建，
汉化没丢）。

### 3) 字体粘连：修复一直没上线
`DLLSource\WorldTMPFontPatch\src\WorldTMPFontPatchPlugin.cs` 12-12 21:05 已经是
「用 Unity 6 的 TMP 从 TTF 重新生成动态字体」的版本，但 `BepInEx\plugins\ChineseTranslation\WorldTMPFontPatch.dll`
一直是 **11-02 的老产物**——21:03 那局日志只有 `TMP Font: mi_sans SDF loaded`
（走的是回退分支，加载 2021 构建的旧 SDF 资产，拉丁 advance 偏窄 → 数字/英文粘连）。
本轮修好编译链并重出：csproj 补 `netstandard` + `UnityEngine.TextCoreFontEngineModule`
+ `TextCoreTextEngineModule` 引用，Unity 引用从 `ReliableDLLStorage` 改指
`AIWar2_Data\Managed`（运行时真身）。产物 25088B `ADAE0309`。
`FontMetricsFix.dll`（用户侧，替换 `WorldTMPFontPatch.cachedTMPFont` 字段）与本插件同向，
两者最后写入字段者生效，结果等价。

### 4) deploy.ps1
Windows 会留下 `0 线程 0 句柄` 的 AIWar2 僵尸条目，`Get-Process -Name` 照样枚举到，
导致部署永远卡在 `Read-Host`。已改成再用 `Get-Process -Id` 复核一次才算「真在运行」。

### 5) verify_audit_entries 现状
新增 1162 条，错误 5（`Build Harvester` / `Civil War` 命中安全闸、Viz 3 条原文不在基线
ldstr 池）+ 译法冲突 1（空串键）。这 5 条属 `audit\` 里的历史条目，**实际下发的字典
已被闸门挡掉**（`_AIWarExternalCode.guarded.tmp.json` 里二者为空），不影响游戏文本。

### 6) 字体粘连的实测结论（21:27–21:37 五次实机启动）
用试参数矩阵在真机跑，结论很硬：

- **运行时重建 TMP 字体在 Unity 6 下做不到**：`TMP_FontAsset.CreateFontAsset(...)` 在
  512/1024/2048 图集、pad 4/5/9、single/multi 全组合下都抛
  `UnityException: Failed to create texture because of invalid parameters`，
  栈是 `TMP_FontAsset.CreateFontAsset → new Texture2D(w,h,TextureFormat.Alpha8,…)` ——
  游戏自带的 TMP 版本还在用 `TextureFormat.Alpha8` 建图集，Unity 6 直接判非法参数。
  => 任何"运行时重新生成字体"的方案（WorldTMPFontPatch 新代码、用户的 FontMetricsFix）必然失败。
- **`AssetBundle.LoadFromFile` 是按文件内容去重的**：FontMetricsFix 先加载
  `I18NFont4UnityGame\mi_sans` 后因上面那个异常**从不 Unload**，之后任何插件再加载同一个包
  （哪怕拷成另一份 `mi_sans.bundle`）都会拿到 null，Unity 只留一句
  `another AssetBundle with the same files is already loaded`（写在 Player.log，不进 BepInEx 日志）。
  这就是 21:27 那局 `WorldTMPFontPatch` 一条字体日志都没有、字全用回原版字体的原因。
- **已修**：WorldTMPFontPatch 现在 LoadFromFile 拿不到包时用
  `AssetBundle.GetAllLoadedAssetBundles()` 复用已经加载的那个包（日志 `STEP reused already-loaded bundle`），
  只在自己 LoadFromFile 成功时才 Unload；重建失败则回退加载包内 `mi_sans SDF` 旧资产。
  实测 21:37 启动：`reused already-loaded bundle` → 5 组参数全 FAILED → `SDF loaded (fallback legacy asset)`，
  字体替换恢复正常（21:27 那局是彻底没替换）。
- 遗留：`FontMetricsFix.dll` 每次启动都会报一条红错并白占一个已加载包；它和本插件目标重复，
  且已被证明不可行。**建议删掉或改名成 .off**，等把 SDF 资产在 Unity 6 编辑器里重烘焙后再谈。
- 数字/英文粘连（`1,0Ø`）只剩下一条真路子：**离线重做 SDF 资产**（用 Unity 6 的 TMP 烘焙出
  正确 advance 的 `mi_sans SDF`，替换 `I18NFont4UnityGame\mi_sans` 里的 TMP_FontAsset）。
  运行时这条路已被上面的 Alpha8 事实堵死。

## 6.016 GeneralFixes 更新重打（2026-12-18）

详见 `audit\audit_dll_ui.md` 第二十一节。要点：

- 6.016 无新增可见文本（XML 缺口 0，633 文件 / 23,330 处），只重打 DLL。
- Steam 更新后 6 个未改动的中文 XML 残留（SpireSidekick_Techs / MacrophageHistiocytes /
  Poi_DeathEffects / CLAIM_ShipClass / Z_Fleets / NA_ObjectiveCategories）需先从
  `_backup\game_20261212_151120.zip` 恢复英文再 `localize_xml.py build`，否则只出 627 个文件。
- `tools\check_update.ps1` 路径推导已修（脚本在 tools\ 下取父级/祖父级）；快照必须用
  Windows PowerShell 5.1 跑（pwsh 7 的 JavaScriptSerializer 读不了 arcenui_translations.json）。
- `verify_patch.py` 增加 `bin\ilpatch.exe` 回退路径；ilpatch 落 `<asm>.new.dll` 时须手工覆盖。
- 6.016 产物哈希：Core `E2075408` / Universal `48438675` / Viz `6CA4BFB4`；
  External `9BB15347` / Deep `E04B610D` / ExtViz `0E844595`；基线 `external_base.json` 已更新。

## 碎片字符串路线落地：显示层整句模板 + 伤害修正转写（2026-12-18）

用户反馈“碎片拼接怪句”后落地两条路线，已部署（待实测回收 captured_en.tsv）：

- **WorldTMPFontPatch 插件 v2**（`DLLBin\WorldTMPFontPatch.dll` 重编 40 KB，哈希 `39DC26F5`）：
  - `src\TextCapture.cs` v2：不再滤掉含中文的串，凡含 2+ 连续拉丁字母的渲染串全采；按文本去重累加，启动读回旧 `captured_en.tsv` 合并，不再覆盖；caller 取 3 帧并带 `obj=对象名`。
  - `src\RuntimeZh.cs`：激活为显示层整句模板引擎，读 `BepInEx\plugins\ChineseTranslation\display_zh.tsv`（原句<TAB>译文）。英文列 `{d}` 为数字槽位（可匹配 `-?12,345/0.5/25%`），中文列 `{0}{1}` 按槽位回填；精确整串优先，其次模板（字面量长者优先），整串不中再逐行匹配；对 `TMP_Text.set_text` / `UI.Text.set_text` 做 Harmony prefix 改 `ref string value` 并带缓存。
  - `src\DamageModifierZh.cs`：路线B试点。Harmony prefix 重写 `Window_PrototypeInGameHoverEntityInfo.WriteDamageModifierData` 与 `DamageModifierText.AddCompactLine`，覆盖 BasedOn / ComparisonType / AppliesTo / MultiplesOf / MaxMultiplier 全分支；未知枚举或异常返回 true 走原版英文。AIWarExternalCode 运行时才加载，故由插件 `Update()` 每 2 秒轮询、最多 15 次后挂载。
  - csproj 新增 Compile：`src\RuntimeZh.cs`、`src\DamageModifierZh.cs`；新增引用 `AIWar2_Data\Managed\ArcenAIW2Core.dll` 与 `GameData\ModdableLogicDLLs\AIWarExternalCode.dll`（Private=False）。
  - 编译：框架 MSBuild + `/p:CscToolPath=...roslyn412\tasks\net472`，改源后先清 `obj`/`bin`。
- `deploy.ps1` 新增拷贝 `DLLBin\display_zh.tsv` 到插件目录；`DLLBin\*.dll` 被 .gitignore 忽略，二进制需另行备份。
- 待回收：用户实测后取 `BepInEx\plugins\ChineseTranslation\captured_en.tsv`（含半中半英与整句英文），筛选整理进 `display_zh.tsv`。

## 停止 I18NFont4UnityGame 刷红字（2026-12-18）

- 现象：启动后控制台连续刷 500+ 条红色 `NullReferenceException: xiaoye97.I18NFont4UnityGame.TMPFontPatch`（上一版 12-12 其实也有 1041 条，非新插件引起）。
- 根因：`I18NFont4UnityGame.LoadFont` 要从 `plugins\I18NFont4UnityGame\mi_sans` 加载 AssetBundle，但同内容包已被 FontMetricsFix/WorldTMPFontPatch 加载，`LoadFromFile` 返回 null（`can't be loaded because another AssetBundle with the same files is already loaded`），其字体字段为空后每个 UI 预制体 `OnEnable` 都抛 NRE。字体替换本来就由 WorldTMPFontPatch 接管，这个插件是纯副作用。
- 处置：游戏目录里把 `BepInEx\plugins\I18NFont4UnityGame\I18NFont4UnityGame.dll` 改名为 `.dll.disabled`；`deploy.ps1` 该段改为只拷 `sarasa_gothic` 素材并把旧 dll 强制改名禁用。`mi_sans` 字体包保留（WorldTMPFontPatch 复用）。

## 清掉启动时剩余红字（2026-12-18）

- 禁用 I18NFont 后还剩 6 条红色 Unity 错误，全部来自 `WorldTMPFontPatch.EnsureFonts` 自己：
  1 条 `The AssetBundle '...I18NFont4UnityGame\mi_sans' can't be loaded because another AssetBundle with the same files is already loaded.`（先调 LoadFromFile 才去复用已加载包）；
  5 条 `Texture must have width greater than 0.`（5 组 `TMP_FontAsset.CreateFontAsset` 运行时重建试验在 Unity 6 上全失败并抛异常）。
- 已改：先遍历 `AssetBundle.GetAllLoadedAssetBundles()` 复用已加载的 `mi_sans`，找不到才 `LoadFromFile`；删掉 5 组运行时重建试验，直接加载包内 `mi_sans SDF`。
- 注意：游戏运行时 `BepInEx\plugins\ChineseTranslation\WorldTMPFontPatch.dll` 被锁，需退出游戏后再覆盖。
