using FunSlot.Core.Domain;

namespace FunSlot.Core.Contracts
{
    public interface IPayoutCalculator
    {
        long Calculate(Grid grid, WinStatBook? stats = null);
    }
}
