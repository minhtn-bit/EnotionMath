# FunSlot

## Code Structure

- `Configuration/`: reads `data.json` and maps values into typed models.
- `Simulation/`: creates symbol grids and calculates win amounts.
- `Statistics/`: collects win records and prints summary tables.

## Flow Logic

1. **Program setup (`Program.cs`)**
   - Load configuration with `GameConfigurationLoader`.
   - Create `SimulationSettings` (`RowCounts`, `SpinCount`, `UseQuasiSequence`).
   - Run `SimulationRunner.Run(...)`.

2. **Simulation initialization (`SimulationRunner`)**
   - Create `SymbolSampler`.
   - Create `SpinGridGenerator`, `PayoutCalculator`, and `WinCombinationCollector`.

3. **Pipeline for each spin**
   - **Create grid (`SpinGridGenerator`)**
     - Create an empty grid from `RowCounts`.
     - Fill each position using `SymbolSampler.SelectSymbol(...)`.
   - **Calculate win (`PayoutCalculator`)**
     - Mark symbols that appear on the first reel.
     - Count symbol occurrences by reel.
     - Calculate way count from left to right until the first missing reel.
     - Read payout from `PayoutByReelCount` using matched reel count.
     - Add spin win amount when payout per way is positive.
   - **Record statistics (`WinCombinationCollector`)**
     - Aggregate by `symbolCode|matchedReelCount`.
     - Track win count, total way count, and total win amount.

4. **Finalize simulation**
   - `SimulationResult` returns:
     - `TotalWinAmount`
     - `AverageWinAmount`
     - `ReturnToPlayerPercent`
     - all win combination records
   - `WinCombinationPrinter` prints the result table.

## Quasi Sequence (Simple)

`UseQuasiSequence` switches sampling from pseudo-random values to a Halton sequence.

- **Pseudo-random**: values are independent but can cluster in short runs.
- **Halton sequence**: values are more evenly distributed across the interval.

Because symbol selection uses cumulative weight ranges, more even input values usually give:

- faster stabilization of return-to-player estimates,
- lower short-run noise for the same spin count.
