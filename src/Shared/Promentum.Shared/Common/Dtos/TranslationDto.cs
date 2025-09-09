namespace Promentum.Shared.Common.Dtos;
public record TranslationDto
    {
        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string LanguageCode { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }