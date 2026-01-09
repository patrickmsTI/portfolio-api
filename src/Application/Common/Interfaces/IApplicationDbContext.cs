using PortfolioAPI.Domain.Entities;

namespace PortfolioAPI.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Photo> Photos { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
