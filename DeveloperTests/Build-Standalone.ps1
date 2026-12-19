param(
 [Parameter(Mandatory=$true)][string]$UnityEditorDirectory,
 [Parameter(Mandatory=$true)][string]$DfuProjectDirectory,
 [Parameter(Mandatory=$true)][string]$HarmonyAssembly,
 [switch]$ReplaceGenerated
)
# Compile away from Unity. Only a successful compile may update the three
# project assets. A failed rebuild leaves any previous output unchanged.
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$src=Join-Path $root 'SpriteSoundFramework-main'
$relative='Assets/Game/Mods/SSF-Reverberated-1.4.3'
$destination=Join-Path $DfuProjectDirectory $relative
$names=@('SpriteSoundFramework.dll.bytes','modsettings.json','SpriteSoundFramework.dfmod.json')
foreach ($name in $names) {
 if ((Test-Path -LiteralPath (Join-Path $destination $name)) -and !$ReplaceGenerated) {
   throw "Existing asset $name. Review it before using -ReplaceGenerated."
 }
}
$compiler=Join-Path $UnityEditorDirectory 'Data/Tools/Roslyn/csc.exe'
$engine=Join-Path $UnityEditorDirectory 'Data/Managed/UnityEngine'
$api=Join-Path $UnityEditorDirectory 'Data/MonoBleedingEdge/lib/mono/4.7.1-api'
$ref=[Reflection.AssemblyName]::GetAssemblyName($HarmonyAssembly)
if ($ref.Name -cne '0Harmony' -or $ref.Version.ToString() -ne '2.4.2.0') {throw 'Use a Harmony 2.4.2.0 reference (Lib.Harmony 2.4.2, net472).'}
$scratch=Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $scratch | Out-Null
$assembly=Join-Path $scratch $names[0]
try {
$argsList=@('/nologo','/target:library','/optimize+','/nowarn:0436',"/out:$assembly")
foreach ($f in Get-ChildItem -LiteralPath $engine -Filter 'UnityEngine*.dll') {$argsList+="/reference:$($f.FullName)"}
foreach ($name in @('mscorlib','System','System.Core')) {$argsList+="/reference:$api/$name.dll"}
foreach ($name in @('Assembly-CSharp','Assembly-CSharp-firstpass')) {$argsList+="/reference:$DfuProjectDirectory/Library/ScriptAssemblies/$name.dll"}
$argsList+="/reference:$HarmonyAssembly"
foreach ($f in Get-ChildItem -LiteralPath $src -Filter '*.cs') {$argsList+=$f.FullName}
& $compiler @argsList
if ($LASTEXITCODE -ne 0) {throw 'SSF compilation failed; do not package this output.'}
$manifest=Get-Content -LiteralPath (Join-Path $src $names[2]) -Encoding UTF8 -Raw | ConvertFrom-Json
if ($manifest.ModVersion -ne '1.4.3') { throw 'Wrong source version.' }
$manifest.Files=@("$relative/$($names[0])","$relative/$($names[1])")
New-Item -ItemType Directory -Force -Path $destination | Out-Null
Copy-Item -LiteralPath $assembly -Destination $destination -Force
Copy-Item -LiteralPath (Join-Path $src $names[1]) -Destination $destination -Force
$manifest | ConvertTo-Json -Depth 10 | Set-Content -Encoding UTF8 -LiteralPath (Join-Path $destination $names[2])
Write-Output "Compiled SSF-R 1.4.3 project assets in $destination"
Write-Output 'Build a platform .dfmod in Unity before testing the game.'
} finally {
 if (Test-Path -LiteralPath $assembly) { Remove-Item -LiteralPath $assembly }
 Remove-Item -LiteralPath $scratch
}
