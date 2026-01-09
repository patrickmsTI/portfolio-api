using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using PortfolioAPI.Application.Common.Interfaces;
using PortfolioAPI.Application.Videos;

namespace PortfolioAPI.Infrastructure.Persistence.Repositories;

public class VideoRepositoryDynamo : IVideoRepository
{
    private readonly IAmazonDynamoDB _dynamo;
    private readonly string _tableName = "Videos";

    public VideoRepositoryDynamo(IAmazonDynamoDB dynamo)
    {
        _dynamo = dynamo;
    }

    public async Task<string> InsertAsync(string url)
    {
        var id = Guid.NewGuid().ToString();

        var item = new Dictionary<string, AttributeValue>
        {
            ["Id"] = new AttributeValue { S = id },
            ["Url"] = new AttributeValue { S = url },
            ["CreatedAt"] = new AttributeValue { S = DateTime.UtcNow.ToString("o") }
        };

        var request = new PutItemRequest
        {
            TableName = _tableName,
            Item = item
        };

        await _dynamo.PutItemAsync(request);
        return id;
    }

    public async Task<List<VideoDto>> GetListAsync()
    {
        var request = new ScanRequest
        {
            TableName = _tableName
        };

        var response = await _dynamo.ScanAsync(request);

        return response.Items
            .Select(x => new VideoDto
            {
                Id = x["Id"].S,
                Url = x["Url"].S
            })
            .ToList();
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
}
