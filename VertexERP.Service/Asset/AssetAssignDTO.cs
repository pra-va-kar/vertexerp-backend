namespace VertexERP.Service.Asset
{
    public class AssetAssignDTO
    {
        public List<AssetsDTO> Assets { get; set; }
        public List<EmployeeListDTO> AssignTo { get; set; }
        public DateOnly AssignedDate { get; set; }
        public string? Remarks { get; set; }
    }
    public class AssetsDTO
    {
        public int AssetId { get; set; }
        public int Quantity { get; set; }
    }
    public class EmployeeListDTO
    {
        public int EmployeeId { get; set; }
    }
}
