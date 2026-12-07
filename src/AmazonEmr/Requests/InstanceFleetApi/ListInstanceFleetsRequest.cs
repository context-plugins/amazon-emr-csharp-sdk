using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.InstanceFleetApi;

/// <summary>
/// The inputs of the ListInstanceFleets operation.
/// </summary>
public sealed record ListInstanceFleetsRequest
{
    public required XAmzTargetListInstanceFleets XAmzTarget { get; init; }
}
