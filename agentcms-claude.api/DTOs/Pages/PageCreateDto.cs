using System.ComponentModel.DataAnnotations;

namespace AgentCmsClaude.Api.DTOs.Pages;

public class PageCreateDto
{
    [Required]
    public int SiteId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Slug { get; set; }

    public string? Body { get; set; }
    public string? Metadata { get; set; }
}
