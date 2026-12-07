using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the AddJobFlowSteps operation.
/// </summary>
public sealed record AddJobFlowStepsRequest
{
    public required XAmzTargetAddJobFlowSteps XAmzTarget { get; init; }
}
