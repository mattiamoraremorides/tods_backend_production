using Microsoft.AspNetCore.Mvc;
using TodsApi.WebApi.DTOs;
using TodsApi.WebApi.Responses;
using TodsApi.WebApi.Services;

namespace TodsApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PDSController : ControllerBase
{
    private readonly ISoapService _soapService;

    public PDSController(ISoapService soapService)
    {
        _soapService = soapService;
    }

    [HttpPost("GetDescriptionOperationForPDS")]
    public async Task<ActionResult<GetDescriptionForPDAResponse>> GetDescriptionOperationForPDS([FromBody] GetDescriptionForPDADto dto)
    {
        var response = await _soapService.GetDescriptionOperationForPDSAsync(dto);
        return Ok(response);
    }

    [HttpPost("GetTypeOperationPDA")]
    public async Task<ActionResult<GetTypeOperationPDAResponse>> GetTypeOperationPDA([FromBody] GetTypeOperationPDADto dto)
    {
        var response = await _soapService.GetTypeOperationPDAAsync(dto);
        return Ok(response);
    }

    [HttpPost("StartActivity")]
    public async Task<ActionResult<StartActivityResponse>> StartActivity([FromBody] StartActivityDto dto)
    {
        var response = await _soapService.StartActivityAsync(dto);
        return Ok(response);
    }

    [HttpPost("EndActivity")]
    public async Task<ActionResult<EndActivityResponse>> EndActivity([FromBody] EndActivityDto dto)
    {
        var response = await _soapService.EndActivityAsync(dto);
        return Ok(response);
    }

    [HttpPost("Production")]
    public async Task<ActionResult<ProductionResponse>> Production([FromBody] ProductionDto dto)
    {
        var response = await _soapService.ProductionAsync(dto);
        return Ok(response);
    }

    [HttpPost("ChangeGroup")]
    public async Task<ActionResult<ChangeGroupResponse>> ChangeGroup([FromBody] ChangeGroupDto dto)
    {
        var response = await _soapService.ChangeGroupAsync(dto);
        return Ok(response);
    }

    [HttpPost("OperationState")]
    public async Task<ActionResult<OperationStateResponse>> OperationState([FromBody] OperationStateDto dto)
    {
        var response = await _soapService.OperationStateAsync(dto);
        return Ok(response);
    }

    [HttpPost("PauseProduction")]
    public async Task<ActionResult<PauseProductionResponse>> PauseProduction([FromBody] PauseProductionDto dto)
    {
        var response = await _soapService.PauseProductionAsync(dto);
        return Ok(response);
    }

    [HttpPost("EasyConfiguration")]
    public async Task<ActionResult<EasyConfigurationResponse>> EasyConfiguration([FromBody] EasyConfigurationDto dto)
    {
        var response = await _soapService.EasyConfigurationAsync(dto);
        return Ok(response);
    }
}