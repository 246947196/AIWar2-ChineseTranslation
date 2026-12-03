# -*- coding: utf-8 -*-
"""从 ctx dump 中抽出单位 tooltip 链路（EntityText* / HoverEntityInfo / ShipClass 等）的字面量。"""
import io, re, collections

CTX = r"D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\audit\_dump\AIWarExternalCode.ctx.tsv"
OUT = r"D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\audit\_dump\tooltip_chain.tsv"

TYPE_PAT = re.compile(
    r"EntityText|HoverEntityInfo|HoverPlanetInfo|ShipClass|EntityDescription|Descriptions|Window_InGameHover",
    re.I)

rows = []
with io.open(CTX, encoding='utf-8') as f:
    next(f)
    for ln in f:
        parts = ln.rstrip('\n').split('\t')
        if len(parts) < 4:
            continue
        asm, method, off, lit = parts[0], parts[1], parts[2], '\t'.join(parts[3:])
        if not TYPE_PAT.search(method):
            continue
        rows.append((method, off, lit))

print('链路内 ldstr 总数', len(rows))
meth = collections.Counter(m for m, _, _ in rows)
print('涉及方法', len(meth))
for m, c in meth.most_common(25):
    print('  %-95s %d' % (m[-95:], c))
with io.open(OUT, 'w', encoding='utf-8', newline='\n') as f:
    f.write('method\toffset\tliteral\n')
    for m, o, l in rows:
        f.write('%s\t%s\t%s\n' % (m, o, l))
print('written', OUT)
