using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class WorkshiftRepository : RepositoryBase<Workshift>, IWorkShiftRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        public WorkshiftRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            _VertexERPDbContext = VertexERPDbContext;
        }
    }
}
