using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SessionConfigurationOverrides
{
    /// <summary>
    /// The runtime configuration for the session. Contains Spark configuration properties specified at session creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeConfiguration")]
    public IReadOnlyList<EmrServerlessConfiguration>? RuntimeConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SessionConfigurationOverrides? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuntimeConfiguration.ValueEquals(other.RuntimeConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuntimeConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
