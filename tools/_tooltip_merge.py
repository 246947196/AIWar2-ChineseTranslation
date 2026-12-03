# -*- coding: utf-8 -*-
"""合并 tp1..tp4 到 manual_zh.AIWarExternalCode.tsv，并逐条报告安全闸命中情况。

产出：
  - 合并后的 manual_zh.AIWarExternalCode.tsv（UTF-8 无 BOM、LF）
  - audit/_dump/tooltip_merge_report.tsv（原文 / 来源片 / 状态 / 命中哪个闸）
"""
import os, sys, io, json

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ILP = os.path.join(PROJECT, 'tools', 'ilpatch')
DUMP = os.path.join(PROJECT, 'audit', '_dump')
ASM = 'AIWarExternalCode'
TARGET = os.path.join(ILP, 'manual_zh.%s.tsv' % ASM)
PARTS = [os.path.join(ILP, 'manual_zh.%s.tp%d.tsv' % (ASM, i)) for i in (1, 2, 3, 4)]

GATES = {
    'key_strings': os.path.join(PROJECT, 'tools', 'key_strings.txt'),
    'xml_key_strings': os.path.join(ILP, 'xml_key_strings.txt'),
    'dll_key_strings': os.path.join(ILP, 'dll_key_strings.txt'),
    'never_translate': os.path.join(ILP, 'never_translate.txt'),
}

# 与数据键/命令派发同名的字面量：全局替换会破坏比较逻辑，一律不写入
BLOCK = ['damage', 'Enabled', 'Disabled', 'Regenerate', 'None']

# 命中 key_strings.txt 但经逐处核查确认为纯显示（Ext 内无任何比较；
# 百科过滤器 switch 比较的是 XML 里的 InternalName，与本 DLL 无关）——白名单放行
ALLOW = ['Cloaking', 'Recon', 'Hackable', 'Hardened', 'Attritioner', 'Harmonic', 'Electrotoxic']


def load_gates():
    g = {}
    for name, p in GATES.items():
        s = set()
        if os.path.exists(p):
            for line in io.open(p, encoding='utf-8'):
                line = line.rstrip('\n')
                if line and not line.startswith('#'):
                    s.add(line)
        g[name] = s
    return g


def unesc(s):
    return s.replace('\\n', '\n').replace('\\t', '\t')


def read_pairs(path):
    out = []
    if not os.path.exists(path):
        return out
    for i, line in enumerate(io.open(path, encoding='utf-8')):
        line = line.rstrip('\n')
        if not line or line.startswith('#') or '\t' not in line:
            continue
        en, zh = line.split('\t', 1)
        out.append((en, zh, os.path.basename(path), i + 1))
    return out


def main():
    gates = load_gates()
    existing = read_pairs(TARGET)
    exist_keys = {unesc(en) for en, _, _, _ in existing}
    merged = list(existing)
    report = []
    seen = {}
    for path in PARTS:
        tag = os.path.basename(path).split('.tp')[-1].replace('.tsv', 'tp')
        for en, zh, _, ln in read_pairs(path):
            key = unesc(en)
            st = 'keep'
            gate = ''
            if key in BLOCK:
                st, gate = 'drop_block', 'BLOCK名单'
            elif key in ALLOW:
                st, gate = 'keep', 'allow'
            else:
                for gname, s in gates.items():
                    if key in s:
                        gate = gname
                        st = 'guard' if gname in ('key_strings', 'xml_key_strings') else 'risk'
                        break
            if st == 'keep' and key in exist_keys:
                st, gate = 'dup_existing', ''
            if st == 'keep' and key in seen:
                st, gate = 'dup_part', seen[key]
            if st == 'keep':
                merged.append((en, zh, '', 0))
                seen[key] = tag
            report.append([tag, st, gate, en.replace('\t', '\\t'), zh])

    # 写回
    text = '\n'.join((a + '\t' + b) for a, b, _, _ in merged) + '\n'
    with open(TARGET, 'w', encoding='utf-8', newline='\n') as f:
        f.write(text)

    os.makedirs(DUMP, exist_ok=True)
    rp = os.path.join(DUMP, 'tooltip_merge_report.tsv')
    with open(rp, 'w', encoding='utf-8', newline='\n') as f:
        f.write('part\tstatus\tgate\ten\tzh\n')
        for r in report:
            f.write('\t'.join(r) + '\n')

    from collections import Counter
    print('目标文件行数:', len(merged))
    print('分片条目状态:', Counter(r[1] for r in report))
    for r in report:
        if r[1] != 'keep':
            print('  %-6s %-12s %-16s %s' % (r[0], r[1], r[2], repr(r[3])[:100]))
    print('报告:', os.path.relpath(rp, PROJECT))


if __name__ == '__main__':
    sys.exit(main())
