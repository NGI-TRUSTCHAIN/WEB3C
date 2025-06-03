namespace WB3C.Common.DTOS
{
    public class ExportBlockchainResultDTO
    {
        public bool Status { get; set; }
        public string? UrlTransaction { get; set; }
        public string? Message { get; set; }
        public string? DestinationChainName { get; set; }
        public string? ExplorerName { get; set; }
    }
}
