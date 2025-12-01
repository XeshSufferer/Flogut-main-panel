using Flogut_Main_Panel.Models;
using Flogut_Main_Panel.Repository;
using Microsoft.Extensions.Http;

namespace Flogut_Main_Panel.Services.Background;

public class ProxiesStatusCheckerService : BackgroundService
{
    private readonly IProxiesRepository _proxies;
    private readonly ILogger<ProxiesStatusCheckerService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public ProxiesStatusCheckerService(
        ILogger<ProxiesStatusCheckerService> logger,
        IProxiesRepository proxies,
        IHttpClientFactory httpClientFactory)
    {
        _proxies = proxies;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var proxiesResult = await _proxies.GetAllProxies();
                if (!proxiesResult.IsSuccess)
                {
                    _logger.LogError("Failed to retrieve proxies for health check");
                    await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
                    continue;
                }

                var httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromSeconds(30);

                var tasks = proxiesResult.Value
                    .Select(proxy => CheckProxyHealth(proxy, httpClient, stoppingToken))
                    .ToList();

                var results = await Task.WhenAll(tasks);

                var proxiesToUpdate = results
                    .Where(r => r.HasValue) 
                    .Select(r => r.Value.proxy)
                    .ToList();

                if (proxiesToUpdate.Any())
                {
                    await _proxies.UpdateManyProxies(proxiesToUpdate);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in ProxiesStatusCheckerService");
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task<(bool isAlive, Proxy proxy)?> CheckProxyHealth(
        Proxy proxy,
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        try
        {
            var url = $"https://{proxy.Ip}:443/health";
            var response = await httpClient.GetAsync(url, cancellationToken);
            return (response.IsSuccessStatusCode, proxy);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Health check failed for proxy {ProxyIp}", proxy.Ip);
            return (false, proxy);
        }
    }
}