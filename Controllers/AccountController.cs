using GestionStages.Models;
using GestionStages.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GestionStages.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IWebHostEnvironment _env;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IWebHostEnvironment env)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _env = env;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Identifiants invalides.");
            return View(model);
        }

        if (user is EntrepriseUser entreprise && entreprise.Etat != StatutEntreprise.Accepte)
        {
            string msg = entreprise.Etat == StatutEntreprise.Pending
                ? "Votre compte entreprise est en attente de validation par l'administrateur."
                : "Votre compte entreprise a été refusé. Contactez l'administrateur.";
            ModelState.AddModelError(string.Empty, msg);
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);
            return RedirectToAction("Index", "Dashboard");
        }

        ModelState.AddModelError(string.Empty, "Identifiants invalides.");
        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (model.Role != Roles.Candidat && model.Role != Roles.Entreprise)
        {
            ModelState.AddModelError(nameof(model.Role), "Rôle de création de compte invalide.");
        }

        if (model.Role == Roles.Entreprise && string.IsNullOrWhiteSpace(model.NomEntreprise))
            ModelState.AddModelError(nameof(model.NomEntreprise), "Le nom de l’entreprise est obligatoire.");

        if (model.Role == Roles.Candidat)
        {
            if (string.IsNullOrWhiteSpace(model.Nom))
                ModelState.AddModelError(nameof(model.Nom), "Le nom est obligatoire.");
            if (string.IsNullOrWhiteSpace(model.Prenom))
                ModelState.AddModelError(nameof(model.Prenom), "Le prénom est obligatoire.");
        }

        if (!ModelState.IsValid)
            return View(model);

        string? cvPath = null;
        if (model.Role == Roles.Candidat && model.CvFile != null && model.CvFile.Length > 0)
        {
            var uploads = Path.Combine(_env.WebRootPath, "uploads", "cvs");
            Directory.CreateDirectory(uploads);
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.CvFile.FileName);
            var filePath = Path.Combine(uploads, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.CvFile.CopyToAsync(fileStream);
            }
            cvPath = "/uploads/cvs/" + uniqueFileName;
        }

        ApplicationUser user = model.Role == Roles.Candidat
            ? new CandidatUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                Nom = model.Nom ?? "",
                Prenom = model.Prenom ?? "",
                Telephone = model.Telephone,
                Adresse = model.Adresse,
                DateInscription = DateTime.UtcNow,
                Cin = model.Cin,
                CvPath = cvPath
            }
            : new EntrepriseUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                Nom = model.Nom ?? "",
                Prenom = model.Prenom ?? "",
                Telephone = model.Telephone,
                Adresse = model.Adresse,
                DateInscription = DateTime.UtcNow,
                NomEntreprise = model.NomEntreprise!,
                NumeroEnregistrement = model.NumeroEnregistrement,
                Etat = StatutEntreprise.Pending
            };

        var create = await _userManager.CreateAsync(user, model.Password);
        if (!create.Succeeded)
        {
            foreach (var err in create.Errors)
                ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, model.Role);

        if (user is EntrepriseUser)
        {
            TempData["SuccessMessage"] = "Votre compte a été créé et est en attente de validation par un administrateur.";
            return RedirectToAction("Login");
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
