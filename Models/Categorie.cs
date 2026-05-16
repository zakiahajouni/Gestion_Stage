using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models;

public class Categorie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [Display(Name = "Nom de la catégorie")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Description")]
    public string? Description { get; set; }

    public ICollection<OffreStage> OffresStages { get; set; } = new List<OffreStage>();
}
