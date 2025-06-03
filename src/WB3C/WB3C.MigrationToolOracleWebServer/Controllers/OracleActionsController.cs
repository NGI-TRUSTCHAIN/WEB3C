using Microsoft.AspNetCore.Mvc;
using WB3C.Common.DTOS;
using WB3C.MigrationToolOracleWebServer.Services;

namespace WB3C.MigrationToolOracleWebServer.Controllers;

[ApiController]
[Route("[controller]")]
public class OracleActionsController : ControllerBase
{
    #region CTORF

    private readonly IWB3CService _wb3CService;
    private readonly ILogger<OracleActionsController> _logger;

    public OracleActionsController(IWB3CService wb3CService, ILogger<OracleActionsController> logger)
    {
        _wb3CService = wb3CService;
        _logger = logger;
    }

    #endregion

    #region STATUS

    [HttpGet("status")]
    public async Task<IActionResult> GetStatusAsync()
    {
        try
        {
            await Task.Delay(1);
            return Ok("Oracle Actions is running");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    #endregion

    #region STEP 2

    [HttpPost("credentialdetails")]
    public async Task<IActionResult> CredentialDetailAsync(RequestSourceBlockchainVerificationDTO request)
    {
        try
        {
            var result = await _wb3CService.CredentialDetailAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, ex);
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("getuserduplicationrequest")]
    public async Task<IActionResult> GetUserDuplicationRequestAsync(Guid duplicationRequestId)
    {
        try
        {
            var result = await _wb3CService.GetUserDuplicationRequest(duplicationRequestId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, ex);
            return BadRequest(ex.Message);
        }
    }
    #endregion

    #region STEP 3

    [HttpGet("getdestinationchain")]
    public async Task<IActionResult> GetDestinationChainAsync()
    {
        try
        {
            var response = await _wb3CService.GetDestinationChain();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, ex);
            return BadRequest(ex.Message);
        }
    }

    #endregion

    #region STEP 4

    [HttpPost("getcheckouturl")]
    public async Task<IActionResult> GetCheckoutUrlAsync(RequestPaymentDTO request)
    {
        try
        {
            var response = await _wb3CService.GetCheckoutUrl(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, ex);
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("handlepayment")]
    public async Task<IActionResult> HandlePaymentAsync(HandlePaymentDTO request)
    {
        try
        {
            var response = await _wb3CService.HandlePaymentAsync(request);
            return Ok(response);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message, e);
            return BadRequest(e.Message);
        }
    }

    #endregion

    #region STEP 5

    [HttpPost("exporttoblockchain")]
    public async Task<IActionResult> PostExportToBlockchainAsync(ExportBlockchainRequestDTO request)
    {
        var response = await _wb3CService.ExportToBlockchain(request.DuplicationRequestId);

        return Ok(response);
    }

    #endregion

}