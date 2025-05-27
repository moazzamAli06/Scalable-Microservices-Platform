using System.ComponentModel.DataAnnotations;

namespace Translation.API.Dtos
{
    public class CreateTranslationDto
    {
        [Required]
        [RegularExpression(@"^[\w]+(\.[\w]+)*$", ErrorMessage = "Invalid key format. Use dot notation (e.g., 'auth.login.title')")]
        public string Key { get; init; } = string.Empty;

        [Required]
        [RegularExpression("^[a-z]{2}(-[A-Z]{2})?$", ErrorMessage = "Invalid language code format. Use ISO 639-1 (e.g., 'en', 'es', 'fr-FR')")]
        public string LanguageCode { get; init; } = string.Empty;

        [Required]
        public string Value { get; init; } = string.Empty;
    }
}
