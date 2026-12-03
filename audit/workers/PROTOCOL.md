# DLL 隐藏 UI 字面量审计协议（所有 worker 共用）

## 环境
- 仓库根：`D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation`
- 游戏根：`D:\Steam\steamapps\common\AI War 2`
- Shell：PowerShell 7（pwsh）。Python 3.13 可用。
- 只读参考：`AGENTS.md`（项目上下文，尤其「翻译规则」「事故记录：翻译把查找键翻掉了」两节）

## 本协议的目标
找出「长得像代码、但实际上会显示给玩家」的字符串，把可安全翻的直接写进各自的译文文件。
判定口径：
- 只处理会进入 **UI 文本 / 悬浮提示 / 提示条 / 标题 / 表头 / 列名 / 按钮 / 页签 / tooltip / 状态词 / 单位名 / 资源名 / 热键提示 / 拼接格式串** 的字符串。
- 不处理：日志、异常、调试/跟踪输出、内部标识符、XML/JSON 键、控制绑定键、序列化键、资源路径、正则、程序集限定类型名、纯符号、富文本标签、技术型号代号。
- 区分「enum 的 ToString() 名字」（多半是内部键，不翻）与「enum 的显示名」（走 XML display_name 或专门的 DisplayName 方法，另论）。

## 输入（已由主控准备好，不要重跑覆盖）
`audit\_dump\<asm>.cand.tsv`，每行：
```
bucket  literal  n_methods  methods(≤3,;分割)  flags  note
```
- `literal` 已转义：`\\`=反斜杠，`\t`=制表符，`\r`/`\n`=换行。写译文时按同样规则转义。
- `methods` 是 `类型::方法`，`n_methods` 是同一字面量出现在多少个方法里（>1 说明是共享碎片，翻译影响面更大，要更保守）。
- `bucket`：
  - `UI` —— 出现在 Display/Tooltip/Window/Menu/Button/Header/Sidebar 等方法里，**必须逐条判定**
  - `MAYBE` —— 方法名中性，但字面量像人话，**必须逐条判定**（优先 text/frag 形状）
  - `DEBUG` —— 调试/跟踪/日志/网络序列化方法：默认不翻，**抽检 ≥30 条**确认没有误判的 UI 文案
  - `IDENT` —— 键名/路径/类型名/正则：默认不翻，**抽检 ≥30 条**
  - `SKIP` —— 空串/无字母/富文本标记/颜色码/超长：不需要看
- 原始上下文（含 IL 偏移）在 `audit\_dump\<asm>.ctx.tsv`（列：asm / 类型::方法 / IL 偏移 / literal）。
- 需要看某条字面量在 DLL 里出现几次、是否已被替换：
  `& ".\tools\ilpatch\bin\ilpatch.exe" inspect "<dll>" "<字面量片段>"`

## 绝对不能翻（安全闸，命中即"确认不翻"并写明依据）
- `tools\key_strings.txt`、`tools\ilpatch\dll_key_strings.txt`、`tools\ilpatch\xml_key_strings.txt`、`tools\ilpatch\never_translate.txt` 里列出的字面量（参与 `==`/`switch` 比较、XML 属性名、查表键）。
- 序列化/控制绑定键：`Unit`、`Count`、`Hidden`、`next`、`type`、`Name`、`albedo` 等。
- 任何 XML 属性名、节点名、`mark` 之类会被 XML 解析器当属性用的词（翻了会报 `Unrequested attribute`）。
- 纯格式占位符（`{0}`、`%s`、`<color=...>`、`<size=...>`）：占位符与标签必须原样保留，只翻人话部分。
- 逻辑键、资源路径、文件名、程序集名、类型全名、正则。

## 译文写法（各自只写自己的文件，不要动别人的）
- 中文只能写 zh_CN；技术型号/代号（如 `Mk`、`CPA`）按现有译法处理或保留。
- 格式串里保留占位符顺序与数量；不要引入中文引号 `“”`（C# 字符串里用「」）。
- 每条译文必须能在对应 DLL 里通过 `ilpatch inspect`/`dump-ldstr` 回查到原文。

## 交付物
1. `audit\workers\<asm>.md`，含：
   - 结论摘要：各 bucket 条数、已修条数、确认不翻条数、存疑条数
   - 审计表（Markdown 表格，逐条）：
     `原文 | 译文 | DLL | 类型.方法 | IL偏移/行号 | 判定 | 依据`
     判定取值：`已修` / `确认不翻` / `存疑`
     - 表内字面量把 `|` 换成 `\|`，换行写成 `\n`
     - `已修` 的「依据」写清为什么是玩家可见文本（方法名/拼接上下文），并注明已写入哪个译文文件
   - 存疑清单：单独一节，写清缺什么证据才能定
2. 译文文件（见各自任务说明），UTF-8 无 BOM，LF 换行。

## 禁止
- 不要改 `tools\ilpatch\*.merged.json`、不要跑 `merge_all.py`、不要跑 `ilpatch patch`、不要 `build.ps1`/`deploy.ps1`、不要 git 提交。
- 不要碰别的 DLL、别的 worker 的译文文件与报告。
- 不要为了让数字好看去翻日志/调试文本。
- 判定不了的不要猜：标 `存疑` 并写清原因。
