using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Response
{
    public class DinnerPreferenceFlatResponse
    {
        public int? Id { get; set; } = 0;
        public string? UserId { get; set; } = string.Empty;
        public string? EmployeeName { get; set; } = string.Empty;
        public int? Preference { get; set; } = 0;
        public DateOnly? Date { get; set; } 

    }
    public class DinnerPreferenceResponse
    {
        public string? UserId { get; set; } = string.Empty;
        public string? EmployeeName { get; set; } = string.Empty;
        public List<DinnerPreferenceData> Data { get; set; } = new();
    }

    public class DinnerPreferenceData
    {
        public int? Id { get; set; } = 0;
        public string? Preference { get; set; } = null;
        public DateOnly? Date { get; set; } = null;
        public string Day { get; set; } = string.Empty;

    }

}
