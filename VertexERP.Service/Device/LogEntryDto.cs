using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.Device
{
    public class LogEntryDto
    {
        public int EntryNumber { get; set; }
        public uint EnrollNumber { get; set; }
        public int VerifyMode { get; set; }
        public int InOutMode { get; set; }
        public DateTime LogTime { get; set; }
    }
}
