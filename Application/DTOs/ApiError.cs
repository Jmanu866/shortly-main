using System.Xml.Serialization;

namespace Shortly.Application.DTOs;

/// <summary>
/// Standard error payload returned by the REST API for 4xx/5xx responses,
/// serialized as either JSON or XML depending on the request's Accept header.
/// </summary>
[XmlRoot("Error")]
public class ApiError
{
    [XmlElement("Message")]
    public string Message { get; set; } = string.Empty;

    public ApiError()
    {
    }

    public ApiError(string message)
    {
        Message = message;
    }
}
