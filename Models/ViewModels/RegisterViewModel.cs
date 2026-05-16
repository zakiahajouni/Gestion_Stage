using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GestionStages.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "L’email est obligatoire.")]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Au moins 6 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirmation")]
    [Compare(nameof(Password), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "Nom")]
    public string? Nom { get; set; }

    [Display(Name = "Prénom")]
    public string? Prenom { get; set; }

    [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

    [Display(Name = "Adresse")]
    public string? Adresse { get; set; }

    /// <summary>Candidat ou Entreprise (compte administrateur créé par seed).</summary>
    [Required]
    [Display(Name = "Type de compte")]
    public string Role { get; set; } = Roles.Candidat;

    [Display(Name = "CIN")]
    public string? Cin { get; set; }

    [Display(Name = "Curriculum Vitae (PDF/Docx)")]
    public IFormFile? CvFile { get; set; }

    [Display(Name = "Nom de l’entreprise")]
    public string? NomEntreprise { get; set; }

    [Display(Name = "N° d’enregistrement")]
    public string? NumeroEnregistrement { get; set; }
}
