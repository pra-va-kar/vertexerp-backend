using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class VacancyReferall : EntityBase
    {
        [MaxLength(500)]
        public string? Remarks { get; set; }
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string? FullName { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }
        [MaxLength(20, ErrorMessage = "PhoneNumber cannot exceed 20 characters.")]
        public string? PhoneNumber { get; set; }

        public string? AttachmentUrl { get; set; }
        [ForeignKey("Employee")]
        public int ReferredBy { get; set; }
        [ForeignKey("Vacancy")]
        public int VacancyId { get; set;}
        public Employee Employee { get; set; } 
        public Vacancy Vacancy { get; set; }   
        public VacancyReferralStatus Status { get; set; } = VacancyReferralStatus.New;
    }
}
