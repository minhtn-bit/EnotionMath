using System.Text.Json.Serialization;

namespace FunSlot.Configuration
{
    public sealed record SlotGameConfig
    {
        [JsonPropertyName("symbols")]
        public SymbolDefinition[] Symbols { get; init; } = Array.Empty<SymbolDefinition>();

        [JsonPropertyName("reelConfigs")]
        public ReelConfig[] ReelConfigs { get; init; } = Array.Empty<ReelConfig>();

        [JsonPropertyName("baseReel")]
        public string[][] BaseReel { get; init; } = Array.Empty<string[]>();

        [JsonPropertyName("numberScatter")]
        public ScatterCountConfig NumberScatter { get; init; } = new ScatterCountConfig();

        [JsonPropertyName("scatterReelDistribution")]
        public WeightedDistribution ScatterReelDistribution { get; init; } = new WeightedDistribution();

        [JsonPropertyName("scatterRowDistribution")]
        public WeightedDistribution ScatterRowDistribution { get; init; } = new WeightedDistribution();
    }

    public sealed record SymbolDefinition
    {
        [JsonPropertyName("id")]
        public int Id { get; init; }

        [JsonPropertyName("code")]
        public string Code { get; init; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; init; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; init; } = string.Empty;

        [JsonPropertyName("paytable")]
        public int[] Paytable { get; init; } = Array.Empty<int>();

        [JsonPropertyName("freespin")]
        public int[] FreeSpin { get; init; } = Array.Empty<int>();
    }

    public sealed record ReelConfig
    {
        [JsonPropertyName("reelIdx")]
        public int ReelIndex { get; init; }

        [JsonPropertyName("perConfig")]
        public int[] CumulativeWeights { get; init; } = Array.Empty<int>();
    }

    public sealed record ScatterCountConfig
    {
        [JsonPropertyName("value")]
        public int[] Values { get; init; } = Array.Empty<int>();

        [JsonPropertyName("percent")]
        public int[] Percents { get; init; } = Array.Empty<int>();
    }

    public sealed record WeightedDistribution
    {
        [JsonPropertyName("value")]
        public int[] Values { get; init; } = Array.Empty<int>();

        [JsonPropertyName("weight")]
        public int[] Weights { get; init; } = Array.Empty<int>();
    }
}
