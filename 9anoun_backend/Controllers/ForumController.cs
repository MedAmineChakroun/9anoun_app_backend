using System.Security.Claims;
using _9anoun_backend.Data;
using _9anoun_backend.DTO;
using _9anoun_backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _9anoun_backend.Controllers;

// Forum : le citoyen pose une question, l'avocat y répond. La lecture est ouverte à tous.
[ApiController]
[Route("api/forum")]
public class ForumController : ControllerBase
{
    private static readonly string[] Categories =
        { "famille", "travail", "penal", "immobilier", "societes", "civil", "autre" };

    private readonly AppDbContext _db;

    public ForumController(AppDbContext db) => _db = db;

    // GET /api/forum/questions : les 200 questions les plus récentes.
    [HttpGet("questions")]
    public async Task<IActionResult> List()
    {
        var items = await _db.ForumQuestions
            .AsNoTracking()
            .OrderByDescending(q => q.CreatedAt)
            .Take(200)
            .Select(q => new
            {
                id = q.Id,
                title = q.Title,
                body = q.Body,
                category = q.Category,
                authorName = q.Author.FullName,
                createdAt = q.CreatedAt,
                answersCount = q.Answers.Count
            })
            .ToListAsync();
        return Ok(items);
    }

    // GET /api/forum/questions/5 : une question et ses réponses (la plus ancienne d'abord).
    [HttpGet("questions/{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var question = await _db.ForumQuestions
            .AsNoTracking()
            .Where(q => q.Id == id)
            .Select(q => new
            {
                id = q.Id,
                title = q.Title,
                body = q.Body,
                category = q.Category,
                authorName = q.Author.FullName,
                createdAt = q.CreatedAt,
                answersCount = q.Answers.Count,
                answers = q.Answers
                    .OrderBy(a => a.CreatedAt)
                    .Select(a => new
                    {
                        id = a.Id,
                        body = a.Body,
                        lawyerName = a.Lawyer.FullName,
                        createdAt = a.CreatedAt
                    })
            })
            .FirstOrDefaultAsync();

        return question is null ? NotFound(new { errors = new[] { "Question not found." } }) : Ok(question);
    }

    // POST /api/forum/questions : réservé au rôle Citoyen.
    [Authorize(Roles = Roles.Citoyen)]
    [HttpPost("questions")]
    public async Task<IActionResult> Ask(CreateQuestionRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var category = request.Category.Trim().ToLowerInvariant();

        var question = new ForumQuestion
        {
            AuthorId = userId,
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            Category = Categories.Contains(category) ? category : "autre"
        };
        _db.ForumQuestions.Add(question);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = question.Id }, new
        {
            id = question.Id,
            title = question.Title,
            body = question.Body,
            category = question.Category,
            authorName = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            createdAt = question.CreatedAt,
            answersCount = 0
        });
    }

    // POST /api/forum/questions/5/answers : réservé au rôle Lawyer.
    [Authorize(Roles = Roles.Lawyer)]
    [HttpPost("questions/{id:int}/answers")]
    public async Task<IActionResult> Answer(int id, CreateAnswerRequest request)
    {
        if (!await _db.ForumQuestions.AnyAsync(q => q.Id == id))
            return NotFound(new { errors = new[] { "Question not found." } });

        var answer = new ForumAnswer
        {
            QuestionId = id,
            LawyerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            Body = request.Body.Trim()
        };
        _db.ForumAnswers.Add(answer);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            id = answer.Id,
            body = answer.Body,
            lawyerName = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            createdAt = answer.CreatedAt
        });
    }
}
