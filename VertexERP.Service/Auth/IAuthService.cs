namespace VertexERP.Service.Auth
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> Login(LoginDTO credential);
    }
}
