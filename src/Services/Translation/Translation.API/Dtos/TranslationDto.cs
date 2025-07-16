namespace Translation.API.Dtos
{
    public record TranslationDto
    {
        public int Id { get; init; }
        public string Key { get; init; } = string.Empty;
        public string LanguageCode { get; init; } = string.Empty;
        public string Value { get; init; } = string.Empty;
    }
}
