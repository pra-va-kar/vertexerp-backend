
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Country
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        public CountryService(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        public async Task<PagedList<Domain.Entities.Country>> FilterCountry(BaseFilter filter)
        {
            var country = await _countryRepository.FindAll();
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                country = country.Where(x => x.Name.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = country?.Count() ?? 0;
            var filteredData = country?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize)?.ToList() ?? new List<Domain.Entities.Country>();

            return new PagedList<Domain.Entities.Country>(filteredData, recordsTotal, filter.PageNumber, filter.PageSize);
        }
    }
}
