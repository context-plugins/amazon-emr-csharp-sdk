using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.AutoTerminationPolicyApi;

/// <summary>
/// The inputs of the GetAutoTerminationPolicy operation.
/// </summary>
public sealed record GetAutoTerminationPolicyRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
