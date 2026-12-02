using System;
using HarmonyLib;
using ManaOdyssey;
using ManaOdyssey.Core;
using RimWorld;
using RimWorld.Planet;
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
            Log.Message("[Mana Odyssey - Shadow Monarch] Mana cost patches loaded.");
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
}
