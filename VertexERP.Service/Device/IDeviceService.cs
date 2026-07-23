using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.Device
{
    public interface IDeviceService
    {
        Task StoreAttendance(List<LogEntryDto> logs);
    }
}
