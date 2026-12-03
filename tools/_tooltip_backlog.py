# -*- coding: utf-8 -*-
"""单位 tooltip 链路：列出"现役 DLL 里仍是英文"的候选文案。"""
import io, json, re, collections

ROOT = r"D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation"
CHAIN = ROOT + r"\audit\_dump\tooltip_chain.tsv"
NOW = ROOT + r"\audit\_dump\ext_now.json"
OUT = ROOT + r"\audit\_dump\tooltip_backlog.tsv"

CJK = re.compile(r'[\u4e00-\u9fff]')
DEBUG = re.compile(r'DEBUG|Debug|Log|Trace|Exception|Error|WARN|===|-->|\.xml|\.save|\.dll|'
                   r'\{0\}|\{1\}|\{2\}|\{3\}|%s|%d|InternalName|nameof', re.I)

now = set(json.load(io.open(NOW, encoding='utf-8')))

translated = set()
for p in [ROOT + r"\tools\ilpatch\manual_zh.tsv",
          ROOT + r"\tools\ilpatch\manual_zh.AIWarExternalCode.tsv"]:
    for ln in io.open(p, encoding='utf-8-sig'):
        ln = ln.rstrip('\n')
        if not ln or ln.startswith('#') or '\t' not in ln:
            continue
        parts = ln.split('\t')
        k = parts[1] if len(parts) > 2 and parts[0] == '' else parts[0]
        translated.add(k.replace('\\n', '\n').replace('\\t', '\t'))

rows = []
with io.open(CHAIN, encoding='utf-8') as f:
    next(f)
    for ln in f:
        method, off, lit = ln.rstrip('\n').split('\t', 2)
        real = lit.replace('\\n', '\n').replace('\\t', '\t')
        if real not in now:
            continue
        if real in translated:
            continue
        if CJK.search(real):
            continue
        if '<color' in real or real.startswith('<'):
            continue
        if len(re.findall(r'[A-Za-z]', real)) < 4:
            continue
        if not re.search(r'\s', real):
            continue
        if DEBUG.search(real):
            continue
        rows.append((method, off, real))

print('候选 %d 条（仍英文、非调试、多词、未在人工译文里）' % len(rows))
per = collections.Counter(m.split('::')[-1] for m, _, _ in rows)
for m, c in per.most_common(20):
    print('  %-70s %d' % (m, c))
with io.open(OUT, 'w', encoding='utf-8', newline='\n') as f:
    f.write('method\toffset\tliteral\n')
    for m, o, l in rows:
        f.write('%s\t%s\t%s\n' % (m, o, l.replace('\n', '\\n').replace('\t', '\\t')))
print('written', OUT)
