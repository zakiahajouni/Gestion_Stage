using Microsoft.AspNetCore.Identity;

namespace GestionStages.Models;

public abstract class ApplicationUser : IdentityUser
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
    public string? Adresse { get; set; }

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
