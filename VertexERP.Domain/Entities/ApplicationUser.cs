using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsActive { get; set; } = true;

        [MaxLength(500)]
        public string? FullName { get; set; }
        public string? Designation { get; set; }
        public string? ManagerId { get; set; }
        public string? PasswordResetToken { get; set; } 
        public bool? HasTempPasswordChanged { get; set; }
        public DateTimeOffset PasswordResetTokenSentAt { get; set; } = DateTime.UtcNow;


    }
}
