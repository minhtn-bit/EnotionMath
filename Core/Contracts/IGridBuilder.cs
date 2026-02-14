using Core.Domain;

namespace Core.Contracts;

public interface IGridBuilder
{
    void Fill(Grid grid);
}