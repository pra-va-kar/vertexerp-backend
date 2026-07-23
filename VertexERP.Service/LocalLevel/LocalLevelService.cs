using VertexERP.Domain.Repositories;
using VertexERP.Service.District;

namespace VertexERP.Service.LocalLevel
{
    public class LocalLevelService : ILocalLevelService
    {
        private readonly IProvinceRepository _provinceRepository;
        private readonly IDistrictRepository _districtRepository;
        private readonly ILocalLevelRepository _localLevelRepository;

        public LocalLevelService(IProvinceRepository provinceRepository, IDistrictRepository districtRepository, ILocalLevelRepository localLevelRepository)
        {
            _provinceRepository = provinceRepository;
            _districtRepository = districtRepository;
            _localLevelRepository = localLevelRepository;
        }
        public async Task<List<ProvinceAndDistrictsWithLocalLevelResponse>> FilterLocalLevels(int? DistrictId, string searchterm)
        {
            var locallevels = (await _localLevelRepository.FindByCondition(l => (DistrictId == null || l.DistrictId == DistrictId) && (string.IsNullOrEmpty(searchterm) || l.LocalLevelName.ToLower().Contains(searchterm.ToLower())))).ToList();
            var districtIds = locallevels.Select(l => l.DistrictId).Distinct().ToList();
            var districts = (await _districtRepository.FindByCondition(d => districtIds.Contains(d.Id))).ToList();
            var provinceIds = districts.Select(p => p.ProvienceId).Distinct().ToList(); 
            var provinces = (await _provinceRepository.FindByCondition(p => provinceIds.Contains(p.Id))).ToList();
            var provinceWithDistricts = provinces.Select(p => new ProvinceAndDistrictsWithLocalLevelResponse
            {
                ProvinceName = p.Name,
                ProvinceId = p.Id,
                Districts = districts.Where(d => d.ProvienceId == p.Id)
                      .Select(d => new DistrictResponseLocalLevel
                      {
                          Id = d.Id,
                          Name = d.DistrictName,
                          LocalLevels = locallevels.Where(ll => ll.DistrictId == d.Id)
                                                   .Select(ll => new LocalLevelResponse
                                                   {
                                                       Id = ll.Id,
                                                       Name = ll.LocalLevelName,
                                                       NumberOfWards = ll.NumberOfWards
                                                   }).ToList()
                      }).ToList(),
            }).ToList();
            return provinceWithDistricts;      
        }
    }
}
