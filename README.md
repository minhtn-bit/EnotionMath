# FunSlot

Project đã được khôi phục theo module rõ ràng:

```
Program.cs
Configuration/
  SlotGameConfigLoader.cs
  Models/SlotGameConfig.cs
Simulation/
  SlotSimulationSettings.cs
  SlotSimulationRunner.cs
  SlotSimulationResult.cs
  Reels/ReelGridGenerator.cs
  Sampling/WeightedSymbolSampler.cs
  Payout/PaylinePayoutEvaluator.cs
Statistics/
  WinCombinationStat.cs
  WinCombinationStatsCollector.cs
  WinCombinationStatsConsolePrinter.cs
data.json
```

Chạy:

```bash
dotnet build "Fun Slot.sln"
dotnet run --project FunSlot.csproj
```
