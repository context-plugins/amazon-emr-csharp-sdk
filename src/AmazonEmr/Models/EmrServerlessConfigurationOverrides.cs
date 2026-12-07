using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EmrServerlessConfigurationOverrides
{
    /// <summary>
    /// The override configurations for the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationConfiguration")]
    public IReadOnlyList<EmrServerlessConfiguration>? ApplicationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitoringConfiguration")]
    public EmrServerlessMonitoringConfiguration? MonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("diskEncryptionConfiguration")]
    public DiskEncryptionConfiguration? DiskEncryptionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EmrServerlessConfigurationOverrides? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationConfiguration.ValueEquals(other.ApplicationConfiguration)
            && MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && DiskEncryptionConfiguration.ValueEquals(other.DiskEncryptionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationConfiguration);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(DiskEncryptionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
