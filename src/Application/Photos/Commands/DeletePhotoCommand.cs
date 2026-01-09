using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Application.Photos.Commands;

public record DeletePhotoCommand(string Id) : IRequest;

public class DeletePhotoHandler : IRequestHandler<DeletePhotoCommand>
{
    private readonly IPhotoRepository _repo;
    private readonly IAwsS3Service _s3;

    public DeletePhotoHandler(IPhotoRepository repo, IAwsS3Service s3)
    {
        _repo = repo;
        _s3 = s3;
    }

    public async Task Handle(DeletePhotoCommand request, CancellationToken cancellationToken)
    {
        var photo = await _repo.GetByIdAsync(request.Id);

        if (photo != null)
        {
            var urls = new[] { photo.ThumbUrl, photo.MediumUrl, photo.FullUrl };
            foreach (var url in urls)
            {
                if (!string.IsNullOrWhiteSpace(url))
                {
                    await _s3.DeleteAsync(url);
                }
            }
        }

        await _repo.DeleteAsync(request.Id);
    }
}
