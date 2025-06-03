using Newtonsoft.Json;
using PaymentLibrary.CustomExceptions;
using WB3C.BridgeChain;
using WB3C.BridgeChain.Ipfs;
using WB3C.BridgeChain.Nethereum;
using WB3C.Common.DTOS;
using WB3C.Common.Helpers;
using WB3C.DataAccess.Enums;
using WB3C.DataAccess.Models;

namespace WB3C.MigrationToolOracleWebServer.Services
{
    public class WB3CService: IWB3CService
    {
        #region CTORF

        private readonly IChainKernel _chainKernel;
        private readonly IDuplicationRequestsService _duplicationService;
        private readonly IChainsService _chainsService;
        private readonly IPaymentService _paymentService;
        private readonly ILogger<WB3CService> _logger;
        private readonly IConfiguration _configuration;
        private readonly ISendEmailService _sendEmailService;

        public WB3CService(IChainKernel chainKernel, IDuplicationRequestsService duplicationService, IChainsService chainsService, IPaymentService paymentService, ILogger<WB3CService> logger, IConfiguration configuration, ISendEmailService sendEmailService)
        {
            _chainKernel = chainKernel;
            _duplicationService = duplicationService;
            _chainsService = chainsService;
            _paymentService = paymentService;
            _logger = logger;
            _configuration = configuration;
            _sendEmailService = sendEmailService;
        } 

        #endregion

        public async Task<SourceBlockchainTransactionDetailsDTO> CredentialDetailAsync(RequestSourceBlockchainVerificationDTO request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.SourceBlockchainTransaction))
                    throw new NullReferenceException("NoSourceBlockchainTransaction");

                var transactionDetails = await _chainKernel.VerifyChainTransactionAsync(request.SourceBlockchainTransaction);

                var duplicationId = Guid.NewGuid();
                await _duplicationService.CreateDuplicationRequest(new DuplicationRequestDTO()
                {
                    Id = duplicationId,
                    SourceNFTAssetId = transactionDetails.AssetId,
                    SourceNFTName = transactionDetails.AssetName,
                    SourceNFTReceiver = transactionDetails.Receiver,
                    SourceNFTSender = transactionDetails.Sender,
                    SourceNFTUnitName = transactionDetails.UnitName,
                    SourceNFTTransactionUrl = $"https://allo.info/tx/{request.SourceBlockchainTransaction}",
                    SourceNFTTransaction = request.SourceBlockchainTransaction,
                    UrlMetadata = request.UrlMetadata
                });

                return new SourceBlockchainTransactionDetailsDTO
                {
                    DuplicationRequestId = duplicationId,
                    AssetName = transactionDetails.AssetName,
                    AssetId = transactionDetails.AssetId,
                    UnitName = transactionDetails.UnitName,
                    Sender = transactionDetails.Sender,
                    Receiver = transactionDetails.Receiver
                };
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                throw;
            }
        }

        public async Task<IEnumerable<ChainClientDTO>> GetDestinationChain()
        {
            return await _chainsService.GetDestinationChain();
        }

        public async Task<string> GetCheckoutUrl(RequestPaymentDTO requestPaymentDTO)
        {
            try
            {
                var request = new RequestPaymentServiceDTO
                {
                    Descrizione = "Payment Transaction",
                    MailUser = requestPaymentDTO.MailUser,
                    NameCompanyName = requestPaymentDTO.NameCompanyName,
                    TotalPrice = 1,
                    DuplicationRequestId = requestPaymentDTO.DuplicationRequestId,
                    SelectedBlockchain = requestPaymentDTO.SelectedBlockchain
                };

                return await _paymentService.GetCheckoutUrlAsync(request).ConfigureAwait(false);
                
            }
            catch (AliquotaIVAException e)
            {
                _logger.LogError(e, e.Message);
                throw new AliquotaIVAException("ivaNotFound");
            }
            catch (StripeNotFoundException e)
            {
                _logger.LogError(e, e.Message);
                throw new StripeNotFoundException("stripeNotFound");
            }
            catch (StripeNotEnabledException e)
            {
                _logger.LogError(e, e.Message);
                throw new StripeNotEnabledException("stripeNotEnabled");
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                throw new Exception(e.Message);
            }
        }

        public async Task<HandlePaymentResponseDTO> HandlePaymentAsync(HandlePaymentDTO request)
        {
            try
            {
                return await _paymentService.HandlePaymentAsync(request).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                throw;
            }
        }

        public async Task<ExportBlockchainResultDTO> ExportToBlockchain(Guid duplicationRequestId)
        {
            try
            {
                _logger.LogInformation("get duplication request info");
                var duplicationRequest = await _duplicationService.GetDuplicationRequest(duplicationRequestId);
                _logger.LogInformation("get destination chain info");
                var destinationChain = await _chainsService.GetChain(duplicationRequest.DestinationChainId!.Value);
                _logger.LogInformation("set bridge service");

                var bridgeService = new BridgeService(
                    new NFTKernelNethereum(
                        destinationChain.KeyVaultSecretAdminAddressPrivateKey!, 
                        destinationChain.RPCUrl!, 
                        destinationChain.ContractAddress!),
                    new IpfsManager(
                        destinationChain.KeyVaultSecretIPFSApiKey!, 
                        destinationChain.KeyVaultSecretIPFSApiSecret!));
                _logger.LogInformation("get qrcode logo");

                var qrCodeLogo = $"{_configuration["ClientUrl"]}{_configuration["WB3CSettings:QrCodeLogo"]}";

                var response = await bridgeService.DestinationStore(new BridgeData()
                {
                    SourceNFTUnitName = duplicationRequest.SourceNFTUnitName!,
                    SourceNFTName = duplicationRequest.SourceNFTName!,
                    SourceNFTAssetId = duplicationRequest.SourceNFTAssetId!,
                    SourceNFTSender = duplicationRequest.SourceNFTSender!,
                    SourceNFTReceiver = duplicationRequest.SourceNFTReceiver!,
                    SourceNFTTransaction = duplicationRequest.SourceNFTTransaction!,
                    SourceNFTTransactionUrl = duplicationRequest.SourceNFTTransactionUrl!,
                    NftAttributes = new Dictionary<string, string>(),
                    SourceBlockchainName = _configuration["WB3CSettings:SourceBlockchainName"]!,
                    QrCodeText = duplicationRequest.UrlMetadata,
                    DestinationNFTReceiver = destinationChain.AdminAddress!,
                    QrCodeLogo = await qrCodeLogo.ToStreamAsync()
                });

                _logger.LogInformation($"destination store - {JsonConvert.SerializeObject(response)}");
                var destinationNFTUrl = Path.Combine(destinationChain.UrlExplorer!, response.TransactionId);

                await _duplicationService.PatchDuplicationRequest(new DuplicationRequestDTO()
                {
                    Id = duplicationRequestId,
                    DestinationNFTName = response.Name,
                    DestinationNFTTransaction = response.TransactionId,
                    DestinationNFTUrl = destinationNFTUrl,
                    DestinationNFTState = (int)DestinationNFTState.Pending
                });

                _logger.LogInformation("Send email");
                await _sendEmailService.CreateSendEmailAsync(new SendEmail()
                {
                    TemplateEmail = EmailTemplateEnum.TransactionInProgress,
                    UserId = duplicationRequestId,
                });


                _logger.LogInformation("return");
                return new ExportBlockchainResultDTO
                {
                    Status = true,
                    UrlTransaction = destinationNFTUrl,
                    DestinationChainName = destinationChain.Name,
                    ExplorerName = destinationChain.ExplorerName
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                try
                {
                    await _paymentService.RefoundOrders(duplicationRequestId);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, e.Message);
                    throw;
                }

                await _sendEmailService.CreateSendEmailAsync(new SendEmail()
                {
                    TemplateEmail = EmailTemplateEnum.PaymentRefund,
                    UserId = duplicationRequestId,
                });

                return new ExportBlockchainResultDTO
                {
                    Status = false,
                    Message = ex.Message
                };
            }

        }

        public async Task<DuplicationRequestDTO> GetUserDuplicationRequest(Guid duplicationRequestId)
        {
            return await _duplicationService.GetDuplicationRequest(duplicationRequestId);
        }
    }
}
