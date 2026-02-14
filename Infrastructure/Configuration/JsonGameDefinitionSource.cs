using System.Text.Json;
using Core.Contracts;
using Core.Domain;
using Core.Domain.ValueObjects;

namespace Infrastructure.Configuration;

public sealed class JsonGameDefinitionSource : IGameDefinitionSource
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    public GameDefinition Load(string dataFilePathOrName)
    {
        var filePath = ResolveDataFilePath(dataFilePathOrName);

        var fileText = File.ReadAllText(filePath);
        var raw = JsonSerializer.Deserialize<RawGameDefinition>(fileText, Options)!;

        var symbols = raw.Symbols
            .Select(symbol => new SymbolDefinition(
                symbol.Id,
                new SymbolCode(symbol.SymbolCode),
                symbol.Name,
                symbol.Type,
                symbol.Payouts,
                symbol.FreeSpins
            ))
            .ToArray();

        var reels = raw.Reels
            .Select(reel => new ReelDefinition(
                reel.Index,
                reel.Weights
            ))
            .ToArray();

        return new GameDefinition(symbols, reels, raw.ReelSymbols);
    }

    private static string ResolveDataFilePath(string dataFilePathOrName)
    {
        return Path.IsPathRooted(dataFilePathOrName) ? dataFilePathOrName : Path.Combine(AppContext.BaseDirectory, dataFilePathOrName);
    }
}