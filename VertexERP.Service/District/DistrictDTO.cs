using VertexERP.Service.LocalLevel;

namespace VertexERP.Service.District
{
    public class DistrictResponse
    {
        public int Id {  get; set; }
        public string Name { get; set; }

    }
    public class ProvinceWithDistrictsResponse
    {
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        public List<DistrictResponse> Districts { get; set; }
    }
    public class DistrictResponseLocalLevel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<LocalLevelResponse> LocalLevels { get; set; }
    }
}
