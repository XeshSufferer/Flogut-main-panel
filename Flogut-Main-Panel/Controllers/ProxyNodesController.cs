using Flogut_Main_Panel.Dtos;
using Flogut_Main_Panel.Models;
using Flogut_Main_Panel.Repository;
using Flogut_Main_Panel.Services;
using Microsoft.AspNetCore.Mvc;

namespace Flogut_Main_Panel.Controllers;

[ApiController]
[Route("api/proxy-nodes")]
public class ProxyNodesController : ControllerBase
{
    private readonly IProxyService _proxyService;
    private readonly IProxiesRepository _proxiesRepository;

    public ProxyNodesController(
        IProxyService proxyService,
        IProxiesRepository proxiesRepository)
    {
        _proxyService = proxyService;
        _proxiesRepository = proxiesRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? region = null, [FromQuery] bool? isAlive = null)
    {
        var result = await _proxiesRepository.GetAllProxies();
        if (!result.IsSuccess)
            return StatusCode(500, result.Error);

        var nodes = result.Value?.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(region))
            nodes = nodes?.Where(p => p.Region.Equals(region, StringComparison.OrdinalIgnoreCase));

        if (isAlive.HasValue)
            nodes = nodes?.Where(p => p.IsAlive == isAlive.Value);

        var filteredNodes = nodes?.Select(p => new
        {
            id = p.Id,
            ip = p.Ip,
            region = p.Region,
            isAlive = p.IsAlive,
            configsCount = p.Config.ProxyConfigs.Count
        }).ToList();

        return Ok(filteredNodes);
    }

    [HttpGet("{nodeId}")]
    public async Task<IActionResult> GetById(string nodeId)
    {
        var result = await _proxiesRepository.GetProxyById(nodeId);
        if (!result.IsSuccess || result.Value == null)
            return NotFound($"Proxy node not found: {nodeId}");

        var node = result.Value;
        return Ok(new
        {
            id = node.Id,
            ip = node.Ip,
            region = node.Region,
            isAlive = node.IsAlive,
            configs = node.Config.ProxyConfigs.Select(c => new
            {
                domain = c.Domain,
                proxyIp = c.ProxyIp,
                proxyPort = c.ProxyPort
            }).ToList()
        });
    }

    [HttpDelete("{nodeId}")]
    public async Task<IActionResult> Delete(string nodeId)
    {
        var result = await _proxiesRepository.DeleteProxyById(nodeId);
        if (!result.IsSuccess)
            return NotFound(result.Error);

        return Ok(new { message = $"Proxy node deleted: {nodeId}" });
    }

    [HttpPatch("{nodeId}/status")]
    public async Task<IActionResult> UpdateStatus(string nodeId, [FromBody] UpdateStatusRequest request)
    {
        var nodeResult = await _proxiesRepository.GetProxyById(nodeId);
        if (!nodeResult.IsSuccess || nodeResult.Value == null)
            return NotFound($"Proxy node not found: {nodeId}");

        var node = nodeResult.Value;
        node.IsAlive = request.IsAlive;

        var updateResult = await _proxiesRepository.UpdateProxy(node);
        if (!updateResult.IsSuccess)
            return BadRequest(updateResult.Error);

        return Ok(new { message = $"Node status updated: {nodeId}", isAlive = node.IsAlive });
    }

    [HttpPost("{nodeId}/configs")]
    public async Task<IActionResult> AssignConfig(string nodeId, [FromBody] ProxyConfigDto dto)
    {
        var result = await _proxyService.AssignConfigToNodeAsync(nodeId, dto);
        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return Ok(new { message = $"Config assigned to node {nodeId} for domain {dto.Domain}" });
    }

    [HttpGet("{nodeId}/configs")]
    public async Task<IActionResult> GetNodeConfigs(string nodeId)
    {
        var configs = await _proxyService.GetNodeConfigsAsync(nodeId);
        if (configs == null)
            return NotFound($"Node not found: {nodeId}");

        return Ok(configs);
    }

    [HttpDelete("{nodeId}/configs/{domain}")]
    public async Task<IActionResult> RemoveConfig(string nodeId, string domain)
    {
        var result = await _proxyService.RemoveConfigFromNodeAsync(nodeId, domain);
        if (!result.IsSuccess)
            return NotFound(result.Error);

        return Ok(new { message = $"Config removed from node {nodeId} for domain {domain}" });
    }

    [HttpPost("{nodeId}/configs/batch")]
    public async Task<IActionResult> AssignConfigsBatch(string nodeId, [FromBody] List<ProxyConfigDto> configs)
    {
        if (configs == null || configs.Count == 0)
            return BadRequest("Configs list is empty");

        var results = new List<object>();
        foreach (var config in configs)
        {
            var result = await _proxyService.AssignConfigToNodeAsync(nodeId, config);
            results.Add(new
            {
                domain = config.Domain,
                success = result.IsSuccess,
                error = result.Error
            });
        }

        var successCount = results.Count(r => ((dynamic)r).success);
        return Ok(new
        {
            message = $"Processed {configs.Count} configs, {successCount} successful",
            results = results
        });
    }

    [HttpPost("configs/assign-multiple")]
    public async Task<IActionResult> AssignConfigToMultipleNodes(
        [FromBody] AssignConfigToMultipleNodesRequest request)
    {
        if (request.NodeIds == null || request.NodeIds.Count == 0)
            return BadRequest("NodeIds list is empty");

        if (request.Config == null)
            return BadRequest("Config is required");

        var result = await _proxyService.AssignConfigToMultipleNodesAsync(request.NodeIds, request.Config);
        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return Ok(new
        {
            message = $"Config assigned to {request.NodeIds.Count} nodes for domain {request.Config.Domain}"
        });
    }
}

public record UpdateStatusRequest(bool IsAlive);
public record AssignConfigToMultipleNodesRequest(List<string> NodeIds, ProxyConfigDto Config);

