using Core.Domain.ValueObjects;

namespace Core.Domain;

public sealed record GameDefinition(
    SymbolDefinition[] Symbols,
    ReelDefinition[] Reels,
    string[][] ReelSymbols
);

public sealed record SymbolDefinition(
    int Id,
    SymbolCode SymbolCode,
    string Name,
    string Type,
    int[] Payouts,
    int[] FreeSpins
);

public sealed record ReelDefinition(
    int Index,
    int[] Weights
);