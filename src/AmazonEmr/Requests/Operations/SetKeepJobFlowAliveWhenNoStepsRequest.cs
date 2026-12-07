using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the SetKeepJobFlowAliveWhenNoSteps operation.
/// </summary>
public sealed record SetKeepJobFlowAliveWhenNoStepsRequest
{
    public required XAmzTargetSetKeepJobFlowAliveWhenNoSteps XAmzTarget { get; init; }
}
