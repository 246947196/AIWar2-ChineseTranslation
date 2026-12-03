# -*- coding: utf-8 -*-
"""打印某个方法（类型::方法）在 ctx 里按偏移排列的全部字面量，用于看拼接顺序。"""
import glob, io, os, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')


def unesc(s):
    return s.replace('\\n', '\n').replace('\\t', '\t').replace('\\\\', '\\')


method = sys.argv[1]
rows = []
seen = set()
for p in glob.glob(os.path.join(DUMP, '*.ctx.tsv')):
    asm = os.path.basename(p).split('.ctx.tsv')[0]
    with io.open(p, encoding='utf-8') as f:
        next(f)
        for line in f:
            c = line.rstrip('\n').split('\t')
            if len(c) >= 4 and c[1] == method:
                key = (c[2], c[3])
                if key in seen:
                    continue
                seen.add(key)
                rows.append((c[2], unesc(c[3]), asm))

rows.sort()
print('== %s  共 %d 条' % (method, len(rows)))
for off, lit, asm in rows:
    print('  %s  %r' % (off, lit))
