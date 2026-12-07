using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record StepAdditionalInfo
{
    /// <summary>
    /// The YARN application IDs associated with the step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceManagerApplicationIds")]
    public IReadOnlyList<string>? ResourceManagerApplicationIds { get; init; }

    /// <summary>
    /// The address of the YARN resource manager that processed the step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceManager")]
    public string? ResourceManager { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StepAdditionalInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceManagerApplicationIds.ValueEquals(other.ResourceManagerApplicationIds)
            && ResourceManager.ValueEquals(other.ResourceManager)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceManagerApplicationIds);
        hash.AddValue(ResourceManager);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
