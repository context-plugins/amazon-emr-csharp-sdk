using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ListStepsOutput
{
    /// <summary>
    /// The filtered list of steps for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Steps")]
    public IReadOnlyList<StepSummary>? Steps { get; init; }

    /// <summary>
    /// The maximum number of steps that a single ListSteps action returns is 50. To return a longer list of steps, use multiple ListSteps actions along with the Marker parameter, which is a pagination token that indicates the next set of results to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListStepsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Steps.ValueEquals(other.Steps)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Steps);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
