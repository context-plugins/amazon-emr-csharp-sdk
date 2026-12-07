using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record InstanceGroupConfigAmazonEmrOperationsApi
{
    /// <summary>
    /// Friendly name given to the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Market type of the Amazon EC2 instances used to create a cluster node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Market")]
    public MarketVariantOlrmza? Market { get; init; }

    /// <summary>
    /// The role of the instance group in the cluster.
    /// </summary>
    [JsonPropertyName("InstanceRole")]
    public required InstanceRoleInstanceGroupConfig InstanceRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bid price for each Amazon EC2 Spot Instance type as defined by InstanceType. Expressed in USD. If neither BidPrice nor BidPriceAsPercentageOfOnDemandPrice is provided, BidPriceAsPercentageOfOnDemandPrice defaults to 100%.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BidPrice")]
    public string? BidPrice { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type for all instances in the instance group.
    /// </summary>
    [JsonPropertyName("InstanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Target number of instances for the instance group.
    /// </summary>
    [JsonPropertyName("InstanceCount")]
    public required int InstanceCount { get; init; }

    /// <summary>
    /// Amazon EMR releases 4.x or later. The list of configurations supplied for an Amazon EMR cluster instance group. You can specify a separate configuration for each instance group (master, core, and task).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsConfiguration")]
    public EbsConfiguration? EbsConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingPolicy")]
    public AutoScalingPolicy? AutoScalingPolicy { get; init; }

    /// <summary>
    /// The custom AMI ID to use for the provisioned instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomAmiId")]
    public string? CustomAmiId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceGroupConfigAmazonEmrOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Market.ValueEquals(other.Market)
            && InstanceRole.ValueEquals(other.InstanceRole)
            && BidPrice.ValueEquals(other.BidPrice)
            && InstanceType.ValueEquals(other.InstanceType)
            && InstanceCount.ValueEquals(other.InstanceCount)
            && Configurations.ValueEquals(other.Configurations)
            && EbsConfiguration.ValueEquals(other.EbsConfiguration)
            && AutoScalingPolicy.ValueEquals(other.AutoScalingPolicy)
            && CustomAmiId.ValueEquals(other.CustomAmiId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Market);
        hash.AddValue(InstanceRole);
        hash.AddValue(BidPrice);
        hash.AddValue(InstanceType);
        hash.AddValue(InstanceCount);
        hash.AddValue(Configurations);
        hash.AddValue(EbsConfiguration);
        hash.AddValue(AutoScalingPolicy);
        hash.AddValue(CustomAmiId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
