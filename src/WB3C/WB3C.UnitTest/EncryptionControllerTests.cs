using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using WB3C.MigrationToolOracleWebServer.Controllers;
using WB3C.MigrationToolOracleWebServer.Services;
using Xunit;
using Assert = Xunit.Assert;

namespace WB3C.UnitTest
{
    public class EncryptionControllerTests
    {
        private readonly Mock<IEncryptionService> _mockEncryptionService;
        private readonly Mock<ILogger<EncryptionController>> _mockLogger;
        private readonly EncryptionController _controller;

        public EncryptionControllerTests()
        {
            _mockEncryptionService = new Mock<IEncryptionService>();
            _mockLogger = new Mock<ILogger<EncryptionController>>();
            _controller = new EncryptionController(_mockLogger.Object);
        }

        [Fact]
        public void Encrypt_ReturnsOkResult_WhenPlainTextIsValid()
        {
            // Arrange
            var plainText = "TestPlainText";
            var encryptedText = "EncryptedText";
            _mockEncryptionService.Setup(s => s.EncryptString(plainText)).Returns(encryptedText);

            // Act
            var result = _controller.Encrypt(plainText, _mockEncryptionService.Object);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(encryptedText, okResult.Value);
        }

        [Fact]
        public void Encrypt_ReturnsBadRequest_WhenPlainTextIsNullOrEmpty()
        {
            // Act
            var result = _controller.Encrypt(null, _mockEncryptionService.Object);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("EncryptionError", badRequestResult.Value);
        }

        [Fact]
        public void Encrypt_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var plainText = "TestPlainText";
            _mockEncryptionService.Setup(s => s.EncryptString(plainText)).Throws(new Exception("Encryption failed"));

            // Act
            var result = _controller.Encrypt(plainText, _mockEncryptionService.Object);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Encryption failed", badRequestResult.Value);
        }

        [Fact]
        public void Decrypt_ReturnsOkResult_WhenCipherTextIsValid()
        {
            // Arrange
            var cipherText = "EncryptedText";
            var decryptedText = "DecryptedText";
            _mockEncryptionService.Setup(s => s.DecryptString(cipherText)).Returns(decryptedText);

            // Act
            var result = _controller.Decrypt(cipherText, _mockEncryptionService.Object);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(decryptedText, okResult.Value);
        }

        [Fact]
        public void Decrypt_ReturnsBadRequest_WhenCipherTextIsNullOrEmpty()
        {
            // Act
            var result = _controller.Decrypt(null, _mockEncryptionService.Object);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("EncryptionError", badRequestResult.Value);
        }

        [Fact]
        public void Decrypt_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var cipherText = "EncryptedText";
            _mockEncryptionService.Setup(s => s.DecryptString(cipherText)).Throws(new Exception("Decryption failed"));

            // Act
            var result = _controller.Decrypt(cipherText, _mockEncryptionService.Object);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Decryption failed", badRequestResult.Value);
        }
    }
}
