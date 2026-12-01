using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TsebeCareerPrep.Mvc.Controllers;

[AllowAnonymous]
public sealed class SuggestionsController(IHttpClientFactory clients) : Controller
{
    public sealed class SuggestionForm
    {
        [Required, MinLength(5), MaxLength(2000)]
        [Display(Name = "Your suggestion")]
        public string Message { get; set; } = string.Empty;
    }

    [HttpGet]
    public IActionResult Index() => View(new SuggestionForm());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SuggestionForm model, CancellationToken token)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            using var response = await clients.CreateClient("WebsiteAnalytics")
                .PostAsJsonAsync("api/WebsiteAnalytics/suggestions", new { message = model.Message.Trim() }, token);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "We couldn’t send your suggestion right now. Please try again.");
                return View(model);
            }
            ViewBag.Success = "Thank you. Your suggestion has been sent to the team.";
            return View(new SuggestionForm());
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "The server is temporarily unavailable. Please try again.");
            return View(model);
        }
    }
}
