# -*- coding: utf-8 -*-
"""检查 p6012 译文是否真的落到 DLLBin\AIWarExternalCode.dll（英文原文消失、中文命中）。"""
import json, os, subprocess, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ILP = os.path.join(PROJECT, 'tools', 'ilpatch')
DLL = sys.argv[1] if len(sys.argv) > 1 else os.path.join(PROJECT, 'DLLBin', 'AIWarExternalCode.dll')
EXE = os.path.join(ILP, 'bin', 'ilpatch.exe')
TMP = os.path.join(ILP, '_p6012_verify.json')


def unescape(s):
    out, i = [], 0
    while i < len(s):
        if s[i] == '\\' and i + 1 < len(s) and s[i + 1] in 'nt':
            out.append({'n': '\n', 't': '\t'}[s[i + 1]])
            i += 2
            continue
        out.append(s[i]); i += 1
    return ''.join(out)


subprocess.run([EXE, 'dump-ldstr', DLL, TMP], check=True, capture_output=True)
pool = set(json.load(open(TMP, encoding='utf-8')))
os.remove(TMP)

FILES = sys.argv[2:] or [os.path.join(PROJECT, 'audit', '_dump', 'p6012', 'zh_p%d.tsv' % i) for i in range(1, 6)]
bad = 0
n = 0
for p in FILES:
    for line in open(p, encoding='utf-8'):
        line = line.rstrip('\n')
        if not line.strip():
            continue
        en, zh = line.split('\t', 1)
        e, z = unescape(en), unescape(zh)
        n += 1
        if e in pool:
            print('仍为英文:', repr(e[:60])); bad += 1
        if z not in pool:
            print('译文未命中:', repr(z[:60])); bad += 1
print('检查 %d 条，问题 %d' % (n, bad))
sys.exit(1 if bad else 0)
