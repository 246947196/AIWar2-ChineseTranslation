# 导出 DLL 中每条 ldstr 字面量及其所属 类型::方法 与 IL 偏移，用于人工判定上下文
# 用法: .\tools\dump_literals_ctx.ps1 -Dll <dll路径> -Out <tsv输出>
param(
    [Parameter(Mandatory=$true)][string]$Dll,
    [Parameter(Mandatory=$true)][string]$Out
)

$ErrorActionPreference = "Stop"
Add-Type -Path (Join-Path $PSScriptRoot 'ilpatch\bin\Release\net8.0\dnlib.dll') -ErrorAction SilentlyContinue
$dn = [Reflection.Assembly]::LoadFrom((Join-Path $PSScriptRoot 'ilpatch\bin\Release\net8.0\dnlib.dll'))

$mod = [dnlib.DotNet.ModuleDefMD]::Load([IO.Path]::GetFullPath($Dll))
$sb = [System.Text.StringBuilder]::new()
[void]$sb.AppendLine("asm`tmethod`toffset`tliteral")

$types = [System.Collections.Generic.List[object]]::new()
function Add-Types($td) {
    $types.Add($td)
    foreach ($n in $td.NestedTypes) { Add-Types $n }
}
foreach ($td in $mod.GetTypes()) { Add-Types $td }

foreach ($td in $types) {
    foreach ($m in $td.Methods) {
        if (-not $m.HasBody) { continue }
        $ins = $m.Body.Instructions
        for ($i = 0; $i -lt $ins.Count; $i++) {
            $op = $ins[$i]
            if ($op.OpCode.Code.ToString() -ne "LDSTR") { continue }
            $lit = [string]$op.Operand
            # 转义：反斜杠、制表符、回车、换行
            $lit = $lit.Replace('\', '\\').Replace("`t", '\t').Replace("`r", '\r').Replace("`n", '\n')
            $off = if ($op.Offset -ne $null) { $op.Offset.ToString('X4') } else { "?" }
            [void]$sb.AppendLine(($mod.Assembly.Name.String + "`t" + $td.FullName + "::" + $m.Name.String + "`t" + $off + "`t" + $lit))
        }
    }
}

[IO.File]::WriteAllText($Out, $sb.ToString(), (New-Object System.Text.UTF8Encoding($false)))
Write-Output ("written: " + $Out + " lines=" + (($sb.ToString() -split "`n").Count))
