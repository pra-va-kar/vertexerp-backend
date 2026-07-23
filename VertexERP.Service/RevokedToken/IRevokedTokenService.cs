using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.RevokedToken
{
    public interface IRevokedTokenService
    {
        Task SaveRevokedToken(RevokedTokenDto revokedToken);
        Task<bool> IsTokenRevoked(string token);
    }
}
