using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.OrganizationChart
{
    public interface IOrganizationChartService
    {
        Task<List<OrganizationChartDto>> Get();
    }
}
