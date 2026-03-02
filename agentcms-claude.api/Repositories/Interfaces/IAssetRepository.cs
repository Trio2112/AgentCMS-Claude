using AgentCmsClaude.Api.Models;

namespace AgentCmsClaude.Api.Repositories.Interfaces;

public interface IAssetRepository
{
    Task<List<Asset>> GetAllAsync(int? siteId, string? sortBy, string? sortDir);
    Task<Asset?> GetByIdAsync(int id);
    Task<Asset> CreateAsync(Asset asset);
    Task<Asset> UpdateAsync(Asset asset);
    Task DeleteAsync(int id);
}
