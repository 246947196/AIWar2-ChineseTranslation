# -*- coding: utf-8 -*-
"""静态回查（修正版）：英文原串是否已从打补丁后的 DLL 消失，中文是否已出现。"""
import os, subprocess, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ILP = os.path.join(PROJECT, 'tools', 'ilpatch', 'bin', 'ilpatch.exe')
DLL = os.path.join(PROJECT, 'DLLBin', 'AIWarExternalCode.dll')
PAIRS = os.path.join(PROJECT, 'audit', '_dump', 'tooltip_merge_report.tsv')


def unesc(s):
    return s.replace('\\n', '\n').replace('\\t', '\t')


def inspect(sub):
    r = subprocess.run([ILP, 'inspect', DLL, sub], capture_output=True, text=True)
    return ((r.stdout or '') + (r.stderr or '')).splitlines()


def main():
    rows = []
    with open(PAIRS, encoding='utf-8') as f:
        next(f)
        for line in f:
            p = line.rstrip('\n').split('\t')
            if len(p) >= 5 and p[1] == 'keep':
                rows.append((p[0], unesc(p[3]), unesc(p[4])))
    bad = []
    for part, en, zh in rows:
        out = inspect(en)
        exact_left = [l for l in out if l.strip() == en and not l.startswith('[inspect]')]
        zh_out = inspect(zh.strip()[:24]) if len(zh.strip()) >= 4 else inspect(zh)
        zh_exact = [l for l in zh_out if l.strip() == zh.strip()]
        if exact_left:
            bad.append((part, en, '英文仍在', exact_left[:2]))
        elif not zh_exact:
            bad.append((part, en, '中文未命中', zh_out[:2]))
    for b in bad:
        print('CHECK %-6s %-40s %s %s' % (b[0], repr(b[1])[:40], b[2], b[3]))
    print('合计 %d 条，异常 %d 条' % (len(rows), len(bad)))
    return 0 if not bad else 1


if __name__ == '__main__':
    sys.exit(main())
