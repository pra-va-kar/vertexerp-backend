using VertexERP.Domain.Enum;

namespace VertexERP.Service.Resignation
{
    public class AddResignationDTO
    {
        public required string Reason { get; set; }
        public required DateOnly LastDate { get; set; }
    }
    public class ViewResignationDetailDTO
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public required string Reason { get; set; }
        public required DateOnly LastDate { get; set; }
        public string? ApproverRemarks { get; set; }
        public string? Status { get; set; }
        public DateOnly CreatedOnDate { get; set; }
    }

    public class ResignationApprovalDTO
    {
        public int ResignationDetailId { get; set; }
        public ResignationStatus Status { get; set; }
        public string? Remarks { get; set; }
    }
}