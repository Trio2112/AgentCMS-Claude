using AgentCmsClaude.Api.Data;
using AgentCmsClaude.Api.Models;
using AgentCmsClaude.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgentCmsClaude.Api.Repositories;

public class PageRepository : IPageRepository
{
    private readonly AppDbContext _db;

    public PageRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Page>> GetAllAsync(int? siteId, string? sortBy, string? sortDir)
    {
        var query = _db.Pages.AsQueryable();

        if (siteId.HasValue)
            query = query.Where(p => p.SiteId == siteId.Value);

        var descending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy?.ToLowerInvariant() switch
        {
            "title" => descending ? query.OrderByDescending(p => p.Title) : query.OrderBy(p => p.Title),
            "slug"  => descending ? query.OrderByDescending(p => p.Slug)  : query.OrderBy(p => p.Slug),
            "updatedat" => descending ? query.OrderByDescending(p => p.UpdatedAt) : query.OrderBy(p => p.UpdatedAt),
            _ => descending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
        };

        return await query.ToListAsync();
    }

    public Task<Page?> GetByIdAsync(int id) =>
        _db.Pages.FirstOrDefaultAsync(p => p.Id == id);

    public Task<Page?> GetBySlugAsync(int siteId, string slug, int? excludeId = null)
    {
        var query = _db.Pages.Where(p => p.SiteId == siteId && p.Slug == slug);
        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);
        return query.FirstOrDefaultAsync();
    }

    public async Task<Page> CreateAsync(Page page)
    {
        _db.Pages.Add(page);
        await _db.SaveChangesAsync();
        return page;
    }

    public async Task<Page> UpdateAsync(Page page)
    {
        _db.Pages.Update(page);
        await _db.SaveChangesAsync();
        return page;
    }

    public async Task DeleteAsync(int id)
    {
        var page = await _db.Pages.FindAsync(id);
        if (page is not null)
        {
            _db.Pages.Remove(page);
            await _db.SaveChangesAsync();
        }
    }
}
