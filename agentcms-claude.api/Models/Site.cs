namespace AgentCmsClaude.Api.Models;

public class Site
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Page> Pages { get; set; } = new List<Page>();
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
