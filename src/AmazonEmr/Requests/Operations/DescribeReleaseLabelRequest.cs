using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the DescribeReleaseLabel operation.
/// </summary>
public sealed record DescribeReleaseLabelRequest
{
    public required XAmzTargetDescribeReleaseLabel XAmzTarget { get; init; }
}
