using WB3C.DataAccess.DTOs;

namespace WB3C.Common.DTOS
{
    public class DuplicationRequestDTO
    {
        public Guid Id { get; set; }//DuplicationRequestId
        public Guid? PaymentId { get; set; }
        public int? PaymentState { get; set; }
        public Guid? DestinationChainId { get; set; }//Destination BC - step 3
        public string? UserNameCompany { get; set; }//step 4
        public string? UserEmail { get; set; }//step 4
        public string? DestinationNFTName { get; set; }
        public int? DestinationNFTId { get; set; }
        public string? DestinationNFTTransaction { get; set; }//Id transactuon creata
        public string? DestinationNFTUrl { get; set; }//Url Transaction - Step 5
        public string? DestinationNFTUrl2 { get; set; }//Url Transaction - Step 5
        public int? DestinationNFTState { get; set; }//Stato della transazione che potrebbe essere pending all'inizio
        public string? DestinationNFTError { get; set; }//Se la transaction va in errore - Step 5
        public string? SourceNFTName { get; set; }//Asset Name - step 2
        public string? SourceNFTAssetId { get; set; }//Asset Id - step 2
        public string? SourceNFTUnitName { get; set; }//Unit name - step 2
        public string? SourceNFTSender { get; set; }//Sender - step 2
        public string? SourceNFTReceiver { get; set; }//Receiver - step 2
        public string? SourceNFTTransaction { get; set; }//Source credential - step 1
        public string? SourceNFTTransactionUrl { get; set; }//Badge Url - step 1
        public string? UrlMetadata { get; set; }
        public ChainDTO? Chain { get; set; }
    }
}
