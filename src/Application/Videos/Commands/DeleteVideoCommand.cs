using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Application.Videos.Commands;

public record DeleteVideoCommand(string Id) : IRequest;

public class DeleteVideoHandler : IRequestHandler<DeleteVideoCommand>
{
    private readonly IVideoRepository _repo;

    public DeleteVideoHandler(IVideoRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(DeleteVideoCommand request, CancellationToken cancellationToken)
    {
        await _repo.DeleteAsync(request.Id);
    }
}
