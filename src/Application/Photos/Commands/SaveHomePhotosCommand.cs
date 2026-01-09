using System;
using System.Collections.Generic;
using System.Text;
using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Application.Photos.Commands;

public record SaveHomePhotosCommand(List<string> PhotoIds) : IRequest;

public class SaveHomePhotosHandler : IRequestHandler<SaveHomePhotosCommand>
{
    private readonly IConfigRepository _repo;

    public SaveHomePhotosHandler(IConfigRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(SaveHomePhotosCommand request, CancellationToken cancellationToken)
    {
        await _repo.SaveHomePhotosAsync(request.PhotoIds);
    }
}
