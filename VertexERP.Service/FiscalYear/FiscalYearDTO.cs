using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.FiscalYear
{
    public class FiscalYearDTO
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public bool IsCurrent { get; set; }
    }

    public class EditfiscalYearDTO
    {
        public int? Id { get; set; }
        public string Name { get; set; }
    }
}
