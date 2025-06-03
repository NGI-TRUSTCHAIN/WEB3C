using PaymentLibrary;
using PaymentLibrary.Data.Payment;
using PaymentLibrary.Interface;
using PaymentLibrary.Model.DTO;
using PaymentLibrary.Model.Enum;
using WB3C.Common.DTOS;
using WB3C.DataAccess.Enums;
using WB3C.DataAccess.Models;

namespace WB3C.MigrationToolOracleWebServer.Services;

public class PaymentService : IPaymentService
{
    #region CTORF

    private readonly IPaymentManager _paymentManager;
    private readonly IStripeManager _stripeManager;
    private readonly IDuplicationRequestsService _duplicationService;
    private readonly ILogger<PaymentService> _logger;
    private readonly ISendEmailService _sendEmailService;

    private readonly string _source = "PaymentService";

    public PaymentService(IPaymentManager paymentManager, IStripeManager stripeManager, IDuplicationRequestsService duplicationService, ILogger<PaymentService> logger, ISendEmailService sendEmailService)
    {
        _paymentManager = paymentManager;
        _stripeManager = stripeManager;
        _duplicationService = duplicationService;
        _logger = logger;
        _sendEmailService = sendEmailService;
    }
    #endregion

    #region GetCheckoutUrl

    public async Task<string> GetCheckoutUrlAsync(RequestPaymentServiceDTO request, CancellationToken cancellationToken = default)
    {
        try
        {
            await _duplicationService.PatchDuplicationRequest(new DuplicationRequestDTO
            {
                DestinationChainId = request.SelectedBlockchain,
                UserEmail = request.MailUser,
                UserNameCompany = request.NameCompanyName,
                Id = request.DuplicationRequestId
            });

            return await GestisciPagamentoStripe(request, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            await WriteLog(e.Message, LogSeverityEnum.Warning, $"{_source}/GetCheckoutUrlAsync", e.StackTrace, request, cancellationToken).ConfigureAwait(false);
            _logger.LogError(e, e.Message);
            throw;
        }
    }

    private async Task<string> GestisciPagamentoStripe(RequestPaymentServiceDTO request, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _stripeManager.GetStripeSinglePaymentSingleItemCheckoutUrlAsync(new GetStripeCheckoutUrlSingleItemDTO()
            {
                UserId = request.DuplicationRequestId.ToString(),
                Cart = new CartDTO()
                {
                    Descrizione = request.Descrizione,
                    IvaInclusa = true,
                    Prezzo = request.TotalPrice,
                    Quantita = 1
                },
                FrequenzaPagamento = null,
                Nome = request.NameCompanyName,
                Cognome = "",
                Email = request.MailUser,
                RinnovoAutomatico = false,
                MotivoPagamento = null,
                Descrizione = request.Descrizione
            }, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            await WriteLog($"Errore nel mapping dell'oggetto - {e.Message}",
                LogSeverityEnum.Warning,
                $"{_source}/GestisciPagamentoStripe", e.StackTrace, request, cancellationToken).ConfigureAwait(false);
            throw;
        }

    }

    #endregion

    #region RefoundOrder

    public async Task RefoundOrders(Guid duplicationRequestId)
    {
        try
        {

            var duplicationRequest = await _duplicationService.GetDuplicationRequest(duplicationRequestId);
            if (duplicationRequest == null) throw new NullReferenceException("DuplicationRequestNotFound");

            var pagamento = await _paymentManager.GetPaymentById(duplicationRequest.PaymentId!.Value);
            if (pagamento == null) throw new NullReferenceException("PaymentNotFound");

            await _stripeManager.RefundStripePaymentAsync(pagamento.TransazioneId!, "requested_by_customer").ConfigureAwait(false);

        }
        catch (Exception e)
        {
            await WriteLog($"Errore nel Refound Orders - {e.Message}",
                LogSeverityEnum.Warning,
                $"{_source}/RefoundOrders", e.StackTrace, duplicationRequestId).ConfigureAwait(false);
            throw;
        }
    }
    #endregion

    #region WriteLog

    public async Task WriteLog(string message, LogSeverityEnum severity, string source, string? stackTrace = null, Object? request = default,
        CancellationToken cancellationToken = default)
    {
        await _paymentManager.WriteLog(message, severity, source, stackTrace, request, cancellationToken).ConfigureAwait(false);
    }

    #endregion

    #region HandlePayment

    public async Task<HandlePaymentResponseDTO> HandlePaymentAsync(HandlePaymentDTO requestPayment, CancellationToken cancellationToken = default)
    {
        var request = new { HandlePayment = requestPayment };

        try
        {
            int delaySeconds = int.Parse(await _paymentManager.GetValoreByChiaveAsync("delaySeconds", cancellationToken));
            int maxAttempts = int.Parse(await _paymentManager.GetValoreByChiaveAsync("maxAttempts", cancellationToken));
            var ordine = await _paymentManager.GetLastOrdineByUserIdAsync(requestPayment.DuplicationRequestId.ToString(), cancellationToken);

            for (int i = 0; i < maxAttempts; i++)
            {
                var stripeResponse = await _stripeManager.GetPaymentIntentFromSessionAsync(requestPayment.SessionId, cancellationToken).ConfigureAwait(false);
                var stato = GetPaymentStatus(stripeResponse.PaymentStatus);

                if (stato != null)
                {
                    await UpdatePaymentAndDuplicationRequest(stripeResponse, stato.Value, requestPayment.DuplicationRequestId);

                    if (stato == StatoPagamentoEnum.Pagato)
                        await SendEmailBasedOnPaymentStatus("paid", requestPayment.DuplicationRequestId);
                    else
                        await SendEmailBasedOnPaymentStatus("unpaid", requestPayment.DuplicationRequestId);

                    return CreateHandlePaymentResponse(stato.Value, ordine!);
                }

                await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken);
            }

            var cancelled = await _stripeManager.CancelPaymentIfProcessingAsync(requestPayment.SessionId, cancellationToken);
            var status = GetPaymentStatus(cancelled.PaymentStatus);

            await UpdatePaymentAndDuplicationRequest(cancelled, status!.Value, requestPayment.DuplicationRequestId);
            await SendEmailBasedOnPaymentStatus(cancelled.PaymentStatus, requestPayment.DuplicationRequestId);

            return CreateHandlePaymentResponse(status.Value, ordine!);
        }
        catch (Exception e)
        {
            await WriteLog($"Errore nella gestione della risposta stripe - {e.Message}", LogSeverityEnum.Warning, $"{_source}/HandlePaymentAsync", e.StackTrace, request, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }
    
    private StatoPagamentoEnum? GetPaymentStatus(string paymentStatus)
    {
        return paymentStatus switch
        {
            "succeeded" => StatoPagamentoEnum.Pagato,
            "canceled" => StatoPagamentoEnum.Rifiutato,
            _ => StatoPagamentoEnum.Annullato
        };
    }

    private async Task UpdatePaymentAndDuplicationRequest(PaymentStatusDTO paymentStatus, StatoPagamentoEnum status, Guid duplicatioRequestId)
    {
        await _duplicationService.PatchDuplicationRequest(new DuplicationRequestDTO
        {
            PaymentId = paymentStatus.PaymentId,
            PaymentState = (int)status,
            Id = duplicatioRequestId
        });

        await _paymentManager.UpdatePagamentoAsync(paymentStatus.PaymentId, paymentStatus.UserId, 1, paymentStatus.PaymentIntent, status, null);
    }

    private HandlePaymentResponseDTO CreateHandlePaymentResponse(StatoPagamentoEnum status, Ordine ordine)
    {
        return new HandlePaymentResponseDTO
        {
            Esito = status,
            OrdineId = ordine.Id,
            ProgressivoOrdine = ordine.ProgressivoOrdine
        };
    }

    private async Task SendEmailBasedOnPaymentStatus(string paymentStatus, Guid userId)
    {
        EmailTemplateEnum template = paymentStatus switch
        {
            "paid" => EmailTemplateEnum.ConfirmOrder,
            "unpaid" => EmailTemplateEnum.PaymentFailed,
            _ => EmailTemplateEnum.PaymentFailed
        };

        await _sendEmailService.CreateSendEmailAsync(new SendEmail()
        {
            TemplateEmail = template,
            UserId = userId
        });
    }

    #endregion

    #region Ordine

    public async Task<OrdineDTO> GetLastOrdineByUserId(Guid userId)
    {
        var ordine =  await _paymentManager.GetLastOrdineByUserIdAsync(userId.ToString());
        if (ordine == null) throw new NullReferenceException("OrdineNotFound");
        return ordine.ToOrdineDTO();
    }

    #region Pagamento

    public async Task<List<PaymentDTO>> GetPaymentsByOrderId(Guid paymentId)
    {
        var pagamento = await _paymentManager.GetPaymentByOrderId(paymentId);
        if (pagamento == null) throw new NullReferenceException("PaymentNotFound");
        return pagamento.ToListOfPagamentoDTO();
    }

    #endregion

    #endregion
}

