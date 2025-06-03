using PaymentLibrary.Model.Enum;

namespace WB3C.Common.DTOS
{
    public class HandlePaymentResponseDTO
    {
        public StatoPagamentoEnum Esito { get; set; }
        public int? ProgressivoOrdine { get; set; }
        public Guid? OrdineId { get; set; }
    }
}
