using WB3C.Common.DTOS;
using WB3C.DataAccess.DTOs;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public interface IChainsService
    {
        Task<IEnumerable<ChainDTO>> GetChains();
        Task<ChainDTO> GetChain(Guid id);
        Task<IEnumerable<ChainClientDTO>> GetDestinationChain();
        Task<ChainDTO> CreateChain(ChainDTO chainDTO);
        Task UpdateChain(Guid id, ChainDTO chainDTO);
        Task DeleteChain(Guid id);
    }
}