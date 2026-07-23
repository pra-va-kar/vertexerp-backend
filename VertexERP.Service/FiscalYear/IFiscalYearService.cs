using VertexERP.Common.Response;

namespace VertexERP.Service.FiscalYear
{
    public interface IFiscalYearService
    {
        Task<List<FiscalYearDTO>> GetAll();
        Task<string> Edit(EditfiscalYearDTO fiscalYearDTO, string loggedInUser, List<string> errors);
        Task SetFiscalYear();
    }
}