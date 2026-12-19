# Reading a startup log

Choose Options → Enable Mod Logging before restarting DFU. The setting defaults to off. The first activation in a game rotates Mods/Logs/SSF/ssf.log to Mods/Logs/SSF/ssf-prev.log. Later toggles append a resume header. A fully disabled session leaves existing logs alone. If the destination fails, look in the active Player.log or Editor.log. Operational warnings and errors still reach Unity with file logging off.

| Search for | Meaning and next check |
| --- | --- |
| stage=waiting-for-Start | The provider passed its initial checks. This is the first frame wait. |
| library=0Harmony, Version=2.4.2.0 | SSF passed the binding check. Look for the next decision line. |
| binding=accepted extras=0 | SSF and the provider share one supported object. |
| binding=accepted extras=1 | An additional library is present. Continue to hook verification. One warning is expected even when the two display names match. |
| binding=rejected | Read the reason. Compare ssf, providerBase, sameType, sameAssembly and versions. Check provider order, installed versions and competing mods. |
| patched= | Check the vanilla target, then the replacement target if installed. |
| NPCFR=absent or NPCFR=unsupported-signature | Vanilla discovery may proceed. Confirm the replacement mod and version if custom keys are missing. |
| startup failed | Read the first preceding error. No discovery should start. Restart after correcting the cause. |
| stage=ready hooks-retained=true | Hooks survived the second check. Look for Indexed counts and playing=True with virtual=False, then listen in game. |

Numbers such as #1 and #2 identify objects in one startup only. #1 is SSF's binding. A shared provider also shows #1. An extra has its own number even if its name is identical. No library path or mod owner is inferred. Voice state and readiness alone cannot establish what a listener heard. For silent sprites check the sound key, filename case, WAV/JSON pairing, frame, distance and volume. See the [test sheet](RETEST.md).

## Example of a successful start with two libraries

In [Barum’s 1.4.3 run](ValidationRecords/Barum-1.4.3.md), the warning showed `binding=accepted extras=1 ssf=#1 providerBase=#1 sameType=True sameAssembly=True`. Both sides used 2.4.2.0. The extra copy was 2.2.2.0. The next lines showed both patches, the sound index and `stage=ready hooks-retained=true`. The recording confirmed audible blacksmith sounds.

If you see this sequence and hear the expected sound, leave the libraries alone. For a new report, save the current Player.log and ssf.log together before restarting. Check both timestamps so an older Player.log cannot be mistaken for the current run.
