using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.ManagedScalingPolicyApi;

/// <summary>
/// The inputs of the GetManagedScalingPolicy operation.
/// </summary>
public sealed record GetManagedScalingPolicyRequest
{
    public required XAmzTargetAmazonEmrManagedScalingPolicyApi XAmzTarget { get; init; }
}
