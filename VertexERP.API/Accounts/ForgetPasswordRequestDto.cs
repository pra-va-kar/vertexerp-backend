using System.ComponentModel.DataAnnotations;

namespace VertexERP.API.Accounts
{
    public class ForgetPasswordRequestDto
    {
        [Required]
        public string Email { get; set;}

        public string ClientUrl { get; set; }   
    }
}
