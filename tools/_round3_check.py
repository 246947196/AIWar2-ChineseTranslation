# -*- coding: utf-8 -*-
"""本轮第 3 批：核对目标字面量在当前 DLL 里的实际值与所属方法。"""
import os, csv, sys, glob

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(ROOT, "audit", "_dump")

TARGETS = [
    "This fleet hasn't fought a battle",
    "You can see a detailed version",
    "for fleet metrics",
    "for enemy ship metrics",
    "for full verbose fleet metrics",
    "Total strength increase of all",
    "Total strength decrease of all",
    "Fleet Type: ",
    "● steady",
    " over ",
    " min",
    "Threat in the galaxy",
    "Not Threat",
    "Vs Others",
    "Visible, by Planet",
    "Not visible",
    "None visible",
    "intelligence department",
    "science vessel",
    "Science",
    "Next upgrade will cost",
    "None",
]

def main():
    pools = sorted(glob.glob(os.path.join(DUMP, "*.ctx.tsv")))
    hits = {t: [] for t in TARGETS}
    for p in pools:
        asm = os.path.basename(p).replace(".ctx.tsv", "")
        with open(p, encoding="utf-8", errors="replace") as f:
            for line in f:
                parts = line.rstrip("\n").split("\t")
                if len(parts) < 4:
                    continue
                method, off, raw = parts[-3], parts[-2], parts[-1]
                for t in TARGETS:
                    if t in raw and len(hits[t]) < 6:
                        hits[t].append((asm, method, off, raw))
    for t in TARGETS:
        print("=== %r (%d)" % (t, len(hits[t])))
        for asm, method, off, raw in hits[t]:
            print("   %-24s %-70s %s  %r" % (asm, method, off, raw[:90]))

if __name__ == "__main__":
    main()
