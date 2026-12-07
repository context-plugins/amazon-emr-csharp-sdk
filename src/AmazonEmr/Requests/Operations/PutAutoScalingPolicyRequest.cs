using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the PutAutoScalingPolicy operation.
/// </summary>
public sealed record PutAutoScalingPolicyRequest
{
    public required XAmzTargetPutAutoScalingPolicy XAmzTarget { get; init; }
}
