# Sprite Sound Framework - Reverberated 1.4.3

Reverberated gives sprites positional sound, keeps animal sounds from cutting each other off and helps nearby musicians play the same song together.

**What changed in 1.4.3**

Another mod loading a second copy of Harmony could leave every sprite silent. SSF now checks which copy it shares with Daggerfall.Harmony. If both use the supported copy, SSF warns once and continues its startup checks. In [Barum’s test](ValidationRecords/Barum-1.4.3.md), blacksmith sounds returned with Better Town Performance enabled and both libraries loaded. Thanks to Barum for helping track this down!

**AI Disclaimer: This mod and patch were written with Generative AI. For the patch itself, I used ChatGPT
then switched to Codex.**

**If that is a deal breaker, I completely understand and don't necessarily disagree
with your position. I started on this rabbit hole just because I wanted to fix a mod that was breaking my
game when exiting interiors and I am unfamiliar with C#.**

**It is my hope that one day, after dusting off my App Dev Degree and taking on the task of learning C#, I may return to this mod and hand rewrite it.
As it stands now, I want to at least have an open source patch with as much documentation as possible out
there for more talented individuals to come after and make the most out of this code and patch.**

## Using the mod

1. For the DFU 1.1.1 development target, enable [Daggerfall.Harmony](https://www.nexusmods.com/daggerfallunity/mods/1192) before Reverberated. Use provider 2.4.2.2 or later supplying library 2.4.2.0. Use only one enabled copy of each mod.
2. Choose the Windows, OSX (macOS) or Linux64 ZIP that matches the DFU executable. For Windows DFU under Proton, choose Windows. Extract only the .dfmod to StreamingAssets/Mods in the active game folder. Replace the previous SSF edition and keep your sound packs. Flat Replacer is optional. The Source ZIP is for development.
3. Provide the desired WAV and per-sprite JSON files under StreamingAssets/Sound/SpriteSounds. Preserve exact case. Existing packs need no schema changes.
4. For a test, enable Options → Enable Mod Logging before restarting. It defaults to off. Current and previous files are Mods/Logs/SSF/ssf.log and Mods/Logs/SSF/ssf-prev.log. [Read the startup log](DEBUG-LOGGING.md) and [compare test runs](RETEST.md).

## For maintainers

[Build and reproduce](BUILD.md) · [Validation](VALIDATION.txt) · [Changes](CHANGELOG.md) · [Harmony checks](HARMONY-MIGRATION.md) · [Source guide](SpriteSoundFramework-main/README.md)

The blacksmith clangs provide background atmosphere and can play independently of the animation. This test covered startup and audible playback. The earlier tavern timing observation remains a separate question. Triggered sounds and loops still handle pauses at different points.

## Configuration and code both matter

Configuration supplies compatible recordings. Code chooses a song for the band
and starts each recording at the same position on Unity's audio clock.

For example, `182_37-Tavern.wav` and `182_50-Tavern.wav` share the song name
`Tavern`. That suffix is case-sensitive. It must identify the same composition,
tempo, arrangement, and start point. Separate drum/flute/lute parts work if
exported against that same timeline. Complete mixes also work, but playing several
copies can make the result louder or produce interference. This version does not
detect duplicate arrangements, remix instruments, or synchronize sprite animation.

Extra solo songs are allowed. A trio chooses only suffixes present for all three
members. With no shared playable song, the entire band stays silent and logs why;
a missing part never falls back to an unrelated track or the unsuffixed base WAV.

## Group settings

Existing musician JSONs work without edits. These optional fields are merged into
each sprite's existing JSON; preserve its volume, distance and other settings:

```json

{
  "isMusician": true,
  "loop": true,
  "musicianSyncGroup": "",
  "musicianGroupRadius": 12.0
}

```

- Empty group labels enable automatic grouping of nearby musicians. Different
  labels, such as `stage-a` and `stage-b`, keep nearby ensembles separate.

- Every pair in a group must be within the smaller configured radius. The default
  is 12 world units; the accepted range is 0.5f-100f. Groups must share a Unity scene.

- Distance grouping does not recognize rooms or walls. Use smaller radii or
  different labels where necessary. Labels belong to sprite-key JSONs: two placed
  copies of the same key cannot receive different labels through these JSONs alone.

- `randomize` is ignored for musicians; the conductor chooses their songs. Other
  randomized effects retain their own playback and cannot change musician songs.

- Looping musicians are controlled by the conductor. Frame-triggered one-shots
  are suppressed on musician sources so unrelated sounds cannot intrude on a part.

## What the conductor does

1. Finds active musician sprites twice per second and waits 0.75 seconds after a
   group forms. This gives discovery scans time to populate a stage.

2. Intersects the members' song suffixes, chooses one, and loads all needed parts.

3. Checks decoded durations. Parts differing by more than 100 ms are rejected.
   A smaller difference is treated as export padding; the next song is governed
   by the shortest part. Equal durations still cannot prove musical compatibility.

4. Queues every audible part for the same audio-clock start, 150 ms ahead. Pitch
   remains 1 and Doppler is disabled for these sources to prevent speed changes.

5. Freezes the group cursor on pause. On resume, all audible parts are scheduled
   together from that cursor. Leaving hearing range stops only that local source;
   returning joins the group's current song position.
   
6. Advances the playlist once per group. New/destroyed musicians cause regrouping
   and a fresh coordinated song after the settling delay. Range changes alone do
   not alter membership. World transitions cancel pending requests and starts.

Songs load sequentially per band and come from the existing shared clip cache.
A failed load or incompatible length excludes that song for the group's lifetime.
Requests time out after 15 seconds. If nothing compatible remains, one `blocked`
event explains the silence. Restart after editing files; filenames and JSONs are
cached. There is a small scheduling/loading gap between songs; this is not a
gapless mixer. An inaudible band does not preload its next song.

## Debugging

The existing logger still writes `<loaded mod directory>/Logs/SSF/ssf.log` and
rotates the previous session to `ssf-prev.log`. Search for `[Ensemble]`:

| Event | Plain-language meaning |
| --- | --- |
| `formed`, `member` | Group identity, member IDs, sprite keys and shared songs |
| `selected`, `load` | Song selected and a part being loaded |
| `timeline`, `scheduled` | Shared audio-clock start and each source's seek cursor |
| `pause`, `resume` | Saved group song position |
| `sample` | About every 10 seconds: playing/virtual state and cursor difference |
| `recover` | A stopped source rejoined the current group position |
| `rejected`, `blocked` | Unusable part, mismatched duration, or no shared song |
| `song-end`, `retired` | Group advances or is removed/reset |

`driftMs` compares Unity's reported sample cursor with the conductor. It is a
diagnostic estimate, not a measurement of audible speaker timing. Virtual voices
may advance without being mixed. This version does not repeatedly seek a playing
source to chase small reported differences. Device voice limits still apply.

`audit_musicians.py` is a read-only, standard-library Python 3 tool. Pass the
SpriteSounds directory and optionally `--keys 182_37 182_50` to check a prospective
group's common filenames and WAV durations without launching the game. With no
keys it compares all musician configs; runtime grouping is local, not library-wide.

