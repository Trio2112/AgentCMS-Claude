using AgentCmsClaude.Api.DTOs.Pages;
using AgentCmsClaude.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgentCmsClaude.Api.Controllers;

[ApiController]
public class PagesController : ControllerBase
{
    private readonly IPageService _service;

    public PagesController(IPageService service)
    {
        _service = service;
    }

    [HttpGet("pages")]
    public async Task<IActionResult> GetAll([FromQuery] int? siteId, [FromQuery] string? sortBy, [FromQuery] string? sortDir)
    {
        var pages = await _service.GetAllAsync(siteId, sortBy, sortDir);
        return Ok(pages);
    }

    [HttpGet("pages/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var page = await _service.GetByIdAsync(id);
        if (page is null) return NotFound(new { error = "Page not found." });
        return Ok(page);
    }

    [HttpPost("pages")]
    public async Task<IActionResult> Create([FromBody] PageCreateDto dto)
    {
        var (result, error, statusCode) = await _service.CreateAsync(dto);
        if (result is null) return StatusCode(statusCode, new { error });
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("pages/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PageUpdateDto dto)
    {
        var (result, error, statusCode) = await _service.UpdateAsync(id, dto);
        if (result is null) return StatusCode(statusCode, new { error });
        return Ok(result);
    }

    [HttpDelete("pages/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound(new { error = "Page not found." });
        return NoContent();
    }

    [HttpGet("sites/{siteId:int}/slug-check")]
    public async Task<IActionResult> CheckSlug(int siteId, [FromQuery] string slug, [FromQuery] int? excludePageId)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest(new { error = "slug query parameter is required." });

        var (available, normalized) = await _service.CheckSlugAsync(siteId, slug, excludePageId);
        return Ok(new { available, normalized });
    }
}
