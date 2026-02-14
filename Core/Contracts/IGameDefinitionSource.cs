using Core.Domain;

namespace Core.Contracts;

public interface IGameDefinitionSource
{
    GameDefinition Load(string dataFilePathOrName);
}