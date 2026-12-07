using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record ScalingActionAmazonEmrInstanceGroupApi
{
    /// <summary>
    /// Not available for instance groups. Instance groups use the market type specified for the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Market")]
    public MarketScalingAction? Market { get; init; }

    [JsonPropertyName("SimpleScalingPolicyConfiguration")]
    public required SimpleScalingPolicyConfiguration SimpleScalingPolicyConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
