using VertexERP.Domain.Response;


namespace VertexERP.Service.Country
{
    public interface ICountryService
    {
        Task<PagedList<Domain.Entities.Country>> FilterCountry(BaseFilter filter);
    }
}
