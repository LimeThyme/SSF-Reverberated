# Better Town Performance regression checks

## Recorded result

**Passed on 2026-12-14.** [Barum’s 1.4.3 run](ValidationRecords/Barum-1.4.3.md) restored audible blacksmith ambience with Better Town Performance (BTP) enabled. Both libraries were visible, the supported binding passed and both hooks survived. Frame timing is irrelevant to this ambient loop.

The table below is for future regressions. Barum supplied both 1.4.2 comparisons and the 1.4.3 BTP-on result. A matched 1.4.3 BTP-off run, an independent Windows matrix and individual BTP feature checks are outside the recorded result.

## Controlled comparison

Use the affected setup and a separate Windows control. Record the OS, executable, launch method, DFU banner, Unity version if known, SSF version, provider version, BTP version and optional Flat Replacer version. Use disposable profiles, a new character or a copied save, a fixed sound pack, the same location, volume, sprite and mod order. Keep only one SSF edition enabled. Set logging before the measured run and exit fully between changes. Never resave a live character with mods removed.

| Run on each setup | BTP | What to record |
| --- | --- | --- |
| 1.4.2 | Off | Establish a working control and the expected sound. |
| 1.4.2 | On | Can the prior two-library rejection be reproduced? A single visible library may pass. |
| 1.4.3 | Off | Check ordinary startup, playback, pause, range and scene changes. |
| 1.4.3 | On | Record both binding IDs, all visible versions, extra warning count, exact hook outcomes, readiness and audible results. |

Before relaunching, save a matched pair of Player.log and Mods/Logs/SSF/ssf.log per row. Label folders by build and run. Confirm the Player log banner, mod load entries and timestamps. Compare hashes if files look reused. Redact personal paths before sharing.

For each row try a vanilla sound and the blacksmith. Note repeated impacts, missing or doubled sounds, movement, a pause, interior exit and any errors. Check an ensemble if available. With BTP enabled, compare its startup report and town behavior against its baseline. Its script throttling may remain disabled. Record other performance features and any regressions separately.

For the SSF coexistence check, look for two distinct libraries, a shared supported binding, one extra-copy warning, retained hooks and audible playback. Record BTP features separately. If binding is rejected, keep the logs and try disabling only BTP after a full exit. Do not bypass the guard.
