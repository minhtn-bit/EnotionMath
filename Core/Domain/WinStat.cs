using Core.Domain.ValueObjects;

namespace Core.Domain;

public sealed class WinStat(
    SymbolCode symbolCode,
    string symbolName,
    int reelCount)
{
    public SymbolCode SymbolCode { get; } = symbolCode;
    public string SymbolName { get; } = symbolName;
    public int ReelCount { get; } = reelCount;
    public long HitCount { get; private set; }
    public long WayCount { get; private set; }
    public long TotalPayout { get; private set; }

    public void Add(long ways, long payout)
    {
        HitCount++;
        WayCount += ways;
        TotalPayout += payout;
    }
}