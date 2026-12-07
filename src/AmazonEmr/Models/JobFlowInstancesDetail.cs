using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record JobFlowInstancesDetail
{
    /// <summary>
    /// The Amazon EC2 master node instance type.
    /// </summary>
    [JsonPropertyName("MasterInstanceType")]
    public required string MasterInstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The DNS name of the master node. If the cluster is on a private subnet, this is the private DNS name. On a public subnet, this is the public DNS name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterPublicDnsName")]
    public string? MasterPublicDnsName { get; init; }

    /// <summary>
    /// The Amazon EC2 instance identifier of the master node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterInstanceId")]
    public string? MasterInstanceId { get; init; }

    /// <summary>
    /// The Amazon EC2 core and task node instance type.
    /// </summary>
    [JsonPropertyName("SlaveInstanceType")]
    public required string SlaveInstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of Amazon EC2 instances in the cluster. If the value is 1, the same instance serves as both the master and core and task node. If the value is greater than 1, one instance is the master node and all others are core and task nodes.
    /// </summary>
    [JsonPropertyName("InstanceCount")]
    public required int InstanceCount { get; init; }

    /// <summary>
    /// Details about the instance groups in a cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroups")]
    public IReadOnlyList<InstanceGroupDetail>? InstanceGroups { get; init; }

    /// <summary>
    /// An approximation of the cost of the cluster, represented in m1.small/hours. This value is increased one time for every hour that an m1.small instance runs. Larger instances are weighted more heavily, so an Amazon EC2 instance that is roughly four times more expensive would result in the normalized instance hours being increased incrementally four times. This result is only an approximation and does not reflect the actual billing rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NormalizedInstanceHours")]
    public int? NormalizedInstanceHours { get; init; }

    /// <summary>
    /// The name of an Amazon EC2 key pair that can be used to connect to the master node using SSH.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2KeyName")]
    public string? Ec2KeyName { get; init; }

    /// <summary>
    /// For clusters launched within Amazon Virtual Private Cloud, this is the identifier of the subnet where the cluster was launched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2SubnetId")]
    public string? Ec2SubnetId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public PlacementType? Placement { get; init; }

    /// <summary>
    /// Specifies whether the cluster should remain available after completing all steps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeepJobFlowAliveWhenNoSteps")]
    public bool? KeepJobFlowAliveWhenNoSteps { get; init; }

    /// <summary>
    /// Specifies whether the Amazon EC2 instances in the cluster are protected from termination by API calls, user intervention, or in the event of a job-flow error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtected")]
    public bool? TerminationProtected { get; init; }

    /// <summary>
    /// Indicates whether Amazon EMR should gracefully replace core nodes that have degraded within the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnhealthyNodeReplacement")]
    public bool? UnhealthyNodeReplacement { get; init; }

    /// <summary>
    /// The Hadoop version for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HadoopVersion")]
    public string? HadoopVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobFlowInstancesDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MasterInstanceType.ValueEquals(other.MasterInstanceType)
            && MasterPublicDnsName.ValueEquals(other.MasterPublicDnsName)
            && MasterInstanceId.ValueEquals(other.MasterInstanceId)
            && SlaveInstanceType.ValueEquals(other.SlaveInstanceType)
            && InstanceCount.ValueEquals(other.InstanceCount)
            && InstanceGroups.ValueEquals(other.InstanceGroups)
            && NormalizedInstanceHours.ValueEquals(other.NormalizedInstanceHours)
            && Ec2KeyName.ValueEquals(other.Ec2KeyName)
            && Ec2SubnetId.ValueEquals(other.Ec2SubnetId)
            && Placement.ValueEquals(other.Placement)
            && KeepJobFlowAliveWhenNoSteps.ValueEquals(other.KeepJobFlowAliveWhenNoSteps)
            && TerminationProtected.ValueEquals(other.TerminationProtected)
            && UnhealthyNodeReplacement.ValueEquals(other.UnhealthyNodeReplacement)
            && HadoopVersion.ValueEquals(other.HadoopVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MasterInstanceType);
        hash.AddValue(MasterPublicDnsName);
        hash.AddValue(MasterInstanceId);
        hash.AddValue(SlaveInstanceType);
        hash.AddValue(InstanceCount);
        hash.AddValue(InstanceGroups);
        hash.AddValue(NormalizedInstanceHours);
        hash.AddValue(Ec2KeyName);
        hash.AddValue(Ec2SubnetId);
        hash.AddValue(Placement);
        hash.AddValue(KeepJobFlowAliveWhenNoSteps);
        hash.AddValue(TerminationProtected);
        hash.AddValue(UnhealthyNodeReplacement);
        hash.AddValue(HadoopVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
