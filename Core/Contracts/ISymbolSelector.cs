namespace FunSlot.Core.Contracts
{
    public interface ISymbolSelector
    {
        string Select(string[] symbols, int[] cumulativeWeights);
    }
}
