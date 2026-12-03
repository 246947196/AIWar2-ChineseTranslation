# -*- coding: utf-8 -*-
"""按 ctx 的 literal 列做包含式检索，打印 asm/方法/偏移/完整字面量。"""
import glob, io, os, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')


def unesc(s):
    return s.replace('\\n', '\n').replace('\\t', '\t').replace('\\\\', '\\')


for q in sys.argv[1:]:
    print('\n### %r' % q)
    seen = 0
    for p in glob.glob(os.path.join(DUMP, '*.ctx.tsv')):
        asm = os.path.basename(p).split('.ctx.tsv')[0]
        with io.open(p, encoding='utf-8') as f:
            next(f)
            for line in f:
                c = line.rstrip('\n').split('\t')
                if len(c) >= 4 and q in unesc(c[3]):
                    print('   %-24s %-58s %s  %r' % (asm, c[1], c[2], unesc(c[3])[:110]))
                    seen += 1
                    if seen > 12:
                        print('   ...')
                        break
        if seen > 12:
            break
