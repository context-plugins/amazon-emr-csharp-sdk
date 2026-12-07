using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record GetBlockPublicAccessConfigurationOutput
{
    [JsonPropertyName("BlockPublicAccessConfiguration")]
    public required BlockPublicAccessConfiguration BlockPublicAccessConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("BlockPublicAccessConfigurationMetadata")]
    public required BlockPublicAccessConfigurationMetadata BlockPublicAccessConfigurationMetadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
