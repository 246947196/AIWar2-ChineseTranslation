# -*- coding: utf-8 -*-
"""把 dump_literals_ctx.ps1 产出的 (asm/method/offset/literal) 清单分桶去重，
供子代理逐条判定"看起来像代码、其实会显示给玩家"的字符串。

判定输入有两类信号：
  1) 字面量本身的形状（成句/碎片/单词/键名/日志）
  2) 承载它的 类型::方法 名（Display/Tooltip/Window/Menu… = UI；Debug/Trace/Log/ToString… = 调试）

桶：
  UI      —— UI 方法里出现的非日志文本：**必须逐条判定**
  MAYBE   —— 方法名中性，但字面量像人话：**必须逐条判定**
  DEBUG   —— 调试/跟踪/日志方法，或字面量本身是日志/异常：默认不翻，抽检即可
  IDENT   —— 键名/枚举标识/路径/技术串：默认不翻，抽检即可
  SKIP    —— 空串、无字母、过短符号、超长技术串

用法：python tools/audit_dll_literals.py [--asm NAME]
输出：audit/_dump/<asm>.cand.tsv
  列：bucket  literal  n_methods  methods(≤3, ; 分隔)  note
"""
import argparse
import glob
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
PROJECT = os.path.dirname(HERE)
DUMP = os.path.join(PROJECT, 'audit', '_dump')

CJK = re.compile(r'[\u4e00-\u9fff]')
ALPHA = re.compile(r'[A-Za-z]')
HUMP = re.compile(r'[a-z][A-Z]')
IDENT_ONLY = re.compile(r'^[A-Za-z_][A-Za-z0-9_.\-]*$')
PATHY = re.compile(r'([A-Za-z]:\\|\\\\|/Assets/|\.dll\b|\.pdb\b|\.png\b|\.wav\b|'
                   r'\.ogg\b|\.mp3\b|\.prefab\b|\.bundle\b|\.asset\b|\.cs\b|'
                   r'\.xml\b|\.json\b|\.txt\b|\.ttf\b|\.shader\b)')

LOG_WORDS = re.compile(
    r'(Exception|\bError\b|\bERROR\b|Warning|\bWARN|Debug|DEBUG|Assert|\bassert|'
    r'\bFail|Failed|Failed to|Unable|Cannot|Could not|Couldn\'t|Invalid|invalid|'
    r'\bTrace\b|\btrace\b|StackTrace|stack trace|\bnull\b|\bNULL\b|TID\b|Thread|thread|'
    r'Harmony|dnlib|\bIL\b|TODO|FIXME|not found|Not found|Missing|Corrupt|'
    r'debugCode|debugStage|debugDisplay|DebugCode|debug only|whoops)')

UI_METHOD = re.compile(
    r'(Display|Tooltip|GetText|GetName|DisplayName|Title|Label|Button|Header|'
    r'Sidebar|Popup|Window_|Window\b|Menu|Options|Description|GetDetails|'
    r'AppendStateForInterface|StateForDisplay|Notification|Notifier|ChatLog|'
    r'\bHUD\b|Refresh|SetText|Legend|TooltipHandler)')

# 网络/序列化/读写管道里的文本一律不当作 UI 文案
PIPE_METHOD = re.compile(
    r'(SendMessage|OnMessage|Serialize|Deserialize|Write[A-Z]|Read[A-Z]|Networking|'
    r'Packet|Steam\w*Socket|Tubes|NetSync)')

DBG_METHOD = re.compile(
    r'(Debug|\bTrace|Trace\b|Log|Diag|Dump|ToString|Assert|Console|WriteLine|'
    r'Err|Warn|Profiler|Benchmark)')

MARKUP = re.compile(r'^(</?(color|size|b|i|u|sub|sup|sprite|link|pos|line-height|'
                    r'material|font|align|indent|noparse|quarter|smallcaps|'
                    r'voffset|cspace|mspace|alpha)[=\s>/]?)$', re.I)
HEXCOLOR = re.compile(r'^[0-9a-fA-F]{6,8}$')


def humps(s):
    return len(HUMP.findall(s)) + 1


def shape(s):
    """只看字面量形状：text / frag / word / ident / log / skip"""
    if not s.strip():
        return 'skip', '空串'
    if not ALPHA.search(s):
        return 'skip', '无字母'
    if len(s) > 400:
        return 'skip', '超长技术串'
    if PATHY.search(s):
        return 'ident', '路径/文件名'
    if re.match(r'^[A-Za-z_][\w`+.]*,\s*[A-Za-z][\w.]*$', s):
        return 'ident', '程序集限定类型名'
    if '\\b(' in s or '\\b' in s or re.search(r'\[[^\]]*\|[^\]]*\]', s):
        return 'ident', '正则表达式'
    if HEXCOLOR.match(s) or MARKUP.match(s.strip()):
        return 'skip', '富文本标记/颜色码'
    if LOG_WORDS.search(s):
        return 'log', ','.join(sorted(set(w.lower() for w in LOG_WORDS.findall(s))))
    has_space = bool(re.search(r'\s', s))
    fmt = ('{' in s) or ('}' in s) or ('%s' in s) or ('%d' in s)
    if not has_space:
        if IDENT_ONLY.match(s):
            n = humps(s)
            if len(s) <= 3:
                return 'word', '极短词'
            if '_' in s or n >= 3 or (s.isupper() and len(s) >= 5) or len(s) > 24:
                return 'ident', '键名/标识(驼峰%d,长%d)' % (n, len(s))
            return 'word', '单词(驼峰%d)' % n
        if fmt or re.search(r'[:：]\s*$', s) or len(s) <= 8:
            return 'frag', '格式碎片/后缀'
        return 'word', '无空格短串'
    # 有空格
    if len(s) <= 200 and len(ALPHA.findall(s)) >= 2:
        if fmt:
            return 'frag', '含占位符的模板'
        return 'text', '成句'
    return 'skip', '超长'


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--asm', default=None)
    args = ap.parse_args()

    files = sorted(glob.glob(os.path.join(DUMP, '*.ctx.tsv')))
    if args.asm:
        files = [f for f in files if os.path.basename(f).startswith(args.asm + '.')]
    if not files:
        print('no ctx.tsv found')
        return 1

    for f in files:
        asm = os.path.basename(f)[:-len('.ctx.tsv')]
        agg = {}   # literal -> {'methods': set, 'shapes': set, 'ui': bool, 'dbg': bool, 'notes': set}
        with open(f, encoding='utf-8') as fh:
            next(fh)
            for line in fh:
                line = line.rstrip('\n')
                if not line:
                    continue
                parts = line.split('\t')
                if len(parts) < 4:
                    continue
                method, esc = parts[1], '\t'.join(parts[3:])
                lit = (esc.replace('\\n', '\n').replace('\\r', '\r')
                          .replace('\\t', '\t').replace('\\\\', '\\'))
                if CJK.search(lit):
                    continue
                sh, note = shape(lit)
                rec = agg.setdefault(lit, {'methods': [], 'shape': set(), 'ui': False,
                                           'dbg': False, 'pipe': False, 'notes': set()})
                if method not in rec['methods']:
                    rec['methods'].append(method)
                rec['shape'].add(sh)
                rec['notes'].add(note)
                if UI_METHOD.search(method):
                    rec['ui'] = True
                if DBG_METHOD.search(method):
                    rec['dbg'] = True
                if PIPE_METHOD.search(method):
                    rec['pipe'] = True

        rows = []
        for lit, rec in agg.items():
            shapes = rec['shape']
            # 命中过 UI 方法的非日志/非标识串优先
            if 'log' in shapes:
                bucket = 'DEBUG' if rec['dbg'] or 'log' in shapes else 'DEBUG'
                note = '日志/异常词'
                if rec['ui'] and not rec['dbg']:
                    bucket, note = 'UI', '日志词但出现在 UI 方法，需确认是否弹窗文案'
            elif 'ident' in shapes:
                bucket = 'IDENT'
                note = '键名/路径'
            elif 'skip' in shapes and not ({'text', 'frag', 'word'} & shapes):
                bucket = 'SKIP'
                note = '空串/无字母/富文本标记/超长'
            elif rec['dbg'] and not rec['ui']:
                bucket = 'DEBUG' if shapes & {'text', 'frag'} else 'IDENT'
                note = '调试/跟踪方法'
            elif rec['pipe'] and not rec['ui']:
                bucket = 'DEBUG'
                note = '网络/序列化管道'
            elif rec['pipe'] and rec['ui']:
                bucket = 'DEBUG'
                note = '网络管道(方法名含 UI 词，需确认)'
            elif rec['ui']:
                bucket = 'UI'
                note = 'UI 方法'
            else:
                bucket = 'MAYBE' if shapes & {'text', 'frag', 'word'} else 'IDENT'
                note = '中性方法'
            meths = rec['methods']
            rows.append((bucket, lit, len(meths), meths[:3], '|'.join(sorted(rec['notes'])), note))

        order = {'UI': 0, 'MAYBE': 1, 'DEBUG': 2, 'IDENT': 3, 'SKIP': 4}
        rows.sort(key=lambda r: (order[r[0]], r[1].lower()))
        out = os.path.join(DUMP, asm + '.cand.tsv')
        with open(out, 'w', encoding='utf-8', newline='\n') as fh:
            fh.write('bucket\tliteral\tn_methods\tmethods\tflags\tnote\n')
            for r in rows:
                lit = r[1].replace('\\', '\\\\').replace('\t', '\\t').replace('\r', '\\r').replace('\n', '\\n')
                fh.write('%s\t%s\t%d\t%s\t%s\t%s\n' % (r[0], lit, r[2], ';'.join(r[3]), r[4], r[5]))

        stat = {}
        for r in rows:
            stat[r[0]] = stat.get(r[0], 0) + 1
        print('%-36s uniq=%5d  ' % (asm, len(rows)) +
              '  '.join('%s=%d' % (k, stat[k]) for k in ('UI', 'MAYBE', 'DEBUG', 'IDENT', 'SKIP') if k in stat))
    return 0


if __name__ == '__main__':
    sys.exit(main())
