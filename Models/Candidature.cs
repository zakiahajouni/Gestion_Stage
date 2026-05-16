namespace GestionStages.Models;

public class Candidature
{
    public int Id { get; set; }

    public string CandidatUserId { get; set; } = null!;
    public CandidatUser Candidat { get; set; } = null!;

    public int OffreStageId { get; set; }
    public OffreStage Offre { get; set; } = null!;

    public DateTime DatePostulation { get; set; } = DateTime.UtcNow;
    public StatutCandidature Statut { get; set; } = StatutCandidature.EnAttente;
}
