using WB3C.Common.DTOS;

namespace WB3C.BridgeChain;

public interface INFTKernel
{
    public Task<string> MintNFT(string recipientAddress, string NFTData = "");
    Task<TransactionResultDTO?> GetEthereumTransactionStatusAsync(string transactionId, string openSeaBaseUrl);
    Task<TransactionResultDTO?> GetPolygonTransactionStatusAsync(string transactionId, string openSeaBaseUrl);
}
