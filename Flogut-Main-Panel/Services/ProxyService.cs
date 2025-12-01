using Flogut_Main_Panel.Models;
using Flogut_Main_Panel.Repository;

namespace Flogut_Main_Panel.Services;

public class ProxyService : IProxyService
{

    private readonly ILogger<ProxyService> _logger;
    private readonly IProxiesRepository _proxies;
    
    public ProxyService(IProxiesRepository proxies, ILogger<ProxyService> logger)
    {
        _proxies = proxies;
        _logger = logger;
    }

    public async Task<Result> CreateNewProxy()
    {
        
    }
}