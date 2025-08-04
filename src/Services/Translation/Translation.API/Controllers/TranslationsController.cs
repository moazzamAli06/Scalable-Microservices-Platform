using ClosedXML.Excel;
using DocumentFormat.OpenXml.EMMA;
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
    public class TranslationController : ControllerBase
    {
        private readonly TranslationService _translationService;

        public TranslationController(TranslationService translationService)
        {
            _translationService = translationService;
        }

        // Upload Excel file with pivoted language columns
        [HttpPost("upload")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0; // Reset stream position

                var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheets.First(); // Assuming first worksheet
                var range = worksheet.RangeUsed();
                int rowCount = range.RowCount();
                int colCount = range.ColumnCount();

                var translations = await _translationService.GetTranslationsAsync();
                int maxId = translations.Any() ? translations.Max(t => t.Id) : 0;
                int nextId = maxId + 1;

                // Get language codes from header row (row 1), columns 2 to colCount - 2
                var languageCodes = new List<string>();
                for (int col = 2; col <= colCount - 2; col++)
                {
                    var langCode = worksheet.Cell(1, col).GetString().Trim();
                    if (!string.IsNullOrEmpty(langCode))
                        languageCodes.Add(langCode);
                }

                // Process each row starting from row 2
                for (int row = 2; row <= rowCount; row++)
                {
                    var translationKey = worksheet.Cell(row, 1).GetString().Trim();
                    if (string.IsNullOrEmpty(translationKey))
                        continue; // Skip empty keys

                    var context = worksheet.Cell(row, colCount - 1).GetString().Trim();
                    var status = worksheet.Cell(row, colCount).GetString().Trim();

                    // Process each language column
                    for (int col = 2; col <= colCount - 2; col++)
                    {
                        var languageCode = worksheet.Cell(1, col).GetString().Trim();
                        var value = worksheet.Cell(row, col).GetString().Trim();

                        if (string.IsNullOrEmpty(value))
                            continue; // Skip empty translations

                        var translation = new Models.Translation
                        {
                            Key = translationKey,
                            Value = value,
                            LanguageCode = languageCode,
                            Status = status
                        };

                        // Check if translation exists
                        var existing = translations.FirstOrDefault(t =>
                            t.Key == translation.Key &&
                            t.LanguageCode == translation.LanguageCode);

                        if (existing != null)
                        {
                            // Update existing translation
                            existing.Value = translation.Value;
                            existing.Status = translation.Status;
                        }
                        else
                        {
                            // Add new translation with a new Id
                            translation.Id = nextId++;
                            translations.Add(translation);
                        }
                    }
                }

                await _translationService.SaveTranslationsAsync(translations);
                return Ok("Translations updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error processing file: {ex.Message}");
            }
        }
        // GET: api/translations/download
        [HttpGet("download")]
        public async Task<IActionResult> DownloadTranslations()
        {
            var translations = await _translationService.GetTranslationsAsync();
            var nested = NestedJsonConverter.ConvertToNestedStructureByLanguage(translations);

            var json = JsonSerializer.Serialize(nested, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            return File(bytes, "application/json", "translations.json");
        }
        // Download translations as Excel file with pivoted language columns
        [HttpGet("download/excel")]
        public async Task<IActionResult> DownloadExcel()
        {
            try
            {
                var translations = await _translationService.GetTranslationsAsync();

                // Get unique language codes and keys
                var languageCodes = translations.Select(t => t.LanguageCode).Distinct().OrderBy(l => l).ToList();
                var translationKeys = translations.Select(t => t.Key).Distinct().OrderBy(k => k).ToList();

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Translations");

                    // Add headers
                    worksheet.Cell(1, 1).Value = "Key";
                    for (int i = 0; i < languageCodes.Count; i++)
                    {
                        worksheet.Cell(1, i + 2).Value = languageCodes[i];
                    }
                    worksheet.Cell(1, languageCodes.Count + 3).Value = "Status";

                    // Add data
                    for (int row = 0; row < translationKeys.Count; row++)
                    {
                        var key = translationKeys[row];
                        worksheet.Cell(row + 2, 1).Value = key;

                        foreach (var lang in languageCodes)
                        {
                            var translation = translations.FirstOrDefault(t =>
                                t.Key == key && t.LanguageCode == lang);
                            if (translation != null)
                            {
                                int col = languageCodes.IndexOf(lang) + 2;
                                worksheet.Cell(row + 2, col).Value = translation.Value;
                            }
                        }

                        var firstTranslation = translations.FirstOrDefault(t => t.Key == key);
                        if (firstTranslation != null)
                        {
                            int contextCol = languageCodes.Count + 2;
                            int statusCol = languageCodes.Count + 3;
                            worksheet.Cell(row + 2, statusCol).Value = firstTranslation.Status;
                        }
                    }

                    // AutoFit columns
                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var bytes = stream.ToArray();
                        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "translations.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error generating file: {ex.Message}");
            }
        }

        // CRUD endpoints
        [HttpGet]
        public async Task<IActionResult> GetTranslations()
        {
            var translations = await _translationService.GetTranslationsAsync();
            return Ok(translations);
        }

        [HttpPost]
        public async Task<IActionResult> AddTranslation([FromBody] Models.Translation translation)
        {
            var addedTranslation = await _translationService.AddTranslationAsync(translation);
            return CreatedAtAction(nameof(GetTranslations), new { id = addedTranslation.Id }, addedTranslation);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTranslation(int id, [FromBody] Models.Translation translation)
        {
            var updatedTranslation = await _translationService.UpdateTranslationAsync(id, translation);
            if (updatedTranslation == null)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTranslation(int id)
        {
            var deleted = await _translationService.DeleteTranslationAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}