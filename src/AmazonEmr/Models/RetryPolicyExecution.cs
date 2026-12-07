using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record RetryPolicyExecution
{
    /// <summary>
    /// The current number of attempts made on the driver of the job.
    /// </summary>
    [JsonPropertyName("currentAttemptCount")]
    public required int CurrentAttemptCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
