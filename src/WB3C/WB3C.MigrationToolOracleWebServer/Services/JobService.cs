using PaymentLibrary.Model.DTO;
using PaymentLibrary.Model.Enum;
using System.Net.Mail;
using System.Net.Mime;
using WB3C.BridgeChain;
using WB3C.BridgeChain.Ipfs;
using WB3C.BridgeChain.Nethereum;
using WB3C.Common.DTOS;
using WB3C.DataAccess.Enums;
using WB3C.DataAccess.Models;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public class JobService : IJobService
    {
        #region CTORF

        private readonly ILogger<JobService> _logger;
        private readonly IEmailSenderStandardService _emailSender;
        private readonly ISendEmailService _sendEmailService;
        private readonly IDuplicationRequestsService _duplicationRequestsService;
        private readonly IChainsService _chainsService;
        private readonly IConfiguration _configuration;
        private readonly IPaymentService _paymentService;

        public JobService(ILogger<JobService> logger, IEmailSenderStandardService emailSender, IDuplicationRequestsService duplicationRequestsService, ISendEmailService sendEmailService, IConfiguration configuration, IPaymentService paymentService, IChainsService chainsService)
        {
            _logger = logger;
            _emailSender = emailSender;
            _duplicationRequestsService = duplicationRequestsService;
            _sendEmailService = sendEmailService;
            _configuration = configuration;
            _paymentService = paymentService;
            _chainsService = chainsService;
        }

        #endregion

        public async Task SendEmail()
        {
            _logger.LogInformation("<--------------------------------- START JOB SEND EMAIL ---------------------------->");
            var emailToSend = _sendEmailService.GetAllSendEmailsAsync().Result
                .Where(x => !x.Send)
                .OrderBy(x => x.DataInserimento).ToList();
            foreach (var email in emailToSend)
            {

                try
                {
                    var sendEmail = await SendEmail(email.UserId, email.TemplateEmail).ConfigureAwait(false);

                    if (!sendEmail) continue;

                    email.Send = sendEmail;
                    email.SentTime = DateTime.UtcNow;
                    email.SendError = null;
                    await _sendEmailService.UpdateSendEmailAsync(email).ConfigureAwait(false);
                }
                catch (Exception e)
                {
                    email.Send = false;
                    email.SentTime = DateTime.UtcNow;
                    email.SendError = e.Message;
                    await _sendEmailService.UpdateSendEmailAsync(email).ConfigureAwait(false);
                }
            }
            _logger.LogInformation("<--------------------------------- END JOB SEND EMAIL ---------------------------->");
        }

        private async Task<bool> SendEmail(Guid duplicationRequestId, EmailTemplateEnum template)
        {
            try
            {
                var user = await _duplicationRequestsService.GetDuplicationRequest(duplicationRequestId).ConfigureAwait(false);

                var userEmail = user.UserEmail;
                Attachment? attachment = null;

                object? model = null;
                string? subject = null;
                var ordine = await _paymentService.GetLastOrdineByUserId(duplicationRequestId);
                var pagamenti = await _paymentService.GetPaymentsByOrderId(ordine.Id);
                switch (template)
                {
                    case EmailTemplateEnum.ConfirmOrder:
                        model = new
                        {
                            datetime = ordine.DataOrdine,
                            destinationbc = user.Chain!.Name,
                        };
                        subject = "Confirm Order";
                        attachment = await GetAttachment(ordine, user).ConfigureAwait(false);
                        break;
                    case EmailTemplateEnum.PaymentFailed:
                        subject = "Payment failed";
                        break;
                    case EmailTemplateEnum.PaymentRefund:
                        var pagamento = pagamenti.Where(x => x.StatoPagamento == StatoPagamentoEnum.Rimborsato)
                            .OrderBy(x => x.DataTransazione).First();
                        model = new
                        {
                            destinationbc = user.Chain!.Name,
                            amount = pagamento.TotalePagamento,
                            paymentmethod = pagamento.TipoPagamento,
                            refunddatetime = pagamento.DataTransazione,
                        };
                        subject = "Payment Refund";
                        break;
                    case EmailTemplateEnum.TransactionInProgress:
                        model = new
                        {
                            destinationbc = user.Chain!.Name,
                            transactionlink = user.DestinationNFTUrl,
                        };
                        subject = "Transaction in progress";
                        break;
                    case EmailTemplateEnum.TransactionSuccess:
                        model = new
                        {
                            destinationbc = user.Chain!.Name,
                            transactiondetaillink = user.DestinationNFTUrl,
                            transactionnftlink = user.DestinationNFTUrl2,
                        };
                        subject = "Transaction Success";
                        break;
                    case EmailTemplateEnum.TransactionFailed:
                        model = new
                        {
                            destinationbc = user.Chain!.Name,
                            transactionlink = user.DestinationNFTUrl2
                        };
                        subject = "Transaction Failed";
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(template), template, null);
                }
                if (attachment != null)
                {

                    await _emailSender.SendEmailTemplateAsync(userEmail!, subject!, "it",
                        template, model!, null, [attachment]).ConfigureAwait(false);
                }
                else
                {
                    await _emailSender.SendEmailTemplateAsync(userEmail!, subject!, "it",
                        template, model!).ConfigureAwait(false);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "JobService: Errore nell'invio dell'email");
                throw;
            }
        }


        public async Task UpdateTransactionStatus()
        {
            try
            {
                var duplicationRequests = _duplicationRequestsService.GetDuplicationRequests().Result
                        .Where(x => x.DestinationNFTState == (int)DestinationNFTState.Pending);

                foreach (var duplicationRequest in duplicationRequests)
                {
                    var destinationChain = await _chainsService.GetChain(duplicationRequest.DestinationChainId!.Value);

                    var bridgeService = new BridgeService(
                        new NFTKernelNethereum(
                            destinationChain.KeyVaultSecretAdminAddressPrivateKey!,
                            destinationChain.RPCUrl!,
                            destinationChain.ContractAddress!),
                        new IpfsManager(
                            destinationChain.KeyVaultSecretIPFSApiKey!,
                            destinationChain.KeyVaultSecretIPFSApiSecret!));

                    var transactionId = duplicationRequest.DestinationNFTTransaction;
                    var transaction = await bridgeService.GetTransactionStatusAsync(transactionId!, destinationChain).ConfigureAwait(false);

                    if (transaction == null) continue;

                    switch (transaction.state)
                    {
                        case DestinationNFTState.Success:
                            await _duplicationRequestsService.PatchDuplicationRequest(new DuplicationRequestDTO()
                            {
                                Id = duplicationRequest.Id,
                                DestinationNFTState = (int)DestinationNFTState.Success,
                                DestinationNFTUrl2 = transaction.TestnetUrl
                            });
                            await _sendEmailService.CreateSendEmailAsync(new SendEmail()
                            {
                                UserId = duplicationRequest.Id,
                                TemplateEmail = EmailTemplateEnum.TransactionSuccess
                            });
                            break;
                        case DestinationNFTState.Failed:
                            await _duplicationRequestsService.PatchDuplicationRequest(new DuplicationRequestDTO()
                            {
                                Id = duplicationRequest.Id,
                                DestinationNFTState = (int)DestinationNFTState.Failed,
                                DestinationNFTUrl2 = transaction.TestnetUrl
                            });
                            await _sendEmailService.CreateSendEmailAsync(new SendEmail()
                            {
                                UserId = duplicationRequest.Id,
                                TemplateEmail = EmailTemplateEnum.TransactionFailed
                            });
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "UpdateTransactionStatus error");
                throw new Exception();
            }
        }

        private async Task<Attachment> GetAttachment(OrdineDTO ordine, DuplicationRequestDTO user)
        {
            try
            {
                string clientUrl = _configuration["ClientUrl"]!;
                string logoUrl = $"{clientUrl}/brand/wb3c_logo.png";
                string bgUrl = $"{clientUrl}/brand/background.png";

                var pdfModel = new
                {
                    logoimage = logoUrl,
                    bgimage = bgUrl,
                    recepitnumber = ordine.ProgressivoOrdine,
                    sellername = _configuration["Seller:SellerName"],
                    selleraddress = _configuration["Seller:SelleraAdress"],
                    selleremail = _configuration["Seller:SellerEmail"],
                    sellervat = _configuration["Seller:SellerVat"],
                    sellerwebsite = _configuration["Seller:SellerWebsite"],
                    ordernumber = ordine.ProgressivoOrdine,
                    orderdate = ordine.DataOrdine,
                    customername = user.UserNameCompany,
                    customeremail = user.UserEmail,
                    itemcost = ordine.TotaleOrdine,
                    subtotal = ordine.TotaleImponibile,
                    discount = 0,
                    vat = "22%",
                    totalvat = ordine.TotaleIva,
                    totalorder = ordine.TotaleOrdine,
                };
                var htmlContent = await _emailSender.GetTemplateAsync("PaymentReceipt.html").ConfigureAwait(false);
                var template = await htmlContent.RenderAsync(pdfModel).ConfigureAwait(false);
                var pdfBytes = await _emailSender.GeneratePdfFromHtml(template);
                var pdfStream = new MemoryStream(pdfBytes);
                return new Attachment(pdfStream, "PaymentReceipt.pdf", MediaTypeNames.Application.Pdf);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetAttachment error");
                throw new Exception();
            }
        }
    }
}
