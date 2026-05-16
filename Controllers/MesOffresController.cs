using GestionStages.Data;
using GestionStages.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionStages.Controllers;

[Authorize(Roles = Roles.Entreprise)]
public class MesOffresController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public MesOffresController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var offres = await _context.OffresStages
            .Include(o => o.Categorie)
            .Where(o => o.EntrepriseUserId == user.Id)
            .OrderByDescending(o => o.DateCreation)
            .ToListAsync();

        return View(offres);
    }

    public async Task<IActionResult> Create()
    {
        ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom");
        return View(new OffreStage { DateLimite = DateTime.UtcNow.AddMonths(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Titre,Description,DateLimite,Lieu,Type,TypeContrat,NbPlaces,CategorieId")] OffreStage offre)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        ModelState.Remove("EntrepriseUserId");
        ModelState.Remove("Entreprise");

        if (offre.DateLimite.Date < DateTime.UtcNow.Date)
        {
            ModelState.AddModelError(nameof(offre.DateLimite), "La date limite ne peut pas être dans le passé.");
        }

        if (ModelState.IsValid)
        {
            offre.EntrepriseUserId = user.Id;
            offre.DateCreation = DateTime.UtcNow;
            offre.Statut = StatutOffre.Ouverte;

            _context.Add(offre);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom", offre.CategorieId);
        return View(offre);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var offre = await _context.OffresStages.FirstOrDefaultAsync(o => o.Id == id && o.EntrepriseUserId == user.Id);
        if (offre == null) return NotFound();

        ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom", offre.CategorieId);
        return View(offre);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Description,DateLimite,Lieu,Type,TypeContrat,NbPlaces,CategorieId")] OffreStage offreEdit)
    {
        if (id != offreEdit.Id) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var offre = await _context.OffresStages.FirstOrDefaultAsync(o => o.Id == id && o.EntrepriseUserId == user.Id);
        if (offre == null) return NotFound();

        ModelState.Remove("EntrepriseUserId");
        ModelState.Remove("Entreprise");

        if (offreEdit.DateLimite.Date < DateTime.UtcNow.Date)
        {
            ModelState.AddModelError(nameof(offreEdit.DateLimite), "La date limite ne peut pas être dans le passé.");
        }

        if (ModelState.IsValid)
        {
            offre.Titre = offreEdit.Titre;
            offre.Description = offreEdit.Description;
            offre.DateLimite = offreEdit.DateLimite;
            offre.Lieu = offreEdit.Lieu;
            offre.Type = offreEdit.Type;
            offre.TypeContrat = offreEdit.TypeContrat;
            offre.NbPlaces = offreEdit.NbPlaces;
            offre.CategorieId = offreEdit.CategorieId;

            _context.Update(offre);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom", offreEdit.CategorieId);
        return View(offreEdit);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var offre = await _context.OffresStages
            .Include(o => o.Categorie)
            .FirstOrDefaultAsync(m => m.Id == id && m.EntrepriseUserId == user.Id);
        
        if (offre == null) return NotFound();

        return View(offre);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var offre = await _context.OffresStages.FirstOrDefaultAsync(o => o.Id == id && o.EntrepriseUserId == user.Id);
        
        if (offre != null)
        {
            _context.OffresStages.Remove(offre);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
