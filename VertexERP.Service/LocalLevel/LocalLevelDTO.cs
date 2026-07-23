using VertexERP.Service.District;

namespace VertexERP.Service.LocalLevel
{
    public class LocalLevelResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int NumberOfWards { get; set; }
    }
    public class ProvinceAndDistrictsWithLocalLevelResponse
    {
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        public List<DistrictResponseLocalLevel> Districts { get; set; }
    }
}

