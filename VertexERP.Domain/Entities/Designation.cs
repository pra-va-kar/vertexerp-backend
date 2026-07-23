namespace VertexERP.Domain.Entities
{
    public class Designation : EntityBase
    {
        public string Type { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
