using System;
using System.Collections.Generic;
using HarmonyLib;
using ManaOdyssey;
using ManaOdyssey.Core;
using ManaOdyssey.Vfx;
using ManaOdyssey.Vfx.Core;
using RimWorld;
using RimWorld.Planet;
using ShadowMonarch;
using UnityEngine;
using VanillaPsycastsExpanded;
using VEF.Abilities;
using Verse;
using Ability = VEF.Abilities.Ability;
using AbilityDef = VEF.Abilities.AbilityDef;

namespace ManaOdysseyShadowMonarchCompat
{
    [StaticConstructorOnStartup]
    internal static class Startup
    {
        static Startup()
        {
            new Harmony("MissFloWo.ManaOdysseyShadowMonarchCompat").PatchAll();
            Log.Message("[Mana Odyssey - Shadow Monarch] Mana cost, cast-training, kill-credit, and ISEKAI chest-protection patches loaded.");
        }
    }

    internal static class ShadowMonarchMana
    {
        internal static bool IsTarget(AbilityDef def)
        {
            return def != null && def.defName != null &&
                   def.defName.StartsWith("SM_", StringComparison.Ordinal);
        }

        internal static float Cost(AbilityExtension_Psycast extension, Pawn pawn)
        {
            if (extension == null || pawn == null) return 0f;

            CompManaCast mana = pawn.TryGetComp<CompManaCast>();
            if (mana == null) return 0f;

            float factor = 1f;
            StatDef costFactor = DefDatabase<StatDef>.GetNamedSilentFail("VPE_PsyfocusCostFactor");
            if (costFactor != null) factor = pawn.GetStatValue(costFactor);

            return Mathf.Max(0f, extension.psyfocusCost * factor * mana.MaxMana);
        }

        internal static bool HasMana(Pawn pawn, AbilityExtension_Psycast extension)
        {
            if (pawn == null) return false;
            CompManaCore core = pawn.TryGetComp<CompManaCore>();
            CompManaCast mana = pawn.TryGetComp<CompManaCast>();
            if (core == null || !core.IsMage || mana == null) return false;
            if (ManaCastUtility.FreeMana) return true;
            return mana.Mana >= Cost(extension, pawn);
        }
    }

    // Tracks spell-damaged victims until they die, so delayed deaths retain caster credit.
    internal static class SpellKillAttributionTracker
    {
        private struct AttributionEntry
        {
            public Pawn Caster;
            public int ExpireTick;
        }

        private const int AttributionWindowTicks = 600;
        private static readonly Dictionary<int, AttributionEntry> RecentSpellVictims =
            new Dictionary<int, AttributionEntry>();

        internal static void Clear()
        {
            RecentSpellVictims.Clear();
        }

        internal static void RecordSpellHarm(Pawn victim, Pawn caster)
        {
            if (victim == null || caster == null || victim == caster) return;

            int now = Find.TickManager?.TicksGame ?? 0;
            RecentSpellVictims[victim.thingIDNumber] = new AttributionEntry
            {
                Caster = caster,
                ExpireTick = now + AttributionWindowTicks
            };
        }

        internal static bool TryConsumeCaster(Pawn victim, out Pawn caster)
        {
            caster = null;
            if (victim == null) return false;

            int id = victim.thingIDNumber;
            if (!RecentSpellVictims.TryGetValue(id, out AttributionEntry entry))
                return false;

            RecentSpellVictims.Remove(id);

            int now = Find.TickManager?.TicksGame ?? 0;
            if (now > entry.ExpireTick || entry.Caster == null || entry.Caster.Destroyed)
                return false;

            caster = entry.Caster;
            return true;
        }
    }

    [HarmonyPatch(typeof(AbilityExtension_Psycast), nameof(AbilityExtension_Psycast.GetPsyfocusUsedByPawn))]
    internal static class Patch_GetPsyfocusUsedByPawn
    {
        private static bool Prefix(AbilityExtension_Psycast __instance, Pawn pawn, ref float __result)
        {
            if (!ShadowMonarchMana.IsTarget(__instance.abilityDef)) return true;
            __result = 0f;
            return false;
        }
    }

    [HarmonyPatch(typeof(AbilityExtension_Psycast), nameof(AbilityExtension_Psycast.IsEnabledForPawn))]
    internal static class Patch_IsEnabledForPawn
    {
        private static bool Prefix(AbilityExtension_Psycast __instance, Ability ability, ref bool __result, ref string reason)
        {
            if (!ShadowMonarchMana.IsTarget(ability?.def)) return true;

            Pawn pawn = ability.pawn;
            if (__instance.path != null && !__instance.path.CanPawnUnlock(pawn))
            {
                reason = __instance.path.lockedReason;
                __result = false;
                return false;
            }

            if (pawn.Downed)
            {
                reason = "IsIncapped".Translate(pawn.LabelShort, pawn);
                __result = false;
                return false;
            }

            if (!ShadowMonarchMana.HasMana(pawn, __instance))
            {
                CompManaCast mana = pawn.TryGetComp<CompManaCast>();
                float cost = ShadowMonarchMana.Cost(__instance, pawn);
                float have = mana != null ? mana.Mana : 0f;
                reason = "Not enough Mana Odyssey mana (" +
                         Mathf.FloorToInt(have) + " / " + Mathf.CeilToInt(cost) + ").";
                __result = false;
                return false;
            }

            reason = string.Empty;
            __result = true;
            return false;
        }
    }

    [HarmonyPatch(typeof(AbilityExtension_Psycast), nameof(AbilityExtension_Psycast.Cast))]
    internal static class Patch_Cast
    {
        private static bool Prefix(AbilityExtension_Psycast __instance, GlobalTargetInfo[] targets, Ability ability)
        {
            if (!ShadowMonarchMana.IsTarget(ability?.def)) return true;

            CompManaCast mana = ability.pawn.TryGetComp<CompManaCast>();
            float cost = ShadowMonarchMana.Cost(__instance, ability.pawn);
            if (mana != null && (ManaCastUtility.FreeMana || mana.TrySpend(cost))) return false;

            Messages.Message("Not enough Mana Odyssey mana to cast " + ability.def.label + ".",
                ability.pawn, MessageTypeDefOf.RejectInput, false);
            return false;
        }
    }

    [HarmonyPatch(typeof(AbilityExtension_Psycast), nameof(AbilityExtension_Psycast.GetDescription))]
    internal static class Patch_GetDescription
    {
        private static void Postfix(AbilityExtension_Psycast __instance, Ability ability, ref string __result)
        {
            if (!ShadowMonarchMana.IsTarget(ability?.def)) return;
            float cost = ShadowMonarchMana.Cost(__instance, ability.pawn);
            if (cost > 0f)
                __result += (string.IsNullOrEmpty(__result) ? "" : "\n") + "Mana cost: " + cost.ToString("0");
        }
    }

    // Counts a Mana Odyssey spell once when its spell execution reaches SpellCaster.Cast.
    // This is separate from damage and kill attribution, so misses and non-damaging spells count.
    [HarmonyPatch(typeof(SpellCaster), nameof(SpellCaster.Cast))]
    internal static class Patch_SpellCaster_Cast_RecordTraining
    {
        private static void Postfix(Pawn caster, SpellDef spell)
        {
            if (!ShadowMonarchSettings.shadowTrainingEnabled) return;
            if (caster == null || !caster.Spawned || spell?.steps == null || spell.steps.Count == 0) return;
            if (caster.Map == null || caster.Map.GetComponent<MapComponent_Vfx>() == null) return;
            if (!ShadowTrainingGameComp.IsMonarch(caster)) return;

            ShadowTrainingGameComp training = Current.Game?.GetComponent<ShadowTrainingGameComp>();
            training?.RecordAbilityCast(caster);
        }
    }

    // Mana Odyssey's SpellHarm detector distinguishes spell damage from ordinary damage.
    [HarmonyPatch(typeof(Thing), nameof(Thing.PostApplyDamage))]
    internal static class Patch_Thing_PostApplyDamage_SpellAttribution
    {
        private static void Postfix(Thing __instance, DamageInfo dinfo, float totalDamageDealt)
        {
            if (totalDamageDealt <= 0f || !(__instance is Pawn victim)) return;
            if (!(dinfo.Instigator is Pawn caster) || !ShadowTrainingGameComp.IsMonarch(caster)) return;
            if (SpellHarm.Is(victim, dinfo))
                SpellKillAttributionTracker.RecordSpellHarm(victim, caster);
        }
    }

    // Mana Odyssey's area spells can otherwise destroy sealed ISEKAI Dungeons treasure chests.
    // Block only Mana Odyssey spell damage; ordinary damage still follows RimWorld's normal rules.
    [HarmonyPatch]
    internal static class Patch_Thing_TakeDamage_ProtectIsekaiTreasureChests
    {
        private static readonly HashSet<string> ProtectedChestDefs = new HashSet<string>(StringComparer.Ordinal)
        {
            "IsekaiDungeons_TreasureChestPlain",
            "IsekaiDungeons_TreasureChestFine",
            "IsekaiDungeons_TreasureChestGrand",
            "IsekaiDungeons_TreasureChestMythic"
        };

        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Thing), nameof(Thing.TakeDamage), new[] { typeof(DamageInfo) });
        }

        private static bool Prefix(Thing __instance, DamageInfo dinfo)
        {
            return __instance?.def == null ||
                   !ProtectedChestDefs.Contains(__instance.def.defName) ||
                   !SpellHarm.Is(__instance, dinfo);
        }
    }

    // Shadow Monarch already credits direct Pawn-instigator kills. This patch only handles delayed deaths.
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.Kill))]
    internal static class Patch_Pawn_Kill_SpellTrainingCredit
    {
        private static void Prefix(Pawn __instance, DamageInfo? dinfo, Hediff exactCulprit)
        {
            if (__instance == null || __instance.Dead) return;

            if (dinfo.HasValue &&
                dinfo.Value.Instigator is Pawn directInstigator &&
                ShadowTrainingGameComp.IsMonarch(directInstigator))
            {
                SpellKillAttributionTracker.TryConsumeCaster(__instance, out _);
                return;
            }

            if (!ShadowMonarchSettings.shadowTrainingEnabled) return;
            if (!SpellKillAttributionTracker.TryConsumeCaster(__instance, out Pawn spellCaster)) return;

            ShadowTrainingGameComp trainComp = Current.Game?.GetComponent<ShadowTrainingGameComp>();
            if (trainComp != null)
                trainComp.RecordMonarchKill(spellCaster);
        }
    }

    [HarmonyPatch(typeof(Game), nameof(Game.LoadGame))]
    internal static class Patch_Game_LoadGame_ClearSpellAttribution
    {
        private static void Prefix()
        {
            SpellKillAttributionTracker.Clear();
        }
    }

    [HarmonyPatch(typeof(Game), nameof(Game.InitNewGame))]
    internal static class Patch_Game_InitNewGame_ClearSpellAttribution
    {
        private static void Prefix()
        {
            SpellKillAttributionTracker.Clear();
        }
    }
}
