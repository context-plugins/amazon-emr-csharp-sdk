using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record AddInstanceGroupsOutput
{
    /// <summary>
    /// The job flow ID in which the instance groups are added.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobFlowId")]
    public string? JobFlowId { get; init; }

    /// <summary>
    /// Instance group IDs of the newly created instance groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroupIds")]
    public IReadOnlyList<string>? InstanceGroupIds { get; init; }

    /// <summary>
    /// The Amazon Resource Name of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddInstanceGroupsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobFlowId.ValueEquals(other.JobFlowId)
            && InstanceGroupIds.ValueEquals(other.InstanceGroupIds)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobFlowId);
        hash.AddValue(InstanceGroupIds);
        hash.AddValue(ClusterArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
