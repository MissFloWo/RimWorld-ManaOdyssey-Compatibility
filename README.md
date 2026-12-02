# Mana Odyssey - Shadow Monarch Compatibility

A RimWorld 1.7 compatibility mod for Shadow Monarch and Mana Odyssey.

## What it does

- Targets Shadow Monarch abilities whose Def names begin with `SM_`.
- Replaces their VPE psyfocus cost with Mana Odyssey mana.
- Converts the original psyfocus cost into the same fraction of the pawn's maximum mana.
  - 0.05 psyfocus cost = 5% of maximum mana.
  - 0.20 psyfocus cost = 20% of maximum mana.
  - 0.70 psyfocus cost = 70% of maximum mana.
- Checks and spends Mana Odyssey mana when an ability is used.
- Removes the Shadow Monarch ability's requirement for a VPE psycaster implant, psyfocus, and VPE entropy.
- Keeps VPE path unlock restrictions.
- Leaves other VPE psycasts unchanged.

The cost calculation respects the pawn's VPE psyfocus-cost-factor stat. Mana Odyssey's God mode free-mana setting is respected.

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

The source is included. The compiled DLL is generated locally because the build needs your installed RimWorld and mod assemblies.

1. Install the .NET 10 SDK.
2. Download this repository using the green Code button, then Download ZIP.
3. Extract the ZIP.
4. Open the extracted folder.
5. Open the `Build` folder.
6. Double-click `Build.bat`.
7. If the build succeeds, the DLL will be created at `1.7/Assemblies/ManaOdysseyShadowMonarchCompat.dll`.

The build script searches your RimWorld Mods folder and Steam Workshop folder for the required mod assemblies. It also expects the RimWorld 1.7 game assemblies in the game folder.

## Install

After building, place the extracted compatibility mod folder in:

`C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods`

Enable this mod after Harmony, Mana Odyssey, Vanilla Expanded Framework, Vanilla Psycasts Expanded, and Shadow Monarch.

## Status

The source currently builds successfully against the reported RimWorld 1.7 installation. In-game behavior has not yet been verified.
