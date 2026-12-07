using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record Ec2InstanceAttributes
{
    /// <summary>
    /// The name of the Amazon EC2 key pair to use when connecting with SSH into the master node as a user named "hadoop".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2KeyName")]
    public string? Ec2KeyName { get; init; }

    /// <summary>
    /// Set this parameter to the identifier of the Amazon VPC subnet where you want the cluster to launch. If you do not specify this value, and your account supports EC2-Classic, the cluster launches in EC2-Classic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2SubnetId")]
    public string? Ec2SubnetId { get; init; }

    /// <summary>
    /// Applies to clusters configured with the instance fleets option. Specifies the unique identifier of one or more Amazon EC2 subnets in which to launch Amazon EC2 cluster instances. Subnets must exist within the same VPC. Amazon EMR chooses the Amazon EC2 subnet with the best fit from among the list of RequestedEc2SubnetIds, and then launches all cluster instances within that Subnet. If this value is not specified, and the account and Region support EC2-Classic networks, the cluster launches instances in the EC2-Classic network and uses RequestedEc2AvailabilityZones instead of this setting. If EC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedEc2SubnetIds")]
    public IReadOnlyList<string>? RequestedEc2SubnetIds { get; init; }

    /// <summary>
    /// The Availability Zone in which the cluster will run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2AvailabilityZone")]
    public string? Ec2AvailabilityZone { get; init; }

    /// <summary>
    /// Applies to clusters configured with the instance fleets option. Specifies one or more Availability Zones in which to launch Amazon EC2 cluster instances when the EC2-Classic network configuration is supported. Amazon EMR chooses the Availability Zone with the best fit from among the list of RequestedEc2AvailabilityZones, and then launches all cluster instances within that Availability Zone. If you do not specify this value, Amazon EMR chooses the Availability Zone for you. RequestedEc2SubnetIDs and RequestedEc2AvailabilityZones cannot be specified together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedEc2AvailabilityZones")]
    public IReadOnlyList<string>? RequestedEc2AvailabilityZones { get; init; }

    /// <summary>
    /// The IAM role that was specified when the cluster was launched. The Amazon EC2 instances of the cluster assume this role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public string? IamInstanceProfile { get; init; }

    /// <summary>
    /// The identifier of the Amazon EC2 security group for the master node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmrManagedMasterSecurityGroup")]
    public string? EmrManagedMasterSecurityGroup { get; init; }

    /// <summary>
    /// The identifier of the Amazon EC2 security group for the core and task nodes.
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

    public virtual bool Equals(Ec2InstanceAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ec2KeyName.ValueEquals(other.Ec2KeyName)
            && Ec2SubnetId.ValueEquals(other.Ec2SubnetId)
            && RequestedEc2SubnetIds.ValueEquals(other.RequestedEc2SubnetIds)
            && Ec2AvailabilityZone.ValueEquals(other.Ec2AvailabilityZone)
            && RequestedEc2AvailabilityZones.ValueEquals(other.RequestedEc2AvailabilityZones)
            && IamInstanceProfile.ValueEquals(other.IamInstanceProfile)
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
        hash.AddValue(Ec2KeyName);
        hash.AddValue(Ec2SubnetId);
        hash.AddValue(RequestedEc2SubnetIds);
        hash.AddValue(Ec2AvailabilityZone);
        hash.AddValue(RequestedEc2AvailabilityZones);
        hash.AddValue(IamInstanceProfile);
        hash.AddValue(EmrManagedMasterSecurityGroup);
        hash.AddValue(EmrManagedSlaveSecurityGroup);
        hash.AddValue(ServiceAccessSecurityGroup);
        hash.AddValue(AdditionalMasterSecurityGroups);
        hash.AddValue(AdditionalSlaveSecurityGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
