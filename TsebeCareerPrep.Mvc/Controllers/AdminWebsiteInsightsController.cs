using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TsebeCareerPrep.Mvc.Controllers;

[Authorize(Roles = "Administrator,SuperAdministrator")]
public sealed class AdminWebsiteInsightsController(IHttpClientFactory clients) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token)
    {
        using var response = await clients.CreateClient("AuthenticatedInterviewApi")
            .GetAsync("api/WebsiteAnalytics/overview", token);
        if (response.StatusCode == HttpStatusCode.Unauthorized) return Challenge();
        if (response.StatusCode == HttpStatusCode.Forbidden) return Forbid();
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode, "Unable to retrieve website activity.");
        ViewBag.Suggestions = await response.Content.ReadFromJsonAsync<Overview>(cancellationToken: token);
        using var suggestionsResponse = await clients.CreateClient("AuthenticatedInterviewApi")
            .GetAsync("api/WebsiteAnalytics/suggestions", token);
        if (suggestionsResponse.IsSuccessStatusCode)
            ViewBag.Feedback = await suggestionsResponse.Content.ReadFromJsonAsync<List<SuggestionRow>>(cancellationToken: token) ?? new();
        return View(ViewBag.Suggestions as Overview);
    }

    public sealed class Overview
    {
        public int TotalVisits30Days { get; set; }
        public int TotalActions30Days { get; set; }
        public int UniqueVisitors30Days { get; set; }
        public int TotalVisits { get; set; }
        public int NewSuggestions { get; set; }
        public List<CategoryUsage> TopCategories30Days { get; set; } = new();
    }
    public sealed class CategoryUsage { public string Category { get; set; } = string.Empty; public int Sessions { get; set; } }
    public sealed class SuggestionRow { public int Id { get; set; } public string Message { get; set; } = string.Empty; public DateTime SubmittedUtc { get; set; } public string Status { get; set; } = string.Empty; }
}
