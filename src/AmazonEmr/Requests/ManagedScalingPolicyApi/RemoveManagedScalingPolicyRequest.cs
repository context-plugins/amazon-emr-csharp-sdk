using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.ManagedScalingPolicyApi;

/// <summary>
/// The inputs of the RemoveManagedScalingPolicy operation.
/// </summary>
public sealed record RemoveManagedScalingPolicyRequest
{
    public required XAmzTargetRemoveManagedScalingPolicy XAmzTarget { get; init; }
}
