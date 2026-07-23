using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.API.EmployeeLeaveRequest
{
    public class UpdateLeaveRequestDto 
    {
        [Required]
        public int LeaveRequestId { get; set; }
        [Required]
        [EnumDataType(typeof(LeaveStatus), ErrorMessage = "LeaveStatus value doesn't exist.")]
        public LeaveStatus TargetStatus { get; set; }
        public string? Remarks { get; set; }
        public string? RedirectingUrl { get; set; }
    }
}
