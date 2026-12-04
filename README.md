# Mana Odyssey - Shadow Monarch Compatibility

A RimWorld 1.7 compatibility mod connecting Shadow Monarch abilities and Mana Odyssey's mana and spell systems.

## Features

### Shadow Monarch ability costs
- Shadow Monarch abilities with Def names beginning with `SM_` use Mana Odyssey mana instead of psyfocus.
- Mana cost is based on the ability's original psyfocus cost as a fraction of the pawn's maximum mana.
  - 0.05 psyfocus cost = 5% of maximum mana.
  - 0.20 psyfocus cost = 20% of maximum mana.
  - 0.70 psyfocus cost = 70% of maximum mana.
- Respects the pawn's VPE psyfocus-cost-factor stat.
- Respects Mana Odyssey's free-mana setting.
- Keeps VPE path unlock restrictions.
- Leaves non-Shadow-Monarch VPE psycasts unchanged.

### Shadow Monarch daily training
- A successfully executed Mana Odyssey spell counts toward the Monarch's daily ability-use objective.
- Counts once per spell execution, not once per projectile, VFX step, explosion, or damage tick.
- Misses and non-damaging spells still count.
- Failed casts that never reach spell execution do not count.
- Uses Shadow Monarch's own `RecordAbilityCast` method and training settings.

### Kill training credit
- Mana Odyssey spell damage is tracked against its caster.
- Delayed deaths retain the spell caster's kill credit for a short attribution window.
- Direct kills continue to use Shadow Monarch's normal kill attribution.
- The delayed-death patch avoids double-counting direct kills.

### ISEKAI treasure chest protection
- Mana Odyssey spell damage cannot damage the sealed bronze, silver, gold, or jade treasure chests from ISEKAI Dungeons.
- Ordinary damage to those chests is unchanged.

## Requirements

- RimWorld 1.7
- .NET 10 SDK (for building)
- Harmony
- Mana Odyssey
- Vanilla Expanded Framework
- Vanilla Psycasts Expanded
- Shadow Monarch
- Royalty and any other dependencies required by those mods

## Build on Windows

The compiled DLL is generated locally because the build needs your installed RimWorld and mod assemblies.

1. Install the .NET 10 SDK.
2. Download this repository using the green Code button, then Download ZIP.
3. Extract the ZIP.
4. Open the extracted folder.
5. Open the `Build` folder.
6. Double-click `Build.bat`.
7. If the build succeeds, the DLL will be created at `1.7/Assemblies/ManaOdysseyShadowMonarchCompat.dll`.

The build script searches your RimWorld Mods folder and Steam Workshop folder for the required mod assemblies. It prefers assemblies in a `1.7` folder when available and otherwise uses the first matching installed assembly. Check the paths printed by the script if your installed mod versions differ.

## Install

Place the extracted compatibility mod folder in:

`C:\\Program Files (x86)\\Steam\\steamapps\\common\\RimWorld\\Mods`

Enable this mod after Harmony, Mana Odyssey, Vanilla Expanded Framework, Vanilla Psycasts Expanded, and Shadow Monarch.

## Testing status

The source includes the mana-cost, daily cast-training, and delayed kill-credit patches. The latest source revision still needs a local build and in-game test against your installed RimWorld 1.7 assemblies. A successful earlier build does not verify this latest revision.
