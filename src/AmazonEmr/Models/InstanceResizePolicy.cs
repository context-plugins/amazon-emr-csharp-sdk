using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record InstanceResizePolicy
{
    /// <summary>
    /// Specific list of instances to be terminated when shrinking an instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancesToTerminate")]
    public IReadOnlyList<string>? InstancesToTerminate { get; init; }

    /// <summary>
    /// Specific list of instances to be protected when shrinking an instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancesToProtect")]
    public IReadOnlyList<string>? InstancesToProtect { get; init; }

    /// <summary>
    /// Decommissioning timeout override for the specific list of instances to be terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTerminationTimeout")]
    public int? InstanceTerminationTimeout { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceResizePolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstancesToTerminate.ValueEquals(other.InstancesToTerminate)
            && InstancesToProtect.ValueEquals(other.InstancesToProtect)
            && InstanceTerminationTimeout.ValueEquals(other.InstanceTerminationTimeout)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstancesToTerminate);
        hash.AddValue(InstancesToProtect);
        hash.AddValue(InstanceTerminationTimeout);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
