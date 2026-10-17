using Microsoft.Extensions.Configuration;
using System.IO;
using System.Text.Json;

namespace DOTA2EnemiesItemHolder.CONFIGS
{
    public static class ConfigService
    {
        // Путь к конфигу
        private const string FilePath = "config.json";
        private static readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web) { WriteIndented = true };

        // Загрузка конфига
        public static DefaultConfig Load()
        {
            var builder = new ConfigurationBuilder().AddJsonFile(FilePath, optional: true);
            var config = builder.Build();

            return config.Get<DefaultConfig>() ?? new DefaultConfig();
        }

        // Сохранение конфига
        public static void Save(DefaultConfig positions)
        {
            var jsonString = JsonSerializer.Serialize(positions, _options);
            File.WriteAllText(FilePath, jsonString);
        }
    }
}
