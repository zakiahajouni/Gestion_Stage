namespace GestionStages.Models;

public class EntrepriseUser : ApplicationUser
{
    public string NomEntreprise { get; set; } = string.Empty;
    public StatutEntreprise Etat { get; set; } = StatutEntreprise.Pending;
    public string? NumeroEnregistrement { get; set; }
    public string? CertificatImagePath { get; set; }

    public ICollection<OffreStage> Offres { get; set; } = new List<OffreStage>();
}

public enum StatutEntreprise
{
    Pending,
    Accepte,
    Refuse
}
