using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the RemoveAutoScalingPolicy operation.
/// </summary>
public sealed record RemoveAutoScalingPolicyRequest
{
    public required XAmzTargetRemoveAutoScalingPolicy XAmzTarget { get; init; }
}
