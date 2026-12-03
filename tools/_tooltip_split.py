# -*- coding: utf-8 -*-
"""按文件把单位 tooltip 候选拆成 4 个 worker 分片（每片去重）。"""
import io, collections

P = r"D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\audit\_dump\tooltip_live.tsv"
OUTDIR = r"D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\audit\_dump"

PARTS = {
    'p1_entitytext_attr_systems': ['EntityText.Attr.cs', 'EntityText.Systems.cs', 'EntityText.Extensions.cs',
                                   'EntityText.Fleets.cs', 'TextStyles.cs'],
    'p2_entitytext_writer': ['EntityText.Writer.cs'],
    'p3_hover_entity_info': ['Window_InGameHoverEntityInfo.cs'],
    'p4_prototype_and_planet': ['Window_PrototypeInGameHoverEntityInfo.cs', 'Window_InGameHoverPlanetInfo.cs'],
}

rows = collections.defaultdict(list)
with io.open(P, encoding='utf-8') as f:
    next(f)
    for ln in f:
        rel, line, still, lit = ln.rstrip('\n').split('\t', 3)
        if still != 'Y':
            continue
        rows[rel.split('\\')[-1]].append((rel, line, lit))

for part, files in PARTS.items():
    seen = set()
    out = []
    for fn in files:
        for rel, line, lit in rows.get(fn, []):
            if lit in seen:
                continue
            seen.add(lit)
            out.append((rel, line, lit))
    path = OUTDIR + '\\' + part + '.tsv'
    with io.open(path, 'w', encoding='utf-8', newline='\n') as f:
        f.write('source\tliteral\n')
        for rel, line, lit in out:
            f.write('%s:%s\t%s\n' % (rel, line, lit))
    print('%-34s %3d 条 -> %s' % (part, len(out), path.split('\\')[-1]))
