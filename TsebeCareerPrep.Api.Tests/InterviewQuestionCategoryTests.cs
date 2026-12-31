using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TsebeCareerPrep.Api.Controllers;
using TsebeCareerPrep.Api.Data;
using TsebeCareerPrep.Api.Models;

namespace TsebeCareerPrep.Api.Tests;

public class InterviewQuestionCategoryTests
{
    [Fact]
    public async Task CategoryReturnsActiveQuestionsWithSuggestedAnswers()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new ApplicationDbContext(options);
        db.InterviewCategories.Add(new InterviewCategory { Id = 2, Name = "Administration", IsActive = true });
        db.InterviewQuestions.AddRange(
            new InterviewQuestion { Id = 1, InterviewCategoryId = 2, QuestionText = "How do you plan?", SuggestedAnswer = "Prioritise deadlines.", IsActive = true },
            new InterviewQuestion { Id = 2, InterviewCategoryId = 2, QuestionText = "Hidden question", IsActive = false });
        await db.SaveChangesAsync();

        var controller = new InterviewQuestionsController(db);
        var result = Assert.IsType<OkObjectResult>(await controller.GetQuestionsByCategory(2));
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(result.Value));
        var questions = json.RootElement;
        Assert.Equal(1, questions.GetArrayLength());
        Assert.Equal("Prioritise deadlines.", questions[0].GetProperty("SuggestedAnswer").GetString());
    }

    [Fact]
    public async Task MissingCategoryReturnsNotFound()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new ApplicationDbContext(options);
        var controller = new InterviewQuestionsController(db);
        Assert.IsType<NotFoundObjectResult>(await controller.GetQuestionsByCategory(99));
    }
}
