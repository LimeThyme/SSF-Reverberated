param(
 [Parameter(Mandatory=$true)][string]$UnityEditorDirectory,
 [Parameter(Mandatory=$true)][string]$HarmonyAssembly,
 [string]$LegacyAssembly
)
$ErrorActionPreference='Stop'
$compiler=Join-Path $UnityEditorDirectory 'Data/Tools/Roslyn/csc.exe'
$mono=Join-Path $UnityEditorDirectory 'Data/MonoBleedingEdge/bin/mono.exe'
$refs=Join-Path $UnityEditorDirectory 'Data/MonoBleedingEdge/lib/mono/4.7.1-api'
$source=Join-Path (Split-Path $PSScriptRoot -Parent) 'SpriteSoundFramework-main'
$results=Join-Path $PSScriptRoot 'TestResults/Harmony'
New-Item -ItemType Directory -Force -Path $results | Out-Null
if ([Reflection.AssemblyName]::GetAssemblyName($HarmonyAssembly).Version.ToString() -ne '2.4.2.0') {throw 'Tests require the real Harmony 2.4.2 assembly.'}
Copy-Item -LiteralPath $HarmonyAssembly -Destination (Join-Path $results '0Harmony.dll') -Force
foreach ($variant in @('Vanilla','NPCFR','UNSUPPORTED','NOVANILLA','PARTIAL')) {
 $exe=Join-Path $results ($variant+'.exe')
 $arguments=@('/nologo','/target:exe',"/out:$exe","/reference:$refs/mscorlib.dll","/reference:$refs/System.dll","/reference:$refs/System.Core.dll","/reference:$HarmonyAssembly",(Join-Path $PSScriptRoot 'HarmonyMigrationTests.cs.txt'),"$source/SpriteSoundHarmonyBootstrap.cs","$source/SpriteSound_NPCFRPatch.cs")
 if ($variant -ne 'Vanilla') {$arguments+="/define:$variant"}
 & $compiler @arguments
 if ($LASTEXITCODE -ne 0) {throw 'Migration test compilation failed.'}
 & $mono $exe | Tee-Object -FilePath (Join-Path $results ($variant+'.txt'))
 if ($LASTEXITCODE -ne 0) {throw "Migration tests failed: $variant"}
 if ($variant -eq 'Vanilla') {
  foreach ($case in @('extra','reverse','same','split','old','missing','type','badname')) {
   & $exe $case | Tee-Object -FilePath (Join-Path $results "decision-$case.txt")
   if ($LASTEXITCODE -ne 0) {throw "Binding test failed: $case"}
  }
 }
 if ($LegacyAssembly -and $variant -in @('Vanilla','NPCFR')) {
  $legacy=[Reflection.AssemblyName]::GetAssemblyName($LegacyAssembly)
  if ($legacy.Name -cne '0Harmony' -or $legacy.Version.ToString() -ne '2.2.2.0') {throw 'Expected a test-only 0Harmony 2.2.2.0.'}
  & $mono $exe dual $LegacyAssembly | Tee-Object -FilePath (Join-Path $results "$variant-dual-mono.txt")
  if ($LASTEXITCODE -ne 0) {throw "Dual Mono test failed: $variant"}
  & $exe dual $LegacyAssembly | Tee-Object -FilePath (Join-Path $results "$variant-dual-desktop.txt")
  if ($LASTEXITCODE -ne 0) {throw "Dual desktop test failed: $variant"}
 }
}
