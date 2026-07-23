using VertexERP.Domain.Repositories;

namespace VertexERP.Service.Province
{
    public class ProvinceService : IProvinceService
    {
        private readonly IProvinceRepository _provinceRepository;

        public ProvinceService(IProvinceRepository provinceRepository)
        {
            _provinceRepository = provinceRepository;
        }

        public async Task<List<ProvinceResponse>> FilterProvince(string searchTerm)
        {
            var provinces = await _provinceRepository.FindAll();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                provinces = provinces.Where(x => x.Name.ToLower().Contains(searchTerm.ToLower()));
            }
            var provinceResponses = provinces.Select(x => new ProvinceResponse
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();

            return provinceResponses;
        }
    }
}
