using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record JobRunAttemptSummary
{
    /// <summary>
    /// The ID of the application the job is running on.
    /// </summary>
    [JsonPropertyName("applicationId")]
    public required string ApplicationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the job run attempt.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the job run attempt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The mode of the job run attempt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public string? Mode { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the job run.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user who created the job run.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time of when the job run was created.
    /// </summary>
    [JsonPropertyName("jobCreatedAt")]
    public required DateTimeOffset JobCreatedAt { get; init; }

    /// <summary>
    /// The date and time when the job run attempt was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The date and time of when the job run attempt was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the execution role of the job run..
    /// </summary>
    [JsonPropertyName("executionRole")]
    public required string ExecutionRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state of the job run attempt.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state details of the job run attempt.
    /// </summary>
    [JsonPropertyName("stateDetails")]
    public required string StateDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EMR release label of the job run attempt.
    /// </summary>
    [JsonPropertyName("releaseLabel")]
    public required string ReleaseLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the job run, such as Spark or Hive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The attempt number of the job run execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attempt")]
    public int? Attempt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
