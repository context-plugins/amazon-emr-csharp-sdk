using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SimplifiedApplication
{
    /// <summary>
    /// The returned release label application name. For example, hadoop.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The returned release label application version. For example, 3.2.1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
