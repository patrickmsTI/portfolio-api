using PortfolioAPI.Application.Videos;

namespace PortfolioAPI.Application.Common.Interfaces;

public interface IVideoRepository
{
    Task<string> InsertAsync(string url);
    Task<List<VideoDto>> GetListAsync();
    Task DeleteAsync(string id);
}
