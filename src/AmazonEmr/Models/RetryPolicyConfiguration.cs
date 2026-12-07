using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record RetryPolicyConfiguration
{
    /// <summary>
    /// The maximum number of attempts on the job's driver.
    /// </summary>
    [JsonPropertyName("maxAttempts")]
    public required int MaxAttempts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
