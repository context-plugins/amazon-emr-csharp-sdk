using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.InstanceFleetApi;

/// <summary>
/// The inputs of the AddInstanceFleet operation.
/// </summary>
public sealed record AddInstanceFleetRequest
{
    public required XAmzTargetAmazonEmrInstanceFleetApi XAmzTarget { get; init; }
}
