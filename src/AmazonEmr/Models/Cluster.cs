using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record Cluster
{
    /// <summary>
    /// The unique identifier for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the cluster. This parameter can't contain the characters , $, |, or ` (backtick).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public ClusterStatus? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2InstanceAttributes")]
    public Ec2InstanceAttributes? Ec2InstanceAttributes { get; init; }

    /// <summary>
    /// The instance fleet configuration is available only in Amazon EMR releases 4.8.0 and later, excluding 5.0.x versions. The instance group configuration of the cluster. A value of INSTANCE_GROUP indicates a uniform instance group configuration. A value of INSTANCE_FLEET indicates an instance fleets configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCollectionType")]
    public InstanceCollectionType? InstanceCollectionType { get; init; }

    /// <summary>
    /// The path to the Amazon S3 location where logs for this cluster are stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogUri")]
    public string? LogUri { get; init; }

    /// <summary>
    /// The KMS key used for encrypting log files. This attribute is only available with Amazon EMR 5.30.0 and later, excluding Amazon EMR 6.0.0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogEncryptionKmsKeyId")]
    public string? LogEncryptionKmsKeyId { get; init; }

    /// <summary>
    /// The AMI version requested for this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedAmiVersion")]
    public string? RequestedAmiVersion { get; init; }

    /// <summary>
    /// The AMI version running on this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunningAmiVersion")]
    public string? RunningAmiVersion { get; init; }

    /// <summary>
    /// The Amazon EMR release label, which determines the version of open-source application packages installed on the cluster. Release labels are in the form emr-x.x.x, where x.x.x is an Amazon EMR release version such as emr-5.14.0. For more information about Amazon EMR release versions and included application versions and features, see https://docs.aws.amazon.com/emr/latest/ReleaseGuide/. The release label applies only to Amazon EMR releases version 4.0 and later. Earlier versions use AmiVersion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleaseLabel")]
    public string? ReleaseLabel { get; init; }

    /// <summary>
    /// Specifies whether the cluster should terminate after completing all steps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTerminate")]
    public bool? AutoTerminate { get; init; }

    /// <summary>
    /// Indicates whether Amazon EMR will lock the cluster to prevent the Amazon EC2 instances from being terminated by an API call or user intervention, or in the event of a cluster error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtected")]
    public bool? TerminationProtected { get; init; }

    /// <summary>
    /// Indicates whether Amazon EMR should gracefully replace Amazon EC2 core instances that have degraded within the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnhealthyNodeReplacement")]
    public bool? UnhealthyNodeReplacement { get; init; }

    /// <summary>
    /// Indicates whether the cluster is visible to IAM principals in the Amazon Web Services account associated with the cluster. When true, IAM principals in the Amazon Web Services account can perform Amazon EMR cluster actions on the cluster that their IAM policies allow. When false, only the IAM principal that created the cluster and the Amazon Web Services account root user can perform Amazon EMR actions, regardless of IAM permissions policies attached to other IAM principals. The default value is true if a value is not provided when creating a cluster using the Amazon EMR API RunJobFlow command
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisibleToAllUsers")]
    public bool? VisibleToAllUsers { get; init; }

    /// <summary>
    /// The applications installed on this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Applications")]
    public IReadOnlyList<Application>? Applications { get; init; }

    /// <summary>
    /// A list of tags associated with a cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The IAM role that Amazon EMR assumes in order to access Amazon Web Services resources on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceRole")]
    public string? ServiceRole { get; init; }

    /// <summary>
    /// An approximation of the cost of the cluster, represented in m1.small/hours. This value is incremented one time for every hour an m1.small instance runs. Larger instances are weighted more, so an Amazon EC2 instance that is roughly four times more expensive would result in the normalized instance hours being incremented by four. This result is only an approximation and does not reflect the actual billing rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NormalizedInstanceHours")]
    public int? NormalizedInstanceHours { get; init; }

    /// <summary>
    /// The DNS name of the master node. If the cluster is on a private subnet, this is the private DNS name. On a public subnet, this is the public DNS name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterPublicDnsName")]
    public string? MasterPublicDnsName { get; init; }

    /// <summary>
    /// Applies only to Amazon EMR releases 4.x and later. The list of configurations that are supplied to the Amazon EMR cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    /// <summary>
    /// The name of the security configuration applied to the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityConfiguration")]
    public string? SecurityConfiguration { get; init; }

    /// <summary>
    /// An IAM role for automatic scaling policies. The default role is EMR_AutoScaling_DefaultRole. The IAM role provides permissions that the automatic scaling feature requires to launch and terminate Amazon EC2 instances in an instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingRole")]
    public string? AutoScalingRole { get; init; }

    /// <summary>
    /// The way that individual Amazon EC2 instances terminate when an automatic scale-in activity occurs or an instance group is resized. TERMINATE_AT_INSTANCE_HOUR indicates that Amazon EMR terminates nodes at the instance-hour boundary, regardless of when the request to terminate the instance was submitted. This option is only available with Amazon EMR 5.1.0 and later and is the default for clusters created using that version. TERMINATE_AT_TASK_COMPLETION indicates that Amazon EMR adds nodes to a deny list and drains tasks from nodes before terminating the Amazon EC2 instances, regardless of the in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScaleDownBehavior")]
    public ScaleDownBehavior? ScaleDownBehavior { get; init; }

    /// <summary>
    /// Available only in Amazon EMR releases 5.7.0 and later. The ID of a custom Amazon EBS-backed Linux AMI if the cluster uses a custom AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomAmiId")]
    public string? CustomAmiId { get; init; }

    /// <summary>
    /// The size, in GiB, of the Amazon EBS root device volume of the Linux AMI that is used for each Amazon EC2 instance. Available in Amazon EMR releases 4.x and later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsRootVolumeSize")]
    public int? EbsRootVolumeSize { get; init; }

    /// <summary>
    /// Applies only when CustomAmiID is used. Specifies the type of updates that the Amazon Linux AMI package repositories apply when an instance boots using the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RepoUpgradeOnBoot")]
    public RepoUpgradeOnBoot? RepoUpgradeOnBoot { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosAttributes")]
    public KerberosAttributes? KerberosAttributes { get; init; }

    /// <summary>
    /// The Amazon Resource Name of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Outpost where the cluster is launched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// Specifies the number of steps that can be executed concurrently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepConcurrencyLevel")]
    public int? StepConcurrencyLevel { get; init; }

    /// <summary>
    /// Placement group configured for an Amazon EMR cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementGroups")]
    public IReadOnlyList<PlacementGroupConfig>? PlacementGroups { get; init; }

    /// <summary>
    /// The Amazon Linux release specified in a cluster launch RunJobFlow request. If no Amazon Linux release was specified, the default Amazon Linux release is shown in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OSReleaseLabel")]
    public string? OsReleaseLabel { get; init; }

    /// <summary>
    /// The IOPS, of the Amazon EBS root device volume of the Linux AMI that is used for each Amazon EC2 instance. Available in Amazon EMR releases 6.15.0 and later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsRootVolumeIops")]
    public int? EbsRootVolumeIops { get; init; }

    /// <summary>
    /// The throughput, in MiB/s, of the Amazon EBS root device volume of the Linux AMI that is used for each Amazon EC2 instance. Available in Amazon EMR releases 6.15.0 and later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsRootVolumeThroughput")]
    public int? EbsRootVolumeThroughput { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendedSupport")]
    public bool? ExtendedSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringConfiguration")]
    public MonitoringConfiguration? MonitoringConfiguration { get; init; }

    /// <summary>
    /// Indicates whether Spark Connect sessions are enabled on the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionEnabled")]
    public bool? SessionEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Cluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && Ec2InstanceAttributes.ValueEquals(other.Ec2InstanceAttributes)
            && InstanceCollectionType.ValueEquals(other.InstanceCollectionType)
            && LogUri.ValueEquals(other.LogUri)
            && LogEncryptionKmsKeyId.ValueEquals(other.LogEncryptionKmsKeyId)
            && RequestedAmiVersion.ValueEquals(other.RequestedAmiVersion)
            && RunningAmiVersion.ValueEquals(other.RunningAmiVersion)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && AutoTerminate.ValueEquals(other.AutoTerminate)
            && TerminationProtected.ValueEquals(other.TerminationProtected)
            && UnhealthyNodeReplacement.ValueEquals(other.UnhealthyNodeReplacement)
            && VisibleToAllUsers.ValueEquals(other.VisibleToAllUsers)
            && Applications.ValueEquals(other.Applications)
            && Tags.ValueEquals(other.Tags)
            && ServiceRole.ValueEquals(other.ServiceRole)
            && NormalizedInstanceHours.ValueEquals(other.NormalizedInstanceHours)
            && MasterPublicDnsName.ValueEquals(other.MasterPublicDnsName)
            && Configurations.ValueEquals(other.Configurations)
            && SecurityConfiguration.ValueEquals(other.SecurityConfiguration)
            && AutoScalingRole.ValueEquals(other.AutoScalingRole)
            && ScaleDownBehavior.ValueEquals(other.ScaleDownBehavior)
            && CustomAmiId.ValueEquals(other.CustomAmiId)
            && EbsRootVolumeSize.ValueEquals(other.EbsRootVolumeSize)
            && RepoUpgradeOnBoot.ValueEquals(other.RepoUpgradeOnBoot)
            && KerberosAttributes.ValueEquals(other.KerberosAttributes)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && StepConcurrencyLevel.ValueEquals(other.StepConcurrencyLevel)
            && PlacementGroups.ValueEquals(other.PlacementGroups)
            && OsReleaseLabel.ValueEquals(other.OsReleaseLabel)
            && EbsRootVolumeIops.ValueEquals(other.EbsRootVolumeIops)
            && EbsRootVolumeThroughput.ValueEquals(other.EbsRootVolumeThroughput)
            && ExtendedSupport.ValueEquals(other.ExtendedSupport)
            && MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && SessionEnabled.ValueEquals(other.SessionEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(Ec2InstanceAttributes);
        hash.AddValue(InstanceCollectionType);
        hash.AddValue(LogUri);
        hash.AddValue(LogEncryptionKmsKeyId);
        hash.AddValue(RequestedAmiVersion);
        hash.AddValue(RunningAmiVersion);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(AutoTerminate);
        hash.AddValue(TerminationProtected);
        hash.AddValue(UnhealthyNodeReplacement);
        hash.AddValue(VisibleToAllUsers);
        hash.AddValue(Applications);
        hash.AddValue(Tags);
        hash.AddValue(ServiceRole);
        hash.AddValue(NormalizedInstanceHours);
        hash.AddValue(MasterPublicDnsName);
        hash.AddValue(Configurations);
        hash.AddValue(SecurityConfiguration);
        hash.AddValue(AutoScalingRole);
        hash.AddValue(ScaleDownBehavior);
        hash.AddValue(CustomAmiId);
        hash.AddValue(EbsRootVolumeSize);
        hash.AddValue(RepoUpgradeOnBoot);
        hash.AddValue(KerberosAttributes);
        hash.AddValue(ClusterArn);
        hash.AddValue(OutpostArn);
        hash.AddValue(StepConcurrencyLevel);
        hash.AddValue(PlacementGroups);
        hash.AddValue(OsReleaseLabel);
        hash.AddValue(EbsRootVolumeIops);
        hash.AddValue(EbsRootVolumeThroughput);
        hash.AddValue(ExtendedSupport);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(SessionEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
