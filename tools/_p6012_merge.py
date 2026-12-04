# -*- coding: utf-8 -*-
"""把 p6012 分片译文并入 manual_zh.AIWarExternalCode.tsv（追加，不改旧行）。

用法: python tools/_p6012_merge.py [--apply]
不带 --apply 只报告。
"""
import os, sys, json

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
P = os.path.join(PROJECT, 'audit', '_dump', 'p6012')
ILP = os.path.join(PROJECT, 'tools', 'ilpatch')
TARGET = os.path.join(ILP, 'manual_zh.AIWarExternalCode.tsv')
ASM = 'AIWarExternalCode'


def unescape(s):
    out, i = [], 0
    while i < len(s):
        if s[i] == '\\' and i + 1 < len(s) and s[i + 1] in 'nt\\':
            out.append({'n': '\n', 't': '\t', '\\': '\\'}[s[i + 1]])
            i += 2
            continue
        out.append(s[i]); i += 1
    return ''.join(out)


def existing_keys():
    keys = set()
    for n in sorted(os.listdir(ILP)):
        if n.startswith('manual_zh') and n.endswith('.tsv'):
            for line in open(os.path.join(ILP, n), encoding='utf-8'):
                line = line.rstrip('\n')
                if line and not line.startswith('#') and '\t' in line:
                    keys.add(unescape(line.split('\t', 1)[0]))
    for k, v in json.load(open(os.path.join(ILP, ASM + '.external.json'), encoding='utf-8')).items():
        if v.strip():
            keys.add(k)
    return keys


def main():
    apply = '--apply' in sys.argv
    old = existing_keys()
    pairs, seen = [], {}
    for i in range(1, 6):
        p = os.path.join(P, 'zh_p%d.tsv' % i)
        if not os.path.exists(p):
            print('缺 %s' % os.path.basename(p)); continue
        raw = open(p, 'rb').read()
        if raw.startswith(b'\xef\xbb\xbf'):
            raw = raw[3:]
        n = 0
        for line in raw.decode('utf-8').replace('\r\n', '\n').split('\n'):
            if not line.strip() or line.startswith('#'):
                continue
            en, zh = line.split('\t', 1)
            e, z = unescape(en), unescape(zh)
            if e in seen and seen[e] != z:
                print('冲突 %r: %r vs %r' % (e[:50], seen[e][:30], z[:30]))
                continue
            if e in seen:
                continue
            seen[e] = z
            if e in old:
                print('已存在，跳过 %r' % e[:60]); continue
            pairs.append((en, zh)); n += 1
        print('%s: 新增 %d' % (os.path.basename(p), n))
    print('合计待追加 %d 条' % len(pairs))
    if apply and pairs:
        with open(TARGET, 'a', encoding='utf-8', newline='\n') as f:
            for en, zh in pairs:
                f.write(en + '\t' + zh + '\n')
        print('已追加到 %s' % os.path.relpath(TARGET, PROJECT))


main()
