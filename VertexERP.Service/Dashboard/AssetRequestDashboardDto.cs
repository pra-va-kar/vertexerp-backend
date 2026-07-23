using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.Dashboard
{
    public class AssetRequestDashboardDto
    {
        public int AssetId { get; set; }
        public int AssetRequestId { get; set; }
        public int EmployeeId { get; set; }
        public string UserId { get; set; }
        public int AssetType { get; set; }
        public string FullName { get; set; }
        public string AssetName { get; set; }
    }
}
