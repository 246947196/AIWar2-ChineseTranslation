param(
    [string]$Pattern = "",
    [string]$Dll = "D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\DLLBin\AIWarExternalCode.dll"
)
$ErrorActionPreference = "Stop"
Add-Type -Path "C:\Users\Administrator\.nuget\packages\dnlib\3.5.0\lib\net35\dnlib.dll"
$asm = [dnlib.DotNet.ModuleDefMD]::Load($Dll)
foreach ($t in $asm.GetTypes()) {
  foreach ($m in $t.Methods) {
    $full = "$($t.FullName)::$($m.Name)"
    if ($Pattern -and $full -notmatch $Pattern) { continue }
    if (-not $m.HasBody) { continue }
    $ps = @()
    foreach ($p in $m.MethodSig.Params) { $ps += $p.ToString() }
    "$full  static=$($m.IsStatic) params=$($m.MethodSig.Params.Count) ret=$($m.MethodSig.RetType)"
    if ($ps.Count -gt 0) { "    " + ($ps -join " | ") }
  }
}
