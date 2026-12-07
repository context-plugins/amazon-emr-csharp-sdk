using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EmrServerlessApplication
{
    /// <summary>
    /// The ID of the application.
    /// </summary>
    [JsonPropertyName("applicationId")]
    public required string ApplicationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The ARN of the application.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EMR release associated with the application.
    /// </summary>
    [JsonPropertyName("releaseLabel")]
    public required string ReleaseLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of application, such as Spark or Hive.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state of the application.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state details of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateDetails")]
    public string? StateDetails { get; init; }

    /// <summary>
    /// The initial capacity of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initialCapacity")]
    public IReadOnlyDictionary<string, InitialCapacityConfig>? InitialCapacity
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumCapacity")]
    public MaximumAllowedResources? MaximumCapacity { get; init; }

    /// <summary>
    /// The date and time when the application run was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The date and time when the application run was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The tags assigned to the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoStartConfiguration")]
    public AutoStartConfig? AutoStartConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoStopConfiguration")]
    public AutoStopConfig? AutoStopConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The CPU architecture of an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architecture")]
    public string? Architecture { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageConfiguration")]
    public ImageConfiguration? ImageConfiguration { get; init; }

    /// <summary>
    /// The specification applied to each worker type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerTypeSpecifications")]
    public IReadOnlyDictionary<string, WorkerTypeSpecification>? WorkerTypeSpecifications
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Configuration specifications of an application. Each configuration consists of a classification and properties. You use this parameter when creating or updating an application. To see the runtimeConfiguration object of an application, run the GetApplication API operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeConfiguration")]
    public IReadOnlyList<EmrServerlessConfiguration>? RuntimeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitoringConfiguration")]
    public EmrServerlessMonitoringConfiguration? MonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("diskEncryptionConfiguration")]
    public DiskEncryptionConfiguration? DiskEncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interactiveConfiguration")]
    public InteractiveConfiguration? InteractiveConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulerConfiguration")]
    public EmrServerlessSchedulerConfiguration? SchedulerConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityCenterConfiguration")]
    public EmrServerlessIdentityCenterConfiguration? IdentityCenterConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobLevelCostAllocationConfiguration")]
    public JobLevelCostAllocationConfiguration? JobLevelCostAllocationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EmrServerlessApplication? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationId.ValueEquals(other.ApplicationId)
            && Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && Type.ValueEquals(other.Type)
            && State.ValueEquals(other.State)
            && StateDetails.ValueEquals(other.StateDetails)
            && InitialCapacity.ValueEquals(other.InitialCapacity)
            && MaximumCapacity.ValueEquals(other.MaximumCapacity)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && AutoStartConfiguration.ValueEquals(other.AutoStartConfiguration)
            && AutoStopConfiguration.ValueEquals(other.AutoStopConfiguration)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && Architecture.ValueEquals(other.Architecture)
            && ImageConfiguration.ValueEquals(other.ImageConfiguration)
            && WorkerTypeSpecifications.ValueEquals(other.WorkerTypeSpecifications)
            && RuntimeConfiguration.ValueEquals(other.RuntimeConfiguration)
            && MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && DiskEncryptionConfiguration.ValueEquals(other.DiskEncryptionConfiguration)
            && InteractiveConfiguration.ValueEquals(other.InteractiveConfiguration)
            && SchedulerConfiguration.ValueEquals(other.SchedulerConfiguration)
            && IdentityCenterConfiguration.ValueEquals(other.IdentityCenterConfiguration)
            && JobLevelCostAllocationConfiguration.ValueEquals(other.JobLevelCostAllocationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationId);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(Type);
        hash.AddValue(State);
        hash.AddValue(StateDetails);
        hash.AddValue(InitialCapacity);
        hash.AddValue(MaximumCapacity);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(AutoStartConfiguration);
        hash.AddValue(AutoStopConfiguration);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(Architecture);
        hash.AddValue(ImageConfiguration);
        hash.AddValue(WorkerTypeSpecifications);
        hash.AddValue(RuntimeConfiguration);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(DiskEncryptionConfiguration);
        hash.AddValue(InteractiveConfiguration);
        hash.AddValue(SchedulerConfiguration);
        hash.AddValue(IdentityCenterConfiguration);
        hash.AddValue(JobLevelCostAllocationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
