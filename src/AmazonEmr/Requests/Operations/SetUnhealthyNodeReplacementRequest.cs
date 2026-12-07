using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the SetUnhealthyNodeReplacement operation.
/// </summary>
public sealed record SetUnhealthyNodeReplacementRequest
{
    public required XAmzTargetSetUnhealthyNodeReplacement XAmzTarget { get; init; }
}
