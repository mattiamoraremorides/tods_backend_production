using System.ComponentModel.DataAnnotations;

namespace TodsApi.WebApi.DTOs;

public class ChangeGroupDto
{
    public string IdPDA { get; set; }
    public DateTime Date { get; set; }
    
    [Required(ErrorMessage = "NBadge è obbligatorio")]
    [StringLength(20, MinimumLength = 20, ErrorMessage = "NBadge deve essere esattamente di 20 caratteri")]
    [RegularExpression(@"^\d{20}$", ErrorMessage = "NBadge deve contenere solo numeri")]
    public string NBadge { get; set; }
    
    [Required(ErrorMessage = "CodGroup è obbligatorio")]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "CodGroup deve essere esattamente di 4 caratteri")]
    public string CodGroup { get; set; }

    public bool? IsBatchRequest { get; set; } = false;
}