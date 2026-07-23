using System.ComponentModel.DataAnnotations;

namespace VertexERP.API.Accounts
{

    public class VerifyResetPasswordTokenRequestDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Token { get; set; }
    }
    public class ResetPasswordViaEmailRequestDto : VerifyResetPasswordTokenRequestDto
    {
        [Required]
        public string NewPassword { get; set; }

    }
}
