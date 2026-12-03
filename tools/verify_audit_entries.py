# -*- coding: utf-8 -*-
"""审计产出校验：把各 worker 写的译文文件过一遍安全闸和"原文真的在 DLL 里"两道检查。

检查项：
  1. 原文必须真实存在于该 DLL 的 ldstr 池（audit/_dump/<asm>.json，patched 产物直读）
  2. 原文不能命中安全闸清单（key_strings / dll_key_strings / xml_key_strings / never_translate）
  3. 译文非空、与原文不同；占位符 {N}/%s/%d 数量与编号必须一致
  4. 跨文件冲突：同一原文在不同 DLL/文件里译法不一致时报警
  5. core DLL 的 part*.json 还要检查 key 在 <asm>.extract.json 骨架里

用法：
  python tools/verify_audit_entries.py            # 全量
  python tools/verify_audit_entries.py --asm X    # 单个
"""
import argparse
import glob
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
PROJECT = os.path.dirname(HERE)
DUMP = os.path.join(PROJECT, 'audit', '_dump')
ILP = os.path.join(PROJECT, 'tools', 'ilpatch')

CORE = ('ArcenAIW2Core', 'ArcenAIW2Visualization', 'ArcenUniversal')
EXTERNAL = ('AIWarExternalCode', 'AIWarExternalDeepProcessingCode',
            'AIWarExternalVisualizationCode')

PH = re.compile(r'\{(\d+)\}|%s|%d')


def load_protected():
    prot = {}
    for p in (os.path.join(PROJECT, 'tools', 'key_strings.txt'),
              os.path.join(ILP, 'dll_key_strings.txt'),
              os.path.join(ILP, 'xml_key_strings.txt'),
              os.path.join(ILP, 'never_translate.txt')):
        if not os.path.exists(p):
            continue
        for line in open(p, encoding='utf-8'):
            s = line.rstrip('\n')
            if s and not s.startswith('#'):
                prot.setdefault(s, []).append(os.path.basename(p))
    # 显示专用白名单：与 XML 属性值同名、但在外部代码里只用于显示
    allow = os.path.join(ILP, 'display_only_allow.txt')
    if os.path.exists(allow):
        for line in open(allow, encoding='utf-8'):
            s = line.rstrip('\n')
            if s and not s.startswith('#'):
                prot.pop(s, None)
    return prot


def unescape(s):
    out, i = [], 0
    while i < len(s):
        c = s[i]
        if c == '\\' and i + 1 < len(s):
            n = s[i + 1]
            if n == 'n':
                out.append('\n'); i += 2; continue
            if n == 't':
                out.append('\t'); i += 2; continue
            if n == 'r':
                out.append('\r'); i += 2; continue
            if n == '\\':
                out.append('\\'); i += 2; continue
        out.append(c); i += 1
    return ''.join(out)


def ldstr_pool(asm):
    p = os.path.join(DUMP, asm + '.json')
    if os.path.exists(p):
        return set(json.load(open(p, encoding='utf-8')))
    # 退路：从 ctx.tsv 还原
    pool = set()
    ctx = os.path.join(DUMP, asm + '.ctx.tsv')
    if os.path.exists(ctx):
        with open(ctx, encoding='utf-8') as f:
            next(f)
            for line in f:
                parts = line.rstrip('\n').split('\t')
                if len(parts) >= 4:
                    pool.add(unescape(parts[3]))
    return pool


def skeleton_keys(asm):
    p = os.path.join(ILP, asm + '.extract.json')
    if not os.path.exists(p):
        return None
    keys = set(json.load(open(p, encoding='utf-8')).keys())
    full = os.path.join(ILP, asm + '.full.json')
    if os.path.exists(full):
        keys |= set(json.load(open(full, encoding='utf-8')))
    return keys


def check_pairs(asm, pairs, pool, orig_pool, prot, skel):
    errs, warns = [], []
    seen = {}
    ph_bad = []
    for en, zh in pairs:
        key = en
        if en not in pool:
            if en in orig_pool:
                warns.append(('原文已是中文（重复/已译条目）', en))
            else:
                errs.append(('原文不在 DLL ldstr 池', en))
            continue
        if en in prot:
            errs.append(('命中安全闸(%s)' % ','.join(prot[en]), en))
            continue
        if not zh.strip():
            warns.append(('空译文', en)); continue
        if zh.strip() == en.strip():
            warns.append(('译文与原文相同', en)); continue
        if skel is not None and en not in skel:
            errs.append(('key 不在骨架（不会被 ilpatch 应用）', en))
        a = sorted(PH.findall(en)); b = sorted(PH.findall(zh))
        if a != b:
            ph_bad.append((en, zh, a, b))
        seen.setdefault(en, set()).add(zh)
    return errs, warns, ph_bad, seen


def read_external(asm):
    p = os.path.join(ILP, 'manual_zh.%s.tsv' % asm)
    if not os.path.exists(p):
        return []
    pairs = []
    raw = open(p, 'rb').read()
    if raw.startswith(b'\xef\xbb\xbf'):
        print('  !! %s 带 BOM' % os.path.basename(p))
        raw = raw[3:]
    for line in raw.decode('utf-8').replace('\r\n', '\n').split('\n'):
        line = line.rstrip('\n')
        if not line or line.startswith('#') or '\t' not in line:
            continue
        en, zh = line.split('\t', 1)
        pairs.append((unescape(en), unescape(zh)))
    return pairs


NEW_PARTS = {
    'ArcenAIW2Core': ['ArcenAIW2Core.part10.json', 'ArcenAIW2Core.part11.json'],
    'ArcenAIW2Visualization': ['ArcenAIW2Visualization.part2.json'],
    'ArcenUniversal': ['ArcenUniversal.part8.json'],
}


def read_core_newparts(asm):
    """只校验本次审计新增的分片（见 NEW_PARTS），历史分片视为已验收。"""
    out = []
    for base in NEW_PARTS.get(asm, []):
        p = os.path.join(ILP, base)
        if not os.path.exists(p):
            continue
        try:
            d = json.load(open(p, encoding='utf-8-sig'))
        except Exception as e:
            print('  !! %s 解析失败: %s' % (base, e)); continue
        out.extend([(k, v) for k, v in d.items() if isinstance(v, str) and v.strip()])
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--asm', default=None)
    args = ap.parse_args()

    prot = load_protected()
    asms = [a for a in CORE + EXTERNAL if not args.asm or a == args.asm]
    grand = {'pairs': 0, 'err': 0, 'warn': 0, 'ph': 0}
    all_zh = {}

    for asm in asms:
        if asm in EXTERNAL:
            pairs, skel = read_external(asm), None
        else:
            pairs, skel = read_core_newparts(asm), skeleton_keys(asm)
            if skel is None:
                print('  !! 缺 %s.extract.json，跳过骨架检查' % asm)
        if not pairs:
            print('%-36s 无新增译文' % asm)
            continue
        pool = ldstr_pool(asm)
        orig_pool = set()
        fullp = os.path.join(ILP, asm + '.full.json')
        if os.path.exists(fullp):
            orig_pool = set(json.load(open(fullp, encoding='utf-8')))
        errs, warns, ph_bad, seen = check_pairs(asm, pairs, pool, orig_pool, prot, skel)
        print('%-36s 新增 %d 条  错误 %d  警告 %d  占位符不一致 %d'
              % (asm, len(pairs), len(errs), len(warns), len(ph_bad)))
        for tag, k in errs[:20]:
            print('    ERROR %-38s %r' % (tag, k[:60]))
        for tag, k in warns[:20]:
            print('    WARN  %-38s %r' % (tag, k[:60]))
        for en, zh, a, b in ph_bad[:10]:
            print('    PLACEHOLDER %r -> %r  %s -> %s' % (en[:40], zh[:40], a, b))
        grand['pairs'] += len(pairs); grand['err'] += len(errs)
        grand['warn'] += len(warns); grand['ph'] += len(ph_bad)
        for en, zhs in seen.items():
            all_zh.setdefault(en, set()).update(zhs)

    conflicts = [(en, zhs) for en, zhs in all_zh.items() if len(zhs) > 1]
    if conflicts:
        print('\n跨文件同原文多译法 %d 条：' % len(conflicts))
        for en, zhs in conflicts[:20]:
            print('   %r -> %s' % (en[:50], sorted(zhs)))
    print('\n合计：新增 %d / 错误 %d / 警告 %d / 占位符 %d / 译法冲突 %d'
          % (grand['pairs'], grand['err'], grand['warn'], grand['ph'], len(conflicts)))
    return 1 if (grand['err'] or grand['ph']) else 0


if __name__ == '__main__':
    sys.exit(main())
