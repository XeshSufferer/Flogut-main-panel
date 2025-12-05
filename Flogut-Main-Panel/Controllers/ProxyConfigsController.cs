using Flogut_Main_Panel.Services;
using Microsoft.AspNetCore.Mvc;

namespace Flogut_Main_Panel.Controllers;

[ApiController]
[Route("api/proxy-nodes")]
public class ProxyRegistrationController : ControllerBase
{
    private readonly IProxyService _proxyService;
    
    public ProxyRegistrationController(IProxyService proxyService) 
        => _proxyService = proxyService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterNodeRequest req)
    {
        var res = await _proxyService.RegisterNodeAsync(req.Ip, req.Region);
        return res.IsSuccess ? Ok(new { id = res.Value!.Id }) 
            : BadRequest(res.Error);
    }
}

public record RegisterNodeRequest(string Ip, string Region);