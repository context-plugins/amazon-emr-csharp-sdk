using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record InstanceFleetConfig
{
    /// <summary>
    /// The friendly name of the instance fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The node type that the instance fleet hosts. Valid values are MASTER, CORE, and TASK.
    /// </summary>
    [JsonPropertyName("InstanceFleetType")]
    public required InstanceFleetType InstanceFleetType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The target capacity of On-Demand units for the instance fleet, which determines how many On-Demand Instances to provision. When the instance fleet launches, Amazon EMR tries to provision On-Demand Instances as specified by InstanceTypeConfig. Each instance configuration has a specified WeightedCapacity. When an On-Demand Instance is provisioned, the WeightedCapacity units count toward the target capacity. Amazon EMR provisions instances until the target capacity is totally fulfilled, even if this results in an overage. For example, if there are 2 units remaining to fulfill capacity, and Amazon
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetOnDemandCapacity")]
    public int? TargetOnDemandCapacity { get; init; }

    /// <summary>
    /// The target capacity of Spot units for the instance fleet, which determines how many Spot Instances to provision. When the instance fleet launches, Amazon EMR tries to provision Spot Instances as specified by InstanceTypeConfig. Each instance configuration has a specified WeightedCapacity. When a Spot Instance is provisioned, the WeightedCapacity units count toward the target capacity. Amazon EMR provisions instances until the target capacity is totally fulfilled, even if this results in an overage. For example, if there are 2 units remaining to fulfill capacity, and Amazon EMR can only provisi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetSpotCapacity")]
    public int? TargetSpotCapacity { get; init; }

    /// <summary>
    /// The instance type configurations that define the Amazon EC2 instances in the instance fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypeConfigs")]
    public IReadOnlyList<InstanceTypeConfig>? InstanceTypeConfigs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchSpecifications")]
    public InstanceFleetProvisioningSpecifications? LaunchSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResizeSpecifications")]
    public InstanceFleetResizingSpecifications? ResizeSpecifications { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public string? Context { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceFleetConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && InstanceFleetType.ValueEquals(other.InstanceFleetType)
            && TargetOnDemandCapacity.ValueEquals(other.TargetOnDemandCapacity)
            && TargetSpotCapacity.ValueEquals(other.TargetSpotCapacity)
            && InstanceTypeConfigs.ValueEquals(other.InstanceTypeConfigs)
            && LaunchSpecifications.ValueEquals(other.LaunchSpecifications)
            && ResizeSpecifications.ValueEquals(other.ResizeSpecifications)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(InstanceFleetType);
        hash.AddValue(TargetOnDemandCapacity);
        hash.AddValue(TargetSpotCapacity);
        hash.AddValue(InstanceTypeConfigs);
        hash.AddValue(LaunchSpecifications);
        hash.AddValue(ResizeSpecifications);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
