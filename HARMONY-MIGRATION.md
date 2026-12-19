# Harmony compatibility in 1.4.3

## What the change addresses

In Barum’s earlier reports, enabling Better Town Performance coincided with SSF 1.4.2 finding two 0Harmony libraries and stopping. Disabling it produced a ready session with 296 sounds and 222 configurations indexed, plus active voices. The two supplied Player logs were identical. They cannot establish the build or prove that only one mod changed. A working Windows session also used BTP. A BTP warning about script throttling alone does not diagnose an SSF failure.

The previous guard rejected any second library. It did not record whether the two mods actually used different copies. The new decision separates the binding from the inventory. This can address the shared-binding case. A genuinely split binding still fails.

## Startup contract

1. Enable one daggerfall.harmony.dfmod above SSF. The minimum mod version is 2.4.2.2. DFU receives a required, non-peer dependency without a four-part Version field. The bootstrap checks the minimum itself.
2. Confirm one active SubModule. The reviewed provider clears existing hooks synchronously during Start. Wait a frame, then confirm that same component and provider are still active. Revisit this assumption if the provider changes its cleanup timing.
3. Resolve HarmonyRef through that dependency. Its base type and SSF's Harmony type must be the same runtime object, sharing one assembly named 0Harmony at exactly 2.4.2.0. A newer provider still has to meet this contract. No dependency selection by list order, runtime redirection or loose DLL loading is involved.
4. If additional libraries exist, warn once. Incompatible or unverifiable bindings stop before patching. Install the required vanilla SetMaterial cleanup hook. A supported Flat Replacer signature also gets an identity hook. An absent or unsupported optional signature leaves vanilla available. A failed patch operation rolls back SSF ownership.
5. Check each target's owner and exact postfix, wait a frame, recheck the provider and hooks, then start discovery. These checks do not monitor every later frame. Shutdown never requests global cleanup.

Do not add 0Harmony.dll to SSF's distribution or delete DLLs belonging to other mods. Consult the [build guide](BUILD.md) before changing provider versions. See [diagnostic fields](DEBUG-LOGGING.md), [previous provider evidence](History/1.4.2-HARMONY-MIGRATION-EVIDENCE.json) and [regression matrix](RETEST.md).

## In-game result

[Barum’s 1.4.3 test](ValidationRecords/Barum-1.4.3.md) passed with Better Town Performance enabled. SSF and Daggerfall.Harmony 2.4.2.2 shared 0Harmony 2.4.2.0. The separate 2.2.2.0 copy produced one warning. Both vanilla and Flat Replacer hooks survived verification. The index matched the earlier working session and the recording confirmed audible blacksmith ambience.

This session demonstrates the two-library startup path in a game. The two local Unity Mono probes still count as skips because each saw only one object. BTP’s individual optimizations and the precise game build remain unverified.
