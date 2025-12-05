using Flogut_Main_Panel.Dtos;
using Flogut_Main_Panel.Models;
using Flogut_Main_Panel.Repository;
using Microsoft.Extensions.Logging;

namespace Flogut_Main_Panel.Services;

public class ProxyService : IProxyService
{
    private readonly IDomainConfigsRepository _domainConfigsRepo;
    private readonly IProxiesRepository _proxies;
    private readonly ILogger<ProxyService> _logger;

    public ProxyService(
        IDomainConfigsRepository domainConfigsRepo,
        IProxiesRepository proxies,
        ILogger<ProxyService> logger)
    {
        _domainConfigsRepo = domainConfigsRepo;
        _proxies = proxies;
        _logger = logger;
    }

    public async Task<Result> CreateNewProxy()
        => Result.Failure("not available");

    public async Task<List<ProxyConfigDto>> GetAllDomainConfigsAsync()
    {
        var data = await _domainConfigsRepo.GetAllAsync();
        return data.Select(ToDto).ToList();
    }

    public async Task<ProxyConfigDto?> GetDomainConfigAsync(string domain)
    {
        var item = await _domainConfigsRepo.GetByDomainAsync(domain);
        return item == null ? null : ToDto(item);
    }

    public async Task<Result> AddOrUpdateDomainConfigAsync(ProxyConfigDto dto)
    {
        try
        {
            var model = ToModel(dto);
            var success = await _domainConfigsRepo.AddOrUpdateAsync(model);
            return success ? Result.Success() : Result.Failure("Failed to save domain config");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving config for {Domain}", dto.Domain);
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> DeleteDomainConfigAsync(string domain)
    {
        try
        {
            var success = await _domainConfigsRepo.DeleteByDomainAsync(domain);
            return success
                ? Result.Success()
                : Result.Failure("Domain not found");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting config for {Domain}", domain);
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result<Proxy?>> RegisterNodeAsync(string ip, string region)
    {
        var node = new Proxy
        {
            Id = Guid.NewGuid().ToString(),
            Ip = ip,
            Region = region,
            IsAlive = true
        };
        return await _proxies.AddProxy(node);
    }

    public async Task<Result> AssignConfigToNodeAsync(string proxyNodeId, ProxyConfigDto dto)
    {
        var saveRes = await AddOrUpdateDomainConfigAsync(dto);
        if (!saveRes.IsSuccess) return saveRes;

        var nodeRes = await _proxies.GetProxyById(proxyNodeId);
        if (!nodeRes.IsSuccess || nodeRes.Value == null)
            return Result.Failure("Proxy-node not found");

        var node = nodeRes.Value;

        node.Config.ProxyConfigs.RemoveAll(c => c.Domain == dto.Domain);
        node.Config.ProxyConfigs.Add(new UserConfig
        {
            Domain = dto.Domain,
            ProxyIp = node.Ip,
            ProxyPort = 80
        });

        var updRes = await _proxies.UpdateProxy(node);
        return updRes.IsSuccess
            ? Result.Success()
            : Result.Failure(updRes.Error ?? "Update failed");
    }

    public async Task<List<ProxyConfigDto>?> GetNodeConfigsAsync(string nodeId)
    {
        var nodeRes = await _proxies.GetProxyById(nodeId);
        if (!nodeRes.IsSuccess || nodeRes.Value == null)
            return null;

        var node = nodeRes.Value;
        var result = new List<ProxyConfigDto>();

        foreach (var userConfig in node.Config.ProxyConfigs)
        {
            var domainConfig = await _domainConfigsRepo.GetByDomainAsync(userConfig.Domain);
            if (domainConfig != null)
            {
                result.Add(ToDto(domainConfig));
            }
            else
            {
                _logger.LogWarning("Domain config not found for domain: {Domain} in node: {NodeId}", 
                    userConfig.Domain, nodeId);
            }
        }

        return result;
    }

    public async Task<Result> AssignConfigToMultipleNodesAsync(List<string> nodeIds, ProxyConfigDto dto)
    {
        if (nodeIds == null || nodeIds.Count == 0)
            return Result.Failure("Node IDs list is empty");

        var saveRes = await AddOrUpdateDomainConfigAsync(dto);
        if (!saveRes.IsSuccess) return saveRes;

        var errors = new List<string>();
        var successCount = 0;

        foreach (var nodeId in nodeIds)
        {
            var result = await AssignConfigToNodeAsync(nodeId, dto);
            if (result.IsSuccess)
                successCount++;
            else
                errors.Add($"{nodeId}: {result.Error}");
        }

        if (successCount == 0)
            return Result.Failure($"Failed to assign config to any node. Errors: {string.Join("; ", errors)}");

        if (errors.Count > 0)
            _logger.LogWarning("Partial success: {SuccessCount}/{TotalCount} nodes updated. Errors: {Errors}",
                successCount, nodeIds.Count, string.Join("; ", errors));

        return Result.Success();
    }

    public async Task<Result> RemoveConfigFromNodeAsync(string nodeId, string domain)
    {
        var nodeRes = await _proxies.GetProxyById(nodeId);
        if (!nodeRes.IsSuccess || nodeRes.Value == null)
            return Result.Failure("Proxy-node not found");

        var node = nodeRes.Value;
        var removed = node.Config.ProxyConfigs.RemoveAll(c => 
            c.Domain.Equals(domain, StringComparison.OrdinalIgnoreCase));

        if (removed == 0)
            return Result.Failure($"Config for domain {domain} not found on node {nodeId}");

        var updRes = await _proxies.UpdateProxy(node);
        return updRes.IsSuccess
            ? Result.Success()
            : Result.Failure(updRes.Error ?? "Update failed");
    }

    private static ProxyConfigDto ToDto(DomainConfig m) => new()
    {
        Domain = m.Domain,
        BackendUrl = m.BackendUrl,
        DefenseType = m.DefenseType,
        CacheTTL = m.CacheTTL,
        RateLimit = m.RateLimit,
        RateLimitBan = m.RateLimitBan
    };

    private static DomainConfig ToModel(ProxyConfigDto d) => new()
    {
        Domain = d.Domain.ToLowerInvariant(),
        BackendUrl = d.BackendUrl,
        DefenseType = d.DefenseType,
        CacheTTL = d.CacheTTL,
        RateLimit = d.RateLimit,
        RateLimitBan = d.RateLimitBan
    };
}