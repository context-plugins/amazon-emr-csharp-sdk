using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record GetOnClusterAppUiPresignedUrlOutput
{
    /// <summary>
    /// Used to determine if the presigned URL is ready.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PresignedURLReady")]
    public bool? PresignedUrlReady { get; init; }

    /// <summary>
    /// The cluster's generated presigned URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PresignedURL")]
    public string? PresignedUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
