using GestionStages.Data;
using GestionStages.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;

namespace GestionStages.Controllers;

[Authorize]
public class CandidaturesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CandidaturesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [Authorize(Roles = Roles.Candidat)]
    public async Task<IActionResult> MesDemandes()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var candidatures = await _db.Candidatures
            .Include(c => c.Offre)
            .ThenInclude(o => o.Entreprise)
            .Where(c => c.CandidatUserId == user.Id)
            .OrderByDescending(c => c.DatePostulation)
            .ToListAsync();

        return View(candidatures);
    }

    [Authorize(Roles = Roles.Candidat)]
    public async Task<IActionResult> DetailsDemande(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var candidature = await _db.Candidatures
            .Include(c => c.Offre)
            .ThenInclude(o => o.Entreprise)
            .Include(c => c.Candidat)
            .FirstOrDefaultAsync(c => c.Id == id && c.CandidatUserId == user.Id);

        if (candidature == null) return NotFound();

        return View(candidature);
    }

    [Authorize(Roles = Roles.Entreprise)]
    public async Task<IActionResult> EntrepriseCandidatures()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var candidatures = await _db.Candidatures
            .Include(c => c.Candidat)
            .Include(c => c.Offre)
            .Where(c => c.Offre.EntrepriseUserId == user.Id)
            .OrderByDescending(c => c.DatePostulation)
            .ToListAsync();

        return View(candidatures);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Entreprise)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Traiter(int id, StatutCandidature statut)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var candidature = await _db.Candidatures
            .Include(c => c.Offre)
            .Include(c => c.Candidat)
            .FirstOrDefaultAsync(c => c.Id == id && c.Offre.EntrepriseUserId == user.Id);

        if (candidature == null) return NotFound();

        candidature.Statut = statut;
        await _db.SaveChangesAsync();

        if (statut == StatutCandidature.Acceptee)
        {
            try
            {
                // Configuration SMTP (Exemple avec Gmail)
                // Pour utiliser Gmail, vous devez générer un "Mot de passe d'application" dans votre compte Google
                var fromAddress = new MailAddress("votre.email@gmail.com", "Plateforme GestionStages");
                var toAddress = new MailAddress(candidature.Candidat.Email, $"{candidature.Candidat.Prenom} {candidature.Candidat.Nom}");
                const string fromPassword = "VOTRE_MOT_DE_PASSE_D_APPLICATION"; // REMPLACEZ PAR VOTRE MOT DE PASSE D'APPLICATION GMAIL
                const string subject = "Votre candidature a été acceptée !";
                string body = $"Bonjour {candidature.Candidat.Prenom},\n\n" +
                              $"Nous avons le plaisir de vous informer que l'entreprise {candidature.Offre.Entreprise.NomEntreprise} " +
                              $"a accepté votre candidature pour le poste : {candidature.Offre.Titre}.\n\n" +
                              $"L'entreprise vous contactera très prochainement pour la suite du processus.\n\n" +
                              $"Cordialement,\nL'équipe GestionStages";

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
                };
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    await smtp.SendMailAsync(message);
                }

                TempData["SuccessMessage"] = $"La candidature a été acceptée. L'email a bien été envoyé à {candidature.Candidat.Email} !";
            }
            catch (Exception ex)
            {
                // Si l'envoi échoue (mot de passe incorrect, pas d'internet, etc.)
                TempData["ErrorMessage"] = $"La candidature est acceptée, mais l'envoi de l'email a échoué. Erreur : {ex.Message}";
                Console.WriteLine($"ERREUR EMAIL: {ex}");
            }
        }
        else if (statut == StatutCandidature.Refusee)
        {
            TempData["SuccessMessage"] = "Candidature refusée.";
        }

        return RedirectToAction(nameof(EntrepriseCandidatures));
    }
}
