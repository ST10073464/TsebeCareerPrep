using System.ComponentModel.DataAnnotations;

namespace TsebeCareerPrep.Api.Models;

public sealed class WebsiteActivity
{
    public long Id { get; set; }
    [Required, MaxLength(80)] public string VisitorId { get; set; } = string.Empty;
    [MaxLength(450)] public string? UserId { get; set; }
    [Required, MaxLength(30)] public string ActivityType { get; set; } = "PageView";
    [Required, MaxLength(300)] public string PagePath { get; set; } = string.Empty;
    public DateTime OccurredUtc { get; set; } = DateTime.UtcNow;
}
