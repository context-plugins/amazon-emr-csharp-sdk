using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the TerminateSession operation.
/// </summary>
public sealed record TerminateSessionRequest
{
    public required XAmzTargetTerminateSession XAmzTarget { get; init; }
}
