# Changelog

Notable changes to Sprite Sound Framework and Reverberated follow [Keep a Changelog 1.1.0](https://keepachangelog.com/en/1.1.0/). This project uses the maintainer's version labels, including parallel editions. It has no documented strict Semantic Versioning policy. The 1.4.3 date records release finalization. Earlier release dates are unknown.

[Unreleased](#unreleased) · [1.4.3](#143---2026-12-19) · [1.4.2](#142) · [1.4.1](#141) · [1.4.0](#140) · [1.3.9-DEBUG](#139-debug) · [1.3.8-DEBUG](#138-debug) · [1.3.8-RELEASE](#138-release) · [1.3.8](#138) · [Earlier work](#earlier-work) · [1.1](#11)

See the [history audit](History/README.md) for reconstructed changes, test records and version uncertainties.

## Unreleased

## 1.4.3 - 2026-12-19

[Barum’s gameplay test](ValidationRecords/Barum-1.4.3.md) · [Source comparison](History/1.4.2-to-1.4.3.diff) · [Test status](VALIDATION.txt)

### Added

- Startup diagnostics identify the Harmony library used by SSF and the provider, distinguish separate copies with identical names and report the binding decision.
- Added regression tests for shared and mismatched bindings, provider loss, partial installation, hook ownership and startup with two real Harmony libraries on desktop test objects.

### Changed

- Startup checks the same enabled provider and component after both waits and verifies each SSF hook before scanning for sprites.
- Moved build output to the versioned Unity project folder under Assets/Game/Mods. The Windows, macOS and Linux64 packages use the same SSF code and rely on Daggerfall.Harmony for the library.
- Updated the build, validation, troubleshooting and comparison guides. Consolidated the version history and synchronized the Nexus export.

### Fixed

- An extra Harmony copy alone no longer blocks startup when SSF and Daggerfall.Harmony actually share the supported 2.4.2.0 type and assembly. SSF warns once and proceeds to hook checks. Sprite sounds returned in Barum’s test with Better Town Performance enabled and both 2.4.2.0 and 2.2.2.0 loaded.
- SSF rejects ambiguous enabled providers and removes its own hooks if the provider disappears during verification.
- Corrected the manifest description, test paths and examples to match Mods/Logs/SSF/ssf.log and Mods/Logs/SSF/ssf-prev.log.

## 1.4.2

Release date unknown.

### Added

- Required daggerfall.harmony.dfmod ahead of Reverberated, with provider 2.4.2.2 or later and library 2.4.2.0.
- Reported missing or disabled providers, incorrect load order, version and assembly conflicts, individual hooks and startup results.
- Added build tooling, dependency migration tests with real Harmony, a package audit and a migration guide.

### Changed

- Used direct Harmony calls. Waited for provider startup cleanup, installed hooks, then verified ownership on the next frame before discovery. This version required exactly one loaded Harmony library.
- Kept vanilla identity cleanup mandatory and Flat Replacer optional. Warned on unsupported replacement signatures, guarded duplicate startup and limited rollback and shutdown to SSF's own patches.
- Moved the final build's two logs to Mods/Logs/SSF/ssf.log and Mods/Logs/SSF/ssf-prev.log. Updated the checkbox tooltip. Playback and musician configuration stayed the same.

### Removed

- Removed the loose DLL loader and reflective selection of Harmony patch overloads. The provider now supplies the library.

## 1.4.1

Release date unknown.

### Changed

- Expanded comments across nine source files and added a source guide, original-file hashes and method comparison. Documented limitations in frame-trigger pause handling and the unresolved Tavern timing observation.
- Corrected attribution for inherited global music synchronization and clip assignment. Recorded the development sequence and corrected the manifest version.

### Fixed

- Resuming logging in the same game now writes a resume header and keeps the earlier messages together.

## 1.4.0

Release date unknown.

### Added

- Added the saved Enable Mod Logging checkbox under Options, off by default, with a tooltip, settings file and live callback.

### Changed

- Reunited debug and release features in one build. Changing logging leaves playback and musician groups running.
- Rotated logs only on the first activation per game. Later activations append. Disabled intervals close the writer and skip samples, while fully disabled sessions leave both files alone.
- Kept operational warnings and errors in Unity when logging is off. Turning off logging also stops routine diagnostic fallback after a file error.

## 1.3.9-DEBUG

Release date unknown.

### Added

- Added musicianSyncGroup and musicianGroupRadius, defaulting to automatic grouping within 12 world units. Groups share a scene and label, and every pair must fit the smaller radius.
- Added ensemble diagnostics, a musician asset audit and simulated playback tests.

### Changed

- Replaced the global music timeline with local ensembles. Choose only shared, case-sensitive song suffixes. Groups with no playable common track stay silent and report why.
- Load parts before a common audio-clock start, reject differences over 100 milliseconds, keep pitch fixed and disable Doppler. Coordinate track changes and avoid immediate repeats when possible.
- Preserve the shared cursor during pause and let returning musicians rejoin it. Regroup as membership changes and cancel obsolete loads and scheduled starts on transitions.

### Fixed

- Isolated musician song choices from ordinary random sounds and animation-frame triggers.
- Bounded loading time, skipped unusable songs and recovered unexpectedly stopped parts without restarting the entire group.

## 1.3.8-DEBUG

Parallel edition of 1.3.8. Release date unknown.

### Added

- Preserved the tested playback, identity and compatibility hooks in a developer package with detailed troubleshooting comments and build notes.
- Added a dedicated logger with immediate writes, orderly shutdown, competing-writer protection and Unity fallback.

### Changed

- Replaced timestamped application-data logs with current and previous files beside the mod. Left older files untouched.

## 1.3.8-RELEASE

Parallel edition of 1.3.8. Release date unknown.

### Changed

- Packaged the same playback fixes, identity and hooks with general maintenance comments, build instructions and validation notes. Kept operational messages in Unity.

### Removed

- Removed detailed playback telemetry and temporary diagnostic sampling from this edition.

## 1.3.8

Preserved tested baseline. Release date unknown.

### Added

- Gave SSF its own child audio source and filter. For 201-series animals, suspend native random playback when a replacement is ready, restore prior states on release and clean up owned audio on destruction.
- Traced animal starts, stops, pause reasons, cursor, voice state, gain and native suppression.

### Changed

- Applied DFU's sound-volume setting to initial and ongoing gain. Updated the patch title, credits, description, version and seven-file build paths while retaining the original GUID and DFU target.

### Removed

- Retired the temporary duplicate-key helper and instance-based loop offsets. New loops start at zero and retain recorded silence.

### Fixed

- Blocked loop starts and range resumes during pause, including loads completed while paused. Pausing no longer advances the active playlist by itself.
- Restored clip assignment for random and musician playlists after an intermediate regression. Original 1.1 already assigned the clips.
- Rechecked playback generation, activity and range around frame-triggered loads. The loop-specific post-load pause wait still does not apply to one-shots.

## Earlier work

Reconstructed between 1.1 and 1.3.8 from [development snapshots](History/Early-development.txt). No individual release numbers or dates are established.

### Added

- Added voice-state changes, device limits and sample-rate diagnostics in the editor and then in player builds.
- Tried an instance-based offset for duplicate loops. The experiment ended by 1.3.8.

### Changed

- Introduced a single active playlist, delayed range checks after activation, reacquired missing player references and stopped work when disabled.
- Distinguished game pauses from distance suspension. Established loops could resume at their prior position. Added a two-unit exit margin near the hearing boundary.
- Aligned the main and secondary range calculations after testing different logarithmic limits. Added a smooth outer fade for logarithmic sounds and gave nearby sounds higher priority.

### Fixed

- Kept routine scans and repeated same-key initialization from restarting playback. Reinitialized pooled sprites when their key changed.
- Tracked the active coroutine and invalidated stale loads and cleanup with a playback generation number. Covered paused sources during hard stops.
- Filtered triggers, billboards and emitter colliders out of obstruction checks.
- Restored a playlist branch that had become unreachable in an intermediate snapshot. The separate missing clip assignment was fixed by 1.3.8.

## 1.1

Original release. Release date unknown.

### Added

- Added positional WAV playback and per-sprite JSON under StreamingAssets/Sound/SpriteSounds, with volume, distance, attenuation, loops, random variants and animation-frame triggers.
- Indexed and cached clips and settings. Looked up sound keys using saved identities, texture names and vanilla archive and record numbers.
- Discovered sprites at startup, during transitions and in periodic scans. Included NPC Flat Replacer hooks.
- Added global musician song and timing coordination, game pause forwarding and obstruction-based muffling.
