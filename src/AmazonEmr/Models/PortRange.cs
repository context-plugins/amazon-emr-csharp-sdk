using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record PortRange
{
    /// <summary>
    /// The smallest port number in a specified range of port numbers.
    /// </summary>
    [JsonPropertyName("MinRange")]
    public required int MinRange { get; init; }

    /// <summary>
    /// The smallest port number in a specified range of port numbers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRange")]
    public int? MaxRange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
