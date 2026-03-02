using AgentCmsClaude.Api.DTOs.Pages;
using AgentCmsClaude.Api.Helpers;
using AgentCmsClaude.Api.Models;
using AgentCmsClaude.Api.Repositories.Interfaces;
using AgentCmsClaude.Api.Services.Interfaces;
using AutoMapper;

namespace AgentCmsClaude.Api.Services;

public class PageService : IPageService
{
    private readonly IPageRepository _repo;
    private readonly ISiteRepository _siteRepo;
    private readonly IMapper _mapper;

    public PageService(IPageRepository repo, ISiteRepository siteRepo, IMapper mapper)
    {
        _repo = repo;
        _siteRepo = siteRepo;
        _mapper = mapper;
    }

    public async Task<List<PageResponseDto>> GetAllAsync(int? siteId, string? sortBy, string? sortDir)
    {
        var pages = await _repo.GetAllAsync(siteId, sortBy, sortDir);
        return _mapper.Map<List<PageResponseDto>>(pages);
    }

    public async Task<PageResponseDto?> GetByIdAsync(int id)
    {
        var page = await _repo.GetByIdAsync(id);
        return page is null ? null : _mapper.Map<PageResponseDto>(page);
    }

    public async Task<(PageResponseDto? result, string? error, int statusCode)> CreateAsync(PageCreateDto dto)
    {
        var site = await _siteRepo.GetByIdAsync(dto.SiteId);
        if (site is null)
            return (null, $"Site {dto.SiteId} not found.", 404);

        var slug = string.IsNullOrWhiteSpace(dto.Slug)
            ? SlugHelper.Generate(dto.Title)
            : SlugHelper.Normalize(dto.Slug);

        if (string.IsNullOrEmpty(slug))
            return (null, "Could not generate a valid slug from the provided title.", 400);

        var existing = await _repo.GetBySlugAsync(dto.SiteId, slug);
        if (existing is not null)
            return (null, $"Slug '{slug}' is already in use for this site.", 409);

        var page = _mapper.Map<Page>(dto);
        page.Slug = slug;
        page.CreatedAt = DateTime.UtcNow;
        page.UpdatedAt = DateTime.UtcNow;

        var created = await _repo.CreateAsync(page);
        return (_mapper.Map<PageResponseDto>(created), null, 201);
    }

    public async Task<(PageResponseDto? result, string? error, int statusCode)> UpdateAsync(int id, PageUpdateDto dto)
    {
        var page = await _repo.GetByIdAsync(id);
        if (page is null)
            return (null, "Page not found.", 404);

        if (!string.IsNullOrWhiteSpace(dto.Slug))
        {
            var slug = SlugHelper.Normalize(dto.Slug);
            if (string.IsNullOrEmpty(slug))
                return (null, "Could not normalize the provided slug.", 400);

            var existing = await _repo.GetBySlugAsync(page.SiteId, slug, excludeId: id);
            if (existing is not null)
                return (null, $"Slug '{slug}' is already in use for this site.", 409);

            page.Slug = slug;
        }

        page.Title = dto.Title;
        page.Body = dto.Body;
        page.Metadata = dto.Metadata;
        page.UpdatedAt = DateTime.UtcNow;

        var updated = await _repo.UpdateAsync(page);
        return (_mapper.Map<PageResponseDto>(updated), null, 200);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var page = await _repo.GetByIdAsync(id);
        if (page is null) return false;
        await _repo.DeleteAsync(id);
        return true;
    }

    public async Task<(bool available, string normalized)> CheckSlugAsync(int siteId, string slug, int? excludePageId)
    {
        var normalized = SlugHelper.Normalize(slug);
        if (string.IsNullOrEmpty(normalized))
            return (false, normalized);

        var existing = await _repo.GetBySlugAsync(siteId, normalized, excludeId: excludePageId);
        return (existing is null, normalized);
    }
}
