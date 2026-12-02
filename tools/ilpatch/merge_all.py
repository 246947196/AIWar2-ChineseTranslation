import json, os, sys, shutil, glob, re

DLL = sys.argv[1] if len(sys.argv) > 1 else "ArcenAIW2Core"
FORCE = "--force" in sys.argv
HERE = os.path.dirname(os.path.abspath(__file__))
# Adjust for working directory
if not os.path.exists(os.path.join(HERE, "tools/ilpatch")):
    HERE = os.getcwd()

SKELETON = os.path.join(HERE, "tools/ilpatch", f"{DLL}.extract.json")
OUTPUT = os.path.join(HERE, "tools/ilpatch", f"{DLL}.merged.json")
# 参与代码比较的字面量：宁可不翻，也不能让中文进 DLL。
PROTECT_FILE = os.path.join(HERE, "tools/ilpatch", "dll_key_strings.txt")
XML_KEY_FILE = os.path.join(HERE, "tools/ilpatch", "xml_key_strings.txt")

with open(SKELETON, "r", encoding="utf-8") as f:
    skeleton = json.load(f)

# Extract translations from all part files
part_files = sorted(glob.glob(os.path.join(HERE, "tools/ilpatch", f"{DLL}.part*.json")))
translations = {}
for pf in part_files:
    with open(pf, "r", encoding="utf-8") as f:
        content = f.read()
    pattern = re.compile(r'^\s*"((?:[^"\\]|\\.)*)"\s*:\s*"((?:[^"\\]|\\.)*)"\s*,?\s*$', re.MULTILINE)
    for m in pattern.finditer(content):
        key = m.group(1)
        val = m.group(2)
        while '\\\\' in key:
            key = key.replace('\\\\', '\\')
        key = key.replace('\\n', '\n').replace('\\t', '\t').replace('\\r', '\r')
        if val.strip():
            while '\\\\' in val:
                val = val.replace('\\\\', '\\')
            val = val.replace('\\n', '\n').replace('\\t', '\t').replace('\\r', '\r')
            translations[key] = val

injected = 0
for key, val in translations.items():
    if key in skeleton:
        skeleton[key] = val
        injected += 1
    else:
        print("Warning: key not found in skeleton: " + repr(key[:60]))

# 安全闸：分片里有译文却一条都对不上骨架，说明骨架过期了。
# 此时若继续写盘，merged.json 会被清成一堆空值（翻译全丢），必须中止。
if translations and injected == 0:
    print()
    print("*** ERROR: 分片里 %d 条译文，没有一条能对上 skeleton（注入 0 条）***" % len(translations))
    print("*** 说明 %s.extract.json 已过期（不是从当前 DLL 抽取的）。***" % DLL)
    print("*** 先重新抽取骨架再合并：***")
    print("***   tools/ilpatch/bin/ilpatch.exe extract <当前DLL> tools/ilpatch/%s.extract.json ***" % DLL)
    print("*** 已中止，merged.json 未被修改。***")
    sys.exit(1)

# Regression check
OLD_MERGED = OUTPUT + ".bak"
if os.path.exists(OLD_MERGED):
    with open(OLD_MERGED, "r", encoding="utf-8") as f:
        old = json.load(f)
    new_translated = [k for k, v in skeleton.items() if v.strip()]
    old_translated = set(k for k, v in old.items() if v.strip())
    lost = old_translated - set(new_translated)
    old_keys = set(old.keys())
    new_keys = set(skeleton.keys())
    overlap = len(old_keys & new_keys) / max(len(old_keys), len(new_keys)) if old_keys else 1.0
    version_changed = overlap < 0.9
    if lost:
        print(f"\n*** REGRESSION [{DLL}]: {len(lost)} previously translated keys went empty! ***")
        for k in sorted(lost)[:10]:
            print(f"  LOST: {k[:60]}")
        if version_changed:
            print("  -> Skeleton changed (game version update), continuing.")
        elif FORCE:
            print("  -> FORCE mode: recovering lost keys from .bak and continuing.")
            for k in lost:
                if k in old and old[k] and old[k].strip():
                    skeleton[k] = old[k]
                    print(f"  RECOVERED: {k[:60]}")
        else:
            print("  -> Skeleton unchanged. Use --force to recover from .bak and continue.")
            sys.exit(1)

# 安全闸：代码里参与 == / != / Equals / switch 比较的字面量必须保持英文。
# 这些值一旦翻成中文，XML 里仍是英文的枚举值就会和 DLL 里的比较失配，逻辑直接错。
protected = set()
for protect_file in (PROTECT_FILE, XML_KEY_FILE):
    if not os.path.exists(protect_file):
        continue
    with open(protect_file, "r", encoding="utf-8") as f:
        for line in f:
            line = line.rstrip("\n")
            if line and not line.startswith("#"):
                protected.add(line)
forced = 0
for k in list(skeleton.keys()):
    if k in protected and skeleton[k].strip():
        skeleton[k] = ""
        forced += 1
if forced:
    print(f"[{DLL}] 安全闸：{forced} 条参与代码比较的字面量已强制保留英文")

# Write
with open(OUTPUT, "w", encoding="utf-8") as f:
    json.dump(skeleton, f, ensure_ascii=False, indent=2)
shutil.copy2(OUTPUT, OLD_MERGED)

total = len(skeleton)
translated = sum(1 for v in skeleton.values() if v.strip())
print(f"\n[{DLL}] Total: {total}, Translated: {translated}, Remaining: {total - translated}")
print(f"Output: {OUTPUT}")
