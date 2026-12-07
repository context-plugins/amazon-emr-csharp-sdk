using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EbsConfiguration
{
    /// <summary>
    /// An array of Amazon EBS volume specifications attached to a cluster instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsBlockDeviceConfigs")]
    public IReadOnlyList<EbsBlockDeviceConfig>? EbsBlockDeviceConfigs { get; init; }

    /// <summary>
    /// Indicates whether an Amazon EBS volume is EBS-optimized. The default is false. You should explicitly set this value to true to enable the Amazon EBS-optimized setting for an EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EbsConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EbsBlockDeviceConfigs.ValueEquals(other.EbsBlockDeviceConfigs)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EbsBlockDeviceConfigs);
        hash.AddValue(EbsOptimized);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
