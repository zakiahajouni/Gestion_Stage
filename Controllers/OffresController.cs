using GestionStages.Data;
using GestionStages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace GestionStages.Controllers;

public class OffresController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public OffresController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.OffresStages
            .AsNoTracking()
            .Include(o => o.Entreprise)
            .Where(o => o.Statut == StatutOffre.Ouverte && o.Entreprise.Etat == StatutEntreprise.Accepte);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(o =>
                o.Titre.Contains(term) ||
                (o.Description != null && o.Description.Contains(term)) ||
                (o.Lieu != null && o.Lieu.Contains(term)));
        }

        var list = await query.OrderByDescending(o => o.Id).ToListAsync();
        ViewBag.Search = q;
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var offre = await _db.OffresStages
            .AsNoTracking()
            .Include(o => o.Entreprise)
            .FirstOrDefaultAsync(o =>
                o.Id == id &&
                o.Statut == StatutOffre.Ouverte &&
                o.Entreprise.Etat == StatutEntreprise.Accepte);

        if (offre == null)
            return NotFound();

        return View(offre);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Candidat)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Postuler(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge(); // Or Redirect to Login

        var offre = await _db.OffresStages.FindAsync(id);
        if (offre == null || offre.Statut != StatutOffre.Ouverte) return NotFound();

        // Check if already applied
        var existing = await _db.Candidatures.FirstOrDefaultAsync(c => c.CandidatUserId == user.Id && c.OffreStageId == id);
        if (existing != null)
        {
            TempData["ErrorMessage"] = "Vous avez déjà postulé à cette offre.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var candidature = new Candidature
        {
            CandidatUserId = user.Id,
            OffreStageId = id,
            DatePostulation = DateTime.UtcNow,
            Statut = StatutCandidature.EnAttente
        };

        _db.Candidatures.Add(candidature);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = "Votre candidature a été envoyée avec succès.";
        return RedirectToAction("MesDemandes", "Candidatures");
    }
}
