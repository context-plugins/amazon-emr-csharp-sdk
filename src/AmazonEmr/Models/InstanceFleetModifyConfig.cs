using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record InstanceFleetModifyConfig
{
    /// <summary>
    /// A unique identifier for the instance fleet.
    /// </summary>
    [JsonPropertyName("InstanceFleetId")]
    public required string InstanceFleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The target capacity of On-Demand units for the instance fleet. For more information see InstanceFleetConfig$TargetOnDemandCapacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetOnDemandCapacity")]
    public int? TargetOnDemandCapacity { get; init; }

    /// <summary>
    /// The target capacity of Spot units for the instance fleet. For more information, see InstanceFleetConfig$TargetSpotCapacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetSpotCapacity")]
    public int? TargetSpotCapacity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResizeSpecifications")]
    public InstanceFleetResizingSpecifications? ResizeSpecifications { get; init; }

    /// <summary>
    /// An array of InstanceTypeConfig objects that specify how Amazon EMR provisions Amazon EC2 instances when it fulfills On-Demand and Spot capacities. For more information, see InstanceTypeConfig.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypeConfigs")]
    public IReadOnlyList<InstanceTypeConfig>? InstanceTypeConfigs { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public string? Context { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceFleetModifyConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceFleetId.ValueEquals(other.InstanceFleetId)
            && TargetOnDemandCapacity.ValueEquals(other.TargetOnDemandCapacity)
            && TargetSpotCapacity.ValueEquals(other.TargetSpotCapacity)
            && ResizeSpecifications.ValueEquals(other.ResizeSpecifications)
            && InstanceTypeConfigs.ValueEquals(other.InstanceTypeConfigs)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceFleetId);
        hash.AddValue(TargetOnDemandCapacity);
        hash.AddValue(TargetSpotCapacity);
        hash.AddValue(ResizeSpecifications);
        hash.AddValue(InstanceTypeConfigs);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
