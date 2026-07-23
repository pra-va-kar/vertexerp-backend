namespace VertexERP.Service.Policy
{
    public interface IPolicyService
    {
        Task<List<PolicyResponse>> GetAll();
        Task<string> CreateOrEdit(List<PolicyDTO> dtolist, string loggedInUserId);
        Task<string> Delete(string policyName, string loggedInUserId);
        Task<dynamic> GetArchivedPolicy();
    }
}