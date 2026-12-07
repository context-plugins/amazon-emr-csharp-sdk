using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record InitialCapacityConfig
{
    /// <summary>
    /// The number of workers in the initial capacity configuration.
    /// </summary>
    [JsonPropertyName("workerCount")]
    public required int WorkerCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerConfiguration")]
    public WorkerResourceConfig? WorkerConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
