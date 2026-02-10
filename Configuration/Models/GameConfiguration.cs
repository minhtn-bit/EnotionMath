using System.Text.Json.Serialization;

namespace FunSlot.Configuration
{
    public sealed record GameConfiguration
    {
        [JsonPropertyName("symbols")]
        public SymbolConfiguration[] SymbolConfigurations { get; init; } =
            Array.Empty<SymbolConfiguration>();

        [JsonPropertyName("reelConfigs")]
        public ReelConfiguration[] ReelConfigurations { get; init; } =
            Array.Empty<ReelConfiguration>();

        [JsonPropertyName("baseReel")]
        public string[][] BaseReel { get; init; } = Array.Empty<string[]>();

        [JsonPropertyName("numberScatter")]
        public ScatterCountConfiguration ScatterCountConfiguration { get; init; } =
            new ScatterCountConfiguration();

        [JsonPropertyName("scatterReelDistribution")]
        public WeightedValueDistribution ScatterReelDistribution { get; init; } =
            new WeightedValueDistribution();

        [JsonPropertyName("scatterRowDistribution")]
        public WeightedValueDistribution ScatterRowDistribution { get; init; } =
            new WeightedValueDistribution();
    }

    public sealed record SymbolConfiguration
    {
        [JsonPropertyName("id")]
        public int Identifier { get; init; }

        [JsonPropertyName("code")]
        public string Code { get; init; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; init; } = string.Empty;

        [JsonPropertyName("type")]
        public string SymbolType { get; init; } = string.Empty;

        [JsonPropertyName("paytable")]
        public int[] PayoutByReelCount { get; init; } = Array.Empty<int>();

        [JsonPropertyName("freespin")]
        public int[] FreeSpinByScatterCount { get; init; } = Array.Empty<int>();
    }

    public sealed record ReelConfiguration
    {
        [JsonPropertyName("reelIdx")]
        public int ReelPosition { get; init; }

        [JsonPropertyName("perConfig")]
        public int[] CumulativeWeights { get; init; } = Array.Empty<int>();
    }

    public sealed record ScatterCountConfiguration
    {
        [JsonPropertyName("value")]
        public int[] Values { get; init; } = Array.Empty<int>();

        [JsonPropertyName("percent")]
        public int[] Percentages { get; init; } = Array.Empty<int>();
    }

    public sealed record WeightedValueDistribution
    {
        [JsonPropertyName("value")]
        public int[] Values { get; init; } = Array.Empty<int>();

        [JsonPropertyName("weight")]
        public int[] Weights { get; init; } = Array.Empty<int>();
    }
}
