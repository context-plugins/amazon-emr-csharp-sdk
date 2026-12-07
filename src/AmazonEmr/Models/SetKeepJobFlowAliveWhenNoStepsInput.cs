using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SetKeepJobFlowAliveWhenNoStepsInput
{
    /// <summary>
    /// A list of strings that uniquely identify the clusters to protect. This identifier is returned by RunJobFlow and can also be obtained from DescribeJobFlows.
    /// </summary>
    [JsonPropertyName("JobFlowIds")]
    public required IReadOnlyList<string> JobFlowIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A Boolean that indicates whether to terminate the cluster after all steps are executed.
    /// </summary>
    [JsonPropertyName("KeepJobFlowAliveWhenNoSteps")]
    public required bool KeepJobFlowAliveWhenNoSteps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SetKeepJobFlowAliveWhenNoStepsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobFlowIds.ValueEquals(other.JobFlowIds)
            && KeepJobFlowAliveWhenNoSteps.ValueEquals(other.KeepJobFlowAliveWhenNoSteps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobFlowIds);
        hash.AddValue(KeepJobFlowAliveWhenNoSteps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
