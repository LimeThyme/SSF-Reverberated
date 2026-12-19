# History and source evidence

The [changelog](../CHANGELOG.md) is the current release history. Evidence files here preserve old descriptions, paths, counts and instructions for comparison only. Follow the [current build instructions](../BUILD.md) for 1.4.3. The [release validation](../VALIDATION.txt) and [Barum’s test](../ValidationRecords/Barum-1.4.3.md) document the successful startup with both libraries present.

## Coverage audit

The 1.4.2 candidate and later project changelogs each have 126 bullets. Their first 54 cover later development and scope notes. The last 72 repeat the earlier snapshot history. The candidate's early appendix matches the separate file exactly. Numbers below count bullets in reading order within each linked document. Each range identifies where those items were reconciled. Older path text differs between the copies. The final 1.4.2 source, settings and working logs establish the current path. The earlier labels and the scope of old tests are preserved here.

| Material | Bullet numbers | Where the information went |
| --- | --- | --- |
| [Earlier snapshots](Early-development.txt) | 1–8, 9–14 | 1.1 features, initial limits and original clip attribution |
| Same | 15–23, 24–30 | Earlier work on activation, scanner ownership and stale loads |
| Same | 31–42, 43–50 | Earlier pause, obstruction, voice, device, fade and distance work |
| Same | 51–53 | Earlier duplicate-loop experiment, removed in 1.3.8 |
| Same | 54–63, 64–68 | 1.3.8 audio, controls, regression repairs and manifest |
| Same | 69–72 | Inherited features in 1.1 and later milestones, with unchanged declarations in the method comparison |
| [Later development](Development-notes-1.3.8-to-1.4.2.txt) | 1–7, 8–14 | 1.4.2 dependency migration and 1.4.1 documentation and logging |
| Same | 15–22, 23–34 | 1.4.0 settings and 1.3.9-DEBUG ensembles |
| Same | 35–37, 38–42, 43–45 | Shared work and two parallel 1.3.8 editions |
| Same | 46–51 | Tested 1.3.8 and retained earlier fixes |
| Same | 52–54 | Scope notes below and the build guide |
| [Prior Nexus export](Previous-Nexus-export.txt) | 1–4, 5–12, 13–20 | 1.1, reconstructed development, 1.3.8 |
| Same | 21–25, 26–35, 36–41 | Parallel editions, 1.3.9-DEBUG, 1.4.0 |
| Same | 42–45, 46–53 | 1.4.1 and 1.4.2 |

The maintainer supplied the intermediate labels. Some old manifests still said 1.3.8. [Backup hashes](EARLY-HISTORY-EVIDENCE.json) establish snapshots, including temporary playlist regressions, but cannot establish further releases. No public release date is inferred from the test history. The archived [1.4.1 source notes](Source-review-1.4.1.txt) have a personal directory redacted. See also the [provider review](1.4.2-HARMONY-MIGRATION-EVIDENCE.json), [1.4.2 validation](1.4.2-VALIDATION.txt) and [current method inventory](../SpriteSoundFramework-main/ORIGINAL-METHOD-COMPARISON.txt).

Restoring a missing Dynamic Music file addressed a separate issue. SSF has no credit for that repair. A six-musician test and an observed Tavern offset of about 63 ms are historical observations. Matching durations still cannot guarantee musical alignment. A previous pause test recorded 52 preserved resumes. The scope of that observation excludes post-load pause coverage for frame-triggered sounds.

## Source provenance

The 1.4.2 candidate ZIP matched all 53 archived entries. The later comparison recorded a different logger. Reconstructing its 216 lines from the diff with UTF-8, no BOM, CRLF and one final newline reproduced the recorded SHA-256. The subsequently located final Unity project folder independently matched all ten source hashes. Its manifest and settings matched the installed Windows package's JSON data. No source differences remain unresolved. See [baseline hashes](../baseline.json), the [original comparison](1.1-to-1.4.3.diff) and the [focused patch](1.4.2-to-1.4.3.diff). These diffs cover C# source, including comments. The manifest and tooling changes are summarized in the [change guide](../SpriteSoundFramework-main/SOURCE-CHANGES.md).
