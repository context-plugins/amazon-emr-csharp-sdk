using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ConfigurationOverrides
{
    /// <summary>
    /// The configurations for the application running by the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationConfiguration")]
    public IReadOnlyList<EmrContainersConfiguration>? ApplicationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitoringConfiguration")]
    public EmrContainersMonitoringConfiguration? MonitoringConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfigurationOverrides? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationConfiguration.ValueEquals(other.ApplicationConfiguration)
            && MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationConfiguration);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
