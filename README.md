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
- Harmony
- Mana Odyssey
- Vanilla Expanded Framework
- Vanilla Psycasts Expanded
- Shadow Monarch
- Royalty and any other dependencies required by those mods

## Build the DLL on Windows

The source is included, but the compiled DLL is not included yet. Your game files are needed to compile against the correct RimWorld and mod assemblies.

1. Download this repository using the green Code button, then Download ZIP.
2. Extract the ZIP.
3. Open the extracted folder.
4. Double-click `Build.bat`.
5. Wait for the build result. The script searches your local Mods folder and Steam Workshop folder for the required DLL files.
6. If the build succeeds, `1.7/Assemblies/ManaOdysseyShadowMonarchCompat.dll` will be created.

You need the .NET 8 SDK or a compatible .NET SDK installed, plus the .NET Framework 4.8 targeting pack. If the script reports a missing assembly or a build error, send the full error text.

## Install

After a successful build, place the extracted compatibility mod folder in:

`C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods`

Enable this mod after Mana Odyssey, Vanilla Expanded Framework, Vanilla Psycasts Expanded, and Shadow Monarch.

## Status

Source code and metadata are committed. The DLL still needs to be built locally and tested in-game. This is an initial compatibility implementation, not a verified release.
