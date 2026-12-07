using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record InteractiveConfiguration
{
    /// <summary>
    /// Enables you to connect an application to Amazon EMR Studio to run interactive workloads in a notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("studioEnabled")]
    public bool? StudioEnabled { get; init; }

    /// <summary>
    /// Enables an Apache Livy endpoint that you can connect to and run interactive jobs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("livyEndpointEnabled")]
    public bool? LivyEndpointEnabled { get; init; }

    /// <summary>
    /// Enables interactive sessions on the application. When set to true, you can start interactive sessions using the StartSession operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionEnabled")]
    public bool? SessionEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
