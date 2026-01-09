using PortfolioAPI.Application.Common.Interfaces;
using PortfolioAPI.Application.Photos;
using PortfolioAPI.Application.Photos.Commands;
using PortfolioAPI.Application.Photos.Queries;

namespace PortfolioAPI.Web.Endpoints;

public static class Photos
{
    public static IEndpointRouteBuilder MapPhotosEndpoints(this IEndpointRouteBuilder app)
    {
        var photos = app.MapGroup("/photos")
            .WithTags("Photos");

        photos.MapGet("/list", async (ISender sender) =>
        {
            var items = await sender.Send(new GetPhotosListQuery());
            return Results.Ok(items);
        })
        .WithName("GetPhotosList")
        .Produces<List<PhotoDto>>(StatusCodes.Status200OK)
        .WithSummary("Returns all stored photos")
        .WithDescription("Fetches all photos from DynamoDB");

        photos.MapGet("/list/paged", async (int? limit, string? cursor, ISender sender) =>
        {
            var pageSize = Math.Clamp(limit ?? 24, 1, 100);
            var result = await sender.Send(new GetPhotosPageQuery(pageSize, cursor));
            return Results.Ok(result);
        })
        .WithName("GetPhotosPage")
        .Produces<PhotoPageResult>(StatusCodes.Status200OK)
        .WithSummary("Returns a page of photos")
        .WithDescription("Fetches a page of photos with an optional cursor.");

        photos.MapPost("/insert", async (IFormFileCollection files, IAwsS3Service s3) =>
        {
            if (files == null || files.Count == 0)
            {
                return Results.BadRequest("No files uploaded.");
            }

            var ids = new List<string>();

            foreach (var file in files)
            {
                if (file.Length == 0)
                {
                    continue;
                }

                var id = Guid.NewGuid().ToString();
                var extension = Path.GetExtension(file.FileName);
                if (string.IsNullOrWhiteSpace(extension))
                {
                    extension = ".jpg";
                }

                var key = $"photos/original/{id}{extension.ToLowerInvariant()}";
                var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType;

                using var stream = file.OpenReadStream();
                await s3.UploadAsync(stream, key, contentType);
                ids.Add(id);
            }

            return Results.Ok(new { ids });
        })
        .DisableAntiforgery()
        .Accepts<IFormFileCollection>("multipart/form-data")
        .Produces(StatusCodes.Status200OK)
        .WithName("InsertPhoto")
        .WithSummary("Uploads an image")
        .WithDescription("Uploads files to AWS S3. Metadata is created asynchronously by a Lambda.");


        photos.MapDelete("/{id}", async (string id, ISender sender) =>
        {
            await sender.Send(new DeletePhotoCommand(id));
            return Results.Ok();
        })
        .WithName("DeletePhoto")
        .Produces(StatusCodes.Status200OK)
        .WithSummary("Deletes a photo")
        .WithDescription("Removes the item from DynamoDB and AWS S3 storage.");


        photos.MapPost("/featured", async (List<string> ids, ISender sender) =>
        {
            await sender.Send(new SaveHomePhotosCommand(ids));
            return Results.Ok();
        })
        .WithName("SaveFeaturedPhotos")
        .Accepts<List<string>>("application/json")
        .Produces(StatusCodes.Status200OK)
        .WithSummary("Saves homepage featured photo IDs")
        .WithDescription("Stores the IDs of selected images used in the homepage layout.");


        photos.MapGet("/featured", async (ISender sender) =>
        {
            var ids = await sender.Send(new GetHomePhotosQuery());
            return Results.Ok(ids);
        })
        .WithName("GetFeaturedPhotos")
        .Produces<List<string>>(StatusCodes.Status200OK)
        .WithSummary("Loads homepage featured photos")
        .WithDescription("Fetches the stored list of IDs representing homepage photos.");

        return app;
    }
}
