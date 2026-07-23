using VertexERP.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class HolidayAllocationRepository : RepositoryBase<HolidayAllocation>, IHolidayAllocationRepository
    {
        public HolidayAllocationRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {
        }
    }
}
