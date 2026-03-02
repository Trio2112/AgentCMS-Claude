using System.Text.RegularExpressions;

namespace AgentCmsClaude.Api.Helpers;

public static class SlugHelper
{
    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var slug = input.Trim().ToLowerInvariant();

        // Replace spaces and common separators with hyphens
        slug = Regex.Replace(slug, @"[\s_]+", "-");

        // Remove characters that are not alphanumeric or hyphens
        slug = Regex.Replace(slug, @"[^a-z0-9\-]", "");

        // Collapse multiple consecutive hyphens
        slug = Regex.Replace(slug, @"-{2,}", "-");

        // Trim leading/trailing hyphens
        slug = slug.Trim('-');

        return slug;
    }

    public static string Generate(string title) => Normalize(title);
}
