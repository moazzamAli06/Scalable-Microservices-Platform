using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Translation.API.Data;
using Translation.API.Dtos;
using Translation.API.Models;
using Translation.API.Utilities;

namespace Translation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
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

        // GET: api/translations/download
        [HttpGet("download")]
        public async Task<IActionResult> DownloadTranslations()
        {
            var translations = await _storageService.ReadTranslationsAsync();
            var nested = NestedJsonConverter.ConvertToNestedStructureByLanguage(translations);

            var json = JsonSerializer.Serialize(nested, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            return File(bytes, "application/json", "translations.json");
        }
        // GET: api/translations/download/excel
        [HttpGet("download/excel")]
        public async Task<IActionResult> DownloadTranslationsAsExcel()
        {
            var translations = await _storageService.ReadTranslationsAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Translations");

                // Add headers
                worksheet.Cell(1, 1).Value = "Id";
                worksheet.Cell(1, 2).Value = "Key";
                worksheet.Cell(1, 3).Value = "LanguageCode";
                worksheet.Cell(1, 4).Value = "Value";

                // Add data
                for (int i = 0; i < translations.Count; i++)
                {
                    var translation = translations[i];
                    worksheet.Cell(i + 2, 1).Value = translation.Id;
                    worksheet.Cell(i + 2, 2).Value = translation.Key;
                    worksheet.Cell(i + 2, 3).Value = translation.LanguageCode;
                    worksheet.Cell(i + 2, 4).Value = translation.Value;
                }

                // Auto-fit columns
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var bytes = stream.ToArray();
                    return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "translations.xlsx");
                }
            }
        }

        // POST: api/translations/upload/excel
        [HttpPost("upload/excel")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Invalid file format. Please upload an .xlsx file.");
            }

            var translations = new List<Translation.API.Models.Translation>();
            var keyValidator = new RegularExpressionAttribute(@"^[\w]+(\.[\w]+)*$");
            var langValidator = new RegularExpressionAttribute("^[a-z]{2}(-[A-Z]{2})?$");

            try
            {
                using (var stream = file.OpenReadStream())
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1);
                    var rowCount = worksheet.RowsUsed().Count();

                    if (rowCount < 2)
                    {
                        return BadRequest("Excel file is empty or missing headers.");
                    }

                    // Validate headers
                    var expectedHeaders = new[] { "Id", "Key", "LanguageCode", "Value"};
                    for (int col = 1; col <= 4; col++)
                    {
                        if (worksheet.Cell(1, col).GetString() != expectedHeaders[col - 1])
                        {
                            return BadRequest($"Invalid header at column {col}. Expected '{expectedHeaders[col - 1]}'.");
                        }
                    }

                    for (int row = 2; row <= rowCount; row++)
                    {
                        var translation = new Translation.API.Models.Translation
                        {
                            Id = int.TryParse(worksheet.Cell(row, 1).GetString(), out var id) ? id : 0,
                            Key = worksheet.Cell(row, 2).GetString() ?? string.Empty,
                            LanguageCode = worksheet.Cell(row, 3).GetString() ?? string.Empty,
                            Value = worksheet.Cell(row, 4).GetString() ?? string.Empty,
                            CreatedAt = DateTime.TryParse(worksheet.Cell(row, 5).GetString(), out var createdAt) ? createdAt : DateTime.UtcNow,
                            UpdatedAt = DateTime.TryParse(worksheet.Cell(row, 6).GetString(), out var updatedAt) ? updatedAt : DateTime.UtcNow
                        };

                        if (string.IsNullOrEmpty(translation.Key) || string.IsNullOrEmpty(translation.LanguageCode) || string.IsNullOrEmpty(translation.Value))
                        {
                            return BadRequest($"Invalid data at row {row}: Key, LanguageCode, and Value are required.");
                        }

                        if (!keyValidator.IsValid(translation.Key))
                        {
                            return BadRequest($"Invalid key format at row {row}: Use dot notation (e.g., 'auth.login.title').");
                        }

                        if (!langValidator.IsValid(translation.LanguageCode))
                        {
                            return BadRequest($"Invalid language code format at row {row}: Use ISO 639-1 (e.g., 'en', 'es', 'fr-FR').");
                        }

                        translations.Add(translation);
                    }
                }

                // Merge with existing translations, preserving existing IDs and Updating duplicates
                var existingTranslations = await _storageService.ReadTranslationsAsync();
                var maxId = existingTranslations.Any() ? existingTranslations.Max(t => t.Id) : 0;

                foreach (var translation in translations)
                {
                    if (translation.Id == 0)
                    {
                        translation.Id = ++maxId;
                    }
                    else if (existingTranslations.Any(t => t.Id == translation.Id))
                    {
                        // Update existing translation
                        var existing = existingTranslations.First(t => t.Id == translation.Id);
                        existing.Key = translation.Key;
                        existing.LanguageCode = translation.LanguageCode;
                        existing.Value = translation.Value;
                        existing.UpdatedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        existingTranslations.Add(translation);
                    }
                }

                // Remove duplicates (keep the latest by ID for same key and language code)
                var uniqueTranslations = existingTranslations
                    .GroupBy(t => (t.Key, t.LanguageCode))
                    .Select(g => g.OrderByDescending(t => t.Id).First())
                    .ToList();

                await _storageService.WriteTranslationsAsync(uniqueTranslations);
                return Ok("Translations uploaded successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error processing Excel file: {ex.Message}");
            }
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
