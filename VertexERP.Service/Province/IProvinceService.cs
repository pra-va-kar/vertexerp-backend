namespace VertexERP.Service.Province
{
    public interface IProvinceService
    {
        Task<List<ProvinceResponse>> FilterProvince(string searchTerm);
    }
}