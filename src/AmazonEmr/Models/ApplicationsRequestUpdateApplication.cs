using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ApplicationsRequestUpdateApplication
{
    /// <summary>
    /// The client idempotency token of the application to update. Its value must be unique for each request.
    /// </summary>
    [JsonPropertyName("clientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The capacity to initialize when the application is updated.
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
    public ImageConfigurationInput? ImageConfiguration { get; init; }

    /// <summary>
    /// The key-value pairs that specify worker type to WorkerTypeSpecificationInput. This parameter must contain all valid worker types for a Spark or Hive application. Valid worker types include Driver and Executor for Spark applications and HiveDriver and TezTask for Hive applications. You can either set image details in this parameter for each worker type, or in imageConfiguration for all worker types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerTypeSpecifications")]
    public IReadOnlyDictionary<string, WorkerTypeSpecificationInput>? WorkerTypeSpecifications
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interactiveConfiguration")]
    public InteractiveConfiguration? InteractiveConfiguration { get; init; }

    /// <summary>
    /// The Amazon EMR release label for the application. You can change the release label to use a different release of Amazon EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("releaseLabel")]
    public string? ReleaseLabel { get; init; }

    /// <summary>
    /// The Configuration specifications to use when updating an application. Each configuration consists of a classification and properties. This configuration is applied across all the job runs submitted under the application.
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
    [JsonPropertyName("schedulerConfiguration")]
    public EmrServerlessSchedulerConfiguration? SchedulerConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityCenterConfiguration")]
    public IdentityCenterConfigurationInput? IdentityCenterConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobLevelCostAllocationConfiguration")]
    public JobLevelCostAllocationConfiguration? JobLevelCostAllocationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationsRequestUpdateApplication? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && InitialCapacity.ValueEquals(other.InitialCapacity)
            && MaximumCapacity.ValueEquals(other.MaximumCapacity)
            && AutoStartConfiguration.ValueEquals(other.AutoStartConfiguration)
            && AutoStopConfiguration.ValueEquals(other.AutoStopConfiguration)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && Architecture.ValueEquals(other.Architecture)
            && ImageConfiguration.ValueEquals(other.ImageConfiguration)
            && WorkerTypeSpecifications.ValueEquals(other.WorkerTypeSpecifications)
            && InteractiveConfiguration.ValueEquals(other.InteractiveConfiguration)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && RuntimeConfiguration.ValueEquals(other.RuntimeConfiguration)
            && MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && DiskEncryptionConfiguration.ValueEquals(other.DiskEncryptionConfiguration)
            && SchedulerConfiguration.ValueEquals(other.SchedulerConfiguration)
            && IdentityCenterConfiguration.ValueEquals(other.IdentityCenterConfiguration)
            && JobLevelCostAllocationConfiguration.ValueEquals(other.JobLevelCostAllocationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(InitialCapacity);
        hash.AddValue(MaximumCapacity);
        hash.AddValue(AutoStartConfiguration);
        hash.AddValue(AutoStopConfiguration);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(Architecture);
        hash.AddValue(ImageConfiguration);
        hash.AddValue(WorkerTypeSpecifications);
        hash.AddValue(InteractiveConfiguration);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(RuntimeConfiguration);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(DiskEncryptionConfiguration);
        hash.AddValue(SchedulerConfiguration);
        hash.AddValue(IdentityCenterConfiguration);
        hash.AddValue(JobLevelCostAllocationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
