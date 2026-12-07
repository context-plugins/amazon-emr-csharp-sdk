using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record GetAutoTerminationPolicyInput
{
    /// <summary>
    /// Specifies the ID of the Amazon EMR cluster for which the auto-termination policy will be fetched.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
