using System.Text.Json;

namespace FunSlot.Configuration
{
    public static class GameConfigurationLoader
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public static GameConfiguration LoadFromFile(string configurationFileName)
        {
            string configurationPath = ResolveConfigurationPath(configurationFileName);
            string configurationContent = File.ReadAllText(configurationPath);

            GameConfiguration? gameConfiguration = JsonSerializer.Deserialize<GameConfiguration>(
                configurationContent,
                JsonOptions
            );

            if (gameConfiguration == null)
            {
                throw new InvalidOperationException(
                    $"Cannot deserialize slot configuration file: {configurationFileName}"
                );
            }

            return gameConfiguration;
        }

        private static string ResolveConfigurationPath(string configurationFileName)
        {
            return Path.Combine(AppContext.BaseDirectory, configurationFileName);
        }
    }
}
