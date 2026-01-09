using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Application.Videos.Queries;

public record GetVideosListQuery : IRequest<List<VideoDto>>;

public class GetVideosListHandler : IRequestHandler<GetVideosListQuery, List<VideoDto>>
{
    private readonly IVideoRepository _repo;

    public GetVideosListHandler(IVideoRepository repo)
    {
        _repo = repo;
    }

    public Task<List<VideoDto>> Handle(GetVideosListQuery request, CancellationToken cancellationToken)
        => _repo.GetListAsync();
}
