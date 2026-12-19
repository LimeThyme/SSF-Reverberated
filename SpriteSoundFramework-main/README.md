# Sprite Sound Framework - Reverberated 1.4.3 source

These ten C# files build one SSF assembly. The release keeps the code tested by Barum. With Better Town Performance enabled, SSF shared 0Harmony 2.4.2.0 with Daggerfall.Harmony while 2.2.2.0 was also loaded. Both hooks survived startup and the blacksmith sounds returned.

## Building

Use the full source package for BUILD.md, validation records, tests and the project manifest template. The release builds use the ten C# files in the Unity mod’s Source folder with Precompiled enabled. Keep the Harmony build reference outside the mod. At runtime, enable Daggerfall.Harmony 2.4.2.2 or later before SSF. The shared library must be 2.4.2.0.

The source inventory and the Unity project manifest have different file paths. Follow BUILD.md for the matching layout. Players only need the .dfmod for their DFU executable, the provider and a sound pack.

Read the [change guide](SOURCE-CHANGES.md) and [original comparison](ORIGINAL-METHOD-COMPARISON.txt). Keep the [license](LICENSE) and credits when redistributing.
