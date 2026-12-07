using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the RunJobFlow2 operation.
/// </summary>
public sealed record RunJobFlow2Request
{
    public required XAmzTargetRunJobFlow XAmzTarget { get; init; }
}
