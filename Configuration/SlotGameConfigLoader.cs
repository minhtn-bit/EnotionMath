using System.Text.Json;

namespace FunSlot.Configuration
{
    public static class SlotGameConfigLoader
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public static SlotGameConfig LoadFromFile(string configFileName)
        {
            string configPath = ResolveConfigPath(configFileName);
            string content = File.ReadAllText(configPath);

            SlotGameConfig? config = JsonSerializer.Deserialize<SlotGameConfig>(content, JsonOptions);
            if (config == null)
            {
                throw new InvalidOperationException(
                    $"Cannot deserialize slot configuration file: {configFileName}"
                );
            }

            return config;
        }

        private static string ResolveConfigPath(string configFileName)
        {
            return Path.Combine(AppContext.BaseDirectory, configFileName);
        }
    }
}
