using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Application.Videos.Commands;

public record InsertVideoCommand(string Url) : IRequest<string>;

public class InsertVideoHandler : IRequestHandler<InsertVideoCommand, string>
{
    private readonly IVideoRepository _repo;

    public InsertVideoHandler(IVideoRepository repo)
    {
        _repo = repo;
    }

    public Task<string> Handle(InsertVideoCommand request, CancellationToken cancellationToken)
        => _repo.InsertAsync(request.Url);
}
