using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record PutAutoScalingPolicyOutput
{
    /// <summary>
    /// Specifies the ID of a cluster. The instance group to which the automatic scaling policy is applied is within this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterId")]
    public string? ClusterId { get; init; }

    /// <summary>
    /// Specifies the ID of the instance group to which the scaling policy is applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroupId")]
    public string? InstanceGroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingPolicy")]
    public AutoScalingPolicyDescription? AutoScalingPolicy { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
