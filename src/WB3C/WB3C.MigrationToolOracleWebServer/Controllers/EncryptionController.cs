using Microsoft.AspNetCore.Mvc;
using WB3C.MigrationToolOracleWebServer.Services;

namespace WB3C.MigrationToolOracleWebServer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EncryptionController : ControllerBase
    {

        private readonly ILogger<EncryptionController> _logger;

        public EncryptionController(ILogger<EncryptionController> logger)
        {
            _logger = logger;
        }

        [HttpPost("encrypt")]
        public IActionResult Encrypt([FromBody] string plainText, [FromServices] IEncryptionService encryptionService)
        {
            if (string.IsNullOrEmpty(plainText))
            {
                return BadRequest("EncryptionError");
            }

            try
            {
                return Ok(encryptionService.EncryptString(plainText));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Encryption failed");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("decrypt")]
        public IActionResult Decrypt([FromBody] string cipherText, [FromServices] IEncryptionService encryptionService)
        {
            if (string.IsNullOrEmpty(cipherText))
            {
                return BadRequest("EncryptionError");
            }

            try
            {
                return Ok(encryptionService.DecryptString(cipherText));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Decryption failed");
                return BadRequest(ex.Message);
            }
        }
    }
}
