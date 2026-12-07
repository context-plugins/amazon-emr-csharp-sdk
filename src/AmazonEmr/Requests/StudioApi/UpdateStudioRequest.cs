using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioApi;

/// <summary>
/// The inputs of the UpdateStudio operation.
/// </summary>
public sealed record UpdateStudioRequest
{
    public required XAmzTargetUpdateStudio XAmzTarget { get; init; }
}
