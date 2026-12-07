using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record PutAutoScalingPolicyInput
{
    /// <summary>
    /// Specifies the ID of a cluster. The instance group to which the automatic scaling policy is applied is within this cluster.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the ID of the instance group to which the automatic scaling policy is applied.
    /// </summary>
    [JsonPropertyName("InstanceGroupId")]
    public required string InstanceGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("AutoScalingPolicy")]
    public required AutoScalingPolicy AutoScalingPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
