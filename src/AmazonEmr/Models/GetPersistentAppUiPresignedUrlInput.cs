using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record GetPersistentAppUiPresignedUrlInput
{
    /// <summary>
    /// The persistent application user interface ID associated with the presigned URL.
    /// </summary>
    [JsonPropertyName("PersistentAppUIId")]
    public required string PersistentAppUiId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The persistent application user interface type associated with the presigned URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistentAppUIType")]
    public PersistentAppUiType? PersistentAppUiType { get; init; }

    /// <summary>
    /// The application ID associated with the presigned URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationId")]
    public string? ApplicationId { get; init; }

    /// <summary>
    /// A boolean that represents if the caller is an authentication proxy call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthProxyCall")]
    public bool? AuthProxyCall { get; init; }

    /// <summary>
    /// The execution role ARN associated with the presigned URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
