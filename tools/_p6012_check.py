# -*- coding: utf-8 -*-
"""校验 p6012 分片译文：原文在池、安全闸、占位符、引号、空白对齐。

用法:
  python tools/_p6012_check.py audit/_dump/p6012/zh_p1.tsv [...]
"""
import json, os, re, sys

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')
ILP = os.path.join(PROJECT, 'tools', 'ilpatch')
ASM = 'AIWarExternalCode'
PH = re.compile(r'\{(\d+)\}|%s|%d')
CJK = re.compile(r'[\u4e00-\u9fff]')
CJK_PUNCT = '：，。、；！？（）「」『』—…'


def unescape(s):
    out, i = [], 0
    while i < len(s):
        if s[i] == '\\' and i + 1 < len(s) and s[i + 1] in 'ntr\\':
            out.append({'n': '\n', 't': '\t', 'r': '\r', '\\': '\\'}[s[i + 1]])
            i += 2
            continue
        out.append(s[i])
        i += 1
    return ''.join(out)


def load_protected():
    prot = {}
    for p in (os.path.join(PROJECT, 'tools', 'key_strings.txt'),
              os.path.join(ILP, 'dll_key_strings.txt'),
              os.path.join(ILP, 'xml_key_strings.txt'),
              os.path.join(ILP, 'never_translate.txt')):
        if os.path.exists(p):
            for line in open(p, encoding='utf-8'):
                s = line.rstrip('\n')
                if s and not s.startswith('#'):
                    prot.setdefault(s, []).append(os.path.basename(p))
    allow = os.path.join(ILP, 'display_only_allow.txt')
    if os.path.exists(allow):
        for line in open(allow, encoding='utf-8'):
            s = line.rstrip('\n')
            if s and not s.startswith('#'):
                prot.pop(s, None)
    return prot


def existing():
    d = {}
    p = os.path.join(ILP, ASM + '.external.json')
    for k, v in json.load(open(p, encoding='utf-8')).items():
        if v.strip():
            d[k] = v
    for n in sorted(os.listdir(ILP)):
        if n.startswith('manual_zh') and n.endswith('.tsv'):
            for line in open(os.path.join(ILP, n), encoding='utf-8'):
                line = line.rstrip('\n')
                if not line or line.startswith('#') or '\t' not in line:
                    continue
                en, zh = line.split('\t', 1)
                en = en.replace('\\n', '\n').replace('\\t', '\t')
                if zh.strip():
                    d[en] = zh.replace('\\n', '\n').replace('\\t', '\t')
    return d


def main():
    pool = set(json.load(open(os.path.join(DUMP, ASM + '.json'), encoding='utf-8')))
    prot = load_protected()
    ex = existing()
    total = bad = 0
    for path in sys.argv[1:]:
        raw = open(path, 'rb').read()
        if raw.startswith(b'\xef\xbb\xbf'):
            print('!! BOM:', path)
        rows = 0
        for ln, line in enumerate(raw.decode('utf-8-sig').replace('\r\n', '\n').split('\n'), 1):
            if not line.strip() or line.startswith('#'):
                continue
            if '\t' not in line:
                print('!! %s:%d 无制表符' % (os.path.basename(path), ln)); bad += 1; continue
            en, zh = line.split('\t', 1)
            if not zh.strip():
                continue
            rows += 1
            total += 1
            e, z = unescape(en), unescape(zh)
            problems = []
            if e not in pool and e not in ex:
                problems.append('原文不在 ldstr 池')
            if e in prot:
                problems.append('命中安全闸 ' + ','.join(prot[e]))
            if z.strip() == e.strip():
                problems.append('译文与原文相同')
            if re.search(r'[“”]', z):
                problems.append('含中文双引号')
            if sorted(PH.findall(e)) != sorted(PH.findall(z)):
                problems.append('占位符不一致 %s -> %s' % (sorted(PH.findall(e)), sorted(PH.findall(z))))
            if e.startswith(' ') != z.startswith(' '):
                # 中文译文不需要前导空格；只有译文以 ASCII 词字符开头时才检查是否会粘连
                if z[:1].isascii() and (z[:1].isalnum() or z[:1] in '&<(#_'):
                    problems.append('前导空格不一致')
            if e.endswith('\n') != z.endswith('\n'):
                problems.append('结尾换行不一致')
            if e.startswith('\n') != z.startswith('\n'):
                problems.append('开头换行不一致')
            if not CJK.search(z) and not any(c in CJK_PUNCT for c in z):
                problems.append('译文无中文')
            if e in ex and ex[e].strip() and ex[e].strip() != z.strip():
                print('~~ %s  覆盖既有译文 %r -> %r' % (os.path.basename(path), ex[e][:26], z[:26]))
            if '\n' in zh or '\r' in zh:
                problems.append('译文含真实换行')
            if problems:
                bad += 1
                print('!! %s  原文=%r  译文=%r  -> %s' % (os.path.basename(path), e[:70], z[:70], '; '.join(problems)))
        print('-- %s: %d 条' % (os.path.basename(path), rows))
    print('合计 %d 条，问题 %d 条' % (total, bad))
    return 1 if bad else 0


if __name__ == '__main__':
    sys.exit(main())
