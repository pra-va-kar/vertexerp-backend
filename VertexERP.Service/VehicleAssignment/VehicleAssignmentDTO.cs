namespace VertexERP.Service.VehicleAssignment
{
    public class VehicleAssignmentDTO
    {
        public int EmployeeId { get; set; }
        public int VehicleId { get; set; }
    }
    public class VehicleAssignmentResponse
    {
        public int EmployeeId { get; set; }
        public int VehicleId { get; set; }
        public string VehicleName { get; set; }
        public string EmployeeName { get; set; }
        public TimeOnly? ShiftStartTime { get; set; }
        public TimeOnly? ShiftEndTime { get; set; }
    }
    public class EmployeeWithUnassignedVeicleDTO
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string PickUpLocation { get; set; }
        public TimeOnly? ShiftStartTime { get; set; }
        public TimeOnly? ShiftEndTime { get; set; }

    }
}
