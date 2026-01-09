namespace PortfolioAPI.Application.Common.Interfaces;

public interface IAwsS3Service
{
    Task UploadAsync(Stream stream, string key, string contentType);
    Task DeleteAsync(string fileUrl);
}
