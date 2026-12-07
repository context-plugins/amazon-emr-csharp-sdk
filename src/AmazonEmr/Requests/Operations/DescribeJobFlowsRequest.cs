using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the DescribeJobFlows operation.
/// </summary>
public sealed record DescribeJobFlowsRequest
{
    public required XAmzTargetDescribeJobFlows XAmzTarget { get; init; }
}
