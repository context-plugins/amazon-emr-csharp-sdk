using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SetVisibleToAllUsersInput
{
    /// <summary>
    /// The unique identifier of the job flow (cluster).
    /// </summary>
    [JsonPropertyName("JobFlowIds")]
    public required IReadOnlyList<string> JobFlowIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A value of true indicates that an IAM principal in the Amazon Web Services account can perform Amazon EMR actions on the cluster that the IAM policies attached to the principal allow. A value of false indicates that only the IAM principal that created the cluster and the Amazon Web Services root user can perform Amazon EMR actions on the cluster.
    /// </summary>
    [JsonPropertyName("VisibleToAllUsers")]
    public required bool VisibleToAllUsers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SetVisibleToAllUsersInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobFlowIds.ValueEquals(other.JobFlowIds)
            && VisibleToAllUsers.ValueEquals(other.VisibleToAllUsers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobFlowIds);
        hash.AddValue(VisibleToAllUsers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
