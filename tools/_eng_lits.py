# -*- coding: utf-8 -*-
"""列出某类型前缀下所有方法里仍为纯英文的字面量（含 ctx 去重）。"""
import glob, io, os, re, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')
CJK = re.compile(r'[\u4e00-\u9fff]')


def unesc(s):
    return s.replace('\\n', '\n').replace('\\t', '\t').replace('\\\\', '\\')


prefixes = sys.argv[1:]
rows = {}
for p in glob.glob(os.path.join(DUMP, '*.ctx.tsv')):
    asm = os.path.basename(p).split('.ctx.tsv')[0]
    if asm not in ('AIWarExternalCode',):
        continue
    with io.open(p, encoding='utf-8') as f:
        next(f)
        for line in f:
            c = line.rstrip('\n').split('\t')
            if len(c) < 4:
                continue
            m, off, lit = c[1], c[2], unesc(c[3])
            if not any(pr in m for pr in prefixes):
                continue
            if CJK.search(lit):
                continue
            if not re.search(r'[A-Za-z]', lit):
                continue
            key = (m, off)
            rows.setdefault(key, lit)

for (m, off), lit in sorted(rows.items()):
    print('%-70s %s  %r' % (m, off, lit[:120]))
print('合计 %d 条' % len(rows))
