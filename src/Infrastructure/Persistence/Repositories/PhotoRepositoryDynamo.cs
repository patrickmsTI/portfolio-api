using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using PortfolioAPI.Application.Common.Interfaces;
using PortfolioAPI.Application.Photos;

namespace PortfolioAPI.Infrastructure.Persistence.Repositories;

public class PhotoRepositoryDynamo : IPhotoRepository
{
    private readonly IAmazonDynamoDB _dynamo;
    private readonly string _tableName = "Photos";

    public PhotoRepositoryDynamo(IAmazonDynamoDB dynamo)
    {
        _dynamo = dynamo;
    }

    public async Task<List<PhotoDto>> GetListAsync()
    {
        var request = new ScanRequest
        {
            TableName = _tableName
        };

        var response = await _dynamo.ScanAsync(request);

        return response.Items
            .Select(MapPhoto)
            .Where(x => x != null)
            .Select(x => x!)
            .ToList();
    }

    public async Task<PhotoPageResult> GetPageAsync(int limit, string? cursor)
    {
        var request = new ScanRequest
        {
            TableName = _tableName,
            Limit = limit
        };

        if (!string.IsNullOrWhiteSpace(cursor))
        {
            request.ExclusiveStartKey = new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue { S = cursor }
            };
        }

        var response = await _dynamo.ScanAsync(request);

        var items = response.Items
            .Select(MapPhoto)
            .Where(x => x != null)
            .Select(x => x!)
            .ToList();

        string? nextToken = null;
        if (response.LastEvaluatedKey != null
            && response.LastEvaluatedKey.TryGetValue("Id", out var idValue)
            && !string.IsNullOrWhiteSpace(idValue.S))
        {
            nextToken = idValue.S;
        }

        return new PhotoPageResult
        {
            Items = items,
            NextToken = nextToken
        };
    }

    public async Task<PhotoDto?> GetByIdAsync(string id)
    {
        var request = new GetItemRequest
        {
            TableName = _tableName,
            Key = new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue { S = id }
            }
        };

        var response = await _dynamo.GetItemAsync(request);
        if (response.Item == null || response.Item.Count == 0)
        {
            return null;
        }

        return MapPhoto(response.Item);
    }

    public async Task DeleteAsync(string id)
    {
        var request = new DeleteItemRequest
        {
            TableName = _tableName,
            Key = new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue { S = id }
            }
        };

        await _dynamo.DeleteItemAsync(request);
    }

    private static PhotoDto? MapPhoto(Dictionary<string, AttributeValue> item)
    {
        if (!item.TryGetValue("Id", out var idValue) || string.IsNullOrWhiteSpace(idValue.S))
        {
            return null;
        }

        item.TryGetValue("ThumbUrl", out var thumbValue);
        item.TryGetValue("MediumUrl", out var mediumValue);
        item.TryGetValue("FullUrl", out var fullValue);
        item.TryGetValue("Url", out var legacyUrl);

        return new PhotoDto
        {
            Id = idValue.S,
            ThumbUrl = thumbValue?.S ?? string.Empty,
            MediumUrl = mediumValue?.S ?? string.Empty,
            FullUrl = !string.IsNullOrWhiteSpace(fullValue?.S)
                ? fullValue!.S
                : legacyUrl?.S ?? string.Empty
        };
    }
}
