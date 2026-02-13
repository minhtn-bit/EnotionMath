using System.Text.Json.Serialization;

namespace FunSlot.Infrastructure.Configuration
{
    internal sealed record RawGameDefinition
    {
        [JsonPropertyName("symbols")]
        public RawSymbolDefinition[] Symbols { get; init; } = Array.Empty<RawSymbolDefinition>();

        [JsonPropertyName("reelConfigs")]
        public RawReelDefinition[] Reels { get; init; } = Array.Empty<RawReelDefinition>();

        [JsonPropertyName("baseReel")]
        public string[][] ReelSymbols { get; init; } = Array.Empty<string[]>();
    }

    internal sealed record RawSymbolDefinition
    {
        [JsonPropertyName("id")]
        public int Id { get; init; }

        [JsonPropertyName("code")]
        public string SymbolCode { get; init; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; init; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; init; } = string.Empty;

        [JsonPropertyName("paytable")]
        public int[] Payouts { get; init; } = Array.Empty<int>();

        [JsonPropertyName("freespin")]
        public int[] FreeSpins { get; init; } = Array.Empty<int>();
    }

    internal sealed record RawReelDefinition
    {
        [JsonPropertyName("reelIdx")]
        public int Index { get; init; }

        [JsonPropertyName("perConfig")]
        public int[] Weights { get; init; } = Array.Empty<int>();
    }
}
