using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record TerminateJobFlowsInput
{
    /// <summary>
    /// A list of job flows to be shut down.
    /// </summary>
    [JsonPropertyName("JobFlowIds")]
    public required IReadOnlyList<string> JobFlowIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TerminateJobFlowsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobFlowIds.ValueEquals(other.JobFlowIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobFlowIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
