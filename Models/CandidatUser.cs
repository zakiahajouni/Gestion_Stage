namespace GestionStages.Models;

public class CandidatUser : ApplicationUser
{
    public string? Cin { get; set; }
    public string? LettreMotivation { get; set; }
    public string? CvPath { get; set; }

    public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
}
