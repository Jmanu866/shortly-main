using Shortly.Api;
using Shortly.Application.DTOs;
using Shortly.Application.Interfaces;

namespace Shortly.Endpoints;

/// <summary>
/// Maps the REST API endpoints under /api for the Shortly URL shortener.
///
/// Design notes:
/// - Authentication is not required for this delivery, so links created through the API
///   are associated with the first existing user (the admin account seeded by DbInitializer).
/// - The "{id}" route parameter refers to the link's short code (ShortUrl), since that is
///   the natural public identifier of a shortened URL, not the internal numeric database id.
/// - Every endpoint negotiates its response format (JSON or XML) from the Accept header,
///   and returns 406 Not Acceptable when neither format is accepted.
/// </summary>
public static class UrlApiEndpoints
{
    public static void MapUrlApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");

        api.MapPost("/urls", CreateUrlAsync);
        api.MapGet("/urls", GetAllUrlsAsync);
        api.MapGet("/urls/{id}", GetUrlByIdAsync);
        api.MapDelete("/urls/{id}", DeleteUrlAsync);
        api.MapGet("/stats", GetStatsAsync);
    }

    private static async Task<IResult> CreateUrlAsync(
        HttpRequest request, ILinkService linkService, IUserRepository userRepository)
    {
        var mediaType = ContentNegotiation.ResolveResponseType(request);
        if (mediaType is null)
            return ContentNegotiation.NotAcceptable();

        CreateUrlRequest? body;
        try
        {
            body = await ContentNegotiation.ReadBodyAsync<CreateUrlRequest>(request);
        }
        catch (Exception)
        {
            return ContentNegotiation.Write(
                new ApiError("The request body is malformed or does not match the Content-Type header."),
                mediaType, StatusCodes.Status400BadRequest);
        }

        if (body is null || string.IsNullOrWhiteSpace(body.Url))
            return ContentNegotiation.Write(
                new ApiError("The 'url' field is required."), mediaType, StatusCodes.Status400BadRequest);

        if (!Uri.TryCreate(body.Url, UriKind.Absolute, out _))
            return ContentNegotiation.Write(
                new ApiError("The 'url' field must be a valid absolute URL."), mediaType, StatusCodes.Status400BadRequest);

        var owner = await userRepository.GetFirstAsync();
        if (owner is null)
            return ContentNegotiation.Write(
                new ApiError("No user is available to own the link."), mediaType, StatusCodes.Status500InternalServerError);

        var created = await linkService.CreateLink(body.Url, owner.Id);
        return ContentNegotiation.Write(created, mediaType, StatusCodes.Status201Created);
    }

    private static async Task<IResult> GetAllUrlsAsync(HttpRequest request, ILinkService linkService)
    {
        var mediaType = ContentNegotiation.ResolveResponseType(request);
        if (mediaType is null)
            return ContentNegotiation.NotAcceptable();

        var links = await linkService.GetAllLinks();
        return ContentNegotiation.Write(links, mediaType);
    }

    private static async Task<IResult> GetUrlByIdAsync(string id, HttpRequest request, ILinkService linkService)
    {
        var mediaType = ContentNegotiation.ResolveResponseType(request);
        if (mediaType is null)
            return ContentNegotiation.NotAcceptable();

        try
        {
            var link = await linkService.GetLink(id);
            return ContentNegotiation.Write(link, mediaType);
        }
        catch (KeyNotFoundException)
        {
            return ContentNegotiation.Write(
                new ApiError($"No shortened URL found with id '{id}'."), mediaType, StatusCodes.Status404NotFound);
        }
    }

    private static async Task<IResult> DeleteUrlAsync(string id, HttpRequest request, ILinkService linkService)
    {
        var mediaType = ContentNegotiation.ResolveResponseType(request);
        if (mediaType is null)
            return ContentNegotiation.NotAcceptable();

        try
        {
            await linkService.DeleteLink(id);
            return Results.NoContent();
        }
        catch (KeyNotFoundException)
        {
            return ContentNegotiation.Write(
                new ApiError($"No shortened URL found with id '{id}'."), mediaType, StatusCodes.Status404NotFound);
        }
    }

    private static async Task<IResult> GetStatsAsync(HttpRequest request, ILinkService linkService)
    {
        var mediaType = ContentNegotiation.ResolveResponseType(request);
        if (mediaType is null)
            return ContentNegotiation.NotAcceptable();

        var stats = await linkService.GetStats();
        return ContentNegotiation.Write(stats, mediaType);
    }
}
