# Trading Options Overflow Fix

RimWorld 1.7 companion mod for [Trading Options](https://github.com/RimWorldLilly/TradingOptions).

## What it fixes

Trading Options changes generated stock counts in a postfix on `StockGenerator.RandomCountOf` by multiplying the vanilla integer count by a wealth-scaling factor and converting the result back to `int`. When that value exceeds the signed 32-bit range, the conversion can produce a negative number. The guard in this mod runs after Trading Options' postfix and clamps the result. A prefix guard also clamps the count at `StockGeneratorUtility.TryMakeForStock`, before the generated amount is expanded into inventory stacks.

The same `2,000,000,000` guard is applied to trader-side inventory totals and relevant trade-ship stock count accessors so an aggregate that has already wrapped to a negative value is presented as the cap rather than a negative count.

- Values below zero are changed to `2,000,000,000`.
- Values at or above `2,000,000,000` are changed to `2,000,000,000`.
- Values from `0` through `1,999,999,999` are left unchanged.
- Trader-side guards do not modify the colony-side `Tradeable.CountHeldBy` result.

## Dependencies and load order

- RimWorld 1.7
- Harmony (`brrainz.harmony`)
- Trading Options (`joseasoler.TradingOptions`)

The mod declares both dependencies and loads after Trading Options. No settings are required.

## Build

Run `Build.bat` from the mod root. It builds `Assemblies\TradingOptionsOverflowFix.dll` with .NET SDK 10 and references:

- `Assembly-CSharp.dll` from the RimWorld game folder
- `UnityStubs.dll` from the game managed folder
- Harmony 1.7 from Steam Workshop item `2009463077`

The project defaults `GameRoot` to the standard `Mods\TradingOptionsOverflowFix` location under the RimWorld installation. For a non-standard installation, pass `GameRoot` and `GameManagedPath` as MSBuild properties.

Use `Build.bat /nopause` to skip the final pause.
