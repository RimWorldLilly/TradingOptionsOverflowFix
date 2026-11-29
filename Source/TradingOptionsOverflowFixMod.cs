using System.Reflection;
using HarmonyLib;
using Verse;

namespace Lilly.TradingOptionsOverflowFix
{
    [StaticConstructorOnStartup]
    internal static class TradingOptionsOverflowFixStartup
    {
        static TradingOptionsOverflowFixStartup()
        {
            new Harmony("lilly.tradingoptionsoverflowfix")
                .PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
