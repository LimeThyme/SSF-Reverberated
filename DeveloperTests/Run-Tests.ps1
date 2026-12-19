param(
    [Parameter(Mandatory=$true)]
    [string]$UnityEditorDirectory
)
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $UnityEditorDirectory 'Data\Tools\Roslyn\csc.exe'
$references = Join-Path $UnityEditorDirectory 'Data\MonoBleedingEdge\lib\mono\4.7.1-api'
$results = Join-Path $PSScriptRoot 'TestResults'
New-Item -ItemType Directory -Force -Path $results | Out-Null
$executable = Join-Path $results 'MusicianEnsembleTests.exe'
$production = Join-Path (Split-Path $PSScriptRoot -Parent) 'SpriteSoundFramework-main\SpriteSoundEnsembles.cs'
& $compiler /nologo /target:exe "/out:$executable" "/reference:$references\mscorlib.dll" "/reference:$references\System.dll" "/reference:$references\System.Core.dll" (Join-Path $PSScriptRoot 'MusicianEnsembleTests.cs.txt') $production
if ($LASTEXITCODE -ne 0) { throw 'Test compilation failed.' }
& $executable | Tee-Object -FilePath (Join-Path $results 'results.txt')
if ($LASTEXITCODE -ne 0) { throw 'Conductor tests failed.' }

# The logger checks use actual Windows file sharing and an isolated working
# directory. The Unity Debug and Application APIs are test doubles.
foreach ($suite in @('UnifiedLoggerRegressionTests','ToggleTests')) {
    $exe=Join-Path $results "$suite.exe"
    $logger=Join-Path (Split-Path $PSScriptRoot -Parent) 'SpriteSoundFramework-main/SpriteSoundLog.cs'
    & $compiler /nologo /target:exe "/out:$exe" "/reference:$references/mscorlib.dll" "/reference:$references/System.dll" "/reference:$references/System.Core.dll" (Join-Path $PSScriptRoot "$suite.cs.txt") $logger
    if ($LASTEXITCODE -ne 0) {throw "$suite compilation failed"}
    Push-Location $results
    try {
        & $exe | Tee-Object -FilePath (Join-Path $results "$suite.txt")
        if ($LASTEXITCODE -ne 0) {throw "$suite failed"}
    } finally {Pop-Location}
}
