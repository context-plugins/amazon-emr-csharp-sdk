using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SetTerminationProtectionInput
{
    /// <summary>
    /// A list of strings that uniquely identify the clusters to protect. This identifier is returned by RunJobFlow and can also be obtained from DescribeJobFlows .
    /// </summary>
    [JsonPropertyName("JobFlowIds")]
    public required IReadOnlyList<string> JobFlowIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A Boolean that indicates whether to protect the cluster and prevent the Amazon EC2 instances in the cluster from shutting down due to API calls, user intervention, or job-flow error.
    /// </summary>
    [JsonPropertyName("TerminationProtected")]
    public required bool TerminationProtected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SetTerminationProtectionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobFlowIds.ValueEquals(other.JobFlowIds)
            && TerminationProtected.ValueEquals(other.TerminationProtected)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobFlowIds);
        hash.AddValue(TerminationProtected);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
