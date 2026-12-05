$ErrorActionPreference = "Stop"
Add-Type -Path "C:\Users\Administrator\.nuget\packages\dnlib\3.5.0\lib\net35\dnlib.dll"
$dll = "D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\DLLBin\AIWarExternalCode.dll"
$asm = [dnlib.DotNet.ModuleDefMD]::Load($dll)
$fams = @("GetHunterFleetStateForDisplay","GetWardenFleetStateForDisplay","GetMarauderStateForDisplay","GetZenithArchitraveStateForDisplay")
$out = New-Object System.Collections.Generic.List[string]
foreach ($t in $asm.GetTypes()) {
  foreach ($m in $t.Methods) {
    if ($fams -notcontains $m.Name) { continue }
    $out.Add("===== $($t.FullName)::$($m.Name)")
    if (-not $m.HasBody) { continue }
    foreach ($ins in $m.Body.Instructions) {
      if ($ins.OpCode.Code.ToString() -eq "Ldstr") {
        $s = [string]$ins.Operand
        $esc = $s.Replace("\", "\\").Replace("`r", "\r").Replace("`n", "\n").Replace("`t", "\t")
        $out.Add(("  {0:X4}  {1}" -f $ins.Offset, $esc))
      }
    }
  }
}
$out -join "`n" | Out-File -Encoding UTF8 "D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\audit\_dump\p6012\state_now.txt"
Write-Output ("lines=" + $out.Count)
