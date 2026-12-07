using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioApi;

/// <summary>
/// The inputs of the DescribeStudio operation.
/// </summary>
public sealed record DescribeStudioRequest
{
    public required XAmzTargetDescribeStudio XAmzTarget { get; init; }
}
