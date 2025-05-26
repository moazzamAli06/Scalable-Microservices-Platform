namespace Translation.API.Utilities
{
    public class NestedJsonConverter
    {
        public static Dictionary<string, object> ConvertToNestedStructure(Dictionary<string, string> flatTranslations)
        {
            var result = new Dictionary<string, object>();

            foreach (var translation in flatTranslations)
            {
                var keys = translation.Key.Split('.');
                var current = result;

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

            return result;
        }
    }
}
