using AgentCmsClaude.Api.DTOs.Pages;

namespace AgentCmsClaude.Api.Services.Interfaces;

public interface IPageService
{
    Task<List<PageResponseDto>> GetAllAsync(int? siteId, string? sortBy, string? sortDir);
    Task<PageResponseDto?> GetByIdAsync(int id);
    Task<(PageResponseDto? result, string? error, int statusCode)> CreateAsync(PageCreateDto dto);
    Task<(PageResponseDto? result, string? error, int statusCode)> UpdateAsync(int id, PageUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<(bool available, string normalized)> CheckSlugAsync(int siteId, string slug, int? excludePageId);
}
