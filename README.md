## Code Structure

- `Configuration/`: loads `data.json` into typed models.
- `Simulation/`: runtime engine (sampling, reel grid generation, payout).
- `Statistics/`: win-stat aggregation and console output.

## Flow Logic

1. **Program setup (`Program.cs`)**
   - Load configuration using `SlotGameConfigLoader`.
   - Create `SlotSimulationSettings` (`Rows`, `NumberOfSpins`, `UseQuasiSampling`).
   - Run `SlotSimulationRunner.Run(...)`.

2. **Simulation initialization (`SlotSimulationRunner`)**
   - Build `WeightedSymbolSampler`.
   - Build `ReelGridGenerator`, `PaylinePayoutEvaluator`, and `WinCombinationStatsCollector`.

3. **Per-spin pipeline**
   - **Generate symbols (`ReelGridGenerator`)**
     - Create an empty grid from `Rows`.
     - Fill each cell by sampling from reel symbols using cumulative weights.
   - **Compute payout (`PaylinePayoutEvaluator`)**
     - Activate only symbols that appear on reel 1 (left-to-right rule).
     - Count active symbol occurrences per reel.
     - Compute ways by multiplying counts from left to right until first miss.
     - Use `matchedReels - 1` as paytable index and add payout if paytable value > 0.
   - **Collect stats (`WinCombinationStatsCollector`)**
     - Aggregate by `symbolCode|matchedReels`.
     - Track `HitCount`, `TotalWays`, and `TotalPayout`.

4. **Finalize result**
   - Return `SlotSimulationResult`:
     - `TotalPayout`
     - `AveragePayout`
     - `RtpPercent`
     - Win-combination snapshot
   - Print stats table via `WinCombinationStatsConsolePrinter`.

## Quasi Explanation

`UseQuasiSampling` changes how the simulator generates values in `[0, 1)` before mapping them to symbols via cumulative weights.

- **Random sampling (PRNG)**: each draw is independent. This is correct statistically, but short runs can have clusters and gaps by chance.
- **Quasi sampling (Halton sequence)**: draws are deterministic and designed to cover `[0, 1)` more evenly, with less clumping.

### Why this matters in this simulator

Each sampled value is converted to a symbol using cumulative weight ranges.  
With Halton, those ranges are visited more evenly over early/medium runs, so:

- RTP and hit-rate estimates usually stabilize faster.
- Variance is typically lower for the same number of spins.

In short: **Random = more noise in short runs; Quasi = faster convergence**.
