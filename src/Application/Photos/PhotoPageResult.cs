namespace PortfolioAPI.Application.Photos;

public class PhotoPageResult
{
    public List<PhotoDto> Items { get; init; } = [];
    public string? NextToken { get; init; }
}
