using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record MaximumAllowedResources
{
    /// <summary>
    /// The maximum allowed CPU for an application.
    /// </summary>
    [JsonPropertyName("cpu")]
    public required string Cpu
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum allowed resources for an application.
    /// </summary>
    [JsonPropertyName("memory")]
    public required string Memory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum allowed disk for an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disk")]
    public string? Disk { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
