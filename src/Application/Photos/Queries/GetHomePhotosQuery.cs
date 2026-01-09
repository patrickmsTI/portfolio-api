using System;
using System.Collections.Generic;
using System.Text;
using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Application.Photos.Queries;

public record GetHomePhotosQuery : IRequest<List<string>>;

public class GetHomePhotosHandler : IRequestHandler<GetHomePhotosQuery, List<string>>
{
    private readonly IConfigRepository _repo;

    public GetHomePhotosHandler(IConfigRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<string>> Handle(GetHomePhotosQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetHomePhotosAsync();
    }
}
