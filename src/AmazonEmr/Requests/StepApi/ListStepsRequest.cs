using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StepApi;

/// <summary>
/// The inputs of the ListSteps operation.
/// </summary>
public sealed record ListStepsRequest
{
    public required XAmzTargetListSteps XAmzTarget { get; init; }
}
