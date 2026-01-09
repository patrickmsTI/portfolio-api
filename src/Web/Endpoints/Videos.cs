using PortfolioAPI.Application.Videos;
using PortfolioAPI.Application.Videos.Commands;
using PortfolioAPI.Application.Videos.Queries;

namespace PortfolioAPI.Web.Endpoints;

public static class Videos
{
    public static IEndpointRouteBuilder MapVideosEndpoints(this IEndpointRouteBuilder app)
    {
        var videos = app.MapGroup("/videos")
            .WithTags("Videos");

        videos.MapGet("/list", async (ISender sender) =>
        {
            var items = await sender.Send(new GetVideosListQuery());
            return Results.Ok(items);
        })
        .WithName("GetVideosList")
        .Produces<List<VideoDto>>(StatusCodes.Status200OK)
        .WithSummary("Returns all stored videos")
        .WithDescription("Fetches all videos from DynamoDB");

        videos.MapPost("/insert", async (InsertVideoRequest request, ISender sender) =>
        {
            var id = await sender.Send(new InsertVideoCommand(request.Url));
            return Results.Ok(new { id, url = request.Url });
        })
        .Accepts<InsertVideoRequest>("application/json")
        .Produces(StatusCodes.Status200OK)
        .WithName("InsertVideo")
        .WithSummary("Stores a YouTube link")
        .WithDescription("Saves a video link in DynamoDB.");

        videos.MapDelete("/{id}", async (string id, ISender sender) =>
        {
            await sender.Send(new DeleteVideoCommand(id));
            return Results.Ok();
        })
        .WithName("DeleteVideo")
        .Produces(StatusCodes.Status200OK)
        .WithSummary("Deletes a video")
        .WithDescription("Removes the item from DynamoDB.");

        return app;
    }

    public record InsertVideoRequest(string Url);
}
