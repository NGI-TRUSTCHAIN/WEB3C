using System.Text;
using System.Text.Json;
using WB3C.BridgeChain.DTO;
using WB3C.BridgeChain.Ipfs;
using WB3C.BridgeChain.Nethereum;
using WB3C.Common.DTOS;
using WB3C.Common.Helpers;
using WB3C.DataAccess.DTOs;

namespace WB3C.BridgeChain;

public class BridgeService
{
    private readonly IpfsManager _ipfsManager;
    private readonly INFTKernel _nftKernel;

    public BridgeService(INFTKernel nftKernel, IpfsManager ipfsManager)
    {
        _nftKernel = nftKernel;
        _ipfsManager = ipfsManager;
    }

    public async Task<DestinationStoreDTO> DestinationStore(BridgeData bridgeData)
    {
        try
        {
            string? idImage = null;
            string idGroup = Guid.NewGuid().ToString();
            if (!string.IsNullOrEmpty(bridgeData.QrCodeText))
            {
                byte[] qrCodeImage = ImageHelper.GenerateQRCode(bridgeData.QrCodeText, bridgeData.QrCodeLogo);
                idImage = await _ipfsManager.StoreImage(qrCodeImage, idGroup);
            }

            List<Trait> attributes = [];
            attributes.Add(new Trait { TraitType = "Source NFT Name", Value = bridgeData.SourceNFTName });
            attributes.Add(new Trait { TraitType = "Source Receiver", Value = bridgeData.SourceNFTReceiver });
            attributes.Add(new Trait { TraitType = "Source Sender", Value = bridgeData.SourceNFTSender });
            attributes.AddRange(bridgeData.NftAttributes.Select(x => new Trait { TraitType = x.Key, Value = x.Value }));

            var name = $"{bridgeData.SourceNFTUnitName}_{bridgeData.SourceNFTName}_{bridgeData.SourceNFTReceiver}";
            var description = new StringBuilder();
            description.AppendLine($"Asset Name: {bridgeData.SourceNFTName}");
            description.AppendLine($"Asset Id: {bridgeData.SourceNFTAssetId}");
            description.AppendLine($"Unit Name: {bridgeData.SourceNFTUnitName}");
            description.AppendLine($"Sender: {bridgeData.SourceNFTSender}");
            description.AppendLine($"Receiver: {bridgeData.SourceNFTReceiver}");
            description.AppendLine($"Transaction: {bridgeData.SourceNFTTransaction}");
            description.AppendLine($"Url: {bridgeData.SourceNFTTransactionUrl}");

            var metadataModel = new NFTMetadata
            {
                Name = name,
                Description = description.ToString(),
                Image = !string.IsNullOrEmpty(idImage) ? $"https://ipfs.io/ipfs/{idImage}" : null,
                Attributes = attributes
            };

            string jsonContent = JsonSerializer.Serialize(metadataModel, new JsonSerializerOptions { WriteIndented = true });
            var hash = await _ipfsManager.StoreMetadata(jsonContent, idGroup);

            if (!string.IsNullOrWhiteSpace(hash))
            {
                var mintNFTTransaction = await _nftKernel.MintNFT(bridgeData.DestinationNFTReceiver, hash);

                return new DestinationStoreDTO()
                {
                    TransactionId = mintNFTTransaction,
                    Name = name
                };
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Errore: {ex.Message}");
            throw new Exception("Error in DestinationStore", ex);
        }
        return new DestinationStoreDTO();
    }

    public async Task<TransactionResultDTO?> GetTransactionStatusAsync(string transactionId, ChainDTO dastinationChain)
    {
        var openSeaBaseUrl = dastinationChain.OpenSeaBaseUrl;
        switch (dastinationChain.Name)
        {
            case "Ethereum":
                return await _nftKernel.GetEthereumTransactionStatusAsync(transactionId, openSeaBaseUrl!);
            case "Polygon":
                return await _nftKernel.GetPolygonTransactionStatusAsync(transactionId, openSeaBaseUrl!);
            default:
                throw new ArgumentException($"Unsupported destination chain: {dastinationChain.Name}");
        }
    }

}
