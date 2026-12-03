# -*- coding: utf-8 -*-
"""把 tooltip_live.tsv 去重，输出为便于翻译的清单。"""
import io, collections

P = r"D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\audit\_dump\tooltip_live.tsv"
OUT = r"D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\audit\_dump\tooltip_live_unique.tsv"

seen = collections.OrderedDict()
with io.open(P, encoding='utf-8') as f:
    next(f)
    for ln in f:
        rel, line, still, lit = ln.rstrip('\n').split('\t', 3)
        if still != 'Y':
            continue
        if lit not in seen:
            seen[lit] = []
        seen[lit].append('%s:%s' % (rel.split('\\')[-1], line))
print('不同英文串', len(seen))
with io.open(OUT, 'w', encoding='utf-8', newline='\n') as f:
    f.write('literal\thits\n')
    for lit, hits in seen.items():
        f.write('%s\t%d\t%s\n' % (lit, len(hits), hits[0]))
print('written', OUT)
