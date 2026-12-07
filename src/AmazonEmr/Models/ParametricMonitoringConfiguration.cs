using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ParametricMonitoringConfiguration
{
    /// <summary>
    /// Monitoring configurations for the persistent application UI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("persistentAppUI")]
    public string? PersistentAppUi { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudWatchMonitoringConfiguration")]
    public ParametricCloudWatchMonitoringConfiguration? CloudWatchMonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3MonitoringConfiguration")]
    public ParametricS3MonitoringConfiguration? S3MonitoringConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
