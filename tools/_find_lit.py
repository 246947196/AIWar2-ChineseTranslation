# -*- coding: utf-8 -*-
"""跨程序集查字面量所在方法：精确匹配 + 包含式提示。

用法：python tools/_find_lit.py "原文1" "原文2" ...
"""
import glob, io, os, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')


def unesc(s):
    return s.replace('\\n', '\n').replace('\\t', '\t').replace('\\\\', '\\')


def load():
    rows = []
    for p in glob.glob(os.path.join(DUMP, '*.ctx.tsv')):
        asm = os.path.basename(p).split('.ctx.tsv')[0]
        with io.open(p, encoding='utf-8') as f:
            next(f)
            for line in f:
                q = line.rstrip('\n').split('\t')
                if len(q) >= 4:
                    rows.append((asm, q[1], q[2], unesc(q[3])))
    return rows


rows = load()
for target in sys.argv[1:]:
    exact = [r for r in rows if r[3] == target]
    near = [r for r in rows if target in r[3] and r[3] != target]
    print('\n### %r  精确 %d / 近似 %d' % (target, len(exact), len(near)))
    for asm, m, o, _ in exact[:8]:
        print('   EXACT %-28s %s @ %s' % (asm, m, o))
    for asm, m, o, lit in near[:6]:
        print('   NEAR  %-28s %s @ %s  %r' % (asm, m, o, lit[:90]))
