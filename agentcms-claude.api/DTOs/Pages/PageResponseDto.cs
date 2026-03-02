namespace AgentCmsClaude.Api.DTOs.Pages;

public class PageResponseDto
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Body { get; set; }
    public string? Metadata { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
