using AgentCmsClaude.Api.DTOs.Assets;
using AgentCmsClaude.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgentCmsClaude.Api.Controllers;

[ApiController]
[Route("assets")]
public class AssetsController : ControllerBase
{
    private readonly IAssetService _service;

    public AssetsController(IAssetService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? siteId, [FromQuery] string? sortBy, [FromQuery] string? sortDir)
    {
        var assets = await _service.GetAllAsync(siteId, sortBy, sortDir);
        return Ok(assets);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var asset = await _service.GetByIdAsync(id);
        if (asset is null) return NotFound(new { error = "Asset not found." });
        return Ok(asset);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] AssetCreateDto dto)
    {
        var (result, error, statusCode) = await _service.CreateAsync(dto);
        if (result is null) return StatusCode(statusCode, new { error });
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(int id, [FromForm] AssetUpdateDto dto)
    {
        var (result, error, statusCode) = await _service.UpdateAsync(id, dto);
        if (result is null) return StatusCode(statusCode, new { error });
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound(new { error = "Asset not found." });
        return NoContent();
    }
}
