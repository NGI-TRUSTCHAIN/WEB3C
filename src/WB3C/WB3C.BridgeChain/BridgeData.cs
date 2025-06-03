namespace WB3C.BridgeChain;

public class BridgeData
{
    public string? QrCodeText { get; set; }
    public string SourceNFTUnitName { get; set; }
    public string SourceNFTName { get; set; }
    public string SourceNFTAssetId { get; set; }
    public string SourceNFTDescription { get; set; }
    public string SourceNFTReceiver { get; set; }
    public string SourceNFTSender { get; set; }
    public string SourceNFTTransaction { get; set; }
    public string SourceBlockchainName { get; set; }
    public string SourceNFTTransactionUrl { get; set; }
    public string DestinationNFTReceiver { get; set; }
    public Dictionary<string, string> NftAttributes { get; set; }
    public Stream? QrCodeLogo { get; set; }
}
