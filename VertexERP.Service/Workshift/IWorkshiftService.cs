using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.Workshift
{
    public interface IWorkshiftService
    {
        Task CreateWorkshift(WorkshiftDto workshiftDto, List<string> errors);
        Task DeleteWorkshift(int id, List<string> errors);
        Task UpdateWorkshift(int id, UpdateWorkshiftDto workshiftDto, List<string> errors);
        Task<DetailWorkshiftDto> GetWorkshift(int id, List<string> errors);
        Task<List<DetailWorkshiftDto>> GetWorkshifts(List<string> errors);
    }
}
