using GestionStages.Data;
using GestionStages.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStages.Controllers;

[Authorize(Roles = Roles.Administrateur)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Liste des entreprises en attente
    public async Task<IActionResult> DemandesAcces()
    {
        var societes = await _context.EntreprisesUtilisateurs
            .Where(e => e.Etat == StatutEntreprise.Pending)
            .ToListAsync();
        return View(societes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accepter(string id)
    {
        var societe = await _context.EntreprisesUtilisateurs.FindAsync(id);
        if (societe != null)
        {
            societe.Etat = StatutEntreprise.Accepte;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "L'entreprise a été validée avec succès.";
        }
        return RedirectToAction(nameof(DemandesAcces));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Refuser(string id)
    {
        var societe = await _userManager.FindByIdAsync(id);
        if (societe != null)
        {
            await _userManager.DeleteAsync(societe);
            TempData["SuccessMessage"] = "L'entreprise a été refusée et supprimée.";
        }
        return RedirectToAction(nameof(DemandesAcces));
    }
}
