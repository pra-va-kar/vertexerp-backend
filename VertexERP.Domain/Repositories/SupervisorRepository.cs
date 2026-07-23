using VertexERP.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class SupervisorRepository : RepositoryBase<Supervisor>, ISupervisorRepository
    {
        public SupervisorRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {
        }
    }
}
