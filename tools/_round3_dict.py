# -*- coding: utf-8 -*-
"""第 3 批追加：威胁面板 / 舰队指标空态 / 热键后缀 / 强度前缀 / 趋势。

原文一律写成"字面量本来的样子"，换行写成反斜杠加 n 两个字符。
"""
import io, os, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TSV = os.path.join(ROOT, "tools", "ilpatch", "manual_zh.AIWarExternalCode.tsv")

ENTRIES = [
    # ---- 舰队战史空态说明（FleetMetricsBaseInfo::AppendNoMetricsYetExplanation）----
    ("<color=#999999>This fleet hasn't fought a battle on its current planet yet. Moving the flagship to a different planet starts a new battle there and resets this data.</color>\\n",
     "<color=#999999>本舰队尚未在当前星球上打过仗。把旗舰移动到其他星球后，会在那里开启新的战斗并重置这些数据。</color>\\n"),
    ("\\n<color=#999999>You can see a detailed version in the Fleets sidebar.</color>\\n",
     "\\n<color=#999999>你可以在「舰队」侧栏里查看详细版本。</color>\\n"),
    ("<size=80%>How to read a line:\\n",
     "<size=80%>怎样看一条舰船线：\\n"),
    ("<color=#66ff66>Firing:</color> how much of the battle it spent shooting.\\n",
     "<color=#66ff66>开火：</color>它在战斗中用于射击的时间占比。\\n"),
    ("<color=#cc99ff>CC impact:</color> damage the fleet avoided because this line shut down enemy weapons. Estimated from the enemies' listed DPS.\\n",
     "<color=#cc99ff>控制收益：</color>因这条线压制了敌方武器，使舰队免于承受的伤害。按敌方标称 DPS 估算。\\n"),
    ("<color=#aa88ff>Pinned:</color> share of the fleet's damage that landed on enemies this line was holding in place.\\n",
     "<color=#aa88ff>牵制：</color>这条线钉住敌人时，落在这些敌人身上的舰队伤害占比。\\n"),

    # ---- 舰队侧栏热键提示后缀 ----
    ("</color> for fleet metrics.</color>\\n", "</color> 查看舰队指标。</color>\\n"),
    ("</color> for enemy ship metrics.</color>\\n", "</color> 查看敌方舰船指标。</color>\\n"),
    ("</color> for full verbose fleet metrics.</color>\\n", "</color> 查看完整详细的舰队指标。</color>\\n"),

    # ---- 升级说明里的总强度前缀（后面接"防御设施/飞船 的总强度变化约为…"）----
    ("\\nTotal strength increase of all ", "\\n所有"),
    ("\\nTotal strength decrease of all ", "\\n所有"),

    # ---- 威胁面板 ----
    ("<size=125%>Threat in the galaxy: ", "<size=125%>银河内威胁："),
    ("<size=90%><color=#888888>Not Threat:</color>  ", "<size=90%><color=#888888>非威胁：</color>  "),
    ("<b>Visible, by Planet</b>", "<b>按星球查看可见威胁</b>"),
    ("  <size=85%>(click a planet to go there)</size>", "  <size=85%>（点击星球即可前往）</size>"),
    ("<i>Not visible</i>", "<i>不可见</i>"),
    ("None visible.", "没有可见威胁。"),
    ("<i>By tapping into AI communications channels, and combining that with what our sensors can pick up, here's what the intelligence department thinks the AI's capabilities are.</i>",
     "<i>通过监听 AI 的通信信道，并结合我方传感器能探测到的信息，情报部门对 AI 的能力做出了如下判断。</i>"),

    # ---- 趋势行 ----
    ("● steady", "● 稳定"),
]


def main():
    with io.open(TSV, encoding="utf-8") as f:
        existing = f.read()
    lines = existing.split("\n")
    keys = set()
    for line in lines:
        if not line.strip():
            continue
        tab = line.find("\t")
        if tab > 0:
            keys.add(line[:tab])

    appended = 0
    body = []
    for src, dst in ENTRIES:
        if src in keys:
            print("已存在，跳过: %r" % src[:60])
            continue
        if "\t" in src or "\t" in dst:
            print("含制表符，跳过: %r" % src[:60])
            continue
        body.append(src + "\t" + dst)
        appended += 1

    if not body:
        print("没有新增条目")
        return
    if not existing.endswith("\n"):
        existing += "\n"
    with io.open(TSV, "w", encoding="utf-8", newline="\n") as f:
        f.write(existing + "\n".join(body) + "\n")
    print("新增 %d 条，当前总行数 %d" % (appended, len(existing.rstrip("\n").split("\n")) + appended))


if __name__ == "__main__":
    main()
