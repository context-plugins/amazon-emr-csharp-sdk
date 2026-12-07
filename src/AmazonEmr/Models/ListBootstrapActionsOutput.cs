using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ListBootstrapActionsOutput
{
    /// <summary>
    /// The bootstrap actions associated with the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapActions")]
    public IReadOnlyList<Command>? BootstrapActions { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListBootstrapActionsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BootstrapActions.ValueEquals(other.BootstrapActions)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BootstrapActions);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
