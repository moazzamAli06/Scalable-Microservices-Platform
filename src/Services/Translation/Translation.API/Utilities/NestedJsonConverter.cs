using Newtonsoft.Json;
using Promentum.Shared.Common.Dtos;
namespace Translation.API.Utilities
{
    public class NestedJsonConverter
    {
        public static Dictionary<string, object> ConvertToNestedStructureByLanguage(List<TranslationDto> translations)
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

        public static Dictionary<string, string> ConvertToFlatStructure(string lang, List<TranslationDto> translations)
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
