using Flogut_Main_Panel.Models;

namespace Flogut_Main_Panel.Repository;

public interface IProxiesRepository
{
    Task<Result<IQueryable<Proxy>?>> GetAllProxiesAsQueryable();
    Task<Result<Proxy?>> UpdateProxy(Proxy proxy);
    Task<Result> DeleteProxyById(string proxyId);
    Task<Result<Proxy?>> AddProxy(Proxy proxy);
    Task<Result<Proxy?>> GetProxyById(string proxyId);
    Task<Result<List<Proxy>?>> GetAllProxies();
    Task<Result> UpdateManyProxies(IEnumerable<Proxy> proxies);
}