using System.ComponentModel.DataAnnotations;

namespace AgentCmsClaude.Api.DTOs.Assets;

public class AssetCreateDto
{
    [Required]
    public int SiteId { get; set; }

    [MaxLength(500)]
    public string? AltText { get; set; }

    [Required]
    public IFormFile File { get; set; } = null!;
}
