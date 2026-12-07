using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record PersistentAppUiAmazonEmrOperationsApi
{
    /// <summary>
    /// The identifier for the persistent application user interface object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistentAppUIId")]
    public string? PersistentAppUiId { get; init; }

    /// <summary>
    /// The type list for the persistent application user interface object. Valid values include SHS, YTS, or TEZ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistentAppUITypeList")]
    public IReadOnlyList<PersistentAppUiTypeList>? PersistentAppUiTypeList { get; init; }

    /// <summary>
    /// The status for the persistent application user interface object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistentAppUIStatus")]
    public string? PersistentAppUiStatus { get; init; }

    /// <summary>
    /// The author ID for the persistent application user interface object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorId")]
    public string? AuthorId { get; init; }

    /// <summary>
    /// The creation date and time for the persistent application user interface object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The date and time the persistent application user interface object was last changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The reason the persistent application user interface object was last changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastStateChangeReason")]
    public string? LastStateChangeReason { get; init; }

    /// <summary>
    /// A collection of tags for the persistent application user interface object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PersistentAppUiAmazonEmrOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PersistentAppUiId.ValueEquals(other.PersistentAppUiId)
            && PersistentAppUiTypeList.ValueEquals(other.PersistentAppUiTypeList)
            && PersistentAppUiStatus.ValueEquals(other.PersistentAppUiStatus)
            && AuthorId.ValueEquals(other.AuthorId)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastStateChangeReason.ValueEquals(other.LastStateChangeReason)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PersistentAppUiId);
        hash.AddValue(PersistentAppUiTypeList);
        hash.AddValue(PersistentAppUiStatus);
        hash.AddValue(AuthorId);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastStateChangeReason);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
