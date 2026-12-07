using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.AutoTerminationPolicyApi;

/// <summary>
/// The inputs of the RemoveAutoTerminationPolicy operation.
/// </summary>
public sealed record RemoveAutoTerminationPolicyRequest
{
    public required XAmzTargetRemoveAutoTerminationPolicy XAmzTarget { get; init; }
}
