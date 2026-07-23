using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Domain.Repositories
{
    public class PurchaseRequestItemRepositoy : RepositoryBase<PurchaseRequestItem>, IPurchaseRequestItemRepository
    {
        public PurchaseRequestItemRepositoy(VertexERPDbContext context):base(context)
        {
            
        }
    }
}