namespace AgentCmsClaude.Api.DTOs.Assets;

public class AssetResponseDto
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public string Filename { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public long Size { get; set; }
    public string? AltText { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
