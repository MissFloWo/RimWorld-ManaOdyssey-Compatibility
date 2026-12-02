# Mana Odyssey - Shadow Monarch Compatibility

This is a RimWorld 1.7 compatibility mod. It is intended to make Shadow Monarch abilities use Mana Odyssey mana instead of VPE psyfocus.

## Current implementation

- Targets Shadow Monarch ability Defs whose names begin with `SM_`.
- Converts each ability's VPE psyfocus cost into the same fraction of the pawn's Mana Odyssey maximum mana.
  - Example: a 0.20 psyfocus cost becomes 20% of maximum mana.
- Prevents VPE from charging psyfocus for those abilities.
- Checks mana before allowing the ability.
- Spends mana when the ability is cast.
- Leaves non-Shadow-Monarch VPE psycasts unchanged.

## Required mods

- Harmony
- Mana Odyssey
- Vanilla Expanded Framework
- Vanilla Psycasts Expanded
- Shadow Monarch

## Important testing note

This source project has not yet been compiled or tested in RimWorld. The assembly references in the project file assume the standard Steam folder layout. If your mods are installed in a different location, pass the correct paths to MSBuild or update the project properties.

The compatibility patch requires a Mana Odyssey mage core and Mana Odyssey mana component on the caster. It intentionally does not change Shadow Monarch's ability effects, unlock rules, entropy, cooldowns, or targeting.

## Build

Open the project in Visual Studio and build for .NET Framework 4.8. Make sure the reference paths in the project file point to your installed RimWorld 1.7, Mana Odyssey, Harmony, and Vanilla Psycasts Expanded assemblies.

The resulting DLL is written to `1.7/Assemblies/`.
