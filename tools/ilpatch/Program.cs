using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using dnlib.DotNet;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Writer;

// AI War 2 IL-level localization tool.
//
// Modes:
//   inspect    <dll> [contains]   dump unique Ldstr strings (optionally filtered)
//   extract    <dll> <out.json>   dump translatable Ldstr as {"text":""} skeleton
//   dump-ldstr <dll> <out.json>   dump ALL unique Ldstr as ["str1","str2",...] (unfiltered)
//   patch      <dll> <dict.json>  replace Ldstr via dictionary, write in place (with .bak)
//   patch-code <dll> <spec.json>  method-scoped code patches (DisplayName->InternalName field
//                                 swap / single-occurrence Ldstr swap), write in place

class Program
{
    static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.WriteLine("Usage:\n  ilpatch inspect <dll> [contains]\n  ilpatch extract <dll> <out.json>\n  ilpatch dump-ldstr <dll> <out.json>\n  ilpatch patch <dll> <dict.json> [--dry]");
            return 1;
        }

        var mode = args[0].ToLowerInvariant();
        try
        {
            switch (mode)
            {
                case "inspect": return Inspect(args);
                case "extract": return Extract(args);
                case "dump-ldstr": return DumpLdstr(args);
                case "patch": return Patch(args);
                case "patch-code": return PatchCode(args);
                default:
                    Console.WriteLine($"Unknown mode: {mode}");
                    return 1;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("ERROR: " + ex.Message);
            return 2;
        }
    }

    static IEnumerable<TypeDef> AllTypes(ModuleDefMD module)
    {
        var list = new List<TypeDef>();
        foreach (var t in module.Types) AddTypeRecursive(t, list);
        return list;
    }

    static void AddTypeRecursive(TypeDef t, List<TypeDef> list)
    {
        list.Add(t);
        foreach (var nt in t.NestedTypes) AddTypeRecursive(nt, list);
    }

    static IEnumerable<string> UniqueLdstrs(ModuleDefMD module)
    {
        var seen = new HashSet<string>();
        foreach (var type in AllTypes(module))
            foreach (var method in type.Methods)
            {
                if (method.Body == null) continue;
                foreach (var instr in method.Body.Instructions)
                    if (instr.OpCode == OpCodes.Ldstr && instr.Operand is string s && seen.Add(s))
                        yield return s;
            }
    }

    static int Inspect(string[] args)
    {
        if (args.Length < 2) { Console.WriteLine("need dll"); return 1; }
        var dll = args[1];
        var filter = args.Length > 2 ? args[2] : null;
        using var module = ModuleDefMD.Load(dll);
        int total = 0, shown = 0;
        foreach (var s in UniqueLdstrs(module))
        {
            total++;
            if (filter == null || s.Contains(filter, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(s);
                shown++;
            }
        }
        Console.Error.WriteLine($"[inspect] {Path.GetFileName(dll)}: {total} unique, {shown} shown");
        return 0;
    }

    static int Extract(string[] args)
    {
        if (args.Length < 3) { Console.WriteLine("need dll + out.json"); return 1; }
        using var module = ModuleDefMD.Load(args[1]);
        var dict = new Dictionary<string, string>();
        foreach (var s in UniqueLdstrs(module))
            if (LooksTranslatable(s))
                dict[s] = "";
        File.WriteAllText(args[2], JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        Console.Error.WriteLine($"[extract] wrote {dict.Count} entries to {args[2]}");
        return 0;
    }

    static int DumpLdstr(string[] args)
    {
        if (args.Length < 3) { Console.WriteLine("need dll + out.json"); return 1; }
        using var module = ModuleDefMD.Load(args[1]);
        var list = new List<string>();
        foreach (var s in UniqueLdstrs(module))
            list.Add(s);
        var opts = new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        File.WriteAllText(args[2], JsonSerializer.Serialize(list, opts));
        Console.Error.WriteLine($"[dump-ldstr] wrote {list.Count} entries to {args[2]}");
        return 0;
    }

    static int Patch(string[] args)
    {
        if (args.Length < 3) { Console.WriteLine("need dll + dict.json"); return 1; }
        var dll = args[1];
        var dictPath = args[2];
        var dry = args.Any(a => a == "--dry");

        if (!File.Exists(dll)) { Console.Error.WriteLine($"dll not found: {dll}"); return 2; }
        if (!File.Exists(dictPath)) { Console.Error.WriteLine($"dict not found: {dictPath}"); return 2; }

        var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(dictPath));
        if (dict == null) { Console.Error.WriteLine("dict parse failed"); return 2; }

        using var module = ModuleDefMD.Load(dll);

        int replaced = 0, skipped = 0;
        var skippedList = new List<string>();
        foreach (var type in AllTypes(module))
            foreach (var method in type.Methods)
            {
                if (method.Body == null) continue;
                foreach (var instr in method.Body.Instructions)
                {
                    if (instr.OpCode != OpCodes.Ldstr || instr.Operand is not string original) continue;
                    if (dict.TryGetValue(original, out var zh) && !string.IsNullOrEmpty(zh))
                    {
                        instr.Operand = zh;
                        replaced++;
                    }
                    else
                    {
                        skipped++;
                        if (skippedList.Count < 50) skippedList.Add(original);
                    }
                }
            }

        if (dry)
        {
            Console.Error.WriteLine($"[dry] {Path.GetFileName(dll)}: would replace {replaced}, skip {skipped}");
            return 0;
        }

        // backup
        var bak = dll + ".bak";
        if (!File.Exists(bak)) File.Copy(dll, bak, false);

        var opts = new ModuleWriterOptions(module);
        opts.MetadataOptions.Flags |= MetadataFlags.KeepOldMaxStack;
        var outPath = dll + ".patched.tmp";
        module.Write(outPath, opts);

        // round-trip verify
        using (var verify = ModuleDefMD.Load(outPath))
        {
            if (verify.Types.Count == 0) throw new Exception("written module failed to reload");
            // Count ldstr in the written module to detect dropped entries
            int writtenLdstr = 0;
            foreach (var type in AllTypes(verify))
                foreach (var method in type.Methods)
                {
                    if (method.Body == null) continue;
                    foreach (var instr in method.Body.Instructions)
                    {
                        if (instr.OpCode == OpCodes.Ldstr) writtenLdstr++;
                    }
                }
            // Original ldstr count = replaced + skipped (from the patching loop above)
            int originalLdstr = replaced + skipped;
            int dropped = originalLdstr - writtenLdstr;
            Console.Error.WriteLine($"[patch] ldstr count: original={originalLdstr} (replaced={replaced}, skipped={skipped}), written={writtenLdstr}, dropped={dropped}");
            if (dropped > 0)
            {
                Console.Error.WriteLine($"[patch] WARNING: dnlib writer dropped {dropped} ldstr entries! (original {originalLdstr}, written {writtenLdstr})");
                Console.Error.WriteLine("[patch] This is a dnlib metadata writer bug. Affected translations will not take effect.");
            }
        }

        bool overwrote = false;
        try
        {
            // Write to a temp file first, then copy over the target. File.Move's
            // replace-delete can be blocked by file watchers (explorer/steam); Copy
            // overwrites the contents without requiring exclusive delete rights.
            File.Copy(outPath, dll, true);
            overwrote = true;
        }
        catch (IOException)
        {
            FallbackSideBySide(outPath, dll);
        }
        catch (UnauthorizedAccessException)
        {
            FallbackSideBySide(outPath, dll);
        }
        finally
        {
            if (File.Exists(outPath)) File.Delete(outPath);
        }

        if (overwrote)
            Console.Error.WriteLine($"[patch] {Path.GetFileName(dll)}: replaced {replaced}, skipped {skipped}");
        if (skippedList.Count > 0)
            Console.Error.WriteLine("[patch] sample skipped (no dict entry):\n  " + string.Join("\n  ", skippedList));
        return 0;
    }

    // ---------------------------------------------------------------------------------
    // patch-code: 方法作用域的代码补丁。
    //
    // 背景：外部代码 DLL 现在都是「当前版本原版 DLL + ldstr 译文」，而原版有几处用
    // DisplayName（会被汉化的 display_name）做**逻辑比较**，汉化后比较必然失败
    // （典型：Dark Zenith 终端 ConversionList 为空 → 崩溃）。ldstr 补丁只能改字符串，
    // 改不了字段读取，所以这里按方法精确改指令：
    //   displayToInternal  把方法体内所有 ldfld ...::DisplayName 换成 ...::InternalName，
    //                      并把紧跟着的等值比较改写成前缀匹配（match=prefix，默认）：
    //                        ldstr/ldarg "Build Harvester"; call String::op_Equality
    //                     →  callvirt String::StartsWith
    //                      为什么必须前缀：DZ 转换表按阵营分文件，同一件事在变体表里叫
    //                      "Build Harvester (aiallied)" / "(human)" / "(player)" / "(minorfaction)"，
    //                      而英文 display_name 五份完全一样 —— 原版靠 DisplayName 等值一次命中
    //                      所有变体；换 InternalName 后必须用前缀才等价。
    //                      match=equal 时只换字段、保留等值比较。
    //   ldstr              把方法体内第 N 次出现的某个 ldstr 换成另一串
    //                      （用于「同一个字面量既当比较键又当显示文本」的情况：
    //                        只改显示那一条指令，比较那条保持英文）
    // spec 格式见 tools/ilpatch/<asm>.ilcode.json。
    // ---------------------------------------------------------------------------------
    internal class CodeSpec
    {
        public List<FieldSwap>? DisplayToInternal { get; set; }
        public List<LiteralSwap>? Ldstr { get; set; }
    }

    internal class FieldSwap
    {
        public string Type { get; set; } = "";
        public string Method { get; set; } = "";
        public int Expect { get; set; }
        public string Match { get; set; } = "prefix";   // prefix | equal
    }

    internal class LiteralSwap
    {
        public string Type { get; set; } = "";
        public string Method { get; set; } = "";
        public string From { get; set; } = "";
        public string To { get; set; } = "";
        public int Occurrence { get; set; } = 1;   // 1-based；0 = 全部
    }

    static List<MethodDef> FindMethods(ModuleDefMD module, string typeName, string methodName)
    {
        var found = new List<MethodDef>();
        foreach (var t in AllTypes(module))
        {
            if (t.Name != typeName)
                continue;
            foreach (var m in t.Methods)
                if (m.Name == methodName && m.Body != null)
                    found.Add(m);
        }
        if (found.Count == 0)
            throw new Exception($"type/method not found: {typeName}::{methodName}");
        return found;
    }

    static IField FieldRefFor(ModuleDef module, IField orig, string targetName)
    {
        var declType = orig.DeclaringType;
        foreach (var mr in module.GetMemberRefs())
        {
            if (mr.FieldSig != null && mr.Name == targetName && mr.Class == declType)
                return mr;
        }
        return new MemberRefUser(module, targetName, new FieldSig(orig.FieldSig.Type), declType);
    }

    /// <summary>instance bool System.String::StartsWith(string)，用本模块自己的 corlib 引用拼出来。</summary>
    static IMethod StartsWithRef(ModuleDef module)
    {
        foreach (var mr in module.GetMemberRefs())
        {
            if (mr.MethodSig != null && mr.Name == "StartsWith"
                && mr.MethodSig.Params.Count == 1 && mr.MethodSig.HasThis)
                return mr;
        }
        var strRef = module.CorLibTypes.String.ToTypeDefOrRef();
        var sig = MethodSig.CreateInstance(module.CorLibTypes.Boolean, module.CorLibTypes.String);
        return new MemberRefUser(module, "StartsWith", sig, strRef);
    }

    static int PatchCode(string[] args)
    {
        if (args.Length < 3) { Console.WriteLine("need dll + spec.json"); return 1; }
        var dll = args[1];
        var specPath = args[2];
        var dry = args.Any(a => a == "--dry");

        if (!File.Exists(dll)) { Console.Error.WriteLine($"dll not found: {dll}"); return 2; }
        if (!File.Exists(specPath)) { Console.Error.WriteLine($"spec not found: {specPath}"); return 2; }

        var json = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };
        var spec = JsonSerializer.Deserialize<CodeSpec>(File.ReadAllText(specPath), json);
        if (spec == null) { Console.Error.WriteLine("spec parse failed"); return 2; }

        using var module = ModuleDefMD.Load(dll);

        int fields = 0, literals = 0;
        if (spec.DisplayToInternal != null)
        {
            foreach (var s in spec.DisplayToInternal)
            {
                var prefix = !string.Equals(s.Match, "equal", StringComparison.OrdinalIgnoreCase);
                int n = 0;
                foreach (var m in FindMethods(module, s.Type, s.Method))
                {
                    var instrs = m.Body.Instructions;
                    for (int i = 0; i < instrs.Count; i++)
                    {
                        var instr = instrs[i];
                        if (instr.OpCode != OpCodes.Ldfld) continue;
                        if (instr.Operand is not IField f) continue;
                        if (f.Name != "DisplayName") continue;

                        // 先找配对比较再改字段，配对不上就整条失败（不半改）
                        int eq = -1;
                        if (prefix)
                        {
                            for (int j = i + 1; j <= i + 2 && j < instrs.Count; j++)
                            {
                                if (instrs[j].OpCode != OpCodes.Call) continue;
                                if (instrs[j].Operand is not IMethod im) continue;
                                if (im.Name != "op_Equality") continue;
                                if (im.MethodSig == null || im.MethodSig.Params.Count != 2) continue;
                                eq = j;
                                break;
                            }
                            if (eq < 0)
                                throw new Exception($"{s.Type}::{s.Method}: DisplayName read at IL_{instr.Offset:X4} has no paired op_Equality — refuse to half-patch");
                            instrs[eq].OpCode = OpCodes.Callvirt;
                            instrs[eq].Operand = StartsWithRef(module);
                        }
                        instr.Operand = FieldRefFor(module, f, "InternalName");
                        n++;
                    }
                }
                if (s.Expect > 0 && n != s.Expect)
                    throw new Exception($"{s.Type}::{s.Method}: expected {s.Expect} DisplayName reads, found {n} (game version changed? re-audit the spec)");
                if (n == 0)
                    throw new Exception($"{s.Type}::{s.Method}: no DisplayName read found");
                fields += n;
                Console.Error.WriteLine($"[patch-code] {s.Type}::{s.Method}: {n} x DisplayName -> InternalName ({(prefix ? "prefix StartsWith" : "equal")})");
            }
        }
        if (spec.Ldstr != null)
        {
            foreach (var s in spec.Ldstr)
            {
                int n = 0; bool done = false;
                foreach (var m in FindMethods(module, s.Type, s.Method))
                    foreach (var instr in m.Body.Instructions)
                    {
                        if (instr.OpCode != OpCodes.Ldstr || instr.Operand is not string cur) continue;
                        if (cur != s.From) continue;
                        n++;
                        if (s.Occurrence == 0 || n == s.Occurrence)
                        {
                            instr.Operand = s.To;
                            done = true;
                            literals++;
                        }
                    }
                if (!done)
                    throw new Exception($"{s.Type}::{s.Method}: literal '{s.From}' occurrence {s.Occurrence} not found (found {n})");
                Console.Error.WriteLine($"[patch-code] {s.Type}::{s.Method}: '{s.From}' #{s.Occurrence} -> '{s.To}' (found {n})");
            }
        }

        if (dry)
        {
            Console.Error.WriteLine($"[dry] would patch {fields} field reads, {literals} literals");
            return 0;
        }

        var opts = new ModuleWriterOptions(module);
        opts.MetadataOptions.Flags |= MetadataFlags.KeepOldMaxStack;
        var outPath = dll + ".ilcode.tmp";
        module.Write(outPath, opts);

        // 回读校验：确认改动真的落盘
        using (var verify = ModuleDefMD.Load(outPath))
        {
            int stillDisplay = 0;
            if (spec.DisplayToInternal != null)
                foreach (var s in spec.DisplayToInternal)
                    foreach (var m in FindMethods(verify, s.Type, s.Method))
                    {
                        int startsWith = 0;
                        foreach (var instr in m.Body.Instructions)
                        {
                            if (instr.OpCode == OpCodes.Ldfld && instr.Operand is IField f && f.Name == "DisplayName")
                                stillDisplay++;
                            if (instr.OpCode == OpCodes.Callvirt && instr.Operand is IMethod im && im.Name == "StartsWith")
                                startsWith++;
                        }
                        if (!string.Equals(s.Match, "equal", StringComparison.OrdinalIgnoreCase)
                            && s.Expect > 0 && startsWith != s.Expect)
                            throw new Exception($"round-trip verify failed: {s.Type}::{s.Method} has {startsWith} StartsWith calls, expected {s.Expect}");
                    }
            if (spec.Ldstr != null)
                foreach (var s in spec.Ldstr)
                    foreach (var m in FindMethods(verify, s.Type, s.Method))
                        foreach (var instr in m.Body.Instructions)
                            if (instr.OpCode == OpCodes.Ldstr && instr.Operand is string cur && cur == s.From && s.Occurrence == 0)
                                stillDisplay++;
            if (stillDisplay > 0)
                throw new Exception($"round-trip verify failed: {stillDisplay} expected replacements missing in written module");
        }

        try
        {
            File.Copy(outPath, dll, true);
        }
        catch (IOException)
        {
            FallbackSideBySide(outPath, dll);
        }
        catch (UnauthorizedAccessException)
        {
            FallbackSideBySide(outPath, dll);
        }
        finally
        {
            if (File.Exists(outPath)) File.Delete(outPath);
        }

        Console.Error.WriteLine($"[patch-code] {Path.GetFileName(dll)}: {fields} field reads, {literals} literals patched");
        return 0;
    }

    static void FallbackSideBySide(string outPath, string dll)
    {
        var side = Path.ChangeExtension(dll, "new.dll");
        File.Move(outPath, side, true);
        Console.Error.WriteLine($"[patch] target locked; wrote side-by-side: {side}");
        Console.Error.WriteLine($"[patch] close the program holding it, then replace {Path.GetFileName(dll)} with {Path.GetFileName(side)}");
    }

    // Heuristic: keep only player-visible text, skip debug/log/identifier strings.
    static bool LooksTranslatable(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return false;
        var t = s.Trim();
        if (t.Length < 3) return false;
        if (!t.Any(char.IsLetter)) return false;                       // must contain letters
        if (t.Length <= 2) return false;

        // skip pure debug / log markers
        if (t.Contains("debugStage") || t.Contains("debugCode")) return false;
        if (t.StartsWith("START ") || t.StartsWith("FINISH ")) return false;
        if (t.Contains("Inner Error") || t.Contains(" exception") || t.Contains("Exception")) return false;
        if (t.Contains("error at ") || t.Contains("Hit error") || t.Contains("ERROR:")) return false;

        // skip all-caps identifier-like tokens (no lowercase, has underscores)
        if (t.Contains("_") && !t.Any(char.IsLower)) return false;

        // skip format-only strings (just {0}, {1}, etc.)
        if (System.Text.RegularExpressions.Regex.IsMatch(t, @"^\{\w+\}$")) return false;

        // require at least one space OR sentence punctuation OR it's a clear phrase
        bool looksLikePhrase = t.Contains(' ') || t.Contains('.') || t.Contains(':') ||
                               t.Contains('?') || t.Contains('!') || t.Contains(',') ||
                               t.Contains('\'') || t.Contains('(');
        return looksLikePhrase;
    }
}
