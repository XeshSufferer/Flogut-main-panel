using Flogut_Main_Panel.Models;
using MongoDB.Driver;

namespace Flogut_Main_Panel.Repository;

public class DomainConfigsRepository : IDomainConfigsRepository
{
    private readonly IMongoCollection<DomainConfig> _collection;

    public DomainConfigsRepository(IMongoDatabase database, IConfiguration configuration)
    {
        var collectionName = configuration["MONGO_DOMAIN_CONFIGS_COLLECTION"] ?? "DomainConfigs";
        _collection = database.GetCollection<DomainConfig>(collectionName);
    }

    public async Task<List<DomainConfig>> GetAllAsync()
        => await _collection.Find(_ => true).ToListAsync();

    public async Task<DomainConfig?> GetByDomainAsync(string domain)
        => await _collection
            .Find(x => x.Domain == domain.ToLowerInvariant())
            .FirstOrDefaultAsync();

    public async Task<bool> AddOrUpdateAsync(DomainConfig config)
    {
        var result = await _collection.ReplaceOneAsync(
            x => x.Domain == config.Domain,
            config,
            new ReplaceOptions { IsUpsert = true });
        return result.IsAcknowledged;
    }

    public async Task<bool> DeleteByDomainAsync(string domain)
    {
        var result = await _collection.DeleteOneAsync(
            x => x.Domain == domain.ToLowerInvariant());
        return result.DeletedCount > 0;
    }
}