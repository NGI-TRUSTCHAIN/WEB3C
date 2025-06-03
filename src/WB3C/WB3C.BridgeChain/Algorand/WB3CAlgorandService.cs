using Microsoft.Extensions.Options;
using WB3C.Common.Models;
using Algorand;
using Algorand.Indexer;
using WB3C.Common.DTOS;
using Microsoft.Extensions.Logging;
using Algorand.Indexer.Model;

namespace WB3C.BridgeChain.AlgorandChain;


public class WB3CAlgorandService : IChainKernel
{
    private readonly WB3CSettings _wb3cSettings;
    private readonly LookupApi _algodApiInstance;
    private readonly ILogger<WB3CAlgorandService> _logger;
    public WB3CAlgorandService(IOptions<WB3CSettings> wb3cSettings, ILogger<WB3CAlgorandService> logger) 
    {
        _logger = logger;
        _wb3cSettings = wb3cSettings.Value;
        try
        {
            var httpClient = HttpClientConfigurator.ConfigureHttpClient(_wb3cSettings.SourceBlockchainApiUrl, _wb3cSettings.SourceBlockchainApiToken);
            _algodApiInstance = new LookupApi(httpClient);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in WB3CAlgorandService");
            throw new Exception("Error in WB3CAlgorandService", ex);
        }
    }


    public async Task<SourceBlockchainTransactionDetailsDTO> VerifyChainTransactionAsync(string transactionId)
    {
        TransactionResponse? txInfo;
        try
        {
            txInfo = await _algodApiInstance.lookupTransactionAsync(transactionId);
            try
            {
                var sender = txInfo.Transaction.InnerTxns.ElementAt(0).AssetTransferTransaction.Sender;
                var receiver = txInfo.Transaction.InnerTxns.ElementAt(0).AssetTransferTransaction.Receiver;
                var assetId = txInfo.Transaction.InnerTxns.ElementAt(0).AssetTransferTransaction.AssetId;
                var asset = await _algodApiInstance.lookupAssetByIDAsync(assetId);
                var assetName = asset.Asset.Params.Name;
                var assetUnitName = asset.Asset.Params.UnitName;
                return new SourceBlockchainTransactionDetailsDTO
                {       

                    TransactionId = transactionId,
                    Sender = sender,
                    Receiver = receiver,
                    AssetId = assetId.ToString(),
                    AssetName = assetName,
                    UnitName = assetUnitName
                };
            }
            catch (ApiException ex)
            {
                _logger.LogError(ex, "Error in VerifyChainTransactionAsync - Asset Not Found", ex);
                throw new Exception("Asset Not Found", ex);
            }
        }
        catch (ApiException ex)
        {
            _logger.LogError(ex, "Error in VerifyChainTransactionAsync - Transaction Not Found", ex);
            throw new Exception("Transaction Not Found", ex);
        }
        catch (Exception ex)
        {
            throw new Exception("Error in VerifyChainTransactionAsync", ex);

        }
    }
}