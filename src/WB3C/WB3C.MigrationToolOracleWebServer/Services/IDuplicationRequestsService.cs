using WB3C.Common.DTOS;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public interface IDuplicationRequestsService
    {
        Task<IEnumerable<DuplicationRequestDTO>> GetDuplicationRequests();
        Task<DuplicationRequestDTO> GetDuplicationRequest(Guid id);
        Task<DuplicationRequestDTO> CreateDuplicationRequest(DuplicationRequestDTO duplicationRequestDTO);
        Task<DuplicationRequestDTO> UpdateDuplicationRequest(DuplicationRequestDTO duplicationRequestDTO);
        Task<string> DeleteDuplicationRequest(Guid id);
        Task<DuplicationRequestDTO> PatchDuplicationRequest(DuplicationRequestDTO duplicationRequestDTO);
    }
}