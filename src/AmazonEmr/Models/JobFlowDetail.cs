using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record JobFlowDetail
{
    /// <summary>
    /// The job flow identifier.
    /// </summary>
    [JsonPropertyName("JobFlowId")]
    public required string JobFlowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The location in Amazon S3 where log files for the job are stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogUri")]
    public string? LogUri { get; init; }

    /// <summary>
    /// The KMS key used for encrypting log files. This attribute is only available with Amazon EMR 5.30.0 and later, excluding 6.0.0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogEncryptionKmsKeyId")]
    public string? LogEncryptionKmsKeyId { get; init; }

    /// <summary>
    /// Applies only to Amazon EMR AMI versions 3.x and 2.x. For Amazon EMR releases 4.0 and later, ReleaseLabel is used. To specify a custom AMI, use CustomAmiID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmiVersion")]
    public string? AmiVersion { get; init; }

    [JsonPropertyName("ExecutionStatusDetail")]
    public required JobFlowExecutionStatusDetail ExecutionStatusDetail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Instances")]
    public required JobFlowInstancesDetail Instances
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of steps run by the job flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Steps")]
    public IReadOnlyList<StepDetail>? Steps { get; init; }

    /// <summary>
    /// A list of the bootstrap actions run by the job flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootstrapActions")]
    public IReadOnlyList<BootstrapActionDetail>? BootstrapActions { get; init; }

    /// <summary>
    /// A list of strings set by third-party software when the job flow is launched. If you are not using third-party software to manage the job flow, this value is empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedProducts")]
    public IReadOnlyList<string>? SupportedProducts { get; init; }

    /// <summary>
    /// Indicates whether the cluster is visible to IAM principals in the Amazon Web Services account associated with the cluster. When true, IAM principals in the Amazon Web Services account can perform Amazon EMR cluster actions that their IAM policies allow. When false, only the IAM principal that created the cluster and the Amazon Web Services account root user can perform Amazon EMR actions, regardless of IAM permissions policies attached to other IAM principals. The default value is true if a value is not provided when creating a cluster using the Amazon EMR API RunJobFlow command, the CLI creat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisibleToAllUsers")]
    public bool? VisibleToAllUsers { get; init; }

    /// <summary>
    /// The IAM role that was specified when the job flow was launched. The Amazon EC2 instances of the job flow assume this role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobFlowRole")]
    public string? JobFlowRole { get; init; }

    /// <summary>
    /// The IAM role that is assumed by the Amazon EMR service to access Amazon Web Services resources on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceRole")]
    public string? ServiceRole { get; init; }

    /// <summary>
    /// An IAM role for automatic scaling policies. The default role is EMR_AutoScaling_DefaultRole. The IAM role provides a way for the automatic scaling feature to get the required permissions it needs to launch and terminate Amazon EC2 instances in an instance group.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobFlowDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobFlowId.ValueEquals(other.JobFlowId)
            && Name.ValueEquals(other.Name)
            && LogUri.ValueEquals(other.LogUri)
            && LogEncryptionKmsKeyId.ValueEquals(other.LogEncryptionKmsKeyId)
            && AmiVersion.ValueEquals(other.AmiVersion)
            && ExecutionStatusDetail.ValueEquals(other.ExecutionStatusDetail)
            && Instances.ValueEquals(other.Instances)
            && Steps.ValueEquals(other.Steps)
            && BootstrapActions.ValueEquals(other.BootstrapActions)
            && SupportedProducts.ValueEquals(other.SupportedProducts)
            && VisibleToAllUsers.ValueEquals(other.VisibleToAllUsers)
            && JobFlowRole.ValueEquals(other.JobFlowRole)
            && ServiceRole.ValueEquals(other.ServiceRole)
            && AutoScalingRole.ValueEquals(other.AutoScalingRole)
            && ScaleDownBehavior.ValueEquals(other.ScaleDownBehavior)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobFlowId);
        hash.AddValue(Name);
        hash.AddValue(LogUri);
        hash.AddValue(LogEncryptionKmsKeyId);
        hash.AddValue(AmiVersion);
        hash.AddValue(ExecutionStatusDetail);
        hash.AddValue(Instances);
        hash.AddValue(Steps);
        hash.AddValue(BootstrapActions);
        hash.AddValue(SupportedProducts);
        hash.AddValue(VisibleToAllUsers);
        hash.AddValue(JobFlowRole);
        hash.AddValue(ServiceRole);
        hash.AddValue(AutoScalingRole);
        hash.AddValue(ScaleDownBehavior);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
