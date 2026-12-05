# -*- coding: utf-8 -*-
"""Total:/总计 片段一族收口：字典覆盖层清单。"""
import os, sys, json

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ILP = os.path.join(PROJECT, 'tools', 'ilpatch')
OUT = os.path.join(PROJECT, 'audit', '_dump', 'p6012', 'zh_total.tsv')
TARGET = os.path.join(ILP, 'manual_zh.AIWarExternalCode.tsv')

PAIRS = [
    # 猎手面板：总计行
    (' Target Planet ', '，目标星球 '),
    ('Null Target Planet\\n\\n', '无目标星球\\n\\n'),
    # 哨站/朝圣者/死灵法师总计行
    (' (Mark ', '（等级 '),
    ('one of ', '共 '),
    (' ship types, such as ', ' 种舰船，例如 '),
    (' AIP)</color>', ' AI 进度）</color>'),
    (' runs, ', ' 趟，'),
    (' run, ', ' 趟，'),
    ('average ', '平均 '),
    (' Temen):  ', ' 特门）：'),
    ('returned empty', '空手而归'),
    ('\\nHere is how you got your Essence: \\n', '\\n以下是你获取精华的方式：\\n'),
    # 天灾 / 暗黑天顶 / 入侵总计
    ('Total Scourge Strength in ', '天灾总强度：'),
    (' fireteams: <color=#ff0000>', ' 支火力队，合计 <color=#ff0000>'),
    ('Total DZ Strength: <color=#ff0000>', '暗黑天顶总强度：<color=#ff0000>'),
    (' Total Estimate: ', ' 总预估：'),
    # 句末半角句号（均位于 </color> 之后，全局统一）
    ('</color>.\\n', '</color>。\\n'),
    ('</color>.\\n ', '</color>。\\n '),
    ('</color>.\\n\\n', '</color>。\\n\\n'),
    ('</color>. ', '</color>。 '),
    ('</color>.</b>', '</color>。</b>'),
]


def unescape(s):
    out, i = [], 0
    while i < len(s):
        if s[i] == '\\' and i + 1 < len(s) and s[i + 1] in 'nt':
            out.append({'n': '\n', 't': '\t'}[s[i + 1]])
            i += 2
            continue
        out.append(s[i]); i += 1
    return ''.join(out)


def read_tsv(path):
    rows = []
    for line in open(path, encoding='utf-8'):
        line = line.rstrip('\n')
        if not line or line.startswith('#') or '\t' not in line:
            continue
        rows.append(line.split('\t', 1))
    return rows


def main():
    others = {}
    for n in sorted(os.listdir(ILP)):
        if n.startswith('manual_zh') and n.endswith('.tsv') and n != os.path.basename(TARGET):
            for en, zh in read_tsv(os.path.join(ILP, n)):
                others.setdefault(unescape(en), zh.replace('\\n', '\n').replace('\\t', '\t'))
    for k, v in json.load(open(os.path.join(ILP, 'AIWarExternalCode.external.json'), encoding='utf-8')).items():
        if v.strip():
            others.setdefault(k, v)

    rows = read_tsv(TARGET)
    tgt = {}
    for en, zh in rows:
        tgt.setdefault(unescape(en), (en, zh))

    todo = []
    for en, zh in PAIRS:
        key = unescape(en)
        cur = tgt.get(key)
        if cur and unescape(cur[1]) == unescape(zh):
            print('已是目标译文，跳过', en[:40]); continue
        if cur:
            print('覆盖 %-44r %r -> %r' % (key[:44], unescape(cur[1])[:24], unescape(zh)[:24]))
        elif key in others:
            print('新增覆盖层 %-38r (其他 %r) -> %r' % (key[:38], others[key][:20], unescape(zh)[:24]))
        todo.append((en, zh))

    if '--apply' in sys.argv and todo:
        lines = open(TARGET, encoding='utf-8').read().split('\n')
        idx = {}
        for i, ln in enumerate(lines):
            if '\t' in ln and not ln.startswith('#'):
                idx.setdefault(unescape(ln.split('\t', 1)[0]), i)
        app = []
        for en, zh in todo:
            key = unescape(en)
            if key in idx:
                lines[idx[key]] = en + '\t' + zh
            else:
                app.append(en + '\t' + zh)
        while lines and lines[-1] == '':
            lines.pop()
        lines.extend(app); lines.append('')
        open(TARGET, 'w', encoding='utf-8', newline='\n').write('\n'.join(lines))
        print('写入 %d 条（新追加 %d）' % (len(todo), len(app)))

    with open(OUT, 'w', encoding='utf-8', newline='\n') as f:
        for en, zh in PAIRS:
            f.write(en + '\t' + zh + '\n')
    print('清单 %d 条 -> %s' % (len(PAIRS), os.path.relpath(OUT, PROJECT)))


main()
