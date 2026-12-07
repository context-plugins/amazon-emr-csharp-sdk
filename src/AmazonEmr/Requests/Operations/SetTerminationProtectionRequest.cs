using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the SetTerminationProtection operation.
/// </summary>
public sealed record SetTerminationProtectionRequest
{
    public required XAmzTargetSetTerminationProtection XAmzTarget { get; init; }
}
