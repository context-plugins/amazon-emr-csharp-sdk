using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record JobFlowInstancesConfig
{
    /// <summary>
    /// The Amazon EC2 instance type of the master node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterInstanceType")]
    public string? MasterInstanceType { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type of the core and task nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlaveInstanceType")]
    public string? SlaveInstanceType { get; init; }

    /// <summary>
    /// The number of Amazon EC2 instances in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// Configuration for the instance groups in a cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroups")]
    public IReadOnlyList<InstanceGroupConfig>? InstanceGroups { get; init; }

    /// <summary>
    /// The instance fleet configuration is available only in Amazon EMR releases 4.8.0 and later, excluding 5.0.x versions. Describes the Amazon EC2 instances and instance configurations for clusters that use the instance fleet configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFleets")]
    public IReadOnlyList<InstanceFleetConfig>? InstanceFleets { get; init; }

    /// <summary>
    /// The name of the Amazon EC2 key pair that can be used to connect to the master node using SSH as the user called "hadoop."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2KeyName")]
    public string? Ec2KeyName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public PlacementType? Placement { get; init; }

    /// <summary>
    /// Specifies whether the cluster should remain available after completing all steps. Defaults to false. For more information about configuring cluster termination, see Control Cluster Termination in the EMR Management Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeepJobFlowAliveWhenNoSteps")]
    public bool? KeepJobFlowAliveWhenNoSteps { get; init; }

    /// <summary>
    /// Specifies whether to lock the cluster to prevent the Amazon EC2 instances from being terminated by API call, user intervention, or in the event of a job-flow error.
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
    /// Applies only to Amazon EMR release versions earlier than 4.0. The Hadoop version for the cluster. Valid inputs are "0.18" (no longer maintained), "0.20" (no longer maintained), "0.20.205" (no longer maintained), "1.0.3", "2.2.0", or "2.4.0". If you do not set this value, the default of 0.18 is used, unless the AmiVersion parameter is set in the RunJobFlow call, in which case the default version of Hadoop for that AMI version is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HadoopVersion")]
    public string? HadoopVersion { get; init; }

    /// <summary>
    /// Applies to clusters that use the uniform instance group configuration. To launch the cluster in Amazon Virtual Private Cloud (Amazon VPC), set this parameter to the identifier of the Amazon VPC subnet where you want the cluster to launch. If you do not specify this value and your account supports EC2-Classic, the cluster launches in EC2-Classic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2SubnetId")]
    public string? Ec2SubnetId { get; init; }

    /// <summary>
    /// Applies to clusters that use the instance fleet configuration. When multiple Amazon EC2 subnet IDs are specified, Amazon EMR evaluates them and launches instances in the optimal subnet. The instance fleet configuration is available only in Amazon EMR releases 4.8.0 and later, excluding 5.0.x versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2SubnetIds")]
    public IReadOnlyList<string>? Ec2SubnetIds { get; init; }

    /// <summary>
    /// The identifier of the Amazon EC2 security group for the master node. If you specify EmrManagedMasterSecurityGroup, you must also specify EmrManagedSlaveSecurityGroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmrManagedMasterSecurityGroup")]
    public string? EmrManagedMasterSecurityGroup { get; init; }

    /// <summary>
    /// The identifier of the Amazon EC2 security group for the core and task nodes. If you specify EmrManagedSlaveSecurityGroup, you must also specify EmrManagedMasterSecurityGroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmrManagedSlaveSecurityGroup")]
    public string? EmrManagedSlaveSecurityGroup { get; init; }

    /// <summary>
    /// The identifier of the Amazon EC2 security group for the Amazon EMR service to access clusters in VPC private subnets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceAccessSecurityGroup")]
    public string? ServiceAccessSecurityGroup { get; init; }

    /// <summary>
    /// A list of additional Amazon EC2 security group IDs for the master node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalMasterSecurityGroups")]
    public IReadOnlyList<string>? AdditionalMasterSecurityGroups { get; init; }

    /// <summary>
    /// A list of additional Amazon EC2 security group IDs for the core and task nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalSlaveSecurityGroups")]
    public IReadOnlyList<string>? AdditionalSlaveSecurityGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobFlowInstancesConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MasterInstanceType.ValueEquals(other.MasterInstanceType)
            && SlaveInstanceType.ValueEquals(other.SlaveInstanceType)
            && InstanceCount.ValueEquals(other.InstanceCount)
            && InstanceGroups.ValueEquals(other.InstanceGroups)
            && InstanceFleets.ValueEquals(other.InstanceFleets)
            && Ec2KeyName.ValueEquals(other.Ec2KeyName)
            && Placement.ValueEquals(other.Placement)
            && KeepJobFlowAliveWhenNoSteps.ValueEquals(other.KeepJobFlowAliveWhenNoSteps)
            && TerminationProtected.ValueEquals(other.TerminationProtected)
            && UnhealthyNodeReplacement.ValueEquals(other.UnhealthyNodeReplacement)
            && HadoopVersion.ValueEquals(other.HadoopVersion)
            && Ec2SubnetId.ValueEquals(other.Ec2SubnetId)
            && Ec2SubnetIds.ValueEquals(other.Ec2SubnetIds)
            && EmrManagedMasterSecurityGroup.ValueEquals(other.EmrManagedMasterSecurityGroup)
            && EmrManagedSlaveSecurityGroup.ValueEquals(other.EmrManagedSlaveSecurityGroup)
            && ServiceAccessSecurityGroup.ValueEquals(other.ServiceAccessSecurityGroup)
            && AdditionalMasterSecurityGroups.ValueEquals(other.AdditionalMasterSecurityGroups)
            && AdditionalSlaveSecurityGroups.ValueEquals(other.AdditionalSlaveSecurityGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MasterInstanceType);
        hash.AddValue(SlaveInstanceType);
        hash.AddValue(InstanceCount);
        hash.AddValue(InstanceGroups);
        hash.AddValue(InstanceFleets);
        hash.AddValue(Ec2KeyName);
        hash.AddValue(Placement);
        hash.AddValue(KeepJobFlowAliveWhenNoSteps);
        hash.AddValue(TerminationProtected);
        hash.AddValue(UnhealthyNodeReplacement);
        hash.AddValue(HadoopVersion);
        hash.AddValue(Ec2SubnetId);
        hash.AddValue(Ec2SubnetIds);
        hash.AddValue(EmrManagedMasterSecurityGroup);
        hash.AddValue(EmrManagedSlaveSecurityGroup);
        hash.AddValue(ServiceAccessSecurityGroup);
        hash.AddValue(AdditionalMasterSecurityGroups);
        hash.AddValue(AdditionalSlaveSecurityGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
