using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.AutoTerminationPolicyApi;

/// <summary>
/// The inputs of the PutAutoTerminationPolicy operation.
/// </summary>
public sealed record PutAutoTerminationPolicyRequest
{
    public required XAmzTargetPutAutoTerminationPolicy XAmzTarget { get; init; }
}
