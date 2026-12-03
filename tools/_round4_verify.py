# -*- coding: utf-8 -*-
"""按 JSON 解析 dump-ldstr 结果，精确核对目标字面量是否残留。"""
import io, json, os, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(ROOT, "audit", "_dump", "_ext_after4.txt")

TARGETS = [
    "King Unit", "Scope:", "Scope: ", "Battle:", "Battle ", "This fleet",
    "All fleets here", "All fleets here: ", " per second.",
    "Metal income would go from ", "Energy production would go from ",
    "the fleet's previous battle", "an earlier battle of the fleet's",
    "Click ", " to toggle open and closed", "Now",
]


def main():
    with io.open(DUMP, encoding="utf-8") as f:
        vals = set(json.load(f))
    for t in TARGETS:
        print(("残留" if t in vals else "已译/无"), repr(t))
    return 0


if __name__ == "__main__":
    sys.exit(main())
