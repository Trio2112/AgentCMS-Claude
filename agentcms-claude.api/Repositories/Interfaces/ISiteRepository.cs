using AgentCmsClaude.Api.Models;

namespace AgentCmsClaude.Api.Repositories.Interfaces;

public interface ISiteRepository
{
    Task<List<Site>> GetAllAsync();
    Task<Site?> GetByIdAsync(int id);
    Task<Site> CreateAsync(Site site);
    Task<Site> UpdateAsync(Site site);
    Task DeleteAsync(int id);
}
