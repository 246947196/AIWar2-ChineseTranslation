# -*- coding: utf-8 -*-
"""状态面板存量英文收口（第二轮）：字典覆盖层 + 方法级规则的原文键清单。

覆盖层写进 manual_zh.AIWarExternalCode.tsv（程序集专属，优先级高于全局 manual_zh.tsv）。
已经是正确译文的键不重复写。
"""
import os, sys, json

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ILP = os.path.join(PROJECT, 'tools', 'ilpatch')
OUT = os.path.join(PROJECT, 'audit', '_dump', 'p6012', 'zh_state.tsv')
TARGET = os.path.join(ILP, 'manual_zh.AIWarExternalCode.tsv')

PAIRS = [
    # ===== 修既有坏译（覆盖全局 manual_zh.tsv）=====
    (' has ', '拥有 '),
    (' Marauder Fireteams for  <', ' 支掠夺者火力队，强度 <'),
    ('\\nState of ', '\\n状态：'),
    (' seconds.\\n', ' 秒后。\\n'),
    ('Zenith Architrave</color> ', '天顶额枋</color> '),
    ('No fireteams\\n', '没有火力队\\n'),
    ('Not in fireteam mode\\n', '未处于火力队模式\\n'),
    ('Total Warden Strength: ', '守卫总强度： '),
    ('>:\\n', '>：\\n'),
    (').\\n', '）。\\n'),
    # ===== ZA 面板剩余英文 =====
    (' spawners ( ', ' 座生成器（'),
    (' warping in) and ', ' 座跃迁中）以及 '),
    (' pioneers. When it reaches ', ' 名先驱。当达到 '),
    (' planets, it will trigger a civil war.\\n', ' 颗行星时，将引发内战。\\n'),
    ('Civil War Disabled For Me\\n', '内战对我已禁用\\n'),
    ('Other Architraves will attack me in ', '其他额枋将在 '),
    ('Pioneers will spawn in ', '先驱将在 '),
    ('The Architrave will add to its territory in ', '额枋将在 '),
    ('This ZA is friendly towards ', '此额枋对 '),
    (' player factions: ', ' 个玩家派系友好：'),
    (' faction ', ' 派系 '),
    ('This Architrave is in ', '此额枋处于 '),
    ('civil war', '内战'),
    ('war', '战争'),
    ('peace', '和平'),
    (' and is below max territory size (num spawners ', '，且低于领地上限（生成器数 '),
    (' (warping ', '（跃迁中 '),
    (') , territory size ', '），领地规模 '),
    (', max territory size ', '，领地上限 '),
    (' and is TOO DAMN BIG\\n', '，而且实在太大了\\n'),
    (' and is at or above max territory size.\\n', '，且已达到或超过领地上限。\\n'),
    ('Pioneer spawning was interrupted ', '先驱生成被打断 '),
    ('Time last civil war ended ', '上次内战结束时间 '),
    ('Metal reserves: ', '金属储备： '),
    (', golem reserves: ', '，巨像储备： '),
    (', defensive metal reserves: ', '，防御金属储备： '),
    ('Income last second ', '上一秒收入 '),
    ('\\tTerritory: ', '\\t领地： '),
    ('\\nTotal Strength Allowed in peace ', '\\n和平期允许的总战力 '),
    (' and in war: ', '，战争期： '),
    ('\\nFireteams:\\n', '\\n火力队：\\n'),
    ('Total strength in fireteams: ', '火力队总战力： '),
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
        en, zh = line.split('\t', 1)
        rows.append((en, zh))
    return rows


def main():
    existing_all = {}
    for n in sorted(os.listdir(ILP)):
        if n.startswith('manual_zh') and n.endswith('.tsv') and n != os.path.basename(TARGET):
            for en, zh in read_tsv(os.path.join(ILP, n)):
                existing_all.setdefault(unescape(en), zh.replace('\\n', '\n').replace('\\t', '\t'))
    for k, v in json.load(open(os.path.join(ILP, 'AIWarExternalCode.external.json'), encoding='utf-8')).items():
        if v.strip():
            existing_all.setdefault(k, v)

    target_rows = read_tsv(TARGET)
    tgt = {}
    order = []
    for en, zh in target_rows:
        key = unescape(en)
        if key not in tgt:
            order.append(key)
        tgt[key] = (en, zh)

    to_write = []
    for en, zh in PAIRS:
        key = unescape(en)
        cur = tgt.get(key)
        if cur and unescape(cur[1]) == unescape(zh):
            print('已是目标译文，跳过', en[:40])
            continue
        if cur:
            print('覆盖 %-42r : %r -> %r' % (key[:42], unescape(cur[1])[:26], unescape(zh)[:26]))
        elif key in existing_all:
            print('新增覆盖层 %-38r : (其他文件 %r) -> %r' % (key[:38], existing_all[key][:22], unescape(zh)[:26]))
        to_write.append((en, zh))

    if '--apply' in sys.argv and to_write:
        lines = open(TARGET, encoding='utf-8').read().split('\n')
        idx = {}
        for i, ln in enumerate(lines):
            if '\t' in ln and not ln.startswith('#'):
                idx.setdefault(unescape(ln.split('\t', 1)[0]), i)
        appended = []
        for en, zh in to_write:
            key = unescape(en)
            if key in idx:
                lines[idx[key]] = en + '\t' + zh
            else:
                appended.append(en + '\t' + zh)
        while lines and lines[-1] == '':
            lines.pop()
        lines.extend(appended)
        lines.append('')
        open(TARGET, 'w', encoding='utf-8', newline='\n').write('\n'.join(lines))
        print('写入 %d 条（新追加 %d）' % (len(to_write), len(appended)))

    with open(OUT, 'w', encoding='utf-8', newline='\n') as f:
        for en, zh in to_write:
            f.write(en + '\t' + zh + '\n')
    ALL = os.path.join(os.path.dirname(OUT), 'zh_state_all.tsv')
    with open(ALL, 'w', encoding='utf-8', newline='\n') as f:
        for en, zh in PAIRS:
            f.write(en + '\t' + zh + '\n')
    print('本轮变更 %d 条；清单 %s' % (len(to_write), os.path.relpath(OUT, PROJECT)))


main()
