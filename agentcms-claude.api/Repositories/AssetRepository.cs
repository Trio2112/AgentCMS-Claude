using AgentCmsClaude.Api.Data;
using AgentCmsClaude.Api.Models;
using AgentCmsClaude.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgentCmsClaude.Api.Repositories;

public class AssetRepository : IAssetRepository
{
    private readonly AppDbContext _db;

    public AssetRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Asset>> GetAllAsync(int? siteId, string? sortBy, string? sortDir)
    {
        var query = _db.Assets.AsQueryable();

        if (siteId.HasValue)
            query = query.Where(a => a.SiteId == siteId.Value);

        var descending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy?.ToLowerInvariant() switch
        {
            "filename" => descending ? query.OrderByDescending(a => a.Filename) : query.OrderBy(a => a.Filename),
            "size"     => descending ? query.OrderByDescending(a => a.Size)     : query.OrderBy(a => a.Size),
            "updatedat" => descending ? query.OrderByDescending(a => a.UpdatedAt) : query.OrderBy(a => a.UpdatedAt),
            _ => descending ? query.OrderByDescending(a => a.CreatedAt) : query.OrderBy(a => a.CreatedAt),
        };

        return await query.ToListAsync();
    }

    public Task<Asset?> GetByIdAsync(int id) =>
        _db.Assets.FirstOrDefaultAsync(a => a.Id == id);

    public async Task<Asset> CreateAsync(Asset asset)
    {
        _db.Assets.Add(asset);
        await _db.SaveChangesAsync();
        return asset;
    }

    public async Task<Asset> UpdateAsync(Asset asset)
    {
        _db.Assets.Update(asset);
        await _db.SaveChangesAsync();
        return asset;
    }

    public async Task DeleteAsync(int id)
    {
        var asset = await _db.Assets.FindAsync(id);
        if (asset is not null)
        {
            _db.Assets.Remove(asset);
            await _db.SaveChangesAsync();
        }
    }
}
