using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using TsebeCareerPrep.Mvc.Models;

namespace TsebeCareerPrep.Mvc.Controllers
{
    public class InterviewQuestionsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<InterviewQuestionsController> _logger;

        public InterviewQuestionsController(
            IHttpClientFactory httpClientFactory,
            ILogger<InterviewQuestionsController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Category(int id, CancellationToken cancellationToken)
        {
            if (id <= 0) return BadRequest();

            // This named client uses ApiSettings:BaseUrl in every environment.
            var client = _httpClientFactory.CreateClient("PublicInterviewApi");
            ViewBag.CategoryId = id;
            try
            {
                using var response = await client.GetAsync(
                    $"api/InterviewQuestions/category/{id}", cancellationToken);
                if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
                response.EnsureSuccessStatusCode();
                var questions = await response.Content.ReadFromJsonAsync<List<InterviewQuestionViewModel>>(
                    cancellationToken: cancellationToken);
                return View(questions ?? new List<InterviewQuestionViewModel>());
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Could not retrieve questions for category {CategoryId}.", id);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("Timed out retrieving questions for category {CategoryId}.", id);
            }

            Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            ViewBag.QuestionsUnavailable = true;
            return View(new List<InterviewQuestionViewModel>());
        }
    }
}
