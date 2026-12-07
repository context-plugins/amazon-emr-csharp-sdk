using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record DeleteStudioInput
{
    /// <summary>
    /// The ID of the Amazon EMR Studio.
    /// </summary>
    [JsonPropertyName("StudioId")]
    public required string StudioId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
