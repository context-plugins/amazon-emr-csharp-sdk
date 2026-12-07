using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record PrometheusMonitoringConfiguration
{
    /// <summary>
    /// The remote write URL in the Amazon Managed Service for Prometheus workspace to send metrics to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remoteWriteUrl")]
    public string? RemoteWriteUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
