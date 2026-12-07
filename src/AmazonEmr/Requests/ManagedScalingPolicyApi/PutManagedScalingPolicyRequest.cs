using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.ManagedScalingPolicyApi;

/// <summary>
/// The inputs of the PutManagedScalingPolicy operation.
/// </summary>
public sealed record PutManagedScalingPolicyRequest
{
    public required XAmzTargetPutManagedScalingPolicy XAmzTarget { get; init; }
}
