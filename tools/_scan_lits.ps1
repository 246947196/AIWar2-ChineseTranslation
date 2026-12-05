param(
    [string]$Pattern = "Total",
    [string]$Dll = "D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\DLLBin\AIWarExternalCode.dll",
    [string]$OutPath = "D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\audit\_dump\p6012\scan.txt"
)
$ErrorActionPreference = "Stop"
Add-Type -Path "C:\Users\Administrator\.nuget\packages\dnlib\3.5.0\lib\net35\dnlib.dll"
$asm = [dnlib.DotNet.ModuleDefMD]::Load($Dll)
$rx = [regex]$Pattern
$lines = New-Object 'System.Collections.Generic.List[string]'
foreach ($t in $asm.GetTypes()) {
  foreach ($m in $t.Methods) {
    if (-not $m.HasBody) { continue }
    $printed = $false
    foreach ($ins in $m.Body.Instructions) {
      if ($ins.OpCode.Code.ToString() -ne "Ldstr") { continue }
      $s = [string]$ins.Operand
      if (-not $rx.IsMatch($s)) { continue }
      if (-not $printed) { $lines.Add("===== $($t.FullName)::$($m.Name)"); $printed = $true }
      $esc = $s.Replace("\", "\\").Replace("`r", "\r").Replace("`n", "\n").Replace("`t", "\t")
      $lines.Add(("  {0:X4}  {1}" -f $ins.Offset, $esc))
    }
  }
}
$lines -join "`n" | Out-File -Encoding UTF8 $OutPath
Write-Output ("matches=" + $lines.Count)
