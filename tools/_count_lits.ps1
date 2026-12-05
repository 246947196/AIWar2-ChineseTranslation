param([string]$Name = "GetNecromancerAcquisitionHistory")
$ErrorActionPreference = "Stop"
Add-Type -Path "C:\Users\Administrator\.nuget\packages\dnlib\3.5.0\lib\net35\dnlib.dll"
$asm = [dnlib.DotNet.ModuleDefMD]::Load("D:\Steam\steamapps\common\AI War 2\AIWar2_ChineseTranslation\DLLBin\AIWarExternalCode.dll")
foreach ($t in $asm.GetTypes()) {
  foreach ($m in $t.Methods) {
    if ($m.Name -ne $Name) { continue }
    $n = 0
    if ($m.HasBody) { foreach ($i in $m.Body.Instructions) { if ($i.OpCode.Code.ToString() -eq "Ldstr") { $n++ } } }
    "$($t.FullName)::$Name params=$($m.MethodSig.Params.Count) ldstr=$n"
  }
}
