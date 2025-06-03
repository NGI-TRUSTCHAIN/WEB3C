using WB3C.DataAccess.Enums;

namespace WB3C.Common.DTOS
{
    public class TransactionResultDTO
    {
        public string? TestnetUrl { get; set; }
        public DestinationNFTState state { get; set; }
    }
}
