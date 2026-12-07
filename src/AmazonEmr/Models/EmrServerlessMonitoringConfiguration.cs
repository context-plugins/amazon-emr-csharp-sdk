using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EmrServerlessMonitoringConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3MonitoringConfiguration")]
    public EmrServerlessS3MonitoringConfiguration? S3MonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedPersistenceMonitoringConfiguration")]
    public ManagedPersistenceMonitoringConfiguration? ManagedPersistenceMonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudWatchLoggingConfiguration")]
    public CloudWatchLoggingConfiguration? CloudWatchLoggingConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prometheusMonitoringConfiguration")]
    public PrometheusMonitoringConfiguration? PrometheusMonitoringConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
