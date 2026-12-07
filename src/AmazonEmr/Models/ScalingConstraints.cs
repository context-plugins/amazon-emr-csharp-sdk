using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ScalingConstraints
{
    /// <summary>
    /// The lower boundary of Amazon EC2 instances in an instance group below which scaling activities are not allowed to shrink. Scale-in activities will not terminate instances below this boundary.
    /// </summary>
    [JsonPropertyName("MinCapacity")]
    public required int MinCapacity { get; init; }

    /// <summary>
    /// The upper boundary of Amazon EC2 instances in an instance group beyond which scaling activities are not allowed to grow. Scale-out activities will not add instances beyond this boundary.
    /// </summary>
    [JsonPropertyName("MaxCapacity")]
    public required int MaxCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
