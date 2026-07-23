using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class EmployeeLeaveDatesRepository : RepositoryBase<EmployeeLeaveDates>, IEmployeeLeaveDatesRepository
    {
        public EmployeeLeaveDatesRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {
        }
    }
}
