namespace VertexERP.Service.District
{
    public interface IDistrictService
    {
        Task<List<ProvinceWithDistrictsResponse>> FilterDistrict(int? province, string searchterm);
    }
}