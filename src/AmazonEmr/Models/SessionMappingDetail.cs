using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record SessionMappingDetail
{
    /// <summary>
    /// The ID of the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StudioId")]
    public string? StudioId { get; init; }

    /// <summary>
    /// The globally unique identifier (GUID) of the user or group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityId")]
    public string? IdentityId { get; init; }

    /// <summary>
    /// The name of the user or group. For more information, see UserName and DisplayName in the IAM Identity Center Identity Store API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityName")]
    public string? IdentityName { get; init; }

    /// <summary>
    /// Specifies whether the identity mapped to the Amazon EMR Studio is a user or a group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityType")]
    public IdentityTypeVariantWafdqc? IdentityType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the session policy associated with the user or group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionPolicyArn")]
    public string? SessionPolicyArn { get; init; }

    /// <summary>
    /// The time the session mapping was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The time the session mapping was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
