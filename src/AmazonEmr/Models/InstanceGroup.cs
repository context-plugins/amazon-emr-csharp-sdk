using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record InstanceGroup
{
    /// <summary>
    /// The identifier of the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The marketplace to provision instances for this group. Valid values are ON_DEMAND or SPOT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Market")]
    public MarketInstanceGroup? Market { get; init; }

    /// <summary>
    /// The type of the instance group. Valid values are MASTER, CORE or TASK.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroupType")]
    public InstanceGroupType? InstanceGroupType { get; init; }

    /// <summary>
    /// The bid price for each Amazon EC2 Spot Instance type as defined by InstanceType. Expressed in USD. If neither BidPrice nor BidPriceAsPercentageOfOnDemandPrice is provided, BidPriceAsPercentageOfOnDemandPrice defaults to 100%.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BidPrice")]
    public string? BidPrice { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type for all instances in the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The target number of instances for the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedInstanceCount")]
    public int? RequestedInstanceCount { get; init; }

    /// <summary>
    /// The number of instances currently running in this instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunningInstanceCount")]
    public int? RunningInstanceCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public InstanceGroupStatus? Status { get; init; }

    /// <summary>
    /// Amazon EMR releases 4.x or later. The list of configurations supplied for an Amazon EMR cluster instance group. You can specify a separate configuration for each instance group (master, core, and task).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    /// <summary>
    /// The version number of the requested configuration specification for this instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationsVersion")]
    public int? ConfigurationsVersion { get; init; }

    /// <summary>
    /// A list of configurations that were successfully applied for an instance group last time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastSuccessfullyAppliedConfigurations")]
    public IReadOnlyList<ConfigurationModel>? LastSuccessfullyAppliedConfigurations { get; init; }

    /// <summary>
    /// The version number of a configuration specification that was successfully applied for an instance group last time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastSuccessfullyAppliedConfigurationsVersion")]
    public int? LastSuccessfullyAppliedConfigurationsVersion { get; init; }

    /// <summary>
    /// The EBS block devices that are mapped to this instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsBlockDevices")]
    public IReadOnlyList<EbsBlockDevice>? EbsBlockDevices { get; init; }

    /// <summary>
    /// If the instance group is EBS-optimized. An Amazon EBS-optimized instance uses an optimized configuration stack and provides additional, dedicated capacity for Amazon EBS I/O.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShrinkPolicy")]
    public ShrinkPolicy? ShrinkPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingPolicy")]
    public AutoScalingPolicyDescription? AutoScalingPolicy { get; init; }

    /// <summary>
    /// The custom AMI ID to use for the provisioned instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomAmiId")]
    public string? CustomAmiId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Market.ValueEquals(other.Market)
            && InstanceGroupType.ValueEquals(other.InstanceGroupType)
            && BidPrice.ValueEquals(other.BidPrice)
            && InstanceType.ValueEquals(other.InstanceType)
            && RequestedInstanceCount.ValueEquals(other.RequestedInstanceCount)
            && RunningInstanceCount.ValueEquals(other.RunningInstanceCount)
            && Status.ValueEquals(other.Status)
            && Configurations.ValueEquals(other.Configurations)
            && ConfigurationsVersion.ValueEquals(other.ConfigurationsVersion)
            && LastSuccessfullyAppliedConfigurations.ValueEquals(other.LastSuccessfullyAppliedConfigurations)
            && LastSuccessfullyAppliedConfigurationsVersion.ValueEquals(
                other.LastSuccessfullyAppliedConfigurationsVersion)
            && EbsBlockDevices.ValueEquals(other.EbsBlockDevices)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && ShrinkPolicy.ValueEquals(other.ShrinkPolicy)
            && AutoScalingPolicy.ValueEquals(other.AutoScalingPolicy)
            && CustomAmiId.ValueEquals(other.CustomAmiId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Market);
        hash.AddValue(InstanceGroupType);
        hash.AddValue(BidPrice);
        hash.AddValue(InstanceType);
        hash.AddValue(RequestedInstanceCount);
        hash.AddValue(RunningInstanceCount);
        hash.AddValue(Status);
        hash.AddValue(Configurations);
        hash.AddValue(ConfigurationsVersion);
        hash.AddValue(LastSuccessfullyAppliedConfigurations);
        hash.AddValue(LastSuccessfullyAppliedConfigurationsVersion);
        hash.AddValue(EbsBlockDevices);
        hash.AddValue(EbsOptimized);
        hash.AddValue(ShrinkPolicy);
        hash.AddValue(AutoScalingPolicy);
        hash.AddValue(CustomAmiId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
