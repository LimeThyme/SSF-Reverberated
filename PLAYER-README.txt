Sprite Sound Framework - Reverberated 1.4.3

Reverberated gives sprites positional sound, keeps animal sounds from cutting each other off and helps nearby musicians play the same song together.

What changed in 1.4.3

Another mod loading a second copy of Harmony could leave every sprite silent. SSF now checks which copy it shares with Daggerfall.Harmony. If both use the supported copy, SSF warns once and continues its startup checks. In Barum’s test, blacksmith sounds returned with Better Town Performance enabled and both libraries loaded. Thanks to Barum for helping track this down!

Installation

1. Use the ZIP for your DFU executable. Choose Windows for Windows DFU under Proton.
2. Close DFU. Extract the .dfmod into the active StreamingAssets/Mods folder. Replace any previous SSF edition. Keep your sound packs.
3. Enable Daggerfall.Harmony before Reverberated. Use provider 2.4.2.2 or later with 0Harmony 2.4.2.0. The provider is available at https://www.nexusmods.com/daggerfallunity/mods/1192
4. Keep sound files and their JSON settings under StreamingAssets/Sound/SpriteSounds. Preserve filename case. Flat Replacer is optional.

Troubleshooting

Enable Mod Logging in Mod Options and restart. Check Mods/Logs/SSF/ssf.log and Mods/Logs/SSF/ssf-prev.log. A warning with binding=accepted extras=1 followed by stage=ready hooks-retained=true means startup succeeded. A rejected binding requires attention. Check provider version, order and duplicate installations. Leave other mods’ DLLs alone.

The blacksmith clangs provide atmosphere and can play independently of the hammer animation. Barum’s test covered sprite audio in one configuration. The source package contains the test report, full changelog and build instructions.

AI Disclaimer: This mod and patch were written with Generative AI. For the patch itself, I used ChatGPT
then switched to Codex.

If that is a deal breaker, I completely understand and don't necessarily disagree
with your position. I started on this rabbit hole just because I wanted to fix a mod that was breaking my
game when exiting interiors and I am unfamiliar with C#.

It is my hope that one day, after dusting off my App Dev Degree and taking on the task of learning C#, I may return to this mod and hand rewrite it.
As it stands now, I want to at least have an open source patch with as much documentation as possible out
there for more talented individuals to come after and make the most out of this code and patch.
