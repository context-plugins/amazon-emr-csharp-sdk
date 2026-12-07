using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record DescribePersistentAppUiInput
{
    /// <summary>
    /// The identifier for the persistent application user interface.
    /// </summary>
    [JsonPropertyName("PersistentAppUIId")]
    public required string PersistentAppUiId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
