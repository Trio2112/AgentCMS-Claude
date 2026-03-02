using AgentCmsClaude.Api.DTOs.Sites;
using AgentCmsClaude.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgentCmsClaude.Api.Controllers;

[ApiController]
[Route("sites")]
public class SitesController : ControllerBase
{
    private readonly ISiteService _service;

    public SitesController(ISiteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sites = await _service.GetAllAsync();
        return Ok(sites);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var site = await _service.GetByIdAsync(id);
        if (site is null) return NotFound(new { error = "Site not found." });
        return Ok(site);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SiteCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SiteUpdateDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (updated is null) return NotFound(new { error = "Site not found." });
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound(new { error = "Site not found." });
        return NoContent();
    }
}
