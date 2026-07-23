using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class RevokedTokenRepository : RepositoryBase<RevokedToken>, IRevokedTokenRepository
    {
        public RevokedTokenRepository(VertexERPDbContext context) : base(context)
        {
            
        }
    }
}
