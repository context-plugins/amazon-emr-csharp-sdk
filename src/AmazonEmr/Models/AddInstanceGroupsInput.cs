using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record AddInstanceGroupsInput
{
    /// <summary>
    /// Instance groups to add.
    /// </summary>
    [JsonPropertyName("InstanceGroups")]
    public required IReadOnlyList<InstanceGroupConfig> InstanceGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Job flow in which to add the instance groups.
    /// </summary>
    [JsonPropertyName("JobFlowId")]
    public required string JobFlowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddInstanceGroupsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceGroups.ValueEquals(other.InstanceGroups)
            && JobFlowId.ValueEquals(other.JobFlowId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceGroups);
        hash.AddValue(JobFlowId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
