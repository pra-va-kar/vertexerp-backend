namespace VertexERP.Domain.Entities
{
    public class FiscalYear : EntityBase
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool IsCurrent { get; set; } = false;
    }
}
