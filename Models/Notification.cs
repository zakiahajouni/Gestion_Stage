namespace GestionStages.Models;

public class Notification
{
    public int Id { get; set; }
    public string DestinataireId { get; set; } = null!;
    public ApplicationUser Destinataire { get; set; } = null!;

    public string Message { get; set; } = string.Empty;
    public DateTime DateEnvoi { get; set; } = DateTime.UtcNow;
    public bool Lu { get; set; }
}
