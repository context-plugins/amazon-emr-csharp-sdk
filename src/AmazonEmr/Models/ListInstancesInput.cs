using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record ListInstancesInput
{
    /// <summary>
    /// The identifier of the cluster for which to list the instances.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the instance group for which to list the instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroupId")]
    public string? InstanceGroupId { get; init; }

    /// <summary>
    /// The type of instance group for which to list the instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroupTypes")]
    public IReadOnlyList<InstanceGroupTypeAmazonEmrOperationsApi>? InstanceGroupTypes { get; init; }

    /// <summary>
    /// The unique identifier of the instance fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFleetId")]
    public string? InstanceFleetId { get; init; }

    /// <summary>
    /// The node type of the instance fleet. For example MASTER, CORE, or TASK.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFleetType")]
    public InstanceFleetTypeListInstancesInput? InstanceFleetType { get; init; }

    /// <summary>
    /// A list of instance states that will filter the instances returned with this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceStates")]
    public IReadOnlyList<InstanceState>? InstanceStates { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListInstancesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && InstanceGroupId.ValueEquals(other.InstanceGroupId)
            && InstanceGroupTypes.ValueEquals(other.InstanceGroupTypes)
            && InstanceFleetId.ValueEquals(other.InstanceFleetId)
            && InstanceFleetType.ValueEquals(other.InstanceFleetType)
            && InstanceStates.ValueEquals(other.InstanceStates)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterId);
        hash.AddValue(InstanceGroupId);
        hash.AddValue(InstanceGroupTypes);
        hash.AddValue(InstanceFleetId);
        hash.AddValue(InstanceFleetType);
        hash.AddValue(InstanceStates);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
