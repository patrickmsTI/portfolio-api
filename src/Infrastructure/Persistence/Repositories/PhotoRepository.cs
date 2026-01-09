using PortfolioAPI.Application.Common.Interfaces;
using PortfolioAPI.Application.Photos;
using PortfolioAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace PortfolioAPI.Infrastructure.Persistence.Repositories;

public class PhotoRepository : IPhotoRepository
{
    private readonly ApplicationDbContext _context;

    public PhotoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PhotoDto>> GetListAsync()
        => await _context.Photos
            .OrderByDescending(x => x.Id)
            .Select(x => new PhotoDto
            {
                Id = x.Id.ToString(),
                ThumbUrl = x.ThumbUrl,
                MediumUrl = x.MediumUrl,
                FullUrl = x.FullUrl
            })
            .ToListAsync();

    public async Task<PhotoPageResult> GetPageAsync(int limit, string? cursor)
    {
        var query = _context.Photos
            .OrderByDescending(x => x.CreatedAt)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(cursor))
        {
            var cursorCreatedAt = await _context.Photos
                .Where(x => x.Id == cursor)
                .Select(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (cursorCreatedAt != default)
            {
                query = query.Where(x => x.CreatedAt < cursorCreatedAt);
            }
        }

        var items = await query
            .Take(limit)
            .Select(x => new PhotoDto
            {
                Id = x.Id.ToString(),
                ThumbUrl = x.ThumbUrl,
                MediumUrl = x.MediumUrl,
                FullUrl = x.FullUrl
            })
            .ToListAsync();

        var nextToken = items.Count == limit ? items.Last().Id : null;

        return new PhotoPageResult
        {
            Items = items,
            NextToken = nextToken
        };
    }

    public async Task DeleteAsync(string id)
    {
        var photo = await _context.Photos.FindAsync(id);
        if (photo != null)
        {
            _context.Photos.Remove(photo);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<PhotoDto?> GetByIdAsync(string id)
        => await _context.Photos
               .Where(x => x.Id == id)
               .Select(x => new PhotoDto
               {
                   Id = x.Id.ToString(),
                   ThumbUrl = x.ThumbUrl,
                   MediumUrl = x.MediumUrl,
                   FullUrl = x.FullUrl
               })
               .FirstOrDefaultAsync();
}
