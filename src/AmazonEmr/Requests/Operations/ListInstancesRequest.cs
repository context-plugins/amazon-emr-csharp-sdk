using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the ListInstances operation.
/// </summary>
public sealed record ListInstancesRequest
{
    public required XAmzTargetListInstances XAmzTarget { get; init; }
}
