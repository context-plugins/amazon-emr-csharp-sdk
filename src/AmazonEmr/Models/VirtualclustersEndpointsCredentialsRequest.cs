using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record VirtualclustersEndpointsCredentialsRequest
{
    /// <summary>
    /// The IAM Execution Role ARN that will be used by the job run.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of the token requested. Currently supported and default value of this field is “TOKEN.”
    /// </summary>
    [JsonPropertyName("credentialType")]
    public required string CredentialType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Duration in seconds for which the session token is valid. The default duration is 15 minutes and the maximum is 12 hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("durationInSeconds")]
    public int? DurationInSeconds { get; init; }

    /// <summary>
    /// String identifier used to separate sections of the execution logs uploaded to S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logContext")]
    public string? LogContext { get; init; }

    /// <summary>
    /// The client idempotency token of the job run request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
