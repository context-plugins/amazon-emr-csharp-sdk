using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ResourceUtilization
{
    /// <summary>
    /// The aggregated vCPU used per hour from the time the job starts executing until the job is terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vCPUHour")]
    public double? VCpuHour { get; init; }

    /// <summary>
    /// The aggregated memory used per hour from the time the job starts executing until the job is terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryGBHour")]
    public double? MemoryGbHour { get; init; }

    /// <summary>
    /// The aggregated storage used per hour from the time the job starts executing until the job is terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageGBHour")]
    public double? StorageGbHour { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
