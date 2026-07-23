using VertexERP.Domain.Response;

namespace VertexERP.Service.Vender
{
    public interface IVenderService
    {
        Task<PagedList<VenderResponseDto>> FilterVenders(BaseFilter filter);
        Task<VenderDto> AddEditVender(VenderDto dto);
        Task DeleteVender(int id);
        Task<VenderResponseDto> Find(int id);
        Task<bool> IsNameUnique(string Name, int? Id = null);
        Task<bool> IsCodeUnique(string Code, int? Id = null);
        Task<bool> IsEmailUnique(string Email, int? Id = null);
    }
}
