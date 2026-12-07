using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Clusters;

/// <summary>
/// The inputs of the RunJobFlow operation.
/// </summary>
public sealed record RunJobFlowRequest
{
    public required XAmzTargetRunJobFlow XAmzTarget { get; init; }
}
