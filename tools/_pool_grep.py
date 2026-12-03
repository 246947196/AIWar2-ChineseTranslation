# -*- coding: utf-8 -*-
"""在 audit/_dump 下所有字面量池 json 里按子串查，打印来源池与值。"""
import glob, io, json, os, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')

pools = {}
for p in glob.glob(os.path.join(DUMP, '*.json')):
    name = os.path.basename(p)[:-5]
    try:
        data = json.load(io.open(p, encoding='utf-8'))
    except Exception:
        continue
    pools[name] = set(data) if isinstance(data, list) else set(data)

for q in sys.argv[1:]:
    print('\n### %r' % q)
    for name, s in pools.items():
        hits = [x for x in s if q in x]
        for h in hits[:5]:
            print('   %-26s %r' % (name, h[:130]))
