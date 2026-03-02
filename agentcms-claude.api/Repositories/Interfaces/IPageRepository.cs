using AgentCmsClaude.Api.Models;

namespace AgentCmsClaude.Api.Repositories.Interfaces;

public interface IPageRepository
{
    Task<List<Page>> GetAllAsync(int? siteId, string? sortBy, string? sortDir);
    Task<Page?> GetByIdAsync(int id);
    Task<Page?> GetBySlugAsync(int siteId, string slug, int? excludeId = null);
    Task<Page> CreateAsync(Page page);
    Task<Page> UpdateAsync(Page page);
    Task DeleteAsync(int id);
}
