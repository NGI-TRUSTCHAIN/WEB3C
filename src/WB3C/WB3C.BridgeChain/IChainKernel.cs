using WB3C.Common.DTOS;

namespace WB3C.BridgeChain;

public interface IChainKernel
{
    public Task<SourceBlockchainTransactionDetailsDTO> VerifyChainTransactionAsync(string transactionId);
}
