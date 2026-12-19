# Source changes for 1.4.3

The source package includes the two-file diff in History/1.4.2-to-1.4.3.diff. Use the [full comparison](ORIGINAL-METHOD-COMPARISON.txt) for the longer history.

## SpriteSoundHarmonyBootstrap.cs

The DFU entry point still starts logging and creates a single bootstrap. The bootstrap verifies one enabled provider and one active startup component. It checks their identities again after each one-frame wait. The first wait lets the provider clear old hooks. The second detects a disappearing provider or a removed hook before discovery. A failure leaves the mod unready. Early dependency failures skip cleanup calls into code that references Harmony. Once installation starts, failure and destruction release SSF hooks only.

## SpriteSound_NPCFRPatch.cs

CheckBinding takes SSF's actual runtime type, the selected provider's HarmonyRef base type and a snapshot of loaded assemblies. It compares the objects themselves. Inventory order cannot choose a binding. Extra objects get separate numbers and a single warning. One provider mismatch blocks startup even if a suitable version appears elsewhere. Verification now pairs each target with its exact expected postfix and owner. Shutdown clears tracking in a finally block and limits unpatching to com.spritesound.npcfr_fix.

## Packaging and scope

Updated version, description and project paths, retained the installed settings and added build, schema, regression and changelog checks. Preserved eight C# files byte for byte. This includes the scanner and entry point, emitted audio, musician scheduler, identity and key lookup, config, manager and final lowercase logger. An ordinary sound problem after successful startup still needs a separate investigation. No WAV or per-sprite JSON migration is required.

## Release verification

Barum’s 2026-12-14 test reached `stage=ready hooks-retained=true` with both 0Harmony 2.4.2.0 and 2.2.2.0 visible. The vanilla and Flat Replacer hooks survived, and the recording confirmed audible blacksmith ambience with Better Town Performance enabled. The second copy produced one expected warning. The release keeps the tested C# files unchanged. See ValidationRecords/Barum-1.4.3.md in the source package for the limits of the evidence.
