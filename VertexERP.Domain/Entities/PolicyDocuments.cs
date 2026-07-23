using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Entities
{
    public class PolicyDocuments : EntityBase
    {
        public string PolicyName { get; set; }
        public string DocumentS3Key { get; set; }
        public bool IsArchieved { get; set; }
    }
}
