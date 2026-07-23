using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class FormRepository : RepositoryBase<Form>, IFormRepository
    {
        public FormRepository(VertexERPDbContext context) : base(context)
        {

        } 
    }
}
