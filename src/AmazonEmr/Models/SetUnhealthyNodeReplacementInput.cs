using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SetUnhealthyNodeReplacementInput
{
    /// <summary>
    /// The list of strings that uniquely identify the clusters for which to turn on unhealthy node replacement. You can get these identifiers by running the RunJobFlow or the DescribeJobFlows operations.
    /// </summary>
    [JsonPropertyName("JobFlowIds")]
    public required IReadOnlyList<string> JobFlowIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether to turn on or turn off graceful unhealthy node replacement.
    /// </summary>
    [JsonPropertyName("UnhealthyNodeReplacement")]
    public required bool UnhealthyNodeReplacement { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SetUnhealthyNodeReplacementInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobFlowIds.ValueEquals(other.JobFlowIds)
            && UnhealthyNodeReplacement.ValueEquals(other.UnhealthyNodeReplacement)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobFlowIds);
        hash.AddValue(UnhealthyNodeReplacement);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
