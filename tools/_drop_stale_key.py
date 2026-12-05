# -*- coding: utf-8 -*-
"""删掉 manual_zh.AIWarExternalCode.tsv 里针对已中文化字面量的失效键行。"""
import io, sys

TSV = 'tools/ilpatch/manual_zh.AIWarExternalCode.tsv'
STALE = ['\\n以下是你获取 Essence 的方式：\\n', ' 目标星球 ']

lines = io.open(TSV, encoding='utf-8').read().split('\n')
out, dropped = [], 0
for l in lines:
    en = l.split('\t')[0]
    if en in STALE:
        dropped += 1
        continue
    out.append(l)
io.open(TSV, 'w', encoding='utf-8', newline='\n').write('\n'.join(out))
print('删除 %d 行，剩 %d 行' % (dropped, len(out)))
