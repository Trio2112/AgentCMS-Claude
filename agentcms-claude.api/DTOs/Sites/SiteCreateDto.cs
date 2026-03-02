using System.ComponentModel.DataAnnotations;

namespace AgentCmsClaude.Api.DTOs.Sites;

public class SiteCreateDto
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Domain { get; set; } = string.Empty;

    public string? Description { get; set; }
}
