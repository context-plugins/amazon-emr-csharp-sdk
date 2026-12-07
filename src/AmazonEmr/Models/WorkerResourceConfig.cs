using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record WorkerResourceConfig
{
    /// <summary>
    /// The CPU requirements for every worker instance of the worker type.
    /// </summary>
    [JsonPropertyName("cpu")]
    public required string Cpu
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The memory requirements for every worker instance of the worker type.
    /// </summary>
    [JsonPropertyName("memory")]
    public required string Memory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The disk requirements for every worker instance of the worker type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disk")]
    public string? Disk { get; init; }

    /// <summary>
    /// The disk type for every worker instance of the work type. Shuffle optimized disks have higher performance characteristics and are better for shuffle heavy workloads. Default is STANDARD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("diskType")]
    public string? DiskType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
