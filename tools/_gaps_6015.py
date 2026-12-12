# -*- coding: utf-8 -*-
"""6.015 Unity 6 升级后 XML 缺口补译：把 translation_gaps.tsv 的 71 条唯一英文写入 zh_tm.tsv。"""
import io, os, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TM = os.path.join(PROJECT, 'zh_tm.tsv')

FAC = {
    'Dark Spire Svikari': '黑暗尖塔斯维卡里',
    'Malware': '恶意软件',
    'Nanocaust': '纳米灾变',
    'Neinzul Custodians': '奈因祖尔守护者',
    'Renegade Spire': '叛变尖塔',
    'Templar': '圣殿骑士',
}

SIZE = {'mighty': '强大', 'strong': '强力', 'moderate': '中等', 'smaller': '较小'}

TAIL = {
    'A mighty new foe will fight you to the bitter end.': '一个强大的新敌人将与你死战到底。',
    'A new hostile faction will rise against you.': '一个新的敌对派系将崛起对抗你。',
    'A weak new hostile faction will attempt to resist you.': '一个弱小的新敌对派系将试图抵抗你。',
    'A dangerous new faction will try to stop you.': '一个危险的新派系将试图阻止你。',
    'An extremely dangerous faction will bring the fight to you.': '一个极其危险的派系将把战火烧到你面前。',
    'A coalition will form to put you and your abomination down.': '一个联盟将组建起来，把你和你的造物镇压下去。',
    'Its houses will retain their established allegiances.': '它的各家族将保留既有的效忠关系。',
}

# 各派系各档位的后一句（按游戏原文）
TAIL_OF = {
    'Dark Spire Svikari': {'mighty': 0, 'strong': 3, 'moderate': 1, 'smaller': 2},
    'Malware':            {'mighty': 0, 'strong': 3, 'moderate': 1, 'smaller': 2},
    'Nanocaust':          {'mighty': 5, 'strong': 4, 'moderate': 3, 'smaller': 1},
    'Neinzul Custodians': {'mighty': 6, 'strong': 6, 'moderate': 6, 'smaller': 6},
    'Renegade Spire':     {'mighty': 4, 'strong': 0, 'moderate': 3, 'smaller': 1},
    'Templar':            {'mighty': 0, 'strong': 3, 'moderate': 1, 'smaller': 2},
}

TAILS = [
    'A mighty new foe will fight you to the bitter end.',
    'A new hostile faction will rise against you.',
    'A weak new hostile faction will attempt to resist you.',
    'A dangerous new faction will try to stop you.',
    'An extremely dangerous faction will bring the fight to you.',
    'A coalition will form to put you and your abomination down.',
    'Its houses will retain their established allegiances.',
]

DIFF = {'Easier': '简单', 'Moderate': '中等', 'Hard': '困难', 'Brutal': '残暴'}

PAIRS = []

PAIRS.append((
    'View Full Damage Multipliers', '查看完整伤害倍率'))
PAIRS.append((
    'Hold this key and click a ship to open the full list of damage multipliers it has against known enemy ships.  Works in the ships sidebar, the fleet panel and the build sidebar, so it also works for ships you have none of.  Not available for enemy ships.  The strengths tooltip only shows the top of that list.  While this key is held, clicking a ship that has damage multipliers opens the list instead of its normal action.',
    '按住此键并点击一艘舰船，可打开它对已知敌方舰船的完整伤害倍率列表。该功能在舰船侧栏、舰队面板和建造侧栏都可用，因此对你没有任何该型舰船的情况同样有效。对敌方舰船不可用。强度工具提示只显示该列表的顶部内容。按住此键时，点击拥有伤害倍率的舰船会打开该列表，而不是执行其常规操作。'))

for fac, zn in FAC.items():
    for size, szn in SIZE.items():
        en = 'A %s %s force will join you. %s' % (size, fac, TAILS[TAIL_OF[fac][size]])
        zh = '一支%s的%s部队将加入你。%s' % (szn, zn, TAIL[TAILS[TAIL_OF[fac][size]]])
        PAIRS.append((en, zh))
    for d, dzn in DIFF.items():
        for color in ('75dd75', 'f25e1c', 'ffd965'):
            en = '%s: <color=#%s>%s</color>' % (fac, color, d)
            zh = '%s：<color=#%s>%s</color>' % (zn, color, dzn)
            PAIRS.append((en, zh))

BEACON_TAIL = 'Hacking it may bring their forces into the galaxy, but we should be ready to face additional enemies in response.'
BEACON_TAIL_ZH = '入侵它可能会把他们的部队带入银河，但我们要做好准备应对随之而来的更多敌人。'
for fac, zn in [('Dark Spire Svikari', '黑暗尖塔斯维卡里'), ('Malware', '恶意软件'),
                ('Nanocaust', '纳米灾变'), ('Neinzul Custodians', '奈因祖尔守护者'),
                ('Renegade Spire', '叛变尖塔'), ('Templar Without Necromancer', '无死灵法师的圣殿骑士')]:
    PAIRS.append(("This beacon appears to be connected to the '%s'. %s" % (fac, BEACON_TAIL),
                  '这座信标似乎与“%s”相连。%s' % (zn, BEACON_TAIL_ZH)))

for en, zh in [
    ('Dark Spire Svikari Beacon', '黑暗尖塔斯维卡里信标'),
    ('Malware Beacon', '恶意软件信标'),
    ('Nanocaust Balanced Beacon', '纳米灾变平衡信标'),
    ('Neinzul Custodians Beacon', '奈因祖尔守护者信标'),
    ('Renegade Spire Beacon', '叛变尖塔信标'),
    ('Templar Beacon', '圣殿骑士信标'),
    ('Custodians BEAC', '守护者信标'),
    ('Nano Balanced', '纳米平衡'),
    ('Renegade Spire', '叛变尖塔'),
    ('A focused hostile faction pool for the higher-cost Balanced Beacon options.', '用于高成本平衡信标选项的集中敌对派系池。'),
    ('The hostile faction pool used by Balanced Beacons, including Renegade Spire.', '平衡信标使用的敌对派系池，包含叛变尖塔。'),
    ('Dread Concord', '恐惧协约'),
    ('Dread Empires', '恐惧帝国'),
    ('At the beginning of the game, metal will be a big constraint for you. Start by upgrading economy technology, and building an additional metal generator. Try building a Minor Neinzul Stronghold on a nearby system for more metal generators, then use a planetary drill on a high-orichalcum planet. Defend these planets with your moon.',
     '游戏初期，金属会成为你的主要瓶颈。先升级经济科技，并额外建造一座金属发电机。试着在附近星系建造一座小型奈因祖尔要塞以获得更多金属发电机，然后在富含奥利哈钢的星球上使用行星钻机。用你的卫星防守这些星球。'),
    ('{FactionColor}Dyson Sidekick</color>: Getting Started', '{FactionColor}戴森伙伴</color>：新手入门'),
]:
    PAIRS.append((en, zh))


def esc(s):
    return s.replace('\\', '\\\\').replace('\n', '\\n').replace('\r', '\\r').replace('\t', '\\t')


def main():
    rows = [l.rstrip('\n') for l in io.open(TM, encoding='utf-8') if l.strip() and not l.startswith('#')]
    have = set(r.split('\t')[0].replace('\\\\', '\\') for r in rows)
    add = []
    for en, zh in PAIRS:
        if esc(en) in have or en in have:
            continue
        add.append('%s\t%s\tmanual:%s' % (esc(en), esc(zh), '6015gap'))
    if add:
        with io.open(TM, 'a', encoding='utf-8', newline='\n') as f:
            for line in add:
                f.write(line + '\n')
    print('补入 %d 条（清单 %d 条）' % (len(add), len(PAIRS)))


if __name__ == '__main__':
    main()
