using System.ComponentModel.DataAnnotations;

namespace TodsApi.WebApi.DTOs;

public class OperationStateDto
{
    public string IdPDA { get; set; }
    
    [Required(ErrorMessage = "LottoPR è obbligatorio")]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "LottoPR deve essere esattamente di 10 caratteri")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "LottoPR deve contenere solo numeri")]
    public string LottoPR { get; set; }
}