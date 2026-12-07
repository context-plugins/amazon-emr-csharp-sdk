using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record CreatePersistentAppUiInput
{
    /// <summary>
    /// The unique Amazon Resource Name (ARN) of the target resource.
    /// </summary>
    [JsonPropertyName("TargetResourceArn")]
    public required string TargetResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EMRContainersConfig")]
    public EmrContainersConfig? EmrContainersConfig { get; init; }

    /// <summary>
    /// Tags for the persistent application user interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The cross reference for the persistent application user interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XReferer")]
    public string? XReferer { get; init; }

    /// <summary>
    /// The profiler type for the persistent application user interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfilerType")]
    public ProfilerType? ProfilerType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatePersistentAppUiInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetResourceArn.ValueEquals(other.TargetResourceArn)
            && EmrContainersConfig.ValueEquals(other.EmrContainersConfig)
            && Tags.ValueEquals(other.Tags)
            && XReferer.ValueEquals(other.XReferer)
            && ProfilerType.ValueEquals(other.ProfilerType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetResourceArn);
        hash.AddValue(EmrContainersConfig);
        hash.AddValue(Tags);
        hash.AddValue(XReferer);
        hash.AddValue(ProfilerType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
