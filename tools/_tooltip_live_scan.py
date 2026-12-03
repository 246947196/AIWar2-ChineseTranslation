# -*- coding: utf-8 -*-
"""从现役源码 CodeExternal 抽出单位 tooltip 相关英文字面量，并对照现役 DLL 判定是否仍未译。

输出 audit/_dump/tooltip_live.tsv: file, line, literal, still_english, kind
"""
import io, json, os, re, collections

GAME = r"D:\Steam\steamapps\common\AI War 2"
SRC = os.path.join(GAME, 'CodeExternal')
NOW = os.path.join(GAME, r'AIWar2_ChineseTranslation\audit\_dump\ext_now.json')
OUT = os.path.join(GAME, r'AIWar2_ChineseTranslation\audit\_dump\tooltip_live.tsv')

CJK = re.compile(r'[\u4e00-\u9fff]')
FILES = ['EntityText.EntityText', 'EntityText.EntityText', 'EntityText', 'Window_InGameHoverEntityInfo',
         'Window_InGameHoverPlanetInfo', 'Window_PrototypeInGameHoverEntityInfo', 'ShipClass']
# 只保留这些类型的源码文件
KEEP = re.compile(r'EntityText|HoverEntityInfo|HoverPlanetInfo', re.I)
ADD = re.compile(r'\.Add(?:Colored)?\(\s*"((?:[^"\\]|\\.)*)"')
SKIP = re.compile(r'ERROR|Debug|LOG\.|Exception|\.xml|\.save|InternalName|nameof|\{0\}|\{1\}|\{2\}|==|!=', re.I)

now = set(json.load(io.open(NOW, encoding='utf-8')))

rows = []
files = 0
for dirpath, _, names in os.walk(SRC):
    for n in names:
        if not n.endswith('.cs'):
            continue
        p = os.path.join(dirpath, n)
        rel = os.path.relpath(p, SRC)
        if not KEEP.search(rel) or 'obj' in rel or 'bin' in rel:
            continue
        files += 1
        for i, ln in enumerate(io.open(p, encoding='utf-8', errors='ignore'), 1):
            for m in ADD.finditer(ln):
                lit = m.group(1)
                lit = lit.replace('\\n', '\n').replace('\\t', '\t').replace('\\"', '"')
                if len(lit.strip()) < 4:
                    continue
                if CJK.search(lit) or '<color' in lit or lit.startswith('<'):
                    continue
                if not re.search(r'[A-Za-z]{2}', lit):
                    continue
                if SKIP.search(lit):
                    continue
                still = lit in now
                rows.append((rel, i, lit, 'Y' if still else 'N'))

print('扫描源码文件', files, '条候选', len(rows), '其中现役 DLL 仍英文', sum(1 for r in rows if r[3] == 'Y'))
per = collections.Counter(r[0] for r in rows if r[3] == 'Y')
for k, v in per.most_common():
    print('  %-60s %d' % (k, v))
with io.open(OUT, 'w', encoding='utf-8', newline='\n') as f:
    f.write('file\tline\tstill_english\tliteral\n')
    for rel, i, lit, s in rows:
        f.write('%s\t%d\t%s\t%s\n' % (rel, i, s, lit.replace('\n', '\\n')))
print('written', OUT)
