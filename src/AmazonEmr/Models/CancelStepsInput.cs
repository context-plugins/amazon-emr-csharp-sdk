using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record CancelStepsInput
{
    /// <summary>
    /// The ClusterID for the specified steps that will be canceled. Use RunJobFlow and ListClusters to get ClusterIDs.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of StepIDs to cancel. Use ListSteps to get steps and their states for the specified cluster.
    /// </summary>
    [JsonPropertyName("StepIds")]
    public required IReadOnlyList<string> StepIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The option to choose to cancel RUNNING steps. By default, the value is SEND_INTERRUPT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepCancellationOption")]
    public StepCancellationOption? StepCancellationOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CancelStepsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && StepIds.ValueEquals(other.StepIds)
            && StepCancellationOption.ValueEquals(other.StepCancellationOption)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterId);
        hash.AddValue(StepIds);
        hash.AddValue(StepCancellationOption);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
