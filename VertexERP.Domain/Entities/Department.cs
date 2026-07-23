
namespace VertexERP.Domain.Entities
{
    public class Department: EntityBase
    {
        public string DepartmentName { get; set; }
        public string Alias { get; set; }
        public bool IsDeleted { get; set; } = false;   
    }
}
