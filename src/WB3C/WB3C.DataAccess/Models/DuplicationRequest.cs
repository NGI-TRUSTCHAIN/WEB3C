using System.ComponentModel.DataAnnotations.Schema;
using WB3C.DataAccess.Enums;

namespace WB3C.DataAccess.Models;

[Table("DuplicationRequests")]
public class DuplicationRequest : BaseModel
{
    public Guid? PaymentId { get; set; }
    public int? PaymentState { get; set; }
    public Guid? DestinationChainId { get; set; }
    public string? UserNameCompany { get; set; }
    public string? UserEmail { get; set; }
    public string? DestinationNFTName { get; set; }
    public int? DestinationNFTId { get; set; }
    public string? DestinationNFTTransaction { get; set; }
    public string? DestinationNFTUrl { get; set; }
    public string? DestinationNFTUrl2 { get; set; }
    public DestinationNFTState? DestinationNFTState { get; set; }
    public string? DestinationNFTError { get; set; }
    public string? SourceNFTName { get; set; }
    public string? SourceNFTAssetId { get; set; }
    public string? SourceNFTUnitName { get; set; }
    public string? SourceNFTSender { get; set; }
    public string? SourceNFTReceiver { get; set; }
    public string? SourceNFTTransaction { get; set; }
    public string? SourceNFTTransactionUrl { get; set; }
    public string? UrlMetadata { get; set; }

    [ForeignKey(nameof(DestinationChainId))]
    public Chain? DestinationChain { get; set; }
}

