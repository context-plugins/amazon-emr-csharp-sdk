using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record GetOnClusterAppUiPresignedUrlInput
{
    /// <summary>
    /// The cluster ID associated with the cluster's application user interface presigned URL.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The application UI type associated with the cluster's application user interface presigned URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnClusterAppUIType")]
    public OnClusterAppUiType? OnClusterAppUiType { get; init; }

    /// <summary>
    /// The application ID associated with the cluster's application user interface presigned URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationId")]
    public string? ApplicationId { get; init; }

    /// <summary>
    /// Determines if the user interface presigned URL is for a dry run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The execution role ARN associated with the cluster's application user interface presigned URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
