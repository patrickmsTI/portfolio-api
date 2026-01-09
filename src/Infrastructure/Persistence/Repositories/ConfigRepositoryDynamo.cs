using System;
using System.Collections.Generic;
using System.Text;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using PortfolioAPI.Application.Common.Interfaces;

namespace PortfolioAPI.Infrastructure.Persistence.Repositories;

public class ConfigRepositoryDynamo : IConfigRepository
{
    private readonly IAmazonDynamoDB _dynamo;
    private const string TableName = "Config";

    public ConfigRepositoryDynamo(IAmazonDynamoDB dynamo)
    {
        _dynamo = dynamo;
    }

    public async Task SaveHomePhotosAsync(List<string> ids)
    {
        var request = new PutItemRequest
        {
            TableName = TableName,
            Item = new Dictionary<string, AttributeValue>
            {
                { "Key", new AttributeValue { S = "HomePhotos" } },
                { "Values", new AttributeValue { SS = ids } } // String Set
            }
        };

        await _dynamo.PutItemAsync(request);
    }

    public async Task<List<string>> GetHomePhotosAsync()
    {
        var request = new GetItemRequest
        {
            TableName = TableName,
            Key = new Dictionary<string, AttributeValue>
            {
                { "Key", new AttributeValue { S = "HomePhotos" } }
            }
        };

        var response = await _dynamo.GetItemAsync(request);

        if (response.Item == null || !response.Item.ContainsKey("Values"))
            return new List<string>();

        return response.Item["Values"].SS;
    }
}
