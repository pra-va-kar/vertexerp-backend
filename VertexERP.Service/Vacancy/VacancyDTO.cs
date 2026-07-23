using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using VertexERP.Common.Extension;

namespace VertexERP.Service.Vacancy
{
    public class VacancyDTO
    {
        public int? Id { get; set; }
        [Required]
        [MaxLength(300)]
        public string JobTitle { get; set; }
        [Required]
        public int DesignationId { get; set; }
        [Required]
        public int DepartmentId { get; set; }
        [Required]
        [MaxLength(300)]
        public string Experience { get; set; }
        [Required]
        public int NumberOfOpenings { get; set; }
        [Required]
        public DateTimeOffset Deadline { get; set; }
        [Required]
        public string Description { get; set; }
        [PdfValidation]
        [MaxFileSizeInMB(5)]
        public IFormFile? File { get; set; }
    }
    public class VacancyResponse
    { 
        public int? Id { get; set; }
        public string JobTitle { get; set; }
        public int DesignationId { get; set; }
        public string Designation { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public string Experience { get; set; }
        public int NumberOfOpenings { get; set; }
        public DateTimeOffset Deadline { get; set; }
        public string Description { get; set; }
        public DateTimeOffset? PostedOn { get; set; }
        public string Status { get; set; }
        public string FileUrl { get; set; }
        public string CreatedBy { get; set; }
        public int Applicants { get; set; }
        public int? InterviewerId { get; set; }
    }
}
