# -*- coding: utf-8 -*-
"""人工复核后的定点修正（按原文键替换译文）。"""
import os

P = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'audit', '_dump', 'p6012')

FIXES = {
    'zh_p4.tsv': {
        " of yours whose battles on this planet overlapped this fleet's, merged into one.\\n\\n":
            " 属于你，其在本星球的战斗与本舰队重叠，已合并为一条。\\n\\n",
        "\\tA ravaged planet not held by a hostile faction\\n":
            "\\t一颗未被敌对派系占据的被蹂躏星球\\n",
    },
    'zh_p5.tsv': {
        " of AI ships that are launched through the warp gate against your planets.\\n\\n":
            "，即经跃迁门向你星球发射的 AI 舰船。\\n\\n",
        " for now.\\n\\n": "，至少目前如此。\\n\\n",
        " hops away for Malware-infused ships to disrupt.\\n":
            " 跳范围内可扰乱的恶意软件感染单位。\\n",
        "s per Necropolis, which can be handy.\\n</size>":
            "，每座亡者之城可多建造一个，颇为实用。\\n</size>",
    },
    'zh_p2.tsv': {
        " Tier\\n": " 级\\n",
    },
    'zh_p3.tsv': {
        "若失去马古尔，将生成另一只导管。": "若失去马古尔，将生成另一座导管。",
    },
}

SUBSTR = {
    'zh_p3.tsv': {
        "若失去马古尔，将生成另一只导管。": "若失去马古尔，将生成另一座导管。",
    },
}

for name, table in FIXES.items():
    path = os.path.abspath(os.path.join(P, name))
    lines = open(path, encoding='utf-8').read().split('\n')
    out, hit = [], 0
    for ln in lines:
        if '\t' in ln:
            en, zh = ln.split('\t', 1)
            if en in table:
                zh = table[en]
                hit += 1
            for a, b in SUBSTR.get(name, {}).items():
                if a in zh:
                    zh = zh.replace(a, b)
                    hit += 1
            out.append(en + '\t' + zh)
        else:
            out.append(ln)
    open(path, 'w', encoding='utf-8', newline='\n').write('\n'.join(out))
    print(name, 'applied', hit)
