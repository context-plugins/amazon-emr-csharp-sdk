using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ContainerProvider
{
    /// <summary>
    /// The type of the container provider. Amazon EKS is the only supported type as of now.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("type")]
    public string Type { get; private init; } = "EKS";

    /// <summary>
    /// The ID of the container cluster.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("info")]
    public ContainerInfo? Info { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
