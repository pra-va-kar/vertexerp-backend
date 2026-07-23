using VertexERP.Domain.Repositories;

namespace VertexERP.Service.District
{
    public class DistrictService : IDistrictService
    {
        private readonly IDistrictRepository _districtRepository;
        private readonly IProvinceRepository _provinceRepository;

        public DistrictService(IDistrictRepository districtRepository, IProvinceRepository provinceRepository)
        {
            _districtRepository = districtRepository;
            _provinceRepository = provinceRepository;
        }

        public async Task<List<ProvinceWithDistrictsResponse>> FilterDistrict(int? provinceId, string searchterm)
        {
            var districts = (await _districtRepository.FindByCondition(d => (provinceId == null || d.ProvienceId == provinceId) && string.IsNullOrEmpty(searchterm) || d.DistrictName.ToLower().Contains(searchterm.ToLower()))).ToList();
            var provinceIds = districts.Select(d => d.ProvienceId).ToList();
            var provinces = (await _provinceRepository.FindByCondition(p => provinceIds.Contains(p.Id))).ToList();
            var provinceWithDistricts = provinces.Select(p => new ProvinceWithDistrictsResponse
            {
                ProvinceName = p.Name,
                ProvinceId = p.Id,
                Districts = districts.Where(d => d.ProvienceId == p.Id)
                                      .Select(d => new DistrictResponse
                                      {
                                          Id = d.Id,
                                          Name = d.DistrictName
                                      }).ToList()
            }).ToList();
            return provinceWithDistricts;
        }
    }
}

