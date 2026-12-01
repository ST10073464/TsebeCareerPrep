using System.ComponentModel.DataAnnotations;

namespace TsebeCareerPrep.Api.Models;

public sealed class UserSuggestion
{
    public int Id { get; set; }
    [Required, MaxLength(2000)] public string Message { get; set; } = string.Empty;
    [MaxLength(450)] public string? UserId { get; set; }
    public DateTime SubmittedUtc { get; set; } = DateTime.UtcNow;
    [Required, MaxLength(20)] public string Status { get; set; } = "New";
}
