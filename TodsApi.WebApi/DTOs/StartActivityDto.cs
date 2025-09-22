using System.ComponentModel.DataAnnotations;

namespace TodsApi.WebApi.DTOs;

public class StartActivityDto
{
    public string IdPDA { get; set; }
    public DateTime Date { get; set; }
    
    [Required(ErrorMessage = "NBadge è obbligatorio")]
    [StringLength(20, MinimumLength = 20, ErrorMessage = "NBadge deve essere esattamente di 20 caratteri")]
    [RegularExpression(@"^\d{20}$", ErrorMessage = "NBadge deve contenere solo numeri")]
    public string NBadge { get; set; }

    public bool? IsBatchRequest { get; set; } = false;
}