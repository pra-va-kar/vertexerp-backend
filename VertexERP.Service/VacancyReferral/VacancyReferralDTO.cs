using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using VertexERP.Common.Extension;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.VacancyReferral
{
    public class VacancyReferralDTO
    {
        public int? Id { get; set; }
        [MaxLength(500)]
        public string? Remarks { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string FullName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }
        [Required]
        [MaxLength(20, ErrorMessage = "PhoneNumber cannot exceed 20 characters.")]
        public string? PhoneNumber { get; set; }
        [PdfValidation]
        [MaxFileSizeInMB(5)]
        public IFormFile? File { get; set; }
        [Required]
        public int VacancyId { get; set; }
        public string? RedirectingUrl { get; set; }
    }
    public class VacancyReferralResponse
    {
        public int? Id { get; set; }
        public string? Remarks { get; set; }
        public string? FullName { get; set; }
        public DateOnly AppliedDate { get; set; }
        public string? Email { get; set; }
        public VacancyReferralStatus StatusId { get; set; }
        public string Status { get; set; }
        public string? PhoneNumber { get; set; }
        public int VacancyId { get; set; }
        public string? Vacancy { get; set; }
        //public int ReferredById { get; set; }
        public string? ReferredBy { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? Designation {  get; set; }
        public string? Department {  get; set; } 
    }
}
