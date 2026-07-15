using System.Xml.Serialization;

namespace Shortly.Application.DTOs;

/// <summary>
/// Request body for POST /api/urls. Supports both JSON and XML deserialization.
/// </summary>
[XmlRoot("CreateUrlRequest")]
public class CreateUrlRequest
{
    [XmlElement("Url")]
    public string Url { get; set; } = string.Empty;
}
