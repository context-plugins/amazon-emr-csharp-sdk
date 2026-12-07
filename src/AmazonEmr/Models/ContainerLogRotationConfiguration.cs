using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ContainerLogRotationConfiguration
{
    /// <summary>
    /// The file size at which to rotate logs. Minimum of 2KB, Maximum of 2GB.
    /// </summary>
    [JsonPropertyName("rotationSize")]
    public required string RotationSize
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of files to keep in container after rotation.
    /// </summary>
    [JsonPropertyName("maxFilesToKeep")]
    public required int MaxFilesToKeep { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
