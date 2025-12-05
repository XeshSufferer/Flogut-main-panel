using Flogut_Main_Panel.Models;

namespace Flogut_Main_Panel.Repository;

public interface IDomainConfigsRepository
{
    Task<List<DomainConfig>> GetAllAsync();
    Task<DomainConfig?> GetByDomainAsync(string domain);
    Task<bool> AddOrUpdateAsync(DomainConfig config);
    Task<bool> DeleteByDomainAsync(string domain);
}