# -*- coding: utf-8 -*-
"""生成 6.012 新增未译串总表（唯一字面量，含方法/类/出现次数），供分片判定。"""
import json, os, re, collections

ASM = 'AIWarExternalCode'
PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')
DICT = os.path.join(PROJECT, 'tools', 'ilpatch')


def parse(path):
    recs, cur = [], None
    with open(path, encoding='utf-8') as f:
        f.readline()
        for line in f:
            line = line.rstrip('\n')
            if line.startswith(ASM + '\t'):
                if cur:
                    recs.append(cur)
                p = line.split('\t', 3)
                cur = [p[1], p[2], p[3] if len(p) > 3 else '']
            elif cur is not None:
                cur[2] += '\n' + line
    if cur:
        recs.append(cur)
    return recs


def existing():
    d = {}
    p = os.path.join(DICT, ASM + '.external.json')
    for k, v in json.load(open(p, encoding='utf-8')).items():
        if v.strip():
            d[k] = v
    for n in sorted(os.listdir(DICT)):
        if n.startswith('manual_zh') and n.endswith('.tsv'):
            for line in open(os.path.join(DICT, n), encoding='utf-8'):
                line = line.rstrip('\n')
                if not line or line.startswith('#') or '\t' not in line:
                    continue
                en, zh = line.split('\t', 1)
                en = en.replace('\\n', '\n').replace('\\t', '\t')
                if zh.strip():
                    d[en] = zh
    return d


def main():
    new = parse(os.path.join(DUMP, ASM + '.ctx.tsv'))
    prev = parse(os.path.join(DUMP, ASM + '.ctx.tsv.prev6011'))
    ps = {r[2] for r in prev}
    ex = existing()
    first = {}
    cnt = collections.Counter()
    for m, o, l in new:
        if l in ps or l in ex:
            continue
        cnt[l] += 1
        first.setdefault(l, (m, o))
    has_cjk = lambda s: any('\u4e00' <= c <= '\u9fff' for c in s)
    has_alpha = lambda s: bool(re.search(r'[A-Za-z]', s))
    rows = []
    for l, (m, o) in first.items():
        if not has_alpha(l) or has_cjk(l):
            continue
        cls, _, meth = m.rpartition('::')
        rows.append((cls, meth, o, cnt[l], l))
    rows.sort()
    with open(os.path.join(DUMP, '_new6012_all.tsv'), 'w', encoding='utf-8', newline='\n') as f:
        f.write('class\tmethod\toffset\tcount\tliteral\n')
        for c, m, o, n, l in rows:
            f.write('\t'.join((c, m, o, str(n), l.replace('\n', '\\n').replace('\t', '\\t'))) + '\n')
    per = collections.Counter((c, m) for c, m, o, n, l in rows)
    for (c, m), n in per.most_common(200):
        print(n, c + '::' + m)
    print('ROWS', len(rows))


main()
