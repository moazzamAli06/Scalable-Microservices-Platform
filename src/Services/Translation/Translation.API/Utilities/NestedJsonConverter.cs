using Newtonsoft.Json;

namespace Translation.API.Utilities
{
    public class TranslationService
    {
        private readonly string _filePath;

        public TranslationService(IWebHostEnvironment environment)
        {
            // Store the JSON file in the project root or a specific folder
            _filePath = Path.Combine(environment.ContentRootPath, "translations.json");
            // Ensure the Data directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath));
            // Ensure the JSON file exists
            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");
        }

        public async Task<List<Models.Translation>> GetTranslationsAsync()
        {
            var json = await File.ReadAllTextAsync(_filePath);

            return JsonConvert.DeserializeObject<List<Models.Translation>>(json) ?? new List<Models.Translation>();
        }

        public async Task SaveTranslationsAsync(List<Models.Translation> translations)
        {
            var json = JsonConvert.SerializeObject(translations);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<Models.Translation> AddTranslationAsync(Models.Translation translation)
        {
            var translations = await GetTranslationsAsync();
            translation.Id = translations.Any() ? translations.Max(t => t.Id) + 1 : 1;
            translations.Add(translation);
            await SaveTranslationsAsync(translations);
            return translation;
        }

        public async Task<Models.Translation> UpdateTranslationAsync(int id, Models.Translation updatedTranslation)
        {
            var translations = await GetTranslationsAsync();
            var existing = translations.FirstOrDefault(t => t.Id == id);
            if (existing == null)
                return null;

            existing.Key = updatedTranslation.Key;
            existing.Value = updatedTranslation.Value;
            existing.LanguageCode = updatedTranslation.LanguageCode;
            existing.Status = updatedTranslation.Status;

            await SaveTranslationsAsync(translations);
            return existing;
        }

        public async Task<bool> DeleteTranslationAsync(int id)
        {
            var translations = await GetTranslationsAsync();
            var translation = translations.FirstOrDefault(t => t.Id == id);
            if (translation == null)
                return false;

            translations.Remove(translation);
            await SaveTranslationsAsync(translations);
            return true;
        }
    }
    public class NestedJsonConverter
    {
        public static Dictionary<string, object> ConvertToNestedStructureByLanguage(List<Models.Translation> translations)
        {
            var result = new Dictionary<string, object>();

            // Group translations by language code
            var byLanguage = translations
                .GroupBy(t => t.LanguageCode)
                .ToDictionary(g => g.Key, g => g.ToDictionary(t => t.Key, t => t.Value));

            foreach (var language in byLanguage)
            {
                var languageDict = new Dictionary<string, object>();

                // Convert each language's flat key-value pairs to nested structure
                foreach (var translation in language.Value)
                {
                    var keys = translation.Key.Split('.');
                    var current = languageDict;

                    for (int i = 0; i < keys.Length - 1; i++)
                    {
                        if (!current.ContainsKey(keys[i]))
                        {
                            current[keys[i]] = new Dictionary<string, object>();
                        }
                        current = (Dictionary<string, object>)current[keys[i]];
                    }

                    current[keys[keys.Length - 1]] = translation.Value;
                }

                result[language.Key] = languageDict;
            }

            return result;
        }

        public static Dictionary<string, string> ConvertToFlatStructure(string lang, List<Models.Translation> translations)
        {
            var result = new Dictionary<string, string>();

            foreach (var translation in translations.Where(x => x.LanguageCode == lang))
            {
                // Since we want a flat structure without language code prefix,
                // use the Key directly as it already contains the dot-separated structure
                result[translation.Key] = translation.Value;
            }

            return result;
        }
    }
}
