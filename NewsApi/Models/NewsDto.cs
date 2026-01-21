namespace NewsApi.Models;

public class NewsDto
{
    // English content
    public string? NameEn { get; set; }
    public string? TitleEn { get; set; }
    public string? DescriptionEn { get; set; }

    // Arabic content
    public string? NameAr { get; set; }
    public string? TitleAr { get; set; }
    public string? DescriptionAr { get; set; }

    // Parent content ID (use -1 for root, or specific ID to attach to parent)
    public int ParentId { get; set; } = -1;

    // Optional: Publish both languages immediately
    public bool PublishBoth { get; set; } = true;
}