using VertexERP.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class DesignationRepository : RepositoryBase<Designation>, IDesignationRepository
    {
        public DesignationRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {
        }
    }
}
