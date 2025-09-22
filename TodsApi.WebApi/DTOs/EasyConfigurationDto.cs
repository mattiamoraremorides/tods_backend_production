using System.ComponentModel.DataAnnotations;

namespace TodsApi.WebApi.DTOs;

public class EasyConfigurationDto
{
    public string IdPDA { get; set; }
    
    [Required(ErrorMessage = "CodGroup è obbligatorio")]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "CodGroup deve essere esattamente di 4 caratteri")]
    public string CodGroup { get; set; }
}