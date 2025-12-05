using Flogut_Main_Panel.Dtos;
using Flogut_Main_Panel.Models;

namespace Flogut_Main_Panel.Services;

public interface IProxyService
{
    Task<Result> CreateNewProxy();

    Task<List<ProxyConfigDto>> GetAllDomainConfigsAsync();
    Task<ProxyConfigDto?>      GetDomainConfigAsync(string domain);
    Task<Result>               AddOrUpdateDomainConfigAsync(ProxyConfigDto dto);
    Task<Result>               DeleteDomainConfigAsync(string domain);
    
    Task<Result<Proxy?>> RegisterNodeAsync(string ip, string region);
    Task<Result>         AssignConfigToNodeAsync(string proxyNodeId, ProxyConfigDto dto);
    Task<List<ProxyConfigDto>?> GetNodeConfigsAsync(string nodeId);
    
    Task<Result> AssignConfigToMultipleNodesAsync(List<string> nodeIds, ProxyConfigDto dto);
    Task<Result> RemoveConfigFromNodeAsync(string nodeId, string domain);
}