# -*- coding: utf-8 -*-
"""扫描 XML 层仍为纯英文的显示名属性（base / DLC / 模组分层统计）。

用途：DLL 层审计已覆盖"字面量"，但 XML 的 display_name 一类属性走 zh_tm.tsv，
TM 没有的串会原样留在 build_output 与游戏 GameData 里。本脚本按目录层统计残留，
用于安排补译批次。

用法: python tools/scan_xml_english_names.py [--root build_output|<game>/GameData]
"""
import io, re, glob, os, sys, collections

CJK = re.compile(r'[\u4e00-\u9fff]')
ATTR = re.compile(r'\b(display_name|short_name|uncontrolled_name|lobby_prefix|default_display_name)="([^"]*)"')
NUMISH = re.compile(r'[0-9 .,%:+-]+')

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
GAME = os.path.dirname(PROJECT)


def group_of(rel):
    if rel.startswith('Expansions/'):
        return 'Expansions/' + rel.split('/')[1]
    if rel.startswith('XMLMods/'):
        return 'XMLMods/' + rel.split('/')[1]
    if rel.startswith('TotalConversions/'):
        return 'TotalConversions'
    return 'base GameData'


def scan(root):
    occ = collections.Counter()
    distinct = collections.defaultdict(set)
    for p in glob.glob(os.path.join(root, '**', '*.xml'), recursive=True):
        rel = os.path.relpath(p, root).replace('\\', '/')
        g = group_of(rel)
        txt = io.open(p, encoding='utf-8', errors='ignore').read()
        for m in ATTR.finditer(txt):
            v = m.group(2)
            if not v or CJK.search(v) or '{' in v or re.fullmatch(r'<[^>]*>', v):
                continue
            if v.startswith('&lt;'):  # 转义富文本，按标签本身处理
                continue
            if NUMISH.fullmatch(v) or re.search(r'Test |Debug|Dummy|TODO', v):
                continue
            occ[v] += 1
            distinct[g].add(v)
    return occ, distinct


def main():
    root = os.path.join(PROJECT, 'build_output')
    if len(sys.argv) > 1 and sys.argv[1] == '--root' and len(sys.argv) > 2:
        root = sys.argv[2]
    occ, distinct = scan(root)
    print('扫描 %s' % os.path.relpath(root, os.path.dirname(PROJECT)))
    print('纯英文显示名：出现 %d 次 / 不同 %d 种' % (sum(occ.values()), len(occ)))
    per_group = collections.Counter()
    for g, vs in distinct.items():
        per_group[g] = sum(occ[v] for v in vs)
    for g, c in per_group.most_common():
        print('  %-36s 出现 %4d 次 / 不同 %3d 种' % (g, c, len(distinct[g])))


if __name__ == '__main__':
    main()
