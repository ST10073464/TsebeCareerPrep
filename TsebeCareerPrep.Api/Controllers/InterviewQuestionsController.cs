
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TsebeCareerPrep.Api.Data;
using Microsoft.AspNetCore.Authorization;
using TsebeCareerPrep.Api.Models;

namespace TsebeCareerPrep.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InterviewQuestionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InterviewQuestionsController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public sealed class BulkQuestionImportRow
        {
            public int RowNumber { get; set; }
            public string CategoryName { get; set; } = string.Empty;
            public string? CategoryDescription { get; set; }
            public string QuestionText { get; set; } = string.Empty;
            public string? SuggestedAnswer { get; set; }
            public string DifficultyLevel { get; set; } = "Beginner";
            public bool IsActive { get; set; } = true;
        }

        [HttpPost("admin/import")]
        [Authorize(Roles = "SuperAdministrator")]
        public async Task<IActionResult> ImportQuestions(
            [FromBody] List<BulkQuestionImportRow> rows)
        {
            if (rows.Count == 0 || rows.Count > 500)
                return BadRequest(new { message = "Upload between 1 and 500 question rows." });

            var rejected = new List<string>();
            var levels = new[] { "Beginner", "Intermediate", "Advanced" };
            var validRows = new List<BulkQuestionImportRow>();
            for (var i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var line = row.RowNumber > 1 ? row.RowNumber : i + 2;
                var rowErrors = new List<string>();
                if (string.IsNullOrWhiteSpace(row.CategoryName) || row.CategoryName.Trim().Length > 100) rowErrors.Add("category name is required and must be at most 100 characters");
                if (row.CategoryDescription?.Length > 500) rowErrors.Add("category description cannot exceed 500 characters");
                if (string.IsNullOrWhiteSpace(row.QuestionText) || row.QuestionText.Trim().Length < 5 || row.QuestionText.Length > 1000) rowErrors.Add("question must be 5–1000 characters");
                if (row.SuggestedAnswer?.Length > 2000) rowErrors.Add("answer cannot exceed 2000 characters");
                if (!levels.Contains(row.DifficultyLevel, StringComparer.OrdinalIgnoreCase)) rowErrors.Add("difficulty must be Beginner, Intermediate, or Advanced");
                if (rowErrors.Count > 0) rejected.Add($"Row {line}: {string.Join("; ", rowErrors)}.");
                else validRows.Add(row);
            }

            if (validRows.Count == 0) return Ok(new { imported = 0, categoriesCreated = 0, createdCategoryNames = Array.Empty<string>(), categoriesReused = Array.Empty<string>(), duplicates = Array.Empty<string>(), rejected });

            var strategy = _context.Database.CreateExecutionStrategy();
            var categoriesCreated = 0;
            var createdCategoryNames = new List<string>();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                var normalizedNames = validRows.Select(r => r.CategoryName.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                var existingCategories = await _context.InterviewCategories
                    .Where(c => normalizedNames.Contains(c.Name))
                    .ToListAsync();
                categoriesCreated = 0;
                createdCategoryNames.Clear();
                var categoryMap = existingCategories.ToDictionary(
                    c => c.Name.Trim(), c => c, StringComparer.OrdinalIgnoreCase);

                foreach (var name in normalizedNames)
                {
                    if (categoryMap.TryGetValue(name, out var existingCategory))
                    {
                        existingCategory.IsActive = true;
                        continue;
                    }
                    categoriesCreated++;
                    createdCategoryNames.Add(name);
                    var description = validRows.First(r => r.CategoryName.Trim().Equals(name, StringComparison.OrdinalIgnoreCase)).CategoryDescription?.Trim();
                    var category = new InterviewCategory
                    {
                        Name = name,
                        Description = string.IsNullOrWhiteSpace(description) ? $"Interview questions for {name}." : description,
                        IsActive = true
                    };
                    _context.InterviewCategories.Add(category);
                    categoryMap.Add(name, category);
                }

                await _context.SaveChangesAsync();
                var existingText = await _context.InterviewQuestions
                    .Where(q => categoryMap.Values.Select(c => c.Id).Contains(q.InterviewCategoryId))
                    .Select(q => new { q.InterviewCategoryId, q.QuestionText })
                    .ToListAsync();
                var known = new HashSet<string>(existingText.Select(q => $"{q.InterviewCategoryId}:{q.QuestionText.Trim()}"), StringComparer.OrdinalIgnoreCase);
                var questions = new List<InterviewQuestion>();
                var duplicates = new List<string>();
                foreach (var row in validRows)
                {
                    var categoryId = categoryMap[row.CategoryName.Trim()].Id;
                    var key = $"{categoryId}:{row.QuestionText.Trim()}";
                    if (!known.Add(key)) { duplicates.Add($"Row {row.RowNumber}: duplicate question in category '{row.CategoryName}'."); continue; }
                    questions.Add(new InterviewQuestion
                    {
                        InterviewCategoryId = categoryId,
                        QuestionText = row.QuestionText.Trim(),
                        SuggestedAnswer = string.IsNullOrWhiteSpace(row.SuggestedAnswer) ? null : row.SuggestedAnswer.Trim(),
                        DifficultyLevel = levels.First(level => level.Equals(row.DifficultyLevel, StringComparison.OrdinalIgnoreCase)),
                        IsActive = row.IsActive
                    });
                }
                _context.InterviewQuestions.AddRange(questions);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                HttpContext.Items["ImportResult"] = new { imported = questions.Count, categoriesCreated, createdCategoryNames, categoriesReused = existingCategories.Select(c => c.Name).ToArray(), duplicates, rejected };
            });
            return Ok(HttpContext.Items["ImportResult"]);
        }

        // GET: api/InterviewQuestions
        [HttpGet]
        public async Task<IActionResult> GetQuestions()
        {
            var questions = await _context.InterviewQuestions
                .AsNoTracking()
                .Where(q => q.IsActive)
                .OrderBy(q => q.Id)
                .Select(q => new
                {
                    q.Id,
                    q.InterviewCategoryId,
                    q.QuestionText,
                    q.DifficultyLevel
                })
                .ToListAsync();

            return Ok(questions);
        }

        // GET: api/InterviewQuestions/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetQuestion(int id)
        {
            var question = await _context.InterviewQuestions
                .AsNoTracking()
                .Where(q => q.Id == id && q.IsActive)
                .Select(q => new
                {
                    q.Id,
                    q.InterviewCategoryId,
                    q.QuestionText,
                    q.DifficultyLevel
                })
                .FirstOrDefaultAsync();

            if (question == null)
                return NotFound();

            return Ok(question);
        }

        // GET: api/InterviewQuestions/category/1
        [HttpGet("category/{categoryId:int}")]
        public async Task<IActionResult> GetQuestionsByCategory(
            int categoryId)
        {
            var categoryExists = await _context.InterviewCategories
                .AnyAsync(c => c.Id == categoryId && c.IsActive);

            if (!categoryExists)
                return NotFound("Interview category not found.");

            var questions = await _context.InterviewQuestions
                .AsNoTracking()
                .Where(q =>
                    q.InterviewCategoryId == categoryId &&
                    q.IsActive)
                .OrderBy(q => q.Id)
                .Select(q => new
                {
                    q.Id,
                    q.InterviewCategoryId,
                    q.QuestionText,
                    q.SuggestedAnswer,
                    q.DifficultyLevel
                })
                .ToListAsync();

            return Ok(questions);
        }

        // GET: api/InterviewQuestions/admin/all
        // Administrator-only question management listing.
        [HttpGet("admin/all")]
        [Authorize(Roles = "Administrator,SuperAdministrator")]
        public async Task<IActionResult> GetAllQuestionsForAdmin()
        {
            var questions = await _context.InterviewQuestions
                .AsNoTracking()
                .OrderBy(q => q.InterviewCategoryId)
                .ThenBy(q => q.Id)
                .Select(q => new
                {
                    q.Id,
                    q.InterviewCategoryId,
                    q.QuestionText,
                    q.SuggestedAnswer,
                    q.DifficultyLevel,
                    q.IsActive
                })
                .ToListAsync();

            return Ok(questions);
        }


        // POST: api/InterviewQuestions/admin
        // Create a new interview question.
        [HttpPost("admin")]
        [Authorize(Roles = "Administrator,SuperAdministrator")]
        public async Task<IActionResult> CreateQuestion(
            [FromBody] CreateInterviewQuestionRequest request)
        {
            // Verify that the selected category exists and is active.
            var categoryExists = await _context.InterviewCategories
                .AnyAsync(c =>
                    c.Id == request.InterviewCategoryId &&
                    c.IsActive);

            if (!categoryExists)
            {
                return BadRequest(new
                {
                    message = "The selected interview category is invalid or inactive."
                });
            }

            // Validate supported difficulty levels.
            var validDifficultyLevels = new[]
            {
                "Beginner",
                "Intermediate",
                "Advanced"
            };

            if (!validDifficultyLevels.Contains(
                request.DifficultyLevel,
                StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "Difficulty level must be Beginner, Intermediate or Advanced."
                });
            }

            var question = new InterviewQuestion
            {
                InterviewCategoryId = request.InterviewCategoryId,
                QuestionText = request.QuestionText.Trim(),
                SuggestedAnswer = request.SuggestedAnswer?.Trim(),
                DifficultyLevel = validDifficultyLevels.First(
                    level => level.Equals(
                        request.DifficultyLevel,
                        StringComparison.OrdinalIgnoreCase)),
                IsActive = request.IsActive
            };

            _context.InterviewQuestions.Add(question);

            await _context.SaveChangesAsync();

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    message = "Interview question created successfully.",
                    question.Id,
                    question.InterviewCategoryId,
                    question.QuestionText,
                    question.SuggestedAnswer,
                    question.DifficultyLevel,
                    question.IsActive
                });
        }


        // PUT: api/InterviewQuestions/admin/9
        // Administrator-only interview question update.
        [HttpPut("admin/{id:int}")]
        [Authorize(Roles = "Administrator,SuperAdministrator")]
        public async Task<IActionResult> UpdateQuestion(
            int id,
            [FromBody] UpdateInterviewQuestionRequest request)
        {
            var question = await _context.InterviewQuestions
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
            {
                return NotFound(new
                {
                    message = "Interview question not found."
                });
            }

            // Prevent an existing question from being moved
            // to another interview category.
            if (request.InterviewCategoryId != question.InterviewCategoryId)
            {
                return BadRequest(new
                {
                    message =
                        "This question belongs to its original interview category. " +
                        "The category cannot be changed while editing."
                });
            }

            var categoryExists = await _context.InterviewCategories
                .AnyAsync(c =>
                    c.Id == request.InterviewCategoryId &&
                    c.IsActive);


            // A question must remain in its original category.
            // Reject attempts to move it to another category.
            if (request.InterviewCategoryId != question.InterviewCategoryId)
            {
                return BadRequest(new
                {
                    message =
                        "The interview category is locked. " +
                        "A question cannot be moved to another category."
                });
            }


            var validDifficultyLevels = new[]
            {
                "Beginner",
                "Intermediate",
                "Advanced"
            };

            var difficulty = validDifficultyLevels
                .FirstOrDefault(level => level.Equals(
                    request.DifficultyLevel,
                    StringComparison.OrdinalIgnoreCase));

            if (difficulty == null)
            {
                return BadRequest(new
                {
                    message = "Difficulty level must be Beginner, Intermediate or Advanced."
                });
            }

            question.QuestionText = request.QuestionText.Trim();
            question.SuggestedAnswer = request.SuggestedAnswer?.Trim();
            question.DifficultyLevel = difficulty;
            question.IsActive = request.IsActive;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Interview question updated successfully.",
                question.Id,
                question.InterviewCategoryId,
                question.QuestionText,
                question.SuggestedAnswer,
                question.DifficultyLevel,
                question.IsActive
            });
        }



    }
}
