using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record RetryPolicyModel
{
    /// <summary>
    /// Maximum number of attempts for the job run. This parameter is only applicable for BATCH mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAttempts")]
    public int? MaxAttempts { get; init; }

    /// <summary>
    /// Maximum number of failed attempts per hour. This [arameter is only applicable for STREAMING mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxFailedAttemptsPerHour")]
    public int? MaxFailedAttemptsPerHour { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
