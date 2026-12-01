using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic.FileIO;

namespace TsebeCareerPrep.Mvc.Controllers;

[Authorize(Roles = "SuperAdministrator")]
public sealed class AdminQuestionImportController : Controller
{
    private readonly IHttpClientFactory _clients;
    public AdminQuestionImportController(IHttpClientFactory clients) => _clients = clients;

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(2_000_000)]
    public async Task<IActionResult> Index(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0 || file.Length > 2_000_000)
        {
            ModelState.AddModelError("", "Choose a CSV file smaller than 2 MB.");
            return View();
        }

        var rows = new List<QuestionRow>();
        var errors = new List<string>();
        try
        {
            await using var stream = file.OpenReadStream();
            using var parser = new TextFieldParser(stream);
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;
            parser.TrimWhiteSpace = false;
            var header = parser.ReadFields();
            var expected = new[] { "CategoryName", "CategoryDescription", "Question", "Answer", "Difficulty", "Active" };
            if (header is null || !header.SequenceEqual(expected, StringComparer.OrdinalIgnoreCase))
                errors.Add("The CSV headers do not match the template. Download a fresh template and keep its header row unchanged.");
            var line = 1;
            while (!parser.EndOfData && errors.Count < 30)
            {
                line++;
                var fields = parser.ReadFields();
                if (fields is null || fields.All(string.IsNullOrWhiteSpace)) continue;
                if (fields.Length != 6) { errors.Add($"Row {line}: expected 6 columns but found {fields.Length}. If a value contains commas, enclose that value in double quotes."); continue; }
                if (string.IsNullOrWhiteSpace(fields[0]) || fields[0].Trim().Length > 100) { errors.Add($"Row {line}: CategoryName is required and must be at most 100 characters."); continue; }
                if (!bool.TryParse(fields[5], out var active)) { errors.Add($"Row {line}: Active must be TRUE or FALSE."); continue; }
                rows.Add(new QuestionRow(line, fields[0].Trim(), fields[1].Trim(), fields[2], fields[3], fields[4], active));
            }
        }
        catch (MalformedLineException)
        {
            errors.Add("The CSV contains a row with invalid quotation marks. Check the file and try again.");
        }

        if (rows.Count == 0 && errors.Count == 0) errors.Add("The file has no question rows.");
        if (rows.Count == 0) { ViewBag.Errors = errors; return View(); }

        using var response = await _clients.CreateClient("AuthenticatedInterviewApi")
            .PostAsJsonAsync("api/InterviewQuestions/admin/import", rows.Select(r => new
            {
                rowNumber = r.RowNumber,
                categoryName = r.CategoryName,
                categoryDescription = r.CategoryDescription,
                questionText = r.Question,
                suggestedAnswer = r.SuggestedAnswer,
                difficultyLevel = r.Difficulty,
                isActive = r.Active
            }), cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized) return Challenge();
        if (response.StatusCode == HttpStatusCode.Forbidden) return Forbid();
        if (!response.IsSuccessStatusCode)
        {
            try
            {
                using var body = await System.Text.Json.JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
                if (body.RootElement.TryGetProperty("errors", out var details) && details.ValueKind == System.Text.Json.JsonValueKind.Array)
                    ViewBag.Errors = details.EnumerateArray().Select(x => x.GetString()).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                else if (body.RootElement.TryGetProperty("message", out var message))
                    ViewBag.Errors = new[] { message.GetString() };
            }
            catch (System.Text.Json.JsonException) { }
            if (ViewBag.Errors is null) ViewBag.Errors = new[] { "The import could not be completed. No questions were saved." };
            return View();
        }

        var result = await response.Content.ReadFromJsonAsync<ImportSummary>(cancellationToken: cancellationToken);
        ViewBag.ImportResult = result;
        ViewBag.Errors = errors.Concat(result?.Rejected ?? Array.Empty<string>()).Concat(result?.Duplicates ?? Array.Empty<string>()).ToList();
        return View();
    }

    private sealed record QuestionRow(int RowNumber, string CategoryName, string CategoryDescription, string Question, string SuggestedAnswer, string Difficulty, bool Active);
    public sealed class ImportSummary
    {
        public int Imported { get; set; }
        public int CategoriesCreated { get; set; }
        public string[] CreatedCategoryNames { get; set; } = Array.Empty<string>();
        public string[] CategoriesReused { get; set; } = Array.Empty<string>();
        public string[] Duplicates { get; set; } = Array.Empty<string>();
        public string[] Rejected { get; set; } = Array.Empty<string>();
    }
}
