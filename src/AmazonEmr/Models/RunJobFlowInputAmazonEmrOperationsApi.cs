using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record RunJobFlowInputAmazonEmrOperationsApi
{
    /// <summary>
    /// The name of the job flow.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The location in Amazon S3 to write the log files of the job flow. If a value is not provided, logs are not created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogUri")]
    public string? LogUri { get; init; }

    /// <summary>
    /// The KMS key used for encrypting log files. If a value is not provided, the logs remain encrypted by AES-256. This attribute is only available with Amazon EMR releases 5.30.0 and later, excluding Amazon EMR 6.0.0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogEncryptionKmsKeyId")]
    public string? LogEncryptionKmsKeyId { get; init; }

    /// <summary>
    /// A JSON string for selecting additional features.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInfo")]
    public string? AdditionalInfo { get; init; }

    /// <summary>
    /// Applies only to Amazon EMR AMI versions 3.x and 2.x. For Amazon EMR releases 4.0 and later, ReleaseLabel is used. To specify a custom AMI, use CustomAmiID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmiVersion")]
    public string? AmiVersion { get; init; }

    /// <summary>
    /// The Amazon EMR release label, which determines the version of open-source application packages installed on the cluster. Release labels are in the form emr-x.x.x, where x.x.x is an Amazon EMR release version such as emr-5.14.0. For more information about Amazon EMR release versions and included application versions and features, see https://docs.aws.amazon.com/emr/latest/ReleaseGuide/. The release label applies only to Amazon EMR releases version 4.0 and later. Earlier versions use AmiVersion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleaseLabel")]
    public string? ReleaseLabel { get; init; }

    [JsonPropertyName("Instances")]
    public required JobFlowInstancesConfig Instances
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of steps to run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Steps")]
    public IReadOnlyList<StepConfig>? Steps { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the runtime role for steps specified in the RunJobFlow request. The runtime role can be a cross-account IAM role. The runtime role ARN is a combination of account ID, role name, and role type using the following format: arn:partition:iam::account-id:role/role-name. For example, arn:aws:iam::1234567890:role/ReadOnly is a correctly formatted runtime role ARN. This parameter applies only to steps included in the Steps parameter of this RunJobFlow request. It does not apply to steps added later to the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepExecutionRoleArn")]
    public string? StepExecutionRoleArn { get; init; }

    /// <summary>
    /// A list of bootstrap actions to run before Hadoop starts on the cluster nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapActions")]
    public IReadOnlyList<BootstrapActionConfig>? BootstrapActions { get; init; }

    /// <summary>
    /// For Amazon EMR releases 3.x and 2.x. For Amazon EMR releases 4.x and later, use Applications. A list of strings that indicates third-party software to use. For more information, see the Amazon EMR Developer Guide. Currently supported values are: "mapr-m3" - launch the job flow using MapR M3 Edition. "mapr-m5" - launch the job flow using MapR M5 Edition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedProducts")]
    public IReadOnlyList<string>? SupportedProducts { get; init; }

    /// <summary>
    /// For Amazon EMR releases 3.x and 2.x. For Amazon EMR releases 4.x and later, use Applications. A list of strings that indicates third-party software to use with the job flow that accepts a user argument list. Amazon EMR accepts and forwards the argument list to the corresponding installation script as bootstrap action arguments. For more information, see "Launch a Job Flow on the MapR Distribution for Hadoop" in the Amazon EMR Developer Guide. Supported values are: "mapr-m3" - launch the cluster using MapR M3 Edition. "mapr-m5" - launch the cluster using MapR M5 Edition. "mapr" with the user ar
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewSupportedProducts")]
    public IReadOnlyList<SupportedProductConfig>? NewSupportedProducts { get; init; }

    /// <summary>
    /// Applies to Amazon EMR releases 4.0 and later. A case-insensitive list of applications for Amazon EMR to install and configure when launching the cluster. For a list of applications available for each Amazon EMR release version, see the Amazon EMRRelease Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Applications")]
    public IReadOnlyList<Application>? Applications { get; init; }

    /// <summary>
    /// For Amazon EMR releases 4.0 and later. The list of configurations supplied for the Amazon EMR cluster that you are creating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    /// <summary>
    /// The VisibleToAllUsers parameter is no longer supported. By default, the value is set to true. Setting it to false now has no effect. Set this value to true so that IAM principals in the Amazon Web Services account associated with the cluster can perform Amazon EMR actions on the cluster that their IAM policies allow. This value defaults to true for clusters created using the Amazon EMR API or the CLI create-cluster command. When set to false, only the IAM principal that created the cluster and the Amazon Web Services account root user can perform Amazon EMR actions for the cluster, regardless
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisibleToAllUsers")]
    public bool? VisibleToAllUsers { get; init; }

    /// <summary>
    /// Also called instance profile and Amazon EC2 role. An IAM role for an Amazon EMR cluster. The Amazon EC2 instances of the cluster assume this role. The default role is EMR_EC2_DefaultRole. In order to use the default role, you must have already created it using the CLI or console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobFlowRole")]
    public string? JobFlowRole { get; init; }

    /// <summary>
    /// The IAM role that Amazon EMR assumes in order to access Amazon Web Services resources on your behalf. If you've created a custom service role path, you must specify it for the service role when you launch your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceRole")]
    public string? ServiceRole { get; init; }

    /// <summary>
    /// A list of tags to associate with a cluster and propagate to Amazon EC2 instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The name of a security configuration to apply to the cluster.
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
    /// Specifies the way that individual Amazon EC2 instances terminate when an automatic scale-in activity occurs or an instance group is resized. TERMINATE_AT_INSTANCE_HOUR indicates that Amazon EMR terminates nodes at the instance-hour boundary, regardless of when the request to terminate the instance was submitted. This option is only available with Amazon EMR 5.1.0 and later and is the default for clusters created using that version. TERMINATE_AT_TASK_COMPLETION indicates that Amazon EMR adds nodes to a deny list and drains tasks from nodes before terminating the Amazon EC2 instances, regardless
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScaleDownBehavior")]
    public ScaleDownBehaviorRunJobFlowInput? ScaleDownBehavior { get; init; }

    /// <summary>
    /// Available only in Amazon EMR releases 5.7.0 and later. The ID of a custom Amazon EBS-backed Linux AMI. If specified, Amazon EMR uses this AMI when it launches cluster Amazon EC2 instances. For more information about custom AMIs in Amazon EMR, see Using a Custom AMI in the Amazon EMR Management Guide. If omitted, the cluster uses the base Linux AMI for the ReleaseLabel specified. For Amazon EMR releases 2.x and 3.x, use AmiVersion instead. For information about creating a custom AMI, see Creating an Amazon EBS-Backed Linux AMI in the Amazon Elastic Compute Cloud User Guide for Linux Instances.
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
    /// Applies only when CustomAmiID is used. Specifies which updates from the Amazon Linux AMI package repositories to apply automatically when the instance boots using the AMI. If omitted, the default is SECURITY, which indicates that only security updates are applied. If NONE is specified, no updates are applied, and all updates must be applied manually.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RepoUpgradeOnBoot")]
    public RepoUpgradeOnBootRunJobFlowInput? RepoUpgradeOnBoot { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosAttributes")]
    public KerberosAttributes? KerberosAttributes { get; init; }

    /// <summary>
    /// Specifies the number of steps that can be executed concurrently. The default value is 1. The maximum value is 256.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepConcurrencyLevel")]
    public int? StepConcurrencyLevel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedScalingPolicy")]
    public ManagedScalingPolicy? ManagedScalingPolicy { get; init; }

    /// <summary>
    /// The specified placement group configuration for an Amazon EMR cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementGroupConfigs")]
    public IReadOnlyList<PlacementGroupConfigAmazonEmrOperationsApi>? PlacementGroupConfigs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTerminationPolicy")]
    public AutoTerminationPolicy? AutoTerminationPolicy { get; init; }

    /// <summary>
    /// Specifies a particular Amazon Linux release for all nodes in a cluster launch RunJobFlow request. If a release is not specified, Amazon EMR uses the latest validated Amazon Linux release for cluster launch.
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
    /// Indicates whether Spark Connect sessions are enabled on the cluster. When set to true, you can start Spark Connect sessions using the StartSession operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionEnabled")]
    public bool? SessionEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunJobFlowInputAmazonEmrOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && LogUri.ValueEquals(other.LogUri)
            && LogEncryptionKmsKeyId.ValueEquals(other.LogEncryptionKmsKeyId)
            && AdditionalInfo.ValueEquals(other.AdditionalInfo)
            && AmiVersion.ValueEquals(other.AmiVersion)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && Instances.ValueEquals(other.Instances)
            && Steps.ValueEquals(other.Steps)
            && StepExecutionRoleArn.ValueEquals(other.StepExecutionRoleArn)
            && BootstrapActions.ValueEquals(other.BootstrapActions)
            && SupportedProducts.ValueEquals(other.SupportedProducts)
            && NewSupportedProducts.ValueEquals(other.NewSupportedProducts)
            && Applications.ValueEquals(other.Applications)
            && Configurations.ValueEquals(other.Configurations)
            && VisibleToAllUsers.ValueEquals(other.VisibleToAllUsers)
            && JobFlowRole.ValueEquals(other.JobFlowRole)
            && ServiceRole.ValueEquals(other.ServiceRole)
            && Tags.ValueEquals(other.Tags)
            && SecurityConfiguration.ValueEquals(other.SecurityConfiguration)
            && AutoScalingRole.ValueEquals(other.AutoScalingRole)
            && ScaleDownBehavior.ValueEquals(other.ScaleDownBehavior)
            && CustomAmiId.ValueEquals(other.CustomAmiId)
            && EbsRootVolumeSize.ValueEquals(other.EbsRootVolumeSize)
            && RepoUpgradeOnBoot.ValueEquals(other.RepoUpgradeOnBoot)
            && KerberosAttributes.ValueEquals(other.KerberosAttributes)
            && StepConcurrencyLevel.ValueEquals(other.StepConcurrencyLevel)
            && ManagedScalingPolicy.ValueEquals(other.ManagedScalingPolicy)
            && PlacementGroupConfigs.ValueEquals(other.PlacementGroupConfigs)
            && AutoTerminationPolicy.ValueEquals(other.AutoTerminationPolicy)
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
        hash.AddValue(Name);
        hash.AddValue(LogUri);
        hash.AddValue(LogEncryptionKmsKeyId);
        hash.AddValue(AdditionalInfo);
        hash.AddValue(AmiVersion);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(Instances);
        hash.AddValue(Steps);
        hash.AddValue(StepExecutionRoleArn);
        hash.AddValue(BootstrapActions);
        hash.AddValue(SupportedProducts);
        hash.AddValue(NewSupportedProducts);
        hash.AddValue(Applications);
        hash.AddValue(Configurations);
        hash.AddValue(VisibleToAllUsers);
        hash.AddValue(JobFlowRole);
        hash.AddValue(ServiceRole);
        hash.AddValue(Tags);
        hash.AddValue(SecurityConfiguration);
        hash.AddValue(AutoScalingRole);
        hash.AddValue(ScaleDownBehavior);
        hash.AddValue(CustomAmiId);
        hash.AddValue(EbsRootVolumeSize);
        hash.AddValue(RepoUpgradeOnBoot);
        hash.AddValue(KerberosAttributes);
        hash.AddValue(StepConcurrencyLevel);
        hash.AddValue(ManagedScalingPolicy);
        hash.AddValue(PlacementGroupConfigs);
        hash.AddValue(AutoTerminationPolicy);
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
