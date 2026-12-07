using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record DescribeJobFlowsInput
{
    /// <summary>
    /// Return only job flows created after this date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAfter")]
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// Return only job flows created before this date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBefore")]
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>
    /// Return only job flows whose job flow ID is contained in this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobFlowIds")]
    public IReadOnlyList<string>? JobFlowIds { get; init; }

    /// <summary>
    /// Return only job flows whose state is contained in this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobFlowStates")]
    public IReadOnlyList<JobFlowState>? JobFlowStates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeJobFlowsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreatedAfter.ValueEquals(other.CreatedAfter)
            && CreatedBefore.ValueEquals(other.CreatedBefore)
            && JobFlowIds.ValueEquals(other.JobFlowIds)
            && JobFlowStates.ValueEquals(other.JobFlowStates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreatedAfter);
        hash.AddValue(CreatedBefore);
        hash.AddValue(JobFlowIds);
        hash.AddValue(JobFlowStates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
