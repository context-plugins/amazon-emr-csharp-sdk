using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record InstanceFleet
{
    /// <summary>
    /// The unique identifier of the instance fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// A friendly name for the instance fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public InstanceFleetStatus? Status { get; init; }

    /// <summary>
    /// The node type that the instance fleet hosts. Valid values are MASTER, CORE, or TASK.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFleetType")]
    public InstanceFleetTypeInstanceFleet? InstanceFleetType { get; init; }

    /// <summary>
    /// The target capacity of On-Demand units for the instance fleet, which determines how many On-Demand Instances to provision. When the instance fleet launches, Amazon EMR tries to provision On-Demand Instances as specified by InstanceTypeConfig. Each instance configuration has a specified WeightedCapacity. When an On-Demand Instance is provisioned, the WeightedCapacity units count toward the target capacity. Amazon EMR provisions instances until the target capacity is totally fulfilled, even if this results in an overage. For example, if there are 2 units remaining to fulfill capacity, and Amazon
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetOnDemandCapacity")]
    public int? TargetOnDemandCapacity { get; init; }

    /// <summary>
    /// The target capacity of Spot units for the instance fleet, which determines how many Spot Instances to provision. When the instance fleet launches, Amazon EMR tries to provision Spot Instances as specified by InstanceTypeConfig. Each instance configuration has a specified WeightedCapacity. When a Spot instance is provisioned, the WeightedCapacity units count toward the target capacity. Amazon EMR provisions instances until the target capacity is totally fulfilled, even if this results in an overage. For example, if there are 2 units remaining to fulfill capacity, and Amazon EMR can only provisi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetSpotCapacity")]
    public int? TargetSpotCapacity { get; init; }

    /// <summary>
    /// The number of On-Demand units that have been provisioned for the instance fleet to fulfill TargetOnDemandCapacity. This provisioned capacity might be less than or greater than TargetOnDemandCapacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedOnDemandCapacity")]
    public int? ProvisionedOnDemandCapacity { get; init; }

    /// <summary>
    /// The number of Spot units that have been provisioned for this instance fleet to fulfill TargetSpotCapacity. This provisioned capacity might be less than or greater than TargetSpotCapacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedSpotCapacity")]
    public int? ProvisionedSpotCapacity { get; init; }

    /// <summary>
    /// An array of specifications for the instance types that comprise an instance fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypeSpecifications")]
    public IReadOnlyList<InstanceTypeSpecification>? InstanceTypeSpecifications { get; init; }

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

    public virtual bool Equals(InstanceFleet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && InstanceFleetType.ValueEquals(other.InstanceFleetType)
            && TargetOnDemandCapacity.ValueEquals(other.TargetOnDemandCapacity)
            && TargetSpotCapacity.ValueEquals(other.TargetSpotCapacity)
            && ProvisionedOnDemandCapacity.ValueEquals(other.ProvisionedOnDemandCapacity)
            && ProvisionedSpotCapacity.ValueEquals(other.ProvisionedSpotCapacity)
            && InstanceTypeSpecifications.ValueEquals(other.InstanceTypeSpecifications)
            && LaunchSpecifications.ValueEquals(other.LaunchSpecifications)
            && ResizeSpecifications.ValueEquals(other.ResizeSpecifications)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(InstanceFleetType);
        hash.AddValue(TargetOnDemandCapacity);
        hash.AddValue(TargetSpotCapacity);
        hash.AddValue(ProvisionedOnDemandCapacity);
        hash.AddValue(ProvisionedSpotCapacity);
        hash.AddValue(InstanceTypeSpecifications);
        hash.AddValue(LaunchSpecifications);
        hash.AddValue(ResizeSpecifications);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
