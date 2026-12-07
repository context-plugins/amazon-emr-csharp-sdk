using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SchedulerStatus
{
    /// <summary>
    /// The number of job runs currently waiting in the queue (PENDING or SUBMITTED) for the virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentInQueueJobRuns")]
    public int? CurrentInQueueJobRuns { get; init; }

    /// <summary>
    /// The number of job runs currently in the RUNNING state for the virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentConcurrentJobRuns")]
    public int? CurrentConcurrentJobRuns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
