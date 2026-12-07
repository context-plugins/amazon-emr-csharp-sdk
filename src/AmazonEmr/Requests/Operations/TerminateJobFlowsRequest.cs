using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the TerminateJobFlows operation.
/// </summary>
public sealed record TerminateJobFlowsRequest
{
    public required XAmzTargetTerminateJobFlows XAmzTarget { get; init; }
}
