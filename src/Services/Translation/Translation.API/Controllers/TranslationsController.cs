using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Translation.API.Data;
using Translation.API.Dtos;
using Translation.API.Models;
using Translation.API.Utilities;

namespace Translation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TranslationsController : Controller
    {
        private readonly JsonStorageService _storageService;

        public TranslationsController(JsonStorageService storageService)
        {
            _storageService = storageService;
        }

        // GET: api/translations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TranslationDto>>> GetTranslations()
        {
            var translations = await _storageService.ReadTranslationsAsync();
            return Ok(translations.Select(t => new TranslationDto
            {
                Id = t.Id,
                Key = t.Key,
                LanguageCode = t.LanguageCode,
                Value = t.Value
            }));
        }

        // GET: api/translations/key/auth.login.title
        [HttpGet("key/{key}")]
        public async Task<ActionResult<IEnumerable<TranslationDto>>> GetTranslationsByKey(string key)
        {
            var translations = await _storageService.ReadTranslationsAsync();
            var filtered = translations.Where(t => t.Key == key)
                .Select(t => new TranslationDto
                {
                    Id = t.Id,
                    Key = t.Key,
                    LanguageCode = t.LanguageCode,
                    Value = t.Value
                })
                .ToList();

            if (!filtered.Any())
            {
                return NotFound();
            }

            return Ok(filtered);
        }

        // GET: api/translations/download/{languageCode}
        [HttpGet("download/{languageCode}")]
        public async Task<IActionResult> DownloadTranslations(string languageCode)
        {
            var translations = await _storageService.ReadTranslationsAsync();
            var filtered = translations
                .Where(t => t.LanguageCode == languageCode)
                .ToDictionary(t => t.Key, t => t.Value);

            var nested = NestedJsonConverter.ConvertToNestedStructure(filtered);

            var json = JsonSerializer.Serialize(nested, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            return File(bytes, "application/json", $"translations_{languageCode}.json");
        }

        // POST: api/translations
        [HttpPost]
        public async Task<ActionResult<TranslationDto>> CreateTranslation(CreateTranslationDto createDto)
        {
            var translations = await _storageService.ReadTranslationsAsync();
            var translation = new Models.Translation
            {
                Id = await _storageService.GetNextIdAsync(),
                Key = createDto.Key,
                LanguageCode = createDto.LanguageCode,
                Value = createDto.Value,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            translations.Add(translation);
            await _storageService.WriteTranslationsAsync(translations);

            var result = new TranslationDto
            {
                Id = translation.Id,
                Key = translation.Key,
                LanguageCode = translation.LanguageCode,
                Value = translation.Value
            };

            return CreatedAtAction(nameof(GetTranslations), new { id = translation.Id }, result);
        }

        // PUT: api/translations/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTranslation(int id, CreateTranslationDto updateDto)
        {
            var translations = await _storageService.ReadTranslationsAsync();
            var translation = translations.FirstOrDefault(t => t.Id == id);
            if (translation == null)
            {
                return NotFound();
            }

            translation.Key = updateDto.Key;
            translation.LanguageCode = updateDto.LanguageCode;
            translation.Value = updateDto.Value;
            translation.UpdatedAt = DateTime.UtcNow;

            await _storageService.WriteTranslationsAsync(translations);
            return NoContent();
        }

        // DELETE: api/translations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTranslation(int id)
        {
            var translations = await _storageService.ReadTranslationsAsync();
            var translation = translations.FirstOrDefault(t => t.Id == id);
            if (translation == null)
            {
                return NotFound();
            }

            translations.Remove(translation);
            await _storageService.WriteTranslationsAsync(translations);
            return NoContent();
        }
    }
}
