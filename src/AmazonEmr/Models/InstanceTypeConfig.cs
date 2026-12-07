using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record InstanceTypeConfig
{
    /// <summary>
    /// An Amazon EC2 instance type, such as m3.xlarge.
    /// </summary>
    [JsonPropertyName("InstanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of units that a provisioned instance of this type provides toward fulfilling the target capacities defined in InstanceFleetConfig. This value is 1 for a master instance fleet, and must be 1 or greater for core and task instance fleets. Defaults to 1 if not specified.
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
    /// The bid price, as a percentage of On-Demand price, for each Amazon EC2 Spot Instance as defined by InstanceType. Expressed as a number (for example, 20 specifies 20%). If neither BidPrice nor BidPriceAsPercentageOfOnDemandPrice is provided, BidPriceAsPercentageOfOnDemandPrice defaults to 100%.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BidPriceAsPercentageOfOnDemandPrice")]
    public double? BidPriceAsPercentageOfOnDemandPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsConfiguration")]
    public EbsConfiguration? EbsConfiguration { get; init; }

    /// <summary>
    /// A configuration classification that applies when provisioning cluster instances, which can include configurations for applications and software that run on the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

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

    public virtual bool Equals(InstanceTypeConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceType.ValueEquals(other.InstanceType)
            && WeightedCapacity.ValueEquals(other.WeightedCapacity)
            && BidPrice.ValueEquals(other.BidPrice)
            && BidPriceAsPercentageOfOnDemandPrice.ValueEquals(other.BidPriceAsPercentageOfOnDemandPrice)
            && EbsConfiguration.ValueEquals(other.EbsConfiguration)
            && Configurations.ValueEquals(other.Configurations)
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
        hash.AddValue(EbsConfiguration);
        hash.AddValue(Configurations);
        hash.AddValue(CustomAmiId);
        hash.AddValue(Priority);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
