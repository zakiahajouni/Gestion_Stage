namespace GestionStages.Models;

public class OffreStage
{
    public int Id { get; set; }

    public string EntrepriseUserId { get; set; } = null!;
    public EntrepriseUser Entreprise { get; set; } = null!;

    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public DateTime DateLimite { get; set; }
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string? Lieu { get; set; }
    
    public string? Type { get; set; }
    public string? TypeContrat { get; set; }
    
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue, ErrorMessage = "Le nombre de places doit être supérieur à 0.")]
    public int NbPlaces { get; set; } = 1;

    public int? CategorieId { get; set; }
    public Categorie? Categorie { get; set; }
    public StatutOffre Statut { get; set; } = StatutOffre.Ouverte;

    public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
}
