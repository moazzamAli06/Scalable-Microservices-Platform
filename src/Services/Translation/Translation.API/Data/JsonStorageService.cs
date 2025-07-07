using System.Text.Json;
using Translation.API.Models;

namespace Translation.API.Data
{
    public class JsonStorageService
    {
        private readonly string _filePath;
        private readonly object _lock = new object();

        public JsonStorageService(string filePath)
        {
            _filePath = filePath;
            EnsureFileExists();
        }

        private void EnsureFileExists()
        {
            lock (_lock)
            {
                if (!File.Exists(_filePath))
                {
                    File.WriteAllText(_filePath, JsonSerializer.Serialize(new List<Models.Translation>()));
                }
            }
        }

        public async Task<List<Models.Translation>> ReadTranslationsAsync()
        {
            lock (_lock)
            {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Models.Translation>>(json) ?? new List<Models.Translation>();
            }
        }

        public async Task WriteTranslationsAsync(List<Models.Translation> translations)
        {
            lock (_lock)
            {
                var json = JsonSerializer.Serialize(translations, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
        }

        public async Task<int> GetNextIdAsync()
        {
            var translations = await ReadTranslationsAsync();
            return translations.Any() ? translations.Max(t => t.Id) + 1 : 1;
        }
    }
}
