using AgentCmsClaude.Api.Data;
using AgentCmsClaude.Api.Models;
using AgentCmsClaude.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgentCmsClaude.Api.Repositories;

public class SiteRepository : ISiteRepository
{
    private readonly AppDbContext _db;

    public SiteRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Site>> GetAllAsync() =>
        _db.Sites.OrderBy(s => s.Name).ToListAsync();

    public Task<Site?> GetByIdAsync(int id) =>
        _db.Sites.FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Site> CreateAsync(Site site)
    {
        _db.Sites.Add(site);
        await _db.SaveChangesAsync();
        return site;
    }

    public async Task<Site> UpdateAsync(Site site)
    {
        _db.Sites.Update(site);
        await _db.SaveChangesAsync();
        return site;
    }

    public async Task DeleteAsync(int id)
    {
        var site = await _db.Sites.FindAsync(id);
        if (site is not null)
        {
            _db.Sites.Remove(site);
            await _db.SaveChangesAsync();
        }
    }
}
