using System.ComponentModel.DataAnnotations;

namespace AuthApi.DTO
{
    public class ActivateAccountRequestDto
    {
        //move to authdto
        [Required(ErrorMessage = "Activation token is required.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Activation token must be 6 digits.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Activation token must contain only digits.")]
        public required string Token { get; set; }
    }
}
