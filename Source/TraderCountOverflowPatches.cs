using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.TradingOptionsOverflowFix
{
    internal static class TraderCountGuard
    {
        internal const int Maximum = 2000000000;

        internal static int Clamp(int value)
        {
            return value < 0 || value >= Maximum ? Maximum : value;
        }
    }

    // Trading Options multiplies the vanilla RandomCountOf result by a wealth
    // factor and casts it back to int in its own postfix. Run after that patch
    // so both an oversized positive value and an overflowed negative value are
    // corrected before stock generators consume the result.
    [HarmonyPatch(typeof(StockGenerator), "RandomCountOf", new Type[] { typeof(ThingDef) })]
    [HarmonyAfter("joseasoler.TradingOptions")]
    internal static class StockGenerator_RandomCountOf_OverflowFix
    {
        [HarmonyPostfix]
        private static void Postfix(ref int __result)
        {
            __result = TraderCountGuard.Clamp(__result);
        }
    }



    [HarmonyPatch(typeof(StockGeneratorUtility), nameof(StockGeneratorUtility.TryMakeForStock),
        new Type[] { typeof(ThingDef), typeof(int), typeof(Faction) })]
    internal static class StockGeneratorUtility_TryMakeForStock_OverflowFix
    {
        [HarmonyPrefix]
        private static void Prefix(ref int count)
        {
            count = TraderCountGuard.Clamp(count);
        }
    }

    // Tradeable sums several inventory stacks using int. Guard the trader side
    // only, leaving the colony's own inventory count untouched.
    [HarmonyPatch(typeof(Tradeable), nameof(Tradeable.CountHeldBy), new Type[] { typeof(Transactor) })]
    internal static class Tradeable_CountHeldBy_OverflowFix
    {
        [HarmonyPostfix]
        private static void Postfix(Transactor __0, ref int __result)
        {
            if (__0 == Transactor.Trader)
                __result = TraderCountGuard.Clamp(__result);
        }
    }

    [HarmonyPatch(typeof(Tradeable), nameof(Tradeable.CountPostDealFor), new Type[] { typeof(Transactor) })]
    internal static class Tradeable_CountPostDealFor_OverflowFix
    {
        [HarmonyPostfix]
        private static void Postfix(Transactor __0, ref int __result)
        {
            if (__0 == Transactor.Trader)
                __result = TraderCountGuard.Clamp(__result);
        }
    }

    // Trade ships expose their silver stock through CountHeldOf.
    [HarmonyPatch(typeof(TradeShip), nameof(TradeShip.CountHeldOf),
        new Type[] { typeof(ThingDef), typeof(ThingDef) })]
    internal static class TradeShip_CountHeldOf_OverflowFix
    {
        [HarmonyPostfix]
        private static void Postfix(ref int __result)
        {
            __result = TraderCountGuard.Clamp(__result);
        }
    }

    // Legacy/other callers can directly increment an existing trade-ship stack.
    // Correct that stored stack as well as its getter result.
    [HarmonyPatch(typeof(TradeShip), nameof(TradeShip.ChangeCountHeldOf),
        new Type[] { typeof(ThingDef), typeof(ThingDef), typeof(int) })]
    internal static class TradeShip_ChangeCountHeldOf_OverflowFix
    {
        [HarmonyPostfix]
        private static void Postfix(TradeShip __instance, ThingDef __0, ThingDef __1)
        {
            if (__instance == null)
                return;

            ThingOwner things = __instance.GetDirectlyHeldThings();
            for (int i = 0; i < things.Count; i++)
            {
                Thing thing = things[i];
                if (thing != null && thing.def == __0 && thing.Stuff == __1)
                {
                    thing.stackCount = TraderCountGuard.Clamp(thing.stackCount);
                    return;
                }
            }
        }
    }

    // ThingOwner also exposes aggregate stack counts. Restrict this guard to
    // ship-owned inventories so unrelated containers are not changed.
    [HarmonyPatch(typeof(ThingOwner), "get_TotalStackCount")]
    internal static class ThingOwner_TotalStackCount_TraderOverflowFix
    {
        [HarmonyPostfix]
        private static void Postfix(ThingOwner __instance, ref int __result)
        {
            if (__instance != null && __instance.Owner is TradeShip)
                __result = TraderCountGuard.Clamp(__result);
        }
    }

    [HarmonyPatch(typeof(ThingOwner), nameof(ThingOwner.TotalStackCountOfDef),
        new Type[] { typeof(ThingDef) })]
    internal static class ThingOwner_TotalStackCountOfDef_TraderOverflowFix
    {
        [HarmonyPostfix]
        private static void Postfix(ThingOwner __instance, ref int __result)
        {
            if (__instance != null && __instance.Owner is TradeShip)
                __result = TraderCountGuard.Clamp(__result);
        }
    }
}
