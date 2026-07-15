using System.Xml.Serialization;

namespace Shortly.Application.DTOs;

/// <summary>
/// Aggregated usage statistics returned by GET /api/stats.
/// </summary>
[XmlRoot("Stats")]
public class StatsResponse
{
    [XmlElement("TotalUrls")]
    public int TotalUrls { get; set; }

    [XmlElement("TotalClicks")]
    public int TotalClicks { get; set; }

    [XmlElement("AverageClicksPerUrl")]
    public double AverageClicksPerUrl { get; set; }

    [XmlArray("TopLinks")]
    [XmlArrayItem("Link")]
    public List<LinkResponse> TopLinks { get; set; } = new();
}
