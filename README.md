# Mana Odyssey - Shadow Monarch Compatibility

A RimWorld 1.7 compatibility mod for Shadow Monarch and Mana Odyssey.

## What it does

- Targets Shadow Monarch abilities whose Def names begin with `SM_`.
- Replaces their VPE psyfocus charge with Mana Odyssey mana.
- Converts the original psyfocus cost into the same fraction of the pawn's maximum mana.
  - 0.05 psyfocus cost = 5% of maximum mana.
  - 0.20 psyfocus cost = 20% of maximum mana.
  - 0.70 psyfocus cost = 70% of maximum mana.
- Checks the caster's mana before allowing the ability.
- Spends mana when the ability is cast.
- Shows the mana cost in the ability description.
- Leaves other VPE psycasts untouched.

The cost calculation also respects the pawn's VPE psyfocus-cost-factor stat. Mana Odyssey's free-mana setting is respected.

## Requirements

- RimWorld 1.7
- Harmony
- Mana Odyssey
- Vanilla Expanded Framework
- Vanilla Psycasts Expanded
- Shadow Monarch
- Royalty and any other dependencies required by those mods

## Install

1. Download this repository.
2. Put the extracted folder in RimWorld's Mods folder.
3. Enable Mana Odyssey, VPE, Shadow Monarch, and this compatibility mod.
4. Load this compatibility mod after the required mods.

## Build status

The source code and RimWorld mod metadata are present. The DLL has not yet been compiled or tested in-game. Build the project in Visual Studio with .NET Framework 4.8 and valid paths to your local RimWorld 1.7, Harmony, Mana Odyssey, and VPE assemblies. The project writes the compiled DLL to `1.7/Assemblies/`.

## Cost mapping

The original Shadow Monarch XML costs are fractions of psyfocus. This patch uses those values as fractions of Mana Odyssey's maximum mana reserve. It does not alter Shadow Monarch ability effects, targeting, unlock conditions, or cooldowns.
