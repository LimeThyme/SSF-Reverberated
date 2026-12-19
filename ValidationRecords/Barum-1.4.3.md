# Barum’s Better Town Performance test

**Passed on 2026-12-14.** In Barum’s reported Better Town Performance (BTP) session, SSF-R 1.4.3 started with two copies of Harmony loaded, retained both hooks and played audible blacksmith sounds. This resolves the reported loss of sprite audio in that setup. Thanks to Barum for supplying the comparisons, logs and recording.

| Run | Visible 0Harmony versions | Result |
| --- | --- | --- |
| 1.4.2 with BTP enabled | 2.4.2.0 and 2.2.2.0 | SSF stopped before installing hooks. |
| 1.4.2 with BTP disabled | 2.4.2.0 | Ready with 296 sounds and 222 configurations. |
| 1.4.3 with BTP enabled | 2.4.2.0 and 2.2.2.0 | Ready with the same counts. The recording confirms audible playback. |

## What the SSF log shows

The 122-line session ran from 16:44:14 to 16:47:54 UTC. It contained one expected warning and no errors.

| Lines | Observation |
| --- | --- |
| 3–5 | Daggerfall.Harmony 2.4.2.2 was detected. SSF and the provider both used object #1, 0Harmony 2.4.2.0. Object #2 was 2.2.2.0. |
| 5 | `binding=accepted extras=1 ssf=#1 providerBase=#1 sameType=True sameAssembly=True` confirms the shared binding. |
| 6–10 | The vanilla and Flat Replacer SetMaterial hooks installed. The index matched the earlier working run. `stage=ready hooks-retained=true` confirmed both hooks at the next check. |
| 28–44, 58–74, 88–104, 105–121 | Across four snapshots, 68 distinct object IDs reported active, nonvirtual playback across 11 keys, including 177_5. These are totals over time. |
| 122 | The session closed. |

These counts depend on the installed sound pack and scene. A smaller collection can also pass.

## What the recording adds

BTP settings appear around 0:07. Gameplay resumes around 0:09. Six metallic clangs are audible between approximately 0:10.5 and 0:17.8. They provide atmosphere. Matching the hammer animation frame by frame is outside the intended behavior of this sound. No timing change is needed.

## Limits

The supplied Player.log matched earlier copies byte for byte. It cannot identify the exact executable, DFU build, platform, launch method or load order of this run. The BTP screen supports its presence. Individual optimizations, including script throttling, were not measured. The assembly list cannot establish which mod supplied the older library. The result applies to this reported configuration. It does not certify every platform or mod combination.

The original player files remain private. See the [release checks](../VALIDATION.txt), [log guide](../DEBUG-LOGGING.md) and [repeatable comparison](../RETEST.md).
