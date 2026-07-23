using System.ComponentModel.DataAnnotations;

namespace VertexERP.API.Accounts
{
    public class UserRegisterationModel
    {
        [MaxLength(500)]
        [Required]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]        
        public string Password { get; set; }
        public string? Designation { get; set; }
        public string? ManagerId { get; set; }

        public string Role { get; set; }
        public string? ClientUrl { get; set; }
    }
    public class UpdateUserDetailsDto
    {
        public Guid Id { get; set; }
        [MaxLength(500)]
        public string FullName { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
        public string? Designation { get; set; }
        public string? ManagerId { get; set; }
        public string Role { get; set; }
    }
}
