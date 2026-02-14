# FunSlot

## Code Structure

- `Core/`: domain models + contracts, no IO/framework dependency.
- `Application/`: simulation orchestration (`SimulationService`).
- `Infrastructure/`: JSON source, symbol selector, grid builder, payout calculator, console writer.
- `App/`: CLI composition root, dependency registration, runtime settings.

## Build & Run

```bash
dotnet build "Fun Slot.sln"
dotnet run --project App/App.csproj
```

## Runtime Options

- File: `App/appsettings.json`
- Sections:
  - `App:DataFile`
  - `Simulation:Rows`
  - `Simulation:Spins`
  - `Simulation:UseQuasi`
- Environment variable prefix: `FUNSLOT_`

## Flow Logic

1. **Composition (`App/Program.cs`)**
   - Build configuration from `appsettings.json` + `FUNSLOT_` environment variables.
   - Register all dependencies with `AddAppServices(...)`.
   - Resolve `SimulationService` and execute one simulation request.

2. **Input binding**
   - `AppSettings` defines the data file location.
   - `SimulationOptions` defines rows, spin count, and quasi mode.

3. **Simulation loop (`SimulationService`)**
   - Create a fresh `Grid` for each spin.
   - Call `IGridBuilder.Fill(...)` to fill the grid symbols.
   - Call `IPayoutCalculator.Calculate(...)` to evaluate payout.
   - Accumulate total payout and aggregate win stats in `WinStatBook`.
≠
4. **Grid generation (`GridBuilder`)**
   - Iterate every reel and row.
   - Call `ISymbolSelector.Select(...)` with symbol list + cumulative weights.
   - Write selected symbol into the target grid cell.

5. **Payout logic (`WaysPayoutCalculator`)**
   - Detect which symbols are active on reel 1.
   - Count occurrences per symbol across each reel.
   - Compute consecutive left-to-right match length and ways.
   - Resolve payout by matched reel count from symbol paytable.
   - Update spin payout and grouped stats (`symbol + reel count`).

6. **Output**
   - `SimulationSummary` returns total payout, average payout, RTP percent, and win stats.
   - `IWinStatsWriter` (`ConsoleWinStatsWriter`) prints the final table.

## Architecture Rules

- `Core` references no higher layer.
- `Application` references only `Core`.
- `Infrastructure` references `Core`, not `Application`.
- `App` composes `Application` + `Infrastructure`.

## Quasi Sequence (Simple)

`UseQuasi` switches sampling from pseudo-random values to a Halton sequence.

- **Pseudo-random**: independent draws, but short windows can cluster.
- **Halton sequence**: low-discrepancy draws that cover the range more evenly.

Because symbol selection maps values into cumulative-weight ranges, quasi values typically:

- stabilize RTP estimates faster,
- reduce short-run variance for the same number of spins.
