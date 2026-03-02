using AgentCmsClaude.Api.DTOs.Sites;

namespace AgentCmsClaude.Api.Services.Interfaces;

public interface ISiteService
{
    Task<List<SiteResponseDto>> GetAllAsync();
    Task<SiteResponseDto?> GetByIdAsync(int id);
    Task<SiteResponseDto> CreateAsync(SiteCreateDto dto);
    Task<SiteResponseDto?> UpdateAsync(int id, SiteUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
