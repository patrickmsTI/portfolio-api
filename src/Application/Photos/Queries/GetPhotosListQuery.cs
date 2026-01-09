using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Application.Photos.Queries;

public record GetPhotosListQuery : IRequest<List<PhotoDto>>;

public class GetPhotosListHandler : IRequestHandler<GetPhotosListQuery, List<PhotoDto>>
{
    private readonly IPhotoRepository _repo;

    public GetPhotosListHandler(IPhotoRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<PhotoDto>> Handle(GetPhotosListQuery request, CancellationToken cancellationToken)
        => await _repo.GetListAsync();
}
