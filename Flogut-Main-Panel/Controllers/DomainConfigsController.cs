using Flogut_Main_Panel.Dtos;
using Flogut_Main_Panel.Services;
using Microsoft.AspNetCore.Mvc;

namespace Flogut_Main_Panel.Controllers;

[ApiController]
[Route("api/domain-configs")]
public class DomainConfigsController : ControllerBase
{
    private readonly IProxyService _proxyService;

    public DomainConfigsController(IProxyService proxyService)
    {
        _proxyService = proxyService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var configs = await _proxyService.GetAllDomainConfigsAsync();
        return Ok(configs);
    }

    [HttpGet("{domain}")]
    public async Task<IActionResult> GetByDomain(string domain)
    {
        var config = await _proxyService.GetDomainConfigAsync(domain);
        if (config == null)
            return NotFound($"Domain config not found: {domain}");
        return Ok(config);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrUpdate([FromBody] ProxyConfigDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Domain))
            return BadRequest("Domain is required");

        if (string.IsNullOrWhiteSpace(dto.BackendUrl))
            return BadRequest("BackendUrl is required");

        var result = await _proxyService.AddOrUpdateDomainConfigAsync(dto);
        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return Ok(new { message = "Domain config saved successfully", domain = dto.Domain });
    }

    [HttpDelete("{domain}")]
    public async Task<IActionResult> Delete(string domain)
    {
        var result = await _proxyService.DeleteDomainConfigAsync(domain);
        if (!result.IsSuccess)
            return NotFound(result.Error);

        return Ok(new { message = $"Domain config deleted: {domain}" });
    }
}

