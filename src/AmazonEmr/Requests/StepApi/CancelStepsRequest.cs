using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StepApi;

/// <summary>
/// The inputs of the CancelSteps operation.
/// </summary>
public sealed record CancelStepsRequest
{
    public required XAmzTargetAmazonEmrStepApi XAmzTarget { get; init; }
}
