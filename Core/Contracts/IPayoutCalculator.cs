using Core.Domain;

namespace Core.Contracts;

public interface IPayoutCalculator
{
    long Calculate(Grid grid, WinStatBook? stats = null);
}