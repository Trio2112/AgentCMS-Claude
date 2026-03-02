using AgentCmsClaude.Api.DTOs.Assets;
using AgentCmsClaude.Api.Models;
using AgentCmsClaude.Api.Repositories.Interfaces;
using AgentCmsClaude.Api.Services.Interfaces;
using AutoMapper;
using Microsoft.Extensions.Options;

namespace AgentCmsClaude.Api.Services;

public class AssetStorageOptions
{
    public string StorageRootPath { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
}

public class AssetService : IAssetService
{
    private readonly IAssetRepository _repo;
    private readonly ISiteRepository _siteRepo;
    private readonly IMapper _mapper;
    private readonly AssetStorageOptions _storage;

    public AssetService(IAssetRepository repo, ISiteRepository siteRepo, IMapper mapper, IOptions<AssetStorageOptions> storage)
    {
        _repo = repo;
        _siteRepo = siteRepo;
        _mapper = mapper;
        _storage = storage.Value;
    }

    public async Task<List<AssetResponseDto>> GetAllAsync(int? siteId, string? sortBy, string? sortDir)
    {
        var assets = await _repo.GetAllAsync(siteId, sortBy, sortDir);
        return _mapper.Map<List<AssetResponseDto>>(assets);
    }

    public async Task<AssetResponseDto?> GetByIdAsync(int id)
    {
        var asset = await _repo.GetByIdAsync(id);
        return asset is null ? null : _mapper.Map<AssetResponseDto>(asset);
    }

    public async Task<(AssetResponseDto? result, string? error, int statusCode)> CreateAsync(AssetCreateDto dto)
    {
        var site = await _siteRepo.GetByIdAsync(dto.SiteId);
        if (site is null)
            return (null, $"Site {dto.SiteId} not found.", 404);

        var filename = Path.GetFileName(dto.File.FileName);
        var siteDir = Path.Combine(_storage.StorageRootPath, dto.SiteId.ToString());
        Directory.CreateDirectory(siteDir);

        var filePath = Path.Combine(siteDir, filename);
        await using (var stream = new FileStream(filePath, FileMode.Create))
            await dto.File.CopyToAsync(stream);

        var url = $"{_storage.BaseUrl.TrimEnd('/')}/{dto.SiteId}/{filename}";

        var asset = new Asset
        {
            SiteId = dto.SiteId,
            Filename = filename,
            Url = url,
            MimeType = dto.File.ContentType,
            Size = dto.File.Length,
            AltText = dto.AltText,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repo.CreateAsync(asset);
        return (_mapper.Map<AssetResponseDto>(created), null, 201);
    }

    public async Task<(AssetResponseDto? result, string? error, int statusCode)> UpdateAsync(int id, AssetUpdateDto dto)
    {
        var asset = await _repo.GetByIdAsync(id);
        if (asset is null)
            return (null, "Asset not found.", 404);

        if (dto.File is not null)
        {
            // Delete old file
            var oldFilePath = Path.Combine(_storage.StorageRootPath, asset.SiteId.ToString(), asset.Filename);
            if (File.Exists(oldFilePath))
                File.Delete(oldFilePath);

            var filename = Path.GetFileName(dto.File.FileName);
            var siteDir = Path.Combine(_storage.StorageRootPath, asset.SiteId.ToString());
            Directory.CreateDirectory(siteDir);

            var newFilePath = Path.Combine(siteDir, filename);
            await using (var stream = new FileStream(newFilePath, FileMode.Create))
                await dto.File.CopyToAsync(stream);

            asset.Filename = filename;
            asset.Url = $"{_storage.BaseUrl.TrimEnd('/')}/{asset.SiteId}/{filename}";
            asset.MimeType = dto.File.ContentType;
            asset.Size = dto.File.Length;
        }

        asset.AltText = dto.AltText;
        asset.UpdatedAt = DateTime.UtcNow;

        var updated = await _repo.UpdateAsync(asset);
        return (_mapper.Map<AssetResponseDto>(updated), null, 200);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var asset = await _repo.GetByIdAsync(id);
        if (asset is null) return false;

        var filePath = Path.Combine(_storage.StorageRootPath, asset.SiteId.ToString(), asset.Filename);
        if (File.Exists(filePath))
            File.Delete(filePath);

        await _repo.DeleteAsync(id);
        return true;
    }
}
