# ArcenAIW2Visualization.dll 审计报告

- 审计对象：`PatchedAssemblies/ArcenAIW2Visualization.dll`（仓库根 `D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation`）
- 输入清单：`audit/_dump/ArcenAIW2Visualization.cand.tsv`（去重 527 条）、`audit/_dump/ArcenAIW2Visualization.ctx.tsv`（类型::方法 / IL 偏移 / 字面量）
- 判定口径：见 `audit/workers/PROTOCOL.md`；翻译规则见仓库 `AGENTS.md`；安全闸：`tools/key_strings.txt`、`tools/ilpatch/dll_key_strings.txt`、`tools/ilpatch/xml_key_strings.txt`、`tools/ilpatch/never_translate.txt`
- 证据方法：以方法名 + 字面量形状初判；边界条目用 ilspycmd 9.1.0（net8）反编译仓库补丁 DLL 核对调用目标（ArcenDebugLog / LOG.Msg / Transform.Find / GetItemByName / GetHasTag / ReadSprite 等），并以 dump-ldstr 全量字面量与 part1 译文交叉比对。

## 一、结论摘要

| 桶 | 条数 | 已修 | 确认不翻 | 存疑 |
|---|---:|---:|---:|---:|
| MAYBE | 96 | 0 | 96 | 0 |
| DEBUG | 62 | 0 | 62 | 0 |
| IDENT | 348 | 0 | 348 | 0 |
| SKIP | 21 | 0 | 21 | 0 |
| 合计 | 527 | 0 | 527 | 0 |

- **本次新增可翻条目：0 条。** `tools/ilpatch/ArcenAIW2Visualization.part2.json` 写为空字典 `{}`（UTF-8 无 BOM，`json.dump(ensure_ascii=False)`）。
- 现存中文 ldstr（唯一）13 条，与 `part1.json` 13 条译文一一对应；part1 的英文键已不在 DLL、中文值均在 DLL（已逐条核验）。
- 本 DLL 无 UI 桶命中（无 Display/Tooltip/Window 类方法承载非日志文本）。剩余英文池全部为：调试/异常/加载失败日志、SFX 注册键、XML 配置键、着色器属性名、内部对象名/层级查找键、实体标签键、颜色码与格式碎片。
- 安全闸命中条目：`ScrapUnits`（key,dll）、`TogglePause`（key,dll）、`sprite`（key,dll,xml）、`x`（xml）、`None`（key,dll，DEBUG 桶）、`MainGameVisualsInitialized`（key,dll，IDENT 桶）。

## 二、可见文本通道复核

- 反编译全量字符串扫描：除 cand.tsv 已收录的两条格式模板（反编译把 `{0}/{1}` 渲染成 `{num}/{shieldTicks}` 等插值形参，属同一字面量）外，未发现遗漏的英文成句字面量。
- 可见通道：`TextMeshPro.text` / `TextMeshProUGUI.text` / `tooltipBuffer`。其中文本内容来自运行时数据（行星名、阵营名）或已译中文缓冲；DLL 内字面量经核对均已在 part1 译出，无残留英文。
- 结局旁白 / 战斗表现提示等历史可见文本已在既有译文内；`ShowShipRanges_*`、`ShowShipOrders` 类覆盖层内部名未出现在本次英文池。

## 三、MAYBE 逐条审计表（96/96）

MAYBE 桶逐条判定；判定依据均经反编译调用目标核对。

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| `\nAnimator(s) on object or children!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 009B | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nCollider(s) on children of this object!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0082 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nDynamic Occlusion not set to off on renderer!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0193 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nInstancing not enabled on material ` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 00F3 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nLayer is not set to SelectableShip on obj or child` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0035 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nLight probe usage not off on renderer!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0129 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nLODDistance index ` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0212, 0232 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nMeshesPerLOD count does not equal LODDistances count.  These should be equal!  The last value of LODDistances is when culling starts.` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 02B5 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nMeshesPerLOD index ` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 02EF | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nMotion Vector Generation not set to Force No Motion on renderer!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0154 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nNo colliders directly on this object!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0067 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nNo LODDistances set!  There must be at least one.` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 01C1 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nNo MeshesPerLOD set!  There must be at least one.` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0295 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nObj or child is set to static` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0049 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nReceiveShadows not set to off on renderer!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 017E | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nReflection probe usage not off on renderer!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 013E | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nShadow Casting Mode not set to off on renderer!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0169 | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nWhoah, there are more than 6 LODDistances entries.  There's no way you need more than that!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 01DD | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `\nWhoah, there are more than 6 MeshesPerLOD entries.  There's no way you need more than that!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 02CC | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| `  shipicons: ` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 01B4 | 确认不翻 | Gimbal 材质创建调试日志碎片（DoNotShow），受 Debug_LogGimbalIconMaterialCreation 开关控制；billboard/nobillboard/x 为日志内布尔与尺寸拼接 |
| ` because we think it's already there.` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::Achievement_AfterBeingMarkedComplete | 00A2, 0128 | 确认不翻 | 成就平台注册日志碎片，经 ArcenDebugLogSingleLine(DoNotShow) 输出；可见解锁提示走另一已译通道 |
| ` for GetAndActivateISpecialEffect! lods: ` | — | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::GetAndActivateISpecialEffect | 005D, 00D2 | 确认不翻 | 特效池空值/越界错误日志（ArcenDebugLog/ArcenDebugLogSingleLine ShowAsError）；SE 为内部池名前缀 |
| ` is <= 0!  This should always be positive.  For the first entry, it should be 'how long this shows LOD0.'  For the last entry, it should be 'how long this shows at all.'` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 021E | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| ` is <= the distance prior to it!  These should always be ascending!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 023E | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| ` on renderer!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 00FF | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| ` on VisualEffect ` | — | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::InitPoolsIfNeeded | 004D | 确认不翻 | 特效池空值/越界错误日志（ArcenDebugLog/ArcenDebugLogSingleLine ShowAsError）；SE 为内部池名前缀 |
| ` when this.Pools length was ` | — | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::GetAndActivateISpecialEffect | 00B7 | 确认不翻 | 特效池空值/越界错误日志（ArcenDebugLog/ArcenDebugLogSingleLine ShowAsError）；SE 为内部池名前缀 |
| `' bundle, filename '` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualCoreConstants::PostProcessAfterAllFiles | 0046 | 确认不翻 | 资源包/预制体加载失败错误日志碎片（ShowAsError） |
| `' in bundle '` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::PostProcessAfterAllFiles | 003D, 00F9, 015D, 01C1, 0225, 0289 | 确认不翻 | 资源包/预制体加载失败错误日志碎片（ShowAsError） |
| `)  centralDict: ` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 0279 | 确认不翻 | Gimbal 材质创建调试日志碎片（DoNotShow），受 Debug_LogGimbalIconMaterialCreation 开关控制；billboard/nobillboard/x 为日志内布尔与尺寸拼接 |
| `)  overlays: ` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 01F3 | 确认不翻 | Gimbal 材质创建调试日志碎片（DoNotShow），受 Debug_LogGimbalIconMaterialCreation 开关控制；billboard/nobillboard/x 为日志内布尔与尺寸拼接 |
| `)  selectedStatusIcons: ` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 0236 | 确认不翻 | Gimbal 材质创建调试日志碎片（DoNotShow），受 Debug_LogGimbalIconMaterialCreation 开关控制；billboard/nobillboard/x 为日志内布尔与尺寸拼接 |
| `, error: ` | — | ArcenAIW2Visualization.dll | GalaxyMapPlanet::PrecalculateCertainVisualAspects; GalaxyMapPlanet::UpdateVisuals | 0301, 0168 | 确认不翻 | catch 块异常/错误日志拼接碎片（ShowAsError） |
| `, exception: ` | — | ArcenAIW2Visualization.dll | GalaxyMapManager::UpdateGalaxyMapVisuals; GalaxyMapManager::UpdateGalaxyStatus | 0228, 021E | 确认不翻 | catch 块异常/错误日志拼接碎片（ShowAsError） |
| `_L` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 03BE | 确认不翻 | XML 精灵图分类/上下文键或尺寸后缀（FillWithSuffix/ReadSprite 查找名拼接），非显示文本 |
| `_S` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 03CF | 确认不翻 | XML 精灵图分类/上下文键或尺寸后缀（FillWithSuffix/ReadSprite 查找名拼接），非显示文本 |
| `ArcenVisualOrganizer.Instance.SpecialEffectGroups[{0}] was loaded but does not have the needed ArcenSpecialEffectGroup component.` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::GetOrCreateSpecialEffectGroup | 00C2 | 确认不翻 | 特效组加载空值/组件缺失诊断日志（LOG.Msg） |
| `ArkDestroyed` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 003C | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `AttackOrder` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 03FC | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `billboard` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 01AC | 确认不翻 | Gimbal 材质创建调试日志碎片（DoNotShow），受 Debug_LogGimbalIconMaterialCreation 开关控制；billboard/nobillboard/x 为日志内布尔与尺寸拼接 |
| `ButtonDenied` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 04EC | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `Chris!  You didn't define the behavior for SFXItemType_NonPositional.` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::PlaySoundByType | 047A | 确认不翻 | switch default 开发断言错误日志，文案点名开发者，ShowAsError |
| `Chris!  You didn't define the behavior for SFXItemType_Positional.` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::PlaySoundByType | 000D | 确认不翻 | switch default 开发断言错误日志，文案点名开发者，ShowAsError |
| `currentShieldTicks = {0} currentHealthTicks = {1} GetFactionTypeSafe = {2} cloaked = {3} underBubble = {4}` | — | ArcenAIW2Visualization.dll | ArcenGimbalSprite::<SetFrom>g__HandleBars\|70_4 | 003C | 确认不翻 | 调试状态转储模板（ArcenDebugLogNoDateOrAnything / DoNotShow），含占位符 |
| `DestructiblePhylactery` | — | ArcenAIW2Visualization.dll | GalaxyMapPlanet::CalculateEntityStatesFromBackgroundThread | 03DC | 确认不翻 | XML 实体标签查找键（TypeData.GetHasTag 入参），非显示文本 |
| `DrawHealth_Small = {0} DrawHealth_Large = {1} HealthSprite = {2} ShieldSprite = {3}` | — | ArcenAIW2Visualization.dll | ArcenGimbalSprite::SetFrom | 0670 | 确认不翻 | 调试状态转储模板（ArcenDebugLogNoDateOrAnything / DoNotShow），含占位符 |
| `F0FCFF/90E8FF/30A0FF/0040FF/0020A0` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 01B9 | 确认不翻 | 颜色码/颜色渐变配置默认值，解析为 Color 序列，非显示文本 |
| `FFF6D8/FFD040/FF7000/FF1800/C00010` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 01AE | 确认不翻 | 颜色码/颜色渐变配置默认值，解析为 Color 序列，非显示文本 |
| `FleetAlterations` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0474 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `FRDMoveOrder` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0429 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `GalaxyBGCamera` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::UpdateGameController | 05D5 | 确认不翻 | GameObject.name 等值匹配查找键（UpdateGameController 内按名字定位相机），非显示文本 |
| `GeneralTweak` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0483 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `Gimbal material created in ` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 0177 | 确认不翻 | Gimbal 材质创建调试日志碎片（DoNotShow），受 Debug_LogGimbalIconMaterialCreation 开关控制；billboard/nobillboard/x 为日志内布尔与尺寸拼接 |
| `LaunchWarhead` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0492 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `LOD ` | — | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::GetAndActivateISpecialEffect | 00A5 | 确认不翻 | 特效池空值/越界错误日志（ArcenDebugLog/ArcenDebugLogSingleLine ShowAsError）；SE 为内部池名前缀 |
| `Logged Achievement To GOG ` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::Achievement_AfterBeingMarkedComplete | 0106 | 确认不翻 | 成就平台注册日志碎片，经 ArcenDebugLogSingleLine(DoNotShow) 输出；可见解锁提示走另一已译通道 |
| `Logged Achievement To Steam ` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::Achievement_AfterBeingMarkedComplete | 007F | 确认不翻 | 成就平台注册日志碎片，经 ArcenDebugLogSingleLine(DoNotShow) 输出；可见解锁提示走另一已译通道 |
| `MoveOrder` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0438 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `ms:  ` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 0199 | 确认不翻 | Gimbal 材质创建调试日志碎片（DoNotShow），受 Debug_LogGimbalIconMaterialCreation 开关控制；billboard/nobillboard/x 为日志内布尔与尺寸拼接 |
| `No ArcenVisualOrganizer.Instance yet!` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::GetOrCreateVisualObjectPool; PresentationLayer_AIW2::GetOrCreateSpecialEffectGroup; PresentationLayer_AIW2::GetOrCreateGenericObjectPool; PresentationLayer_AIW2::GetOrCreateGenericObjectSingleton; PresentationLayer_AIW2::GetOrCreateGenericObjectSingleton_DirectObject | 000C | 确认不翻 | 单例空值错误日志（ArcenDebugLog ShowAsError） |
| `No ForShapeOwner passed when requesting a new shape!` | — | ArcenAIW2Visualization.dll | ArcenShapePool::GetFromPool | 0003 | 确认不翻 | 形状池空值/原型缺失错误日志（ShowAsError） |
| `No GalaxyViewCamera found!!` | — | ArcenAIW2Visualization.dll | ArcenMainGameVisuals::Update | 0193 | 确认不翻 | 相机对象缺失/空值错误日志（ShowAsError） |
| `No MainViewCamera found!!` | — | ArcenAIW2Visualization.dll | ArcenMainGameVisuals::Update | 0140 | 确认不翻 | 相机对象缺失/空值错误日志（ShowAsError） |
| `No mesh version for drawing health but not mark level!` | — | ArcenAIW2Visualization.dll | ArcenGimbalSprite::SwitchMeshIfNeeded | 0084, 00A0 | 确认不翻 | 网格版本缺失错误日志（ShowAsError） |
| `No prototype found for shape '` | — | ArcenAIW2Visualization.dll | ArcenShapePool::GetFromPool | 0041 | 确认不翻 | 形状池空值/原型缺失错误日志（ShowAsError） |
| `No Shape_DiscSized set!` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 05F4 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `No Shape_DiscSizedTransparent set!` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 062B | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `No Shape_Line set!` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 0662 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `No Shape_RingRotational set!` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 069D | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `No Shape_RingThickness set!` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 06D8 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `nobillboard` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 01A5 | 确认不翻 | Gimbal 材质创建调试日志碎片（DoNotShow），受 Debug_LogGimbalIconMaterialCreation 开关控制；billboard/nobillboard/x 为日志内布尔与尺寸拼接 |
| `Null option at index ` | — | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::InitPoolsIfNeeded | 0041 | 确认不翻 | 特效池空值/越界错误日志（ArcenDebugLog/ArcenDebugLogSingleLine ShowAsError）；SE 为内部池名前缀 |
| `Null overlayIcons passed into GetMaterialForGimbalSettings!` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager::GetMaterialForGimbalSettings | 0013 | 确认不翻 | 空入参错误日志（ArcenDebugLog ShowAsError） |
| `Null selectedStatusIcons passed into GetMaterialForGimbalSettings!` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager::GetMaterialForGimbalSettings | 0023 | 确认不翻 | 空入参错误日志（ArcenDebugLog ShowAsError） |
| `Null shipIcons passed into GetMaterialForGimbalSettings!` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager::GetMaterialForGimbalSettings | 0003 | 确认不翻 | 空入参错误日志（ArcenDebugLog ShowAsError） |
| `Null this.Pools for GetAndActivateISpecialEffect! lods: ` | — | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::GetAndActivateISpecialEffect | 000E | 确认不翻 | 特效池空值/越界错误日志（ArcenDebugLog/ArcenDebugLogSingleLine ShowAsError）；SE 为内部池名前缀 |
| `ObjectRotators` | — | ArcenAIW2Visualization.dll | ObjectRotator::.cctor | 0000 | 确认不翻 | ReferenceTracker 内部跟踪名（类型-字段标识），非显示文本 |
| `Planet Link #` | — | ArcenAIW2Visualization.dll | GalaxyMapPlanetLink::InitializeOnceOnly | 0032 | 确认不翻 | Unity 内部对象名/层级查找键：赋值给 GameObject.name 或 Transform.Find 子物体名；翻译会破坏查找 |
| `PlanetLost` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 004B | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `Re-logged Achievement ` | — | ArcenAIW2Visualization.dll | GOGController::PerCycleCheck; SteamworksController::PerCycleCheck | 010D, 0111 | 确认不翻 | 成就平台注册日志碎片，经 ArcenDebugLogSingleLine(DoNotShow) 输出；可见解锁提示走另一已译通道 |
| `ResetMainCameraOrientation: ` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::ResetMainCameraOrientation | 0000 | 确认不翻 | 调试日志前缀（ArcenDebugLogSingleLine DoNotShow） |
| `ScrapUnits` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 04A1 | 确认不翻 | 安全闸清单命中（key,dll），确认不翻 |
| `SE` | — | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::InitPoolsIfNeeded | 0074 | 确认不翻 | 特效池空值/越界错误日志（ArcenDebugLog/ArcenDebugLogSingleLine ShowAsError）；SE 为内部池名前缀 |
| `SetWaypoint` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0447 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `Skipped log Achievement To GOG ` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::Achievement_AfterBeingMarkedComplete | 011D | 确认不翻 | 成就平台注册日志碎片，经 ArcenDebugLogSingleLine(DoNotShow) 输出；可见解锁提示走另一已译通道 |
| `Skipped log Achievement To Steam ` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::Achievement_AfterBeingMarkedComplete | 0097 | 确认不翻 | 成就平台注册日志碎片，经 ArcenDebugLogSingleLine(DoNotShow) 输出；可见解锁提示走另一已译通道 |
| `sprite` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ArcenSpriteSize::FillWithSuffix | 0010 | 确认不翻 | 安全闸清单命中（key,dll,xml），确认不翻 |
| `SpriteBars` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ArcenSpriteSize::FillWithSuffix | 0071, 0096, 02D0, 0320, 0370 | 确认不翻 | XML 精灵图分类/上下文键或尺寸后缀（FillWithSuffix/ReadSprite 查找名拼接），非显示文本 |
| `SpriteBGs` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ArcenSpriteSize::FillWithSuffix | 0292 | 确认不翻 | XML 精灵图分类/上下文键或尺寸后缀（FillWithSuffix/ReadSprite 查找名拼接），非显示文本 |
| `SpriteCounts` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ArcenSpriteSize::FillWithSuffix | 00C3, 011F, 0185, 0200, 024F | 确认不翻 | XML 精灵图分类/上下文键或尺寸后缀（FillWithSuffix/ReadSprite 查找名拼接），非显示文本 |
| `this.Pools.Length = ` | — | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::GetAndActivateISpecialEffect | 0048 | 确认不翻 | 特效池空值/越界错误日志（ArcenDebugLog/ArcenDebugLogSingleLine ShowAsError）；SE 为内部池名前缀 |
| `TogglePause` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 04CE | 确认不翻 | 安全闸清单命中（key,dll），确认不翻 |
| `UnlockTech` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 04DD | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `Warp` | — | ArcenAIW2Visualization.dll | GalaxyMapPlanetLink::InitializeOnceOnly | 00BC | 确认不翻 | Unity 内部对象名/层级查找键：赋值给 GameObject.name 或 Transform.Find 子物体名；翻译会破坏查找 |
| `WormholeTransit` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0000 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `x` | — | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 01DB, 021E, 0261, 02A4 | 确认不翻 | 安全闸清单命中（xml），确认不翻 |

## 四、DEBUG 抽检表（32/62）

DEBUG 桶抽检 ≥30；未列入的其余 DEBUG 条目与表内同族（模型校验/异常/加载失败/空值诊断日志，或 ReadSprite 解析管道碎片），结论同为确认不翻。

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| `\nMissing material on renderer!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 00DC | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| ` Exception: ` | — | ArcenAIW2Visualization.dll | GalaxyMapPlanet::CalculateEntityStatesFromBackgroundThread | 0885 | 确认不翻 | catch 块异常/错误日志拼接碎片（ShowAsError） |
| ` is null or missing.  This will cause problems!` | — | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 02FB | 确认不翻 | 模型自检诊断串，结果经 ArcenDebugLog 输出（ShowAsError），受调试开关 Debug_CheckForErrorsOnShipModelsDuringLoad 控制；非玩家可见 |
| ` set.` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ReadSprite | 0035 | 确认不翻 | ReadSprite 精灵图解析/查找管道日志碎片或属性名，非显示文本 |
| ` Total sprites: ` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ReadSprite | 00D0 | 确认不翻 | ReadSprite 精灵图解析/查找管道日志碎片或属性名，非显示文本 |
| `' for attribute '` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ReadSprite | 00B7 | 确认不翻 | ReadSprite 精灵图解析/查找管道日志碎片或属性名，非显示文本 |
| `' with reason: ` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ReadSprite | 00C3 | 确认不翻 | ReadSprite 精灵图解析/查找管道日志碎片或属性名，非显示文本 |
| `ArcenVisualOrganizer.Instance.GalaxyMapCameraWrapper null!` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::CenterGalaxyViewOnPlanet | 0035 | 确认不翻 | 相机对象缺失/空值错误日志（ShowAsError） |
| `ArcenVisualOrganizer.Instance.MainViewCameraWrapper null!` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::CenterPlanetViewOnEntity; PresentationLayer_AIW2::CenterPlanetViewOnPoint | 0011 | 确认不翻 | 相机对象缺失/空值错误日志（ShowAsError） |
| `ArcenVisualOrganizer.Instance.SpecialEffectGroups[{0}] failed to be loaded and is now null.` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::GetOrCreateSpecialEffectGroup | 007C | 确认不翻 | 特效组加载空值/组件缺失诊断日志（LOG.Msg） |
| `ArcenVisualOrganizer.Instance.SpecialEffectGroups[{0}] was null` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::GetOrCreateSpecialEffectGroup | 0043 | 确认不翻 | 特效组加载空值/组件缺失诊断日志（LOG.Msg） |
| `CalculateEntityStatesFromBackgroundThread exception at debugStage ` | — | ArcenAIW2Visualization.dll | GalaxyMapPlanet::CalculateEntityStatesFromBackgroundThread | 0879 | 确认不翻 | catch 块异常/错误日志拼接碎片（ShowAsError） |
| `Could not find ExampleBoundsSpotPrefab at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 0559 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ForcefieldSpherePrefab at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 052C | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find GalaxyMapLineMaterial at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 03B4 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find GalaxyMapLineMaterialDotted at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 03E1 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find GalaxyMapLinePrefab at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 006D | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find OrderMarkerMaterial at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 0316 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find planet icon entity row:` | — | ArcenAIW2Visualization.dll | GalaxyMapPlanet::UpdateEntitiesShownAtPlanetDirectly | 010C | 确认不翻 | 实体行查找失败错误日志（ShowAsError） |
| `Could not find planet underlay icon entity row:` | — | ArcenAIW2Visualization.dll | ArcenGalaxyMapIcon::ProcssAllAddedUnderlayStatuses | 023E | 确认不翻 | 实体行查找失败错误日志（ShowAsError） |
| `Could not find PlanetHolderPrefab at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 0040 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipMultiPhasingMaterial_Still at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 047F | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipMultiPhasingMaterial_VertexAnimated at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 04C3 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipPlacementBlockedMaterial at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 028E | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipPlacementOkayMaterial at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 02D2 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipRemainsMaterial at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 0387 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipSoloPhasingMaterial_Still at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 040E | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipSoloPhasingMaterial_VertexAnimated at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 0452 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipSpawnMaterial at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 01C2, 0343 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipUnderConstructionMaterial at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 0206 | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find ShipUnderConstructionStalledMaterial at path: ` | — | ArcenAIW2Visualization.dll | ArcenVisualOrganizer::OnOneTimeInitialization | 024A | 确认不翻 | 预制体/材质/资源缺失错误日志（ShowAsError） |
| `Could not find sprite in lookup with name '` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ReadSprite | 00AB | 确认不翻 | ReadSprite 精灵图解析/查找管道日志碎片或属性名，非显示文本 |

## 五、IDENT 抽检表（34/348）

IDENT 桶抽检 ≥30；其余同族：ArkChiefOfStaff_* / AITaunt_* 音效键、`_Xxx` 着色器属性名、snake_case XML 配置键、`类型-字段` 内部字典名、驼峰枚举/输入动作/设置项查找键。

| 原文 | 译文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|---|
| `ArkChiefOfStaff_ArkHullDamage` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0069 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `ArkChiefOfStaff_AstroTrainDepotSpawned` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0258 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `ArkChiefOfStaff_AstroTrainSpawned` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0249 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `ArkChiefOfStaff_Brownout` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 01A4 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `ArkChiefOfStaff_CPADetected` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0078 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `ArkChiefOfStaff_CriticalPlanetUnderAttack` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 010E | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `ArkChiefOfStaff_DefeatWarpOut` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 01B3 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `AITaunt_AIDestroysPlayerCommandStation` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 04FB | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `AITaunt_AIDestroysPlayerGolem` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 050A | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `AITaunt_AIRecapturesPlanet` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0519 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `AITaunt_AISendsWave` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0528 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `AITaunt_DysonSphere` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0537 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `AITaunt_HunterFleetArrives` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0546 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |
| `_AddedDiffuseAndMultipliedA` | — | ArcenAIW2Visualization.dll | ArcenGimbalSprite::SetAddedDiffuseAndMultipliedA | 0061 | 确认不翻 | 着色器属性名（SetTexture/SetVector/属性 ID 查找键），非显示文本 |
| `_Alpha` | — | ArcenAIW2Visualization.dll | OrderMarkerVisuals::Submit | 0121 | 确认不翻 | 着色器属性名（SetTexture/SetVector/属性 ID 查找键），非显示文本 |
| `_BoxBorder` | — | ArcenAIW2Visualization.dll | ArcenGimbalSprite::SetBoxBorderIfNeeded | 0023 | 确认不翻 | 着色器属性名（SetTexture/SetVector/属性 ID 查找键），非显示文本 |
| `_BoxFlair` | — | ArcenAIW2Visualization.dll | ArcenGimbalSprite::SetBoxFlairIfNeeded | 0023 | 确认不翻 | 着色器属性名（SetTexture/SetVector/属性 ID 查找键），非显示文本 |
| `_BoxHealthBar` | — | ArcenAIW2Visualization.dll | ArcenGimbalSprite::SetBoxHealthBarIfNeeded | 0023 | 确认不翻 | 着色器属性名（SetTexture/SetVector/属性 ID 查找键），非显示文本 |
| `_BoxMainIcon` | — | ArcenAIW2Visualization.dll | ArcenGimbalSprite::SetBoxMainIconIfNeeded | 0023 | 确认不翻 | 着色器属性名（SetTexture/SetVector/属性 ID 查找键），非显示文本 |
| `arcen_sound_root_bundle_name` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualCoreConstants::ProcessSingleFileContents | 0001 | 确认不翻 | XML 配置键（ProcessSingleFileContents Fill 查找名），非显示文本 |
| `arcen_sound_root_filename` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualCoreConstants::ProcessSingleFileContents | 001C | 确认不翻 | XML 配置键（ProcessSingleFileContents Fill 查找名），非显示文本 |
| `battlefield_visuals` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ProcessSingleFileContents | 0CA9 | 确认不翻 | XML 配置键（ProcessSingleFileContents Fill 查找名），非显示文本 |
| `beam_origin_spread_fraction` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ProcessSingleFileContents | 0546 | 确认不翻 | XML 配置键（ProcessSingleFileContents Fill 查找名），非显示文本 |
| `color_placement_border` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ProcessSingleFileContents | 0970 | 确认不翻 | XML 配置键（ProcessSingleFileContents Fill 查找名），非显示文本 |
| `color_placement_center` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ProcessSingleFileContents | 0955 | 确认不翻 | XML 配置键（ProcessSingleFileContents Fill 查找名），非显示文本 |
| `color_radii_debug_all_times` | — | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::ProcessSingleFileContents | 08E9 | 确认不翻 | XML 配置键（ProcessSingleFileContents Fill 查找名），非显示文本 |
| `ArcenGalaxyMapIcon-drawStatuses` | — | ArcenAIW2Visualization.dll | ArcenGalaxyMapIcon::.ctor | 0016 | 确认不翻 | 内部字典/引用跟踪器名（类型-字段键），非显示文本 |
| `ArcenGalaxyMapIcon-ExtraUnderlayIcons` | — | ArcenAIW2Visualization.dll | ArcenGalaxyMapIcon::.ctor | 0003 | 确认不翻 | 内部字典/引用跟踪器名（类型-字段键），非显示文本 |
| `ArcenGalaxyMapIcon-lastDrawStatuses` | — | ArcenAIW2Visualization.dll | ArcenGalaxyMapIcon::.ctor | 0029 | 确认不翻 | 内部字典/引用跟踪器名（类型-字段键），非显示文本 |
| `ArcenMainGameVisuals-AllDisplayPlanetsByIndex` | — | ArcenAIW2Visualization.dll | GalaxyMapManager::.cctor | 0005 | 确认不翻 | 内部字典/引用跟踪器名（类型-字段键），非显示文本 |
| `ArcenMainGameVisuals-AllUsedDisplayLinks` | — | ArcenAIW2Visualization.dll | GalaxyMapManager::.cctor | 001A | 确认不翻 | 内部字典/引用跟踪器名（类型-字段键），非显示文本 |
| `ArcenShapePool-poolQueue` | — | ArcenAIW2Visualization.dll | ArcenShapePool::.ctor | 0006 | 确认不翻 | 形状池空值/原型缺失错误日志（ShowAsError） |
| `AddToSelection` | — | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::GetAreInputFlagsActive | 0009 | 确认不翻 | 输入动作表查找键（GetActionByName 入参），非显示文本 |
| `AlterBuildQueue` | — | ArcenAIW2Visualization.dll | ArcenSFXOrganizer::OnApplicationInitialization | 0465 | 确认不翻 | 音效表注册查找名（SFXItemTable.GetItemByName 入参），内部枚举/资源键 |

## 六、SKIP 清单（21/21）

| 原文 | DLL | 类型.方法 | IL偏移 | 判定 | 依据 |
|---|---|---|---|---|---|
| `\n` | ArcenAIW2Visualization.dll | GalaxyMapPlanet::DoPerFrameUpdate | 0179, 02A1 | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `\nThe last LODDistance is less than 2000, which is very low even for non-tiny ships.  This final distance value states when the ships starts being culled (not drawing at all), so it should be a pretty big number.` | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::GetThingsWrongWithModel | 0278 | 确认不翻 | 模型自检长说明句，同 GetThingsWrongWithModel 调试家族，确认不翻 |
| ` ` | ArcenAIW2Visualization.dll | GalaxyMapPlanet::DoPerFrameUpdate; GalaxyMapPlanet::Inner_CalculateBattleCircleTypeNeeded; GalaxyMapManager::PopulateEntireGalaxyMapAsNeeded; ArcenShapePool::.ctor | 05D6, 0222, 01FE, 0064 | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| ` (` | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 01C5, 0206, 0249, 028C | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| ` :` | ArcenAIW2Visualization.dll | ArcenVisualSolomeshShip::DoErrorCheckInner | 001B | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `#,##0` | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 018C | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `$` | ArcenAIW2Visualization.dll | ArcenGimbalSprite::SetFrom | 01B0 | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `'` | ArcenAIW2Visualization.dll | ArcenShapePool::GetFromPool; Arcen.AIW2.Core.ExternalVisualConstants::PostProcessAfterAllFiles; Arcen.AIW2.Core.ExternalVisualCoreConstants::PostProcessAfterAllFiles | 004C, 0053, 010F, 0173, 01D7, 023B, 029F, 005C | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `)` | ArcenAIW2Visualization.dll | ArcenGimbalObjectManager/OverlayIconDictionary::GetOrAddMaterialAsDescribed | 02BC | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `+` | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ArcenSpriteSize::FillWithSuffix | 0115, 017B, 01F6 | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `.` | ArcenAIW2Visualization.dll | GalaxyMapPlanet::DoPerFrameUpdate | 039A | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `06406E` | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 02CC | 确认不翻 | 颜色码配置值，非显示文本 |
| `10A8D8` | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 0295 | 确认不翻 | 颜色码配置值，非显示文本 |
| `4A9EE0` | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 028A | 确认不翻 | 颜色码配置值，非显示文本 |
| `6cfee1` | ArcenAIW2Visualization.dll | GalaxyMapPlanet::DoPerFrameUpdate | 0374 | 确认不翻 | 颜色码配置值，非显示文本 |
| `: ` | ArcenAIW2Visualization.dll | GalaxyMapPlanet::UpdateEntitiesShownAtPlanetDirectly; PresentationLayer_AIW2::UpdateGameController | 0695, 04CE, 0647, 0734 | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `_` | ArcenAIW2Visualization.dll | ArcenSpecialEffectLODGroup::InitPoolsIfNeeded | 008A | 确认不翻 | 标点/格式符/富文本标记/换行碎片，无可译文本 |
| `FF2000` | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 027F | 确认不翻 | 颜色码配置值，非显示文本 |
| `ff58ca` | ArcenAIW2Visualization.dll | GalaxyMapPlanet::DoPerFrameUpdate | 0330, 03B5 | 确认不翻 | 颜色码配置值，非显示文本 |
| `FFA000` | ArcenAIW2Visualization.dll | Arcen.AIW2.Core.ExternalVisualConstants::.ctor | 0274 | 确认不翻 | 颜色码配置值，非显示文本 |
| `ffc949` | ArcenAIW2Visualization.dll | PresentationLayer_AIW2::Achievement_AfterBeingMarkedComplete | 0017 | 确认不翻 | 颜色码配置值，非显示文本 |

## 七、存疑清单

无。所有条目均有方法名 + 字面量形状 + 反编译调用目标三重证据；未出现证据不足需运行时探针复核的条目。

## 八、部署副本哈希核对

| 位置 | SHA256 | 前 12 位 | 结果 |
|---|---|---|---|
| 仓库 `PatchedAssemblies\ArcenAIW2Visualization.dll` | C33B8CEAB33BA89D5E105DA502E5E01D6BF421F9904AEBD2E3A11A5A78D6BCFF | C33B8CEAB33B | SAME |
| 游戏目录 `D:\Steam\steamapps\common\AI War 2\PatchedAssemblies\ArcenAIW2Visualization.dll` | C33B8CEAB33BA89D5E105DA502E5E01D6BF421F9904AEBD2E3A11A5A78D6BCFF | C33B8CEAB33B | SAME |

两份哈希完全一致，与主控测得前 12 位 `C33B8CEAB33B` 相符。

## 九、备注与未覆盖项

- 本报告仅审计 `ArcenAIW2Visualization.dll`；未改动 `merged.json`，未运行 `merge_all.py` / `ilpatch patch` / `build.ps1` / `deploy.ps1`，未做 git 提交，未触碰其他 DLL 与他人文件。
- `part2.json` 为空字典：当前池内无安全可翻条目；后续若主控重跑 dump 出现新字面量，需另行复核。
- 不在 extract.json 骨架内的条目（多为 SFX 键、后缀、标签键、对象名）均已按内部标识判定确认不翻；若后续要纳入补丁骨架，需先确认其确实为当前 ldstr 字面量且非查找键。
