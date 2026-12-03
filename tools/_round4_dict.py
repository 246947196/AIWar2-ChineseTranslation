# -*- coding: utf-8 -*-
"""第 4 批：舰队战力面板 / 舰队类型 / 资源差值前缀。

键值对按"字面量本来的样子"写，换行写成反斜杠加 n。
Science 不在此列：它是 dll_key_strings 闸内的代码比较键，只能显示层改。
"""
import io, os

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TSV = os.path.join(ROOT, "tools", "ilpatch", "manual_zh.AIWarExternalCode.tsv")

ENTRIES = [
    # 舰队类型名（FleetCategoryPurposeExtensionMethods::GetShortDisplayName / GetFullDisplayName）
    ("King Unit", "王者单位"),
    ("<color=#ffd700>King Unit:</color> ", "<color=#ffd700>王者单位：</color> "),

    # 舰队战力面板（Window_FleetMetricsPopout）
    ("Scope:", "范围："),
    ("Scope: ", "范围："),
    ("Battle:", "战斗："),
    ("Battle ", "战斗 "),
    ("This fleet", "本舰队"),
    ("All fleets here", "此处所有舰队"),
    ("All fleets here: ", "此处所有舰队："),
    ("the fleet's previous battle", "该舰队的上一场战斗"),
    ("an earlier battle of the fleet's", "该舰队更早的一场战斗"),
    ("A fleet's battle lasts from when its flagship arrived on a new planet (or from its first combat after more than a minute without any combat or repairing).\\n\\n",
     "一场战斗从旗舰抵达新星球开始计算（或从它停火、停修超过一分钟后的首次交火开始）。\\n\\n"),
    ("Taken is the damage the fleet absorbed.  Avoided is the damage its crowd control stopped, estimated from the enemies' listed DPS; the % is its share of taken plus avoided.",
     "承受指舰队实际吃下的伤害。规避指它的控制效果压制掉的伤害，按敌方标称 DPS 估算；百分比是它在「承受＋规避」中的占比。"),

    # 资源差值（ShipListerUtils::WriteTotalResourceDeltaForTechUpgradeOrDowngrade）
    ("Metal income would go from ", "金属收入将从 "),
    ("Energy production would go from ", "能量产出将从 "),
    (" per second.", " /秒。"),
]


def main():
    with io.open(TSV, encoding="utf-8") as f:
        existing = f.read()
    keys = set()
    for line in existing.split("\n"):
        if not line.strip():
            continue
        tab = line.find("\t")
        if tab > 0:
            keys.add(line[:tab])

    body = []
    for src, dst in ENTRIES:
        if src in keys:
            print("已存在，跳过: %r" % src[:60])
            continue
        if "\t" in src or "\t" in dst:
            print("含制表符，跳过: %r" % src[:60])
            continue
        body.append(src + "\t" + dst)

    if not body:
        print("没有新增条目")
        return
    if not existing.endswith("\n"):
        existing += "\n"
    with io.open(TSV, "w", encoding="utf-8", newline="\n") as f:
        f.write(existing + "\n".join(body) + "\n")
    total = len((existing + "\n".join(body) + "\n").rstrip("\n").split("\n"))
    print("新增 %d 条，当前总行数 %d" % (len(body), total))


if __name__ == "__main__":
    main()
