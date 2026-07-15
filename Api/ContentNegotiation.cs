using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Shortly.Api;

/// <summary>
/// Implements HTTP content negotiation for the Shortly REST API.
/// Response format is chosen from the request's <c>Accept</c> header; request bodies are
/// parsed according to the <c>Content-Type</c> header. Only JSON and XML are supported.
/// </summary>
public static class ContentNegotiation
{
    public const string Json = "application/json";
    public const string Xml = "application/xml";

    private static readonly string[] XmlAliases = ["application/xml", "text/xml"];

    /// <summary>
    /// Resolves which format the response should use, based on the request's Accept header.
    /// Returns <c>null</c> when none of the accepted media types are supported (caller should
    /// respond with 406 Not Acceptable).
    /// </summary>
    public static string? ResolveResponseType(HttpRequest request)
    {
        var acceptHeader = request.Headers.Accept.ToString();

        // No Accept header at all -> default to JSON, per the assignment's rules.
        if (string.IsNullOrWhiteSpace(acceptHeader))
            return Json;

        var candidates = acceptHeader
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseAcceptEntry)
            .OrderByDescending(entry => entry.Quality);

        foreach (var (mediaType, _) in candidates)
        {
            if (mediaType is "*/*" or "application/*")
                return Json;

            if (mediaType == Json)
                return Json;

            if (XmlAliases.Contains(mediaType))
                return Xml;
        }

        return null;
    }

    private static (string MediaType, double Quality) ParseAcceptEntry(string entry)
    {
        var parts = entry.Split(';', StringSplitOptions.TrimEntries);
        var mediaType = parts[0].ToLowerInvariant();
        var quality = 1.0;

        foreach (var param in parts.Skip(1))
        {
            if (param.StartsWith("q=", StringComparison.OrdinalIgnoreCase) &&
                double.TryParse(param.AsSpan(2), NumberStyles.Float, CultureInfo.InvariantCulture, out var q))
            {
                quality = q;
            }
        }

        return (mediaType, quality);
    }

    /// <summary>Builds the 406 Not Acceptable response used when no supported format is requested.</summary>
    public static IResult NotAcceptable() => Results.Text(
        "Not Acceptable: this API only supports 'application/json' and 'application/xml'.",
        "text/plain",
        Encoding.UTF8,
        StatusCodes.Status406NotAcceptable);

    /// <summary>Serializes <paramref name="data"/> as JSON or XML depending on <paramref name="mediaType"/>.</summary>
    public static IResult Write<T>(T data, string mediaType, int statusCode = StatusCodes.Status200OK) =>
        mediaType == Xml
            ? Results.Content(SerializeXml(data), "application/xml", Encoding.UTF8, statusCode)
            : Results.Json(data, statusCode: statusCode);

    /// <summary>Reads and deserializes the request body as JSON or XML depending on the Content-Type header.</summary>
    public static async Task<T?> ReadBodyAsync<T>(HttpRequest request)
    {
        var contentType = request.ContentType?.Split(';')[0].Trim().ToLowerInvariant();

        using var buffer = new MemoryStream();
        await request.Body.CopyToAsync(buffer);
        buffer.Position = 0;

        if (contentType is not null && XmlAliases.Contains(contentType))
        {
            var serializer = new XmlSerializer(typeof(T));
            return (T?)serializer.Deserialize(buffer);
        }

        // Defaults to JSON for "application/json" or any unspecified/unknown Content-Type,
        // parsed directly so a missing Content-Type header doesn't get rejected.
        if (buffer.Length == 0)
            return default;

        return await System.Text.Json.JsonSerializer.DeserializeAsync<T>(buffer,
            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    private static string SerializeXml<T>(T data)
    {
        var serializer = new XmlSerializer(typeof(T));
        using var stringWriter = new Utf8StringWriter();
        using var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true });
        serializer.Serialize(xmlWriter, data);
        return stringWriter.ToString();
    }

    private sealed class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}
