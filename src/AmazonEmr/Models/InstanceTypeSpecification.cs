using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record InstanceTypeSpecification
{
    /// <summary>
    /// The Amazon EC2 instance type, for example m3.xlarge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The number of units that a provisioned instance of this type provides toward fulfilling the target capacities defined in InstanceFleetConfig. Capacity values represent performance characteristics such as vCPUs, memory, or I/O. If not specified, the default value is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WeightedCapacity")]
    public int? WeightedCapacity { get; init; }

    /// <summary>
    /// The bid price for each Amazon EC2 Spot Instance type as defined by InstanceType. Expressed in USD. If neither BidPrice nor BidPriceAsPercentageOfOnDemandPrice is provided, BidPriceAsPercentageOfOnDemandPrice defaults to 100%.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BidPrice")]
    public string? BidPrice { get; init; }

    /// <summary>
    /// The bid price, as a percentage of On-Demand price, for each Amazon EC2 Spot Instance as defined by InstanceType. Expressed as a number (for example, 20 specifies 20%).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BidPriceAsPercentageOfOnDemandPrice")]
    public double? BidPriceAsPercentageOfOnDemandPrice { get; init; }

    /// <summary>
    /// A configuration classification that applies when provisioning cluster instances, which can include configurations for applications and software bundled with Amazon EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    /// <summary>
    /// The configuration of Amazon Elastic Block Store (Amazon EBS) attached to each instance as defined by InstanceType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsBlockDevices")]
    public IReadOnlyList<EbsBlockDevice>? EbsBlockDevices { get; init; }

    /// <summary>
    /// Evaluates to TRUE when the specified InstanceType is EBS-optimized.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    /// <summary>
    /// The custom AMI ID to use for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomAmiId")]
    public string? CustomAmiId { get; init; }

    /// <summary>
    /// The priority at which Amazon EMR launches the Amazon EC2 instances with this instance type. Priority starts at 0, which is the highest priority. Amazon EMR considers the highest priority first.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public double? Priority { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceTypeSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceType.ValueEquals(other.InstanceType)
            && WeightedCapacity.ValueEquals(other.WeightedCapacity)
            && BidPrice.ValueEquals(other.BidPrice)
            && BidPriceAsPercentageOfOnDemandPrice.ValueEquals(other.BidPriceAsPercentageOfOnDemandPrice)
            && Configurations.ValueEquals(other.Configurations)
            && EbsBlockDevices.ValueEquals(other.EbsBlockDevices)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && CustomAmiId.ValueEquals(other.CustomAmiId)
            && Priority.ValueEquals(other.Priority)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceType);
        hash.AddValue(WeightedCapacity);
        hash.AddValue(BidPrice);
        hash.AddValue(BidPriceAsPercentageOfOnDemandPrice);
        hash.AddValue(Configurations);
        hash.AddValue(EbsBlockDevices);
        hash.AddValue(EbsOptimized);
        hash.AddValue(CustomAmiId);
        hash.AddValue(Priority);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
