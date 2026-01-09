namespace PortfolioAPI.Application.Photos;

public class PhotoDto
{
    public string Id { get; set; } = default!;
    public string ThumbUrl { get; set; } = default!;
    public string MediumUrl { get; set; } = default!;
    public string FullUrl { get; set; } = default!;
}
