using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ModifyInstanceGroupsInput
{
    /// <summary>
    /// The ID of the cluster to which the instance group belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterId")]
    public string? ClusterId { get; init; }

    /// <summary>
    /// Instance groups to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroups")]
    public IReadOnlyList<InstanceGroupModifyConfig>? InstanceGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyInstanceGroupsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && InstanceGroups.ValueEquals(other.InstanceGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterId);
        hash.AddValue(InstanceGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
