using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record EmrContainersMonitoringConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedLogs")]
    public ManagedLogs? ManagedLogs { get; init; }

    /// <summary>
    /// Monitoring configurations for the persistent application UI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("persistentAppUI")]
    public PersistentAppUi? PersistentAppUi { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudWatchMonitoringConfiguration")]
    public CloudWatchMonitoringConfiguration? CloudWatchMonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3MonitoringConfiguration")]
    public EmrContainersS3MonitoringConfiguration? S3MonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerLogRotationConfiguration")]
    public ContainerLogRotationConfiguration? ContainerLogRotationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
