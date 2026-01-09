using System;
using Amazon.S3;
using Amazon.S3.Transfer;
using Microsoft.Extensions.Configuration;
using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Infrastructure.Services;

public class AwsS3Service : IAwsS3Service
{
    private readonly IAmazonS3 _s3;
    private readonly string? _bucket;

    public AwsS3Service(IAmazonS3 s3, IConfiguration config)
    {
        _s3 = s3;
        _bucket = config["AWS:S3Bucket"];
    }

    public async Task UploadAsync(Stream stream, string key, string contentType)
    {
        var uploadRequest = new TransferUtilityUploadRequest
        {
            InputStream = stream,
            BucketName = _bucket,
            Key = key,
            ContentType = contentType
        };

        var transfer = new TransferUtility(_s3);
        await transfer.UploadAsync(uploadRequest);
    }

    public async Task DeleteAsync(string fileUrl)
    {
        var key = GetKeyFromUrl(fileUrl);

        if (!string.IsNullOrWhiteSpace(key))
        {
            await _s3.DeleteObjectAsync(_bucket, key);
        }
    }

    private string? GetKeyFromUrl(string fileUrl)
    {
        if (string.IsNullOrWhiteSpace(fileUrl))
        {
            return null;
        }

        if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var uri))
        {
            return uri.AbsolutePath.TrimStart('/');
        }

        return fileUrl.TrimStart('/');
    }
}
