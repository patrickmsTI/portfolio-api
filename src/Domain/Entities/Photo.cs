namespace PortfolioAPI.Domain.Entities;

public class Photo
{
    public string Id { get; set; } = default!;
    public string ThumbUrl { get; set; } = default!;
    public string MediumUrl { get; set; } = default!;
    public string FullUrl { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
