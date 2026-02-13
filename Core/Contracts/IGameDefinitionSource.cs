using FunSlot.Core.Domain;

namespace FunSlot.Core.Contracts
{
    public interface IGameDefinitionSource
    {
        GameDefinition Load(string dataFilePathOrName);
    }
}
