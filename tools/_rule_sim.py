# -*- coding: utf-8 -*-
"""离线模拟：按 ctx 的 IL 顺序取出目标方法里的字面量，套用插件里的 LitRule，
打印"改前 → 改后"以及拼接预览，确认规则没有打偏。"""
import io, json, os, re

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')
CTX = os.path.join(DUMP, 'AIWarExternalCode.ctx.tsv')
DICT = os.path.join(PROJECT, 'tools', 'ilpatch', '_AIWarExternalCode.merged.tmp.json')

RULES = {
    'Arcen.AIW2.External.EntityAttrText::Write': [
        ('Regenerate', '再生'),
        ('If none remain in the ', '若银河中无一幸存，则 '),
        ('若在 ', '若银河中无一幸存，则 '),
        ('Galaxy ', ''),
        ('银河 ', ''),
        ('If the last ', '若银河中最后 '),
        ('若最后 ', '若银河中最后 '),
        (' in the ', ' 个', 0, 'If the last '),
        (' 在全', ' 个', 0, '若最后 '),
        ('are destroyed ', '被摧毁，'),
        ('被摧毁时， ', '被摧毁，'),
        ('1 of ', '共 '),
        ('1/', '共 '),
        (' ship lines', ' 条舰船线中的 1 条'),
        (' 单位线路', ' 条舰船线中的 1 条'),
    ],
    'Arcen.AIW2.External.SystemText::Write': [
        ('Enabled', '已启用'), ('Disabled', '已禁用'),
        (' due to being in ', '，处于 '), ('（处于 ', '，处于 '),
        (' due to not being in ', '，不在 '), (' 因为不在 ', '，不在 '),
    ],
    'Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo::WriteSystemInfo': [
        ('Enabled', '已启用'), ('Disabled', '已禁用'),
        (' due to being in ', '，处于 '), ('（处于 ', '，处于 '),
        (' due to not being in ', '，不在 '), (' 因为不在 ', '，不在 '),
        ('</color> targets with ', '</color> 个目标各受 '),
        ('</color> 个目标，附带', '</color> 个目标各受 '),
        ('damage', '伤害'),
    ],
    'Arcen.AIW2.External.Window_InGameHoverEntityInfo::_WriteSystemInfo': [
        ('</color> targets with ', '</color> 个目标各受 '),
        ('</color> 个目标，附带', '</color> 个目标各受 '),
        ('damage', '伤害'),
    ],
    'Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo::_GetTextForEntity': [
        (' is', ''), (' are', ''), (' required', ''), (' 所需', ''),
    ],
}

FOCO = {
    'Arcen.AIW2.External.EntityAttrText::Write': [(0x3286, 0x3314), (0x3818, 0x3820), (0x5EF1, 0x5EF5)],
    'Arcen.AIW2.External.SystemText::Write': None,
    'Arcen.AIW2.External.Window_PrototypeInGameHoverEntityInfo::WriteSystemInfo': None,
}


def unesc(s):
    return s.replace('\\n', '\n').replace('\\t', '\t').replace('\\\\', '\\')


def load(method):
    rows = []
    with io.open(CTX, encoding='utf-8') as f:
        next(f)
        for line in f:
            p = line.rstrip('\n').split('\t')
            if len(p) >= 4 and p[1] == method:
                rows.append((int(p[2], 16), unesc(p[3])) if False else (p[2], unesc(p[3])))
    return rows


d = json.load(io.open(DICT, encoding='utf-8'))
for method, rules in RULES.items():
    rows = load(method)
    print('\n===== %s  (%d 条字面量)' % (method, len(rows)))
    counts = {}
    prev = None
    changed = 0
    for off, en in rows:
        cur = d.get(en, en)
        seen = counts.get(cur, 0) + 1
        counts[cur] = seen
        new = cur
        for rule in rules:
            frm, to = rule[0], rule[1]
            occ = rule[2] if len(rule) > 2 else 0
            aft = rule[3] if len(rule) > 3 else None
            if frm == cur and (occ == 0 or occ == seen) and (aft is None or aft == prev):
                new = to
                break
        if new != cur:
            changed += 1
            print('  %s  %-42r -> %r' % (off, cur, new))
        else:
            if method in FOCO:
                print('  %s  %-42r    (保持)' % (off, cur)) if False else None
        prev = cur
    print('  共改写 %d 条' % changed)
