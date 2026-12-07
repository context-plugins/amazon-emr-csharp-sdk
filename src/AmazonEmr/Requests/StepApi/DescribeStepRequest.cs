using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StepApi;

/// <summary>
/// The inputs of the DescribeStep operation.
/// </summary>
public sealed record DescribeStepRequest
{
    public required XAmzTargetDescribeStep XAmzTarget { get; init; }
}
