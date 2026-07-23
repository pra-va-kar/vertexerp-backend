namespace VertexERP.Service.LocalLevel
{
    public interface ILocalLevelService
    {
        Task<List<ProvinceAndDistrictsWithLocalLevelResponse>> FilterLocalLevels(int? DistrictId, string searchterm);
    }
}