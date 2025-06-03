using WB3C.Common.DTOS;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public interface IWB3CService
    {
        Task<SourceBlockchainTransactionDetailsDTO> CredentialDetailAsync(
            RequestSourceBlockchainVerificationDTO request);

        Task<IEnumerable<ChainClientDTO>> GetDestinationChain();
        Task<string> GetCheckoutUrl(RequestPaymentDTO requestPaymentDTO);
        Task<HandlePaymentResponseDTO> HandlePaymentAsync(HandlePaymentDTO request);
        Task<ExportBlockchainResultDTO> ExportToBlockchain(Guid duplicationRequestId);
        Task<DuplicationRequestDTO> GetUserDuplicationRequest(Guid duplicationRequestId);
    }
}
