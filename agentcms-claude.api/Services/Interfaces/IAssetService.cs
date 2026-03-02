using AgentCmsClaude.Api.DTOs.Assets;

namespace AgentCmsClaude.Api.Services.Interfaces;

public interface IAssetService
{
    Task<List<AssetResponseDto>> GetAllAsync(int? siteId, string? sortBy, string? sortDir);
    Task<AssetResponseDto?> GetByIdAsync(int id);
    Task<(AssetResponseDto? result, string? error, int statusCode)> CreateAsync(AssetCreateDto dto);
    Task<(AssetResponseDto? result, string? error, int statusCode)> UpdateAsync(int id, AssetUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
