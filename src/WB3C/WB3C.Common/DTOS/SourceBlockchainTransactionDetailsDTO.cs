namespace WB3C.Common.DTOS;

public class SourceBlockchainTransactionDetailsDTO
{
    public string? AssetName { get; set; }
    public string? AssetId { get; set; }
    public string? UnitName { get; set; }
    public string? Sender { get; set; }
    public string? Receiver { get; set; }
    public string? TransactionId { get; set; }
    public Guid DuplicationRequestId { get; set; }

    public override string ToString()
    {
        return $"AssetName: {AssetName}, AssetId: {AssetId}, UnitName: {UnitName}, Sender: {Sender}, Rceiver: {Receiver}";
    }
}