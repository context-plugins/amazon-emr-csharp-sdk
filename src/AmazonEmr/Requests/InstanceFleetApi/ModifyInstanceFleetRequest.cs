using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.InstanceFleetApi;

/// <summary>
/// The inputs of the ModifyInstanceFleet operation.
/// </summary>
public sealed record ModifyInstanceFleetRequest
{
    public required XAmzTargetModifyInstanceFleet XAmzTarget { get; init; }
}
