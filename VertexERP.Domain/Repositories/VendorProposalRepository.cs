using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Repositories
{
    public class VendorProposalRepository : RepositoryBase<VendorProposal>, IVendorProposalRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        public VendorProposalRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            _VertexERPDbContext = VertexERPDbContext;
        }
    }
}