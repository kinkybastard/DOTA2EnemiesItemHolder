using System.IO;
using System.Text.Json;

namespace DOTA2EnemiesItemHolder.CONFIGS
{
    public static class HeroesConfigService
    {
        private const string FilePath = "heroes.json";
        private static readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web) { WriteIndented = true };

        public static HeroesConfig Load()
        {
            if (!File.Exists(FilePath))
            {
                // Создаем папку при необходимости
                string directory = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Создаем НОВЫЙ ЭКЗЕМПЛЯР, который заполнит свой список в конструкторе
                var defaultConfig = new HeroesConfig();

                Save(defaultConfig);
                return defaultConfig;
            }

            try
            {
                string jsonString = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<HeroesConfig>(jsonString, _options)
                       ?? new HeroesConfig();
            }
            catch
            {
                return new HeroesConfig();
            }
        }

        public static void Save(HeroesConfig config)
        {
            var jsonString = JsonSerializer.Serialize(config, _options);

            string directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(FilePath, jsonString);
        }
    }
}