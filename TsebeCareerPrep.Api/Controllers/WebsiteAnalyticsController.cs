using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TsebeCareerPrep.Api.Data;
using TsebeCareerPrep.Api.Models;

namespace TsebeCareerPrep.Api.Controllers;

[ApiController, Route("api/WebsiteAnalytics")]
public sealed class WebsiteAnalyticsController(ApplicationDbContext db) : ControllerBase
{
    public sealed class VisitRequest
    {
        [Required, MaxLength(80)] public string VisitorId { get; set; } = string.Empty;
        [Required, MaxLength(300)] public string PagePath { get; set; } = string.Empty;
        [Required, MaxLength(30)] public string ActivityType { get; set; } = "PageView";
    }
    public sealed class SuggestionRequest
    {
        [Required, MinLength(5), MaxLength(2000)] public string Message { get; set; } = string.Empty;
    }

    [HttpPost("visit"), AllowAnonymous]
    public async Task<IActionResult> RecordVisit(VisitRequest request)
    {
        if (!request.PagePath.StartsWith('/') || request.PagePath.Contains('?')) return BadRequest();
        db.WebsiteActivities.Add(new WebsiteActivity
        {
            VisitorId = request.VisitorId,
            UserId = User.Identity?.IsAuthenticated == true ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value : null,
            PagePath = request.PagePath,
            ActivityType = request.ActivityType == "Action" ? "Action" : "PageView",
            OccurredUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("suggestions"), AllowAnonymous]
    public async Task<IActionResult> SubmitSuggestion(SuggestionRequest request)
    {
        db.UserSuggestions.Add(new UserSuggestion
        {
            Message = request.Message.Trim(),
            UserId = User.Identity?.IsAuthenticated == true ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value : null
        });
        await db.SaveChangesAsync();
        return Ok(new { message = "Thank you. Your suggestion has been submitted." });
    }

    [HttpGet("overview"), Authorize(Roles = "Administrator,SuperAdministrator")]
    public async Task<IActionResult> Overview()
    {
        var since = DateTime.UtcNow.AddDays(-30);
        var visits = db.WebsiteActivities.Where(x => x.OccurredUtc >= since);
        var pageViews = visits.Where(x => x.ActivityType == "PageView");
        var topCategories = await db.InterviewSessions
            .Where(s => s.StartedAt >= since)
            .GroupBy(s => s.InterviewCategory!.Name)
            .Select(g => new { Category = g.Key, Sessions = g.Count() })
            .OrderByDescending(x => x.Sessions).Take(10).ToListAsync();
        return Ok(new
        {
            TotalVisits30Days = await pageViews.CountAsync(),
            TotalActions30Days = await visits.CountAsync(x => x.ActivityType == "Action"),
            UniqueVisitors30Days = await pageViews.Select(x => x.VisitorId).Distinct().CountAsync(),
            TotalVisits = await db.WebsiteActivities.CountAsync(x => x.ActivityType == "PageView"),
            TopCategories30Days = topCategories,
            NewSuggestions = await db.UserSuggestions.CountAsync(s => s.Status == "New")
        });
    }

    [HttpGet("suggestions"), Authorize(Roles = "Administrator,SuperAdministrator")]
    public async Task<IActionResult> Suggestions() => Ok(await db.UserSuggestions
        .AsNoTracking().OrderByDescending(s => s.SubmittedUtc)
        .Select(s => new { s.Id, s.Message, s.SubmittedUtc, s.Status })
        .Take(200).ToListAsync());
}
