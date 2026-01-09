using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Application.Photos.Queries;

public record GetPhotosPageQuery(int Limit, string? Cursor) : IRequest<PhotoPageResult>;

public class GetPhotosPageHandler : IRequestHandler<GetPhotosPageQuery, PhotoPageResult>
{
    private readonly IPhotoRepository _repo;

    public GetPhotosPageHandler(IPhotoRepository repo)
    {
        _repo = repo;
    }

    public async Task<PhotoPageResult> Handle(GetPhotosPageQuery request, CancellationToken cancellationToken)
        => await _repo.GetPageAsync(request.Limit, request.Cursor);
}
