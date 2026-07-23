using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Org.BouncyCastle.Bcpg;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using VertexERP.Common.Attributes;
using VertexERP.Common.Extension;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using JsonIgnoreAttribute = System.Text.Json.Serialization.JsonIgnoreAttribute;

namespace VertexERP.Service.EmployeeLeaveRequest
{
    public class EmployeeLeaveRequestDto
    {
        //[JsonIgnore]
        public string? UserId { get; set; }
        [Required(ErrorMessage = "Leave reason is required.")]
        public string? LeaveReason { get; set; }
        [MaxLength(200, ErrorMessage = "Subject cannot exceed 200 characters.")]
        [Required(ErrorMessage = "Subject is required.")]
        public string? Subject { get; set; }
        [Required]
        public int LeaveTypeId { get; set; }
        public string? AttachmentUrl { get; set; }
        [FileExtensionValidation]
        [MaxFileSizeInMB(5)]
        public IFormFile? AttachmentFile { get; set; }
        public bool? IsHalfDay { get; set; } = false;
        public HalfDayType? HalfDayType { get; set; }
        public string? RedirectingUrl { get; set; }
        [Required(ErrorMessage = "At least one leave date is required.")]
        public List<DateOnly> LeaveDates { get; set; } = new List<DateOnly>();
    }

    public class CancelLeaveRequestDTO
    {
        public int LeaveRequestId { get; set; }
        public string? Remarks { get; set; }
        public string? RedirectingUrl { get; set; }
    }
    public class EditLeaveRequestDTO
    {
        public int LeaveRequestId { get; set; }
        [Required]
        public List<DateOnly> Dates { get; set; }
        public string? Remarks { get; set; }
        public string? RedirectingUrl { get; set; }
    }

    public class LeaveSheetResponse
    {
        public string? Name { get; set; }
        public List<LeaveTypesAndDates>? Leaves { get; set; }
        

    }
    public class LeaveTypesAndDates
    {
        public string? LeaveType { get; set; }
        public List<DatesAndDays>? DatesAndDays{ get; set; }
        public string? HalfDay { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Reason { get; set; }
    }
    public class DatesAndDays
    {
        public DateOnly? Date { get; set; }
        public string Day { get; set; }
    }
}
