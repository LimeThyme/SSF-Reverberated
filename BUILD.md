# Building and checking 1.4.3

The [release builds](ValidationRecords/Unity-Build-1.4.3.txt) use DFU Mod Builder with Precompiled enabled and LZ4 compression. The [player test](ValidationRecords/Barum-1.4.3.md) passed with both Harmony libraries loaded. The release uses the same ten C# files.

## Environment

Use a working copy of this source package outside Unity. Commands below are relative to that copy. Set the PowerShell variables to your local locations. Paths in this guide are examples. Use Windows PowerShell 5.1 for test capture, Unity 2019.4.41f2 with Roslyn and Mono, a compiled DFU 1.1.1 project, desktop .NET Framework and Python 3.9 or newer. The tests depend on Windows file sharing and the desktop CLR. PowerShell 7 can run the build. The local sandbox blocked its native output pipes for test capture, so the runners were verified via powershell.exe.

```powershell
$UnityEditorDirectory = 'D:\Unity\2019.4.41f2\Editor'
$DfuProjectDirectory = 'D:\Projects\daggerfall-unity-1.1.1'
$HarmonyAssembly = 'D:\References\net472\0Harmony.dll'
$LegacyAssembly = 'D:\References\legacy\0Harmony.dll'
$baseline = 'D:\References\SSF-1.4.2-final'
$original = 'D:\References\SSF-1.1'
$dev = '.\DeveloperTests'
$mod = Join-Path $DfuProjectDirectory 'Assets/Game/Mods/SSF-Reverberated-1.4.3'
$builds = Join-Path $mod 'Builds'
$packages = '..\SSF-Reverberated-1.4.3-Packages'
```

## Release workflow in a disposable Unity project

1. Prepare a clean copy of DFU. Make one trusted 0Harmony 2.4.2.0 reference available to the compiler. The verified build used Assets/Game/Mods/SharedBuildReferences/0Harmony.dll. Keep the reference outside the mod and its Files list. Avoid duplicate references from previous tests. A project reference can affect Editor Play Mode or a full game build.
2. In a new $mod directory, place the ten C# files from SpriteSoundFramework-main under Source. Copy modsettings.json to the mod root. Copy [UnityProjectManifest.json](DeveloperTests/UnityProjectManifest.json) there as SpriteSoundFramework.dfmod.json. The separate manifest under SpriteSoundFramework-main lists the source package layout.
3. In DFU Mod Builder, open the mod root manifest. Check the required daggerfall.harmony dependency, select Precompiled and LZ4, then build StandaloneWindows, StandaloneOSX and StandaloneLinux64. Each output directory under Builds contains one installable .dfmod. Exclude Unity sidecars, project references and intermediate DLL assets.
4. Compare the manifest and source hashes with the package. The release was built with Unity 2019.4.41f2. DFU targets 2019.4.40f1 and warned about the editor version.

## Regression tests

```powershell
powershell.exe -NoProfile -File "$dev/Run-SchemaTests.ps1" -UnityEditorDirectory $UnityEditorDirectory -DfuProjectDirectory $DfuProjectDirectory
powershell.exe -NoProfile -File "$dev/Run-Tests.ps1" -UnityEditorDirectory $UnityEditorDirectory
powershell.exe -NoProfile -File "$dev/Run-HarmonyTests.ps1" -UnityEditorDirectory $UnityEditorDirectory -HarmonyAssembly $HarmonyAssembly -LegacyAssembly $LegacyAssembly
python validate_package.py --baseline "$baseline" --original "$original" --project "$DfuProjectDirectory"
```

Stop on a nonzero exit. The compile reference is Lib.Harmony 2.4.2, lib/net472/0Harmony.dll. The optional legacy input is a separate test-only 2.2.2.0 library. Only supply a trusted assembly. Omit the entire -LegacyAssembly argument to skip that probe. The developer tests keep binaries in DeveloperTests/TestResults. Do not distribute these outputs or copy the references into the game.

## Alternate standalone compile

Use [Build-Standalone.ps1](DeveloperTests/Build-Standalone.ps1) only in a separate copy of the project with an unused mod destination. Keep it away from the release workflow’s Source folder and manifest.

```powershell
& "$dev/Build-Standalone.ps1" -UnityEditorDirectory $UnityEditorDirectory -DfuProjectDirectory $DfuProjectDirectory -HarmonyAssembly $HarmonyAssembly
```

The build checks the reference, compiles the ten source files in a temporary directory and writes only these assets in the specified project.

```text
Assets/Game/Mods/SSF-Reverberated-1.4.3/
    SpriteSoundFramework.dll.bytes
    modsettings.json
    SpriteSoundFramework.dfmod.json
```

The script refuses to overwrite existing assets unless you review the destination and explicitly supply -ReplaceGenerated. A failed compile leaves the previous output unchanged. Check the exit code before packaging. Unity may create .meta files on import. Keep raw source and earlier editions out of the generated folder. Use the generated manifest in DFU Mod Builder to build the desired platform bundle. The three files alone cannot be installed as a .dfmod.

## What runs

- Run-SchemaTests uses DFU's actual serializer on both manifests and both settings files after compilation.
- Run-Tests runs musician, logger and toggle suites. Run-HarmonyTests compiles five variants, exercises controlled identities in fresh processes and optionally runs both real-library probes under Mono and desktop .NET.
- validate_package.py checks the source tree and synchronized exports. The optional --baseline and --original flags point to directories containing only the 10 or 7 reference C# files. Use --sync only when regenerating the text exports after editing CHANGELOG.md. Use --archive with the ZIP path for a byte comparison against a clean copy. Keep the ZIP outside that tree.
- The original-to-current inventory used the previous Roslyn comparison tool with the original directory first and the 1.4.3 source directory second. The release preface describes the gameplay result. Method classifications are unchanged. The two diffs use unified text comparisons of C# files with normalized line endings.

## Verify and package the preserved release

Use a clean source tree without TestResults or Python caches. Run these commands separately from the test copy. The package tool requires the three exact [recorded build hashes](ValidationRecords/Release-Builds.json). Choose a new output directory outside the source tree. Recompilation can change binary hashes. Review new builds independently before changing any record.

```powershell
python package_release.py "$builds" "$packages"
python validate_package.py --baseline "$baseline" --original "$original" --project "$DfuProjectDirectory" --builds "$builds" --packages "$packages" --archive "$packages/SSF-Reverberated-1.4.3-Source.zip"
```

The tool writes a source ZIP, three player ZIPs and SHA256SUMS.txt. Each player ZIP contains only the matching .dfmod, the license and a short guide. The validator checks every source archive entry, each player archive, the two source comparisons, both manifest layouts and all three recorded builds. It checks recorded test totals separately from executing the suites.

See the [validation summary](VALIDATION.txt) and [gameplay regression matrix](RETEST.md) for coverage and remaining limits.
