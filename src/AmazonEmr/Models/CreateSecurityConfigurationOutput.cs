using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record CreateSecurityConfigurationOutput
{
    /// <summary>
    /// The name of the security configuration.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the security configuration was created.
    /// </summary>
    [JsonPropertyName("CreationDateTime")]
    public required DateTimeOffset CreationDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
