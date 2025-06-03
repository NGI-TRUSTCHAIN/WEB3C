namespace WB3C.MigrationToolOracleWebServer.Services
{
    using PaymentLibrary.Model.DTO;
    using PaymentLibrary.Model.Enum;
    using Common.DTOS;

    public interface IPaymentService
    {
        #region GetCheckoutUrl
        Task<string> GetCheckoutUrlAsync(RequestPaymentServiceDTO request, CancellationToken cancellationToken = default);
        #endregion

        #region HandleWebhook
        Task<HandlePaymentResponseDTO> HandlePaymentAsync(HandlePaymentDTO requestPayment, CancellationToken cancellationToken = default);
        #endregion

        #region Log
        Task WriteLog(string message, LogSeverityEnum severity, string source, string? stackTrace = null, Object? request = null, CancellationToken cancellationToken = default);
        #endregion

        Task<List<PaymentDTO>> GetPaymentsByOrderId(Guid paymentId);
        Task<OrdineDTO> GetLastOrdineByUserId(Guid userId);
        Task RefoundOrders(Guid duplicationRequestId);
    }
}

