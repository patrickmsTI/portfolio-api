using PortfolioAPI.Application.Photos;

namespace PortfolioAPI.Application.Common.Interfaces;

public interface IPhotoRepository
{
    Task<List<PhotoDto>> GetListAsync();
    Task<PhotoPageResult> GetPageAsync(int limit, string? cursor);
    Task<PhotoDto?> GetByIdAsync(string id);
    Task DeleteAsync(string id);
}
