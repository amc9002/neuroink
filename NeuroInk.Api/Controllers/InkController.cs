using Microsoft.AspNetCore.Mvc;

using NeuroInk.Api.Logic;
using NeuroInk.Shared.Models;

using System.Text.Json;

namespace NeuroInk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InkController : ControllerBase
    {
        private readonly InkAnalyzer _analyzer;
        private readonly string _libraryPath;

        public InkController(InkAnalyzer analyzer, string libraryPath)
        {
            _analyzer = analyzer;
            _libraryPath = Path.Combine(Directory.GetCurrentDirectory(), "Library");

            // Ствараем тэчку, калі яе няма
            if (!Directory.Exists(_libraryPath))
            {
                Directory.CreateDirectory(_libraryPath);
            }
        }

        [HttpPost]
        public IActionResult ReceiveStroke([FromBody] StrokeData stroke)
        {
            double length = _analyzer.CalculateLength(stroke);
            double density = _analyzer.CalculateDensity(stroke, length);

            Console.WriteLine($"Даўжыня: {length:F2}, Шчыльнасць: {density:F4}");

            return Ok(new { length, density });
        }

        [HttpPost("save-reference")]
        public IActionResult SaveReference([FromBody] LetterData letter)
        {
            if (letter == null || string.IsNullOrEmpty(letter.Symbol) || letter.Strokes.Count == 0)
            {
                return BadRequest("Няпоўныя дадзеныя літары");
            }

            try
            {
                // 1. Свараем падтэчку для канкрэтнай літары (напр. Library/а)
                // Выкарыстоўваем GetHashCode або іншую праверку, каб пазбегнуць праблем з сімваламі
                string folderPath = Path.Combine(_libraryPath, letter.Symbol);
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // 2. Фармуем імя файла: літара_дата_час_мілісекунды.json
                string fileName = $"{letter.Symbol}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.json";
                string filePath = Path.Combine(folderPath, fileName);

                // 3. Серыялізацыя і захаванне
                var normalizedLetter = _analyzer.NormalizeLetter(letter);
                string json = JsonSerializer.Serialize(normalizedLetter, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(filePath, json);

                return Ok(new { message = $"Захавана: {fileName}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Памылка сервера: {ex.Message}");
            }
        }
    }
}