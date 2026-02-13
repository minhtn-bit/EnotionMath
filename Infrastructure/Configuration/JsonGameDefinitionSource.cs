using System.Text.Json;
using FunSlot.Core.Domain;
using FunSlot.Core.Domain.ValueObjects;
using FunSlot.Core.Contracts;

namespace FunSlot.Infrastructure.Configuration
{
    public sealed class JsonGameDefinitionSource : IGameDefinitionSource
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public GameDefinition Load(string dataFilePathOrName)
        {
            string filePath = ResolveDataFilePath(dataFilePathOrName);

            string fileText = File.ReadAllText(filePath);
            RawGameDefinition raw = JsonSerializer.Deserialize<RawGameDefinition>(fileText, Options)!;

            SymbolDefinition[] symbols = raw.Symbols
                .Select(symbol => new SymbolDefinition(
                    symbol.Id,
                    new SymbolCode(symbol.SymbolCode),
                    symbol.Name,
                    symbol.Type,
                    symbol.Payouts,
                    symbol.FreeSpins
                ))
                .ToArray();

            ReelDefinition[] reels = raw.Reels
                .Select(reel => new ReelDefinition(
                    reel.Index,
                    reel.Weights
                ))
                .ToArray();

            return new GameDefinition(symbols, reels, raw.ReelSymbols);
        }

        private static string ResolveDataFilePath(string dataFilePathOrName)
        {
            if (Path.IsPathRooted(dataFilePathOrName))
            {
                return dataFilePathOrName;
            }

            return Path.Combine(AppContext.BaseDirectory, dataFilePathOrName);
        }
    }
}
