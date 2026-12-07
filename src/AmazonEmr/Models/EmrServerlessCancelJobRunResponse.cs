using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EmrServerlessCancelJobRunResponse
{
    /// <summary>
    /// The output contains the application ID on which the job run is cancelled.
    /// </summary>
    [JsonPropertyName("applicationId")]
    public required string ApplicationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The output contains the ID of the cancelled job run.
    /// </summary>
    [JsonPropertyName("jobRunId")]
    public required string JobRunId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
