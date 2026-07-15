using System.Xml.Serialization;
using Shortly.Domain.Entities;

namespace Shortly.Application.DTOs;

[XmlRoot("Link")]
public class LinkResponse
{
    [XmlElement("Id")]
    public long Id { get; init; }

    [XmlElement("Url")]
    public string Url { get; init; } = null!;

    [XmlElement("ShortUrl")]
    public string ShortUrl { get; init; } = null!;

    [XmlElement("Clicks")]
    public int Clicks { get; init; }
    public static LinkResponse From(Link link) => new()
    {
        Id = link.Id,
        Url = link.Url,
        ShortUrl = link.ShortUrl,
        Clicks = link.Clicks
    };
}
