using AgentCmsClaude.Api.DTOs.Sites;
using AgentCmsClaude.Api.Models;
using AgentCmsClaude.Api.Repositories.Interfaces;
using AgentCmsClaude.Api.Services.Interfaces;
using AutoMapper;

namespace AgentCmsClaude.Api.Services;

public class SiteService : ISiteService
{
    private readonly ISiteRepository _repo;
    private readonly IMapper _mapper;

    public SiteService(ISiteRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<SiteResponseDto>> GetAllAsync()
    {
        var sites = await _repo.GetAllAsync();
        return _mapper.Map<List<SiteResponseDto>>(sites);
    }

    public async Task<SiteResponseDto?> GetByIdAsync(int id)
    {
        var site = await _repo.GetByIdAsync(id);
        return site is null ? null : _mapper.Map<SiteResponseDto>(site);
    }

    public async Task<SiteResponseDto> CreateAsync(SiteCreateDto dto)
    {
        var site = _mapper.Map<Site>(dto);
        site.CreatedAt = DateTime.UtcNow;
        site.UpdatedAt = DateTime.UtcNow;
        var created = await _repo.CreateAsync(site);
        return _mapper.Map<SiteResponseDto>(created);
    }

    public async Task<SiteResponseDto?> UpdateAsync(int id, SiteUpdateDto dto)
    {
        var site = await _repo.GetByIdAsync(id);
        if (site is null) return null;

        _mapper.Map(dto, site);
        site.UpdatedAt = DateTime.UtcNow;
        var updated = await _repo.UpdateAsync(site);
        return _mapper.Map<SiteResponseDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var site = await _repo.GetByIdAsync(id);
        if (site is null) return false;
        await _repo.DeleteAsync(id);
        return true;
    }
}
