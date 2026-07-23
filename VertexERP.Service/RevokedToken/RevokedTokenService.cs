using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.RevokedToken
{
    public class RevokedTokenService : IRevokedTokenService
    {
        private readonly IRevokedTokenRepository _revokedTokenRepository;
        private readonly IMapper _mapper;

        public RevokedTokenService(IRevokedTokenRepository revokedTokenRepository, IMapper mapper)
        {
            _revokedTokenRepository = revokedTokenRepository;
            _mapper = mapper;
        }

        public async Task SaveRevokedToken(RevokedTokenDto revokedToken)
        {
            var token = _mapper.Map<Domain.Entities.RevokedToken>(revokedToken);
            await _revokedTokenRepository.Create(token);
            await _revokedTokenRepository.SaveChanges();
        }

        public async Task<bool> IsTokenRevoked(string token)
        {
            return await (await _revokedTokenRepository.FindByCondition((t) => t.Token == token)).AnyAsync();
        }
    }
}
