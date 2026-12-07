using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record InstanceGroupModifyConfig
{
    /// <summary>
    /// Unique ID of the instance group to modify.
    /// </summary>
    [JsonPropertyName("InstanceGroupId")]
    public required string InstanceGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Target size for the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// The Amazon EC2 InstanceIds to terminate. After you terminate the instances, the instance group will not return to its original requested size.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2InstanceIdsToTerminate")]
    public IReadOnlyList<string>? Ec2InstanceIdsToTerminate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShrinkPolicy")]
    public ShrinkPolicy? ShrinkPolicy { get; init; }

    /// <summary>
    /// Type of reconfiguration requested. Valid values are MERGE and OVERWRITE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReconfigurationType")]
    public ReconfigurationType? ReconfigurationType { get; init; }

    /// <summary>
    /// A list of new or modified configurations to apply for an instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceGroupModifyConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceGroupId.ValueEquals(other.InstanceGroupId)
            && InstanceCount.ValueEquals(other.InstanceCount)
            && Ec2InstanceIdsToTerminate.ValueEquals(other.Ec2InstanceIdsToTerminate)
            && ShrinkPolicy.ValueEquals(other.ShrinkPolicy)
            && ReconfigurationType.ValueEquals(other.ReconfigurationType)
            && Configurations.ValueEquals(other.Configurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceGroupId);
        hash.AddValue(InstanceCount);
        hash.AddValue(Ec2InstanceIdsToTerminate);
        hash.AddValue(ShrinkPolicy);
        hash.AddValue(ReconfigurationType);
        hash.AddValue(Configurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
