using Flogut_Main_Panel.Models;
using MongoDB.Driver;

namespace Flogut_Main_Panel.Repository;

public class ProxiesRepository : IProxiesRepository
{

    private readonly IMongoDatabase _db;
    private readonly IMongoCollection<Proxy> _proxies;
    private readonly ILogger<ProxiesRepository> _logger;
    
    public ProxiesRepository(IMongoDatabase db, IConfiguration cfg, ILogger<ProxiesRepository> logger)
    {
        _logger = logger;
        _db = db;
        _proxies = _db.GetCollection<Proxy>(cfg["MONGO_PROXY_COLLECTION_NAME"]);
    }

    public async Task<Result<List<Proxy>?>> GetAllProxies()
    {
        try
        {
            var proxies = await _proxies.Find(proxy => true).ToListAsync();
            return Result<List<Proxy>?>.Success(proxies);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
            return Result<List<Proxy>?>.Failure(e.Message);
        }
    }

    public async Task<Result<Proxy?>> GetProxyById(string proxyId)
    {
        try
        {
            var proxy = await _proxies.Find(proxy => proxy.Id == proxyId).SingleOrDefaultAsync();
            return Result<Proxy?>.Success(proxy);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
            return Result<Proxy?>.Failure(e.Message);
        }
    }

    public async Task<Result<Proxy?>> AddProxy(Proxy proxy)
    {
        try
        {
            await _proxies.InsertOneAsync(proxy);
            return Result<Proxy?>.Success(proxy);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
            return Result<Proxy?>.Failure(e.Message);
        }
    }

    public async Task<Result> DeleteProxyById(string proxyId)
    {
        try
        {
            var result = await _proxies.DeleteOneAsync(proxy => proxy.Id == proxyId);
            return result.DeletedCount > 0 ? Result.Success() : Result.Failure("Proxy not found");
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
            return Result.Failure(e.Message);
        }
    }

    public async Task<Result<Proxy?>> UpdateProxy(Proxy proxy)
    {
        try
        {
            var result = await _proxies.ReplaceOneAsync(p => p.Id == proxy.Id, proxy);
            return result.MatchedCount > 0 ? Result<Proxy?>.Success(proxy) : Result<Proxy?>.Failure("Proxy not found");
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
            return Result<Proxy?>.Failure(e.Message);
        }
    }

    public async Task<Result<IQueryable<Proxy>?>> GetAllProxiesAsQueryable()
    {
        try
        {
            return Result<IQueryable<Proxy>?>.Success(_proxies.AsQueryable());
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
            return Result<IQueryable<Proxy>?>.Failure(e.Message);
        }
    }

    public async Task<Result> UpdateManyProxies(IEnumerable<Proxy> proxies)
    {
        if (proxies == null)
            return Result.Failure("Proxies collection is null");

        var proxyList = proxies.ToList(); 
        if (!proxyList.Any())
            return Result.Success();

        try
        {
            var bulkOps = new List<WriteModel<Proxy>>();

            foreach (var proxy in proxyList)
            {
                var filter = Builders<Proxy>.Filter.Eq(p => p.Id, proxy.Id);
                var replaceOne = new ReplaceOneModel<Proxy>(filter, proxy)
                {
                    IsUpsert = false 
                };
                bulkOps.Add(replaceOne);
            }

            var bulkResult = await _proxies.BulkWriteAsync(bulkOps, new BulkWriteOptions { IsOrdered = false });

            if (bulkResult.MatchedCount != proxyList.Count)
            {
                return Result.Failure($"Only {bulkResult.MatchedCount} out of {proxyList.Count} proxies were found and updated.");
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update multiple proxies");
            return Result.Failure("Failed to update proxies");
        }
    }
    
    
}