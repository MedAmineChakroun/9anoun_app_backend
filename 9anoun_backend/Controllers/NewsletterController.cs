using System.Security.Claims;
using _9anoun_backend.Data;
using _9anoun_backend.DTO;
using _9anoun_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _9anoun_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsletterController : ControllerBase
{
    private readonly AppDbContext _db;

    public NewsletterController(AppDbContext db) => _db = db;

    // POST /api/newsletter/subscribe   { "email": "..." }
    // Ouvert à tous. Si la requête porte un jeton valide (Authorization: Bearer ...) et que
    // l'adresse est celle du compte, l'abonnement est relié à ce compte (UserId).
    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe(NewsletterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var tokenEmail = User.FindFirstValue(ClaimTypes.Email)?.ToLowerInvariant();
        var linkedUserId = tokenEmail == email ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null;

        var existing = await _db.NewsletterSubscribers.FirstOrDefaultAsync(s => s.Email == email);
        if (existing is not null)
        {
            // Abonné d'abord en visiteur, puis connecté : on relie l'abonnement au compte.
            if (existing.UserId is null && linkedUserId is not null)
            {
                existing.UserId = linkedUserId;
                await _db.SaveChangesAsync();
            }
            return Ok(new { email, alreadySubscribed = true });
        }

        _db.NewsletterSubscribers.Add(new NewsletterSubscriber { Email = email, UserId = linkedUserId });
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Deux requêtes simultanées avec la même adresse : l'index unique a refusé la seconde.
            return Ok(new { email, alreadySubscribed = true });
        }
        return Ok(new { email, alreadySubscribed = false });
    }
}
