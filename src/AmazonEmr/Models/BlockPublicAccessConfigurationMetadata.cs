using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record BlockPublicAccessConfigurationMetadata
{
    /// <summary>
    /// The date and time that the configuration was created.
    /// </summary>
    [JsonPropertyName("CreationDateTime")]
    public required DateTimeOffset CreationDateTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name that created or last modified the configuration.
    /// </summary>
    [JsonPropertyName("CreatedByArn")]
    public required string CreatedByArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
