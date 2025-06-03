using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using PaymentLibrary.Model.Enum;
using WB3C.Common.DTOS;
using WB3C.DataAccess.DTOs;
using WB3C.MigrationToolOracleWebServer.Controllers;
using WB3C.MigrationToolOracleWebServer.Services;
using Xunit;
using Assert = Xunit.Assert;

namespace WB3C.UnitTest
{
    public class OracleActionsControllerTests
    {
        private readonly Mock<IWB3CService> _mockService;
        private readonly Mock<ILogger<OracleActionsController>> _mockLogger;
        private readonly OracleActionsController _controller;

        public OracleActionsControllerTests()
        {
            _mockService = new Mock<IWB3CService>();
            _mockLogger = new Mock<ILogger<OracleActionsController>>();
            _controller = new OracleActionsController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetStatusAsync_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetStatusAsync();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Oracle Actions is running", okResult.Value);
        }

        [Fact]
        public async Task CredentialDetailAsync_ReturnsOkResult_WhenServiceReturnsData()
        {
            // Arrange
            var request = new RequestSourceBlockchainVerificationDTO()
            {
                SourceBlockchainTransaction = "TX123456789",
                UrlMetadata = "https://example.com/metadata"
            };
            var expectedResponse = new SourceBlockchainTransactionDetailsDTO
            {
                TransactionId = "12345",
                DuplicationRequestId = Guid.NewGuid(),
                AssetId = "ASSET123",
                AssetName = "TestAsset",
                Receiver = "ReceiverAddress",
                Sender = "SenderAddress",
                UnitName = "UnitTest"
            };
            _mockService.Setup(s => s.CredentialDetailAsync(request))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CredentialDetailAsync(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task CredentialDetailAsync_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var request = new RequestSourceBlockchainVerificationDTO()
            {
                SourceBlockchainTransaction = "TX123456789",
                UrlMetadata = "https://example.com/metadata"
            };
            _mockService.Setup(s => s.CredentialDetailAsync(request))
                        .ThrowsAsync(new Exception("Service error"));

            // Act
            var result = await _controller.CredentialDetailAsync(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Service error", badRequestResult.Value);
        }

        [Fact]
        public async Task GetUserDuplicationRequestAsync_ReturnsOkResult_WhenServiceReturnsData()
        {
            // Arrange
            var duplicationRequestId = Guid.NewGuid();
            var expectedResponse = new DuplicationRequestDTO
            {
                Id = Guid.NewGuid(),
                PaymentId = Guid.NewGuid(),
                PaymentState = 1,
                DestinationChainId = Guid.NewGuid(),
                UserNameCompany = "Test Company",
                UserEmail = "test@example.com",
                DestinationNFTName = "Test NFT",
                DestinationNFTId = 123,
                DestinationNFTTransaction = "TX123456789",
                DestinationNFTUrl = "https://example.com/nft/123",
                DestinationNFTUrl2 = "https://example.com/nft/123/alt",
                DestinationNFTState = 2,
                DestinationNFTError = null,
                SourceNFTName = "Source NFT",
                SourceNFTAssetId = "ASSET123",
                SourceNFTUnitName = "UnitTest",
                SourceNFTSender = "SenderAddress",
                SourceNFTReceiver = "ReceiverAddress",
                SourceNFTTransaction = "TX987654321",
                SourceNFTTransactionUrl = "https://example.com/transaction/987",
                UrlMetadata = "https://example.com/metadata",
                Chain = new ChainDTO
                {
                    Id = Guid.NewGuid(),
                    Name = "Test Chain",
                    Description = "A test blockchain",
                    UrlExplorer = "https://explorer.example.com",
                    ContractAddress = "0x123456789abcdef",
                    AdminAddress = "0xabcdef123456789",
                    RPCUrl = "https://rpc.example.com",
                    Logo = "https://example.com/logo.png",
                    KeyVaultSecretRPCApiKey = "RPC_API_KEY",
                    KeyVaultSecretAdminAddressPrivateKey = "PRIVATE_KEY",
                    KeyVaultSecretIPFSApiKey = "IPFS_API_KEY",
                    KeyVaultSecretIPFSApiSecret = "IPFS_API_SECRET",
                    ExplorerName = "Test Explorer",
                    OpenSeaBaseUrl = "https://opensea.example.com"
                }
            };
            _mockService.Setup(s => s.GetUserDuplicationRequest(duplicationRequestId))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetUserDuplicationRequestAsync(duplicationRequestId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task GetUserDuplicationRequestAsync_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var duplicationRequestId = Guid.NewGuid();
            _mockService.Setup(s => s.GetUserDuplicationRequest(duplicationRequestId))
                .ThrowsAsync(new Exception("Service error"));

            // Act
            var result = await _controller.GetUserDuplicationRequestAsync(duplicationRequestId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Service error", badRequestResult.Value);
        }

        [Fact]
        public async Task GetDestinationChainAsync_ReturnsOkResult_WhenServiceReturnsData()
        {
            // Arrange
            var expectedResponse = new List<ChainClientDTO>(){
                new ChainClientDTO()
                {
                    Description = "Test Chain",
                    Id = Guid.NewGuid(),
                    Logo = "https://example.com/logo.png",
                    Name = "Test Chain"
                }
            };
            _mockService.Setup(s => s.GetDestinationChain())
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetDestinationChainAsync();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task GetDestinationChainAsync_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            _mockService.Setup(s => s.GetDestinationChain())
                .ThrowsAsync(new Exception("Service error"));

            // Act
            var result = await _controller.GetDestinationChainAsync();

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Service error", badRequestResult.Value);
        }

        [Fact]
        public async Task GetCheckoutUrlAsync_ReturnsOkResult_WhenServiceReturnsData()
        {
            // Arrange
            var request = new RequestPaymentDTO();
            var expectedResponse = "https://checkout.url";
            _mockService.Setup(s => s.GetCheckoutUrl(request))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetCheckoutUrlAsync(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task GetCheckoutUrlAsync_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var request = new RequestPaymentDTO();
            _mockService.Setup(s => s.GetCheckoutUrl(request))
                .ThrowsAsync(new Exception("Service error"));

            // Act
            var result = await _controller.GetCheckoutUrlAsync(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Service error", badRequestResult.Value);
        }

        [Fact]
        public async Task HandlePaymentAsync_ReturnsOkResult_WhenServiceReturnsData()
        {
            // Arrange
            var request = new HandlePaymentDTO();
            var expectedResponse = new HandlePaymentResponseDTO
            {
                ProgressivoOrdine = 1,
                OrdineId = Guid.NewGuid(),
                Esito = StatoPagamentoEnum.Pagato
            };
            _mockService.Setup(s => s.HandlePaymentAsync(request))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.HandlePaymentAsync(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task HandlePaymentAsync_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var request = new HandlePaymentDTO();
            _mockService.Setup(s => s.HandlePaymentAsync(request))
                .ThrowsAsync(new Exception("Service error"));

            // Act
            var result = await _controller.HandlePaymentAsync(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Service error", badRequestResult.Value);
        }

        [Fact]
        public async Task PostExportToBlockchainAsync_ReturnsOkResult_WhenServiceReturnsData()
        {
            // Arrange
            var request = new ExportBlockchainRequestDTO { DuplicationRequestId = Guid.NewGuid() };
            var expectedResponse = new ExportBlockchainResultDTO
            {
                Status = true,
                UrlTransaction = "https://blockchain.example.com/transaction/12345",
                Message = "Export completed successfully",
                DestinationChainName = "Test Blockchain",
                ExplorerName = "Test Explorer"
            };

            _mockService.Setup(s => s.ExportToBlockchain(request.DuplicationRequestId))
                        .ReturnsAsync(expectedResponse);

            // ActS
            var result = await _controller.PostExportToBlockchainAsync(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }
    }
}
